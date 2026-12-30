using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace JustAnotherGitGui.Services;

public sealed class GitCli(string directory, CancellationToken cancellation = default, string executable = "git")
{
    public string DirectoryPath { get; } = Path.GetFullPath(directory);

    public Task<string> Run(params string[] args) => Execute(args);

    public Task<string> Execute(string[] args, bool differenceAllowed = false, string? githubToken = null, string? input = null) =>
        Execute(args, reader => reader.ReadToEndAsync(), differenceAllowed, githubToken, input);

    internal async Task<T> Execute<T>(string[] args, Func<StreamReader, Task<T>> reader,
        bool differenceAllowed = false, string? githubToken = null, string? input = null)
    {
        cancellation.ThrowIfCancellationRequested();
        var info = new ProcessStartInfo(executable)
        {
            WorkingDirectory = DirectoryPath, CreateNoWindow = true, UseShellExecute = false,
            RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var key in new[] { "GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_COMMON_DIR", "GIT_OBJECT_DIRECTORY" })
            info.Environment.Remove(key);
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
            output = await reader(process.StandardOutput).ConfigureAwait(false);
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
            stderr = await errorText.ConfigureAwait(false);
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
