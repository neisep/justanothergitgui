using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace JustAnotherGitGui.Services;

public sealed class GitCli(string directory, CancellationToken cancellation = default, string executable = "git",
    bool requireRoot = false)
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    public string DirectoryPath { get; } = Normalize(directory);

    private static string Normalize(string folder)
    {
        // Sessions saved by the Rust client can contain verbatim Windows paths.
        if (OperatingSystem.IsWindows())
        {
            if (folder.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase)) folder = @"\\" + folder[8..];
            else if (folder.StartsWith(@"\\?\", StringComparison.Ordinal)) folder = folder[4..];
        }
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder));
    }

    public Task<string> Run(params string[] args) => Execute(args);

    public Task<string> Execute(string[] args, bool differenceAllowed = false, string? githubToken = null, string? input = null) =>
        Execute(args, reader => reader.ReadToEndAsync(), differenceAllowed, githubToken, input);

    internal async Task<T> Execute<T>(string[] args, Func<StreamReader, Task<T>> reader,
        bool differenceAllowed = false, string? githubToken = null, string? input = null, bool patch = false)
    {
        cancellation.ThrowIfCancellationRequested();
        var info = new ProcessStartInfo(executable)
        {
            WorkingDirectory = DirectoryPath, CreateNoWindow = true, UseShellExecute = false,
            RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var key in new[] { "GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_COMMON_DIR", "GIT_OBJECT_DIRECTORY" })
            info.Environment.Remove(key);
        if (requireRoot)
        {
            // Only FindRoot may discover a parent repository. A linked checkout has a .git file.
            if (!Path.Exists(Path.Combine(DirectoryPath, ".git")))
                throw new InvalidOperationException("The repository is missing. Check the folder and reopen it.");
            if (Directory.GetParent(DirectoryPath) is { } parent)
                info.Environment["GIT_CEILING_DIRECTORIES"] = parent.FullName;
        }
        info.Environment["GIT_TERMINAL_PROMPT"] = "0";
        info.Environment["GIT_MERGE_AUTOEDIT"] = "no";
        info.Environment["GIT_EDITOR"] = "true";
        info.ArgumentList.Add("--literal-pathspecs");
        info.ArgumentList.Add("--no-pager");
        info.ArgumentList.Add("-c");
        info.ArgumentList.Add("color.ui=false");
        if (githubToken != null)
        {
            var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes("x-access-token:" + githubToken));
            info.Environment["JAGG_AUTH"] = "Authorization: Basic " + basic;
            info.ArgumentList.Add("--config-env=http.https://github.com/.extraHeader=JAGG_AUTH");
            info.ArgumentList.Add("-c");
            info.ArgumentList.Add("http.followRedirects=false");
        }
        foreach (var arg in args) info.ArgumentList.Add(arg);
        using var process = new Process { StartInfo = info };
        try { process.Start(); }
        catch (Win32Exception error)
        {
            throw new InvalidOperationException("Cannot start Git. Check the directory and Git installation.", error);
        }

        void Stop()
        {
            try { process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { } // Already exited
        }
        using var registration = cancellation.Register(Stop);
        var errorText = process.StandardError.ReadToEndAsync();
        T output;
        string stderr;
        try
        {
            if (input != null)
                await process.StandardInput.BaseStream.WriteAsync(Encoding.UTF8.GetBytes(input), cancellation).ConfigureAwait(false);
            process.StandardInput.Close();
            // Never replace bytes in a ref or path, or strip a leading BOM from a name.
            // Patch contents, on the other hand, may be in a legacy encoding.
            using var stdout = new StreamReader(process.StandardOutput.BaseStream,
                patch ? Encoding.UTF8 : StrictUtf8, detectEncodingFromByteOrderMarks: false);
            // A hook helper can outlive Git and keep either pipe open after cancellation.
            output = await reader(stdout).WaitAsync(cancellation).ConfigureAwait(false);
        }
        catch (DecoderFallbackException error)
        {
            Stop();
            cancellation.ThrowIfCancellationRequested();
            throw new InvalidOperationException("Git returned data that cannot be decoded safely as UTF-8.", error);
        }
        catch
        {
            // A malformed record can stop the parser while Git is still writing.
            Stop();
            cancellation.ThrowIfCancellationRequested();
            throw;
        }
        finally
        {
            await process.WaitForExitAsync().ConfigureAwait(false);
            stderr = await errorText.WaitAsync(cancellation).ConfigureAwait(false);
        }
        cancellation.ThrowIfCancellationRequested();
        if (process.ExitCode == 0 || (differenceAllowed && process.ExitCode == 1))
            return output;
        var message = stderr.Trim();
        if (githubToken != null)
            message = "Authenticated Git operation failed. Check access, branch and network.";
        message = Regex.Replace(message, @"(?i)https?://\S+@", "https://[redacted]@");
        throw new InvalidOperationException(message.Length > 0 ? message : $"Git exited with code {process.ExitCode}.");
    }
}
