using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace JustAnotherGitGui.Services;

// The .NET client has a separate credential so sign-out leaves the Rust session intact.
public sealed class AccountStore
{
    private const string Target = "justanothergitgui-dotnet";

    public async Task<Account> Load(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        string json = OperatingSystem.IsWindows() ? ReadCredential() : await Secret("lookup", ct);
        Account? account;
        try { account = JsonSerializer.Deserialize(json, GitHubJson.Default.Account); }
        catch (JsonException) { throw new InvalidDataException("Invalid saved account. Sign in again."); }
        if (string.IsNullOrWhiteSpace(account?.Login) || string.IsNullOrWhiteSpace(account.Token))
            throw new InvalidDataException("Invalid saved account. Sign in again.");
        return account;
    }

    public async Task Save(Account account, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var json = JsonSerializer.Serialize(account, GitHubJson.Default.Account);
        if (OperatingSystem.IsWindows()) WriteCredential(json);
        else await Secret("store", ct, json);
    }

    public async Task Delete(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (!OperatingSystem.IsWindows()) await Secret("clear", ct);
        else if (!CredDeleteW(Target, 1, 0)) throw new InvalidOperationException("Could not remove saved sign-in.");
    }

    private static async Task<string> Secret(string command, CancellationToken ct, string? json = null)
    {
        var start = new ProcessStartInfo("secret-tool")
        {
            UseShellExecute = false, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true
        };
        start.ArgumentList.Add(command);
        if (json != null) start.ArgumentList.Add("--label=Just Another Git GUI");
        start.ArgumentList.Add("application");
        start.ArgumentList.Add(Target);
        using var process = new Process { StartInfo = start };
        try { process.Start(); }
        catch (Win32Exception error)
        {
            throw new InvalidOperationException("Cannot start secret-tool. Install libsecret-tools for keyring access.", error);
        }
        using var registration = ct.Register(() =>
        {
            try { process.Kill(); }
            catch (InvalidOperationException) { } // Already exited
        });
        var output = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        if (json != null) await process.StandardInput.WriteAsync(json.AsMemory(), ct);
        process.StandardInput.Close();
        await process.WaitForExitAsync();
        await Task.WhenAll(output, stderr);
        ct.ThrowIfCancellationRequested();
        if (process.ExitCode != 0) throw new InvalidOperationException("Keyring unavailable or no saved sign-in.");
        return await output;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Credential
    {
        public uint Flags, Type;
        public string TargetName;
        public IntPtr Comment;
        public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
        public int Size;
        public IntPtr Blob;
        public uint Persist, Count;
        public IntPtr Attributes, Alias;
        public string Username;
    }

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)] private static extern bool CredWriteW(ref Credential credential, uint flags);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)] private static extern bool CredReadW(string target, uint type, uint flags, out IntPtr credential);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode)] private static extern bool CredDeleteW(string target, uint type, uint flags);
    [DllImport("advapi32.dll")] private static extern void CredFree(IntPtr buffer);

    private static string ReadCredential()
    {
        if (!CredReadW(Target, 1, 0, out var ptr)) throw new InvalidOperationException("No saved GitHub sign-in.");
        try
        {
            var c = Marshal.PtrToStructure<Credential>(ptr);
            return Marshal.PtrToStringUni(c.Blob, c.Size / 2);
        }
        finally { CredFree(ptr); }
    }

    private static void WriteCredential(string json)
    {
        var c = new Credential { Type = 1, TargetName = Target, Username = "GitHub", Persist = 2,
            Blob = Marshal.StringToCoTaskMemUni(json), Size = Encoding.Unicode.GetByteCount(json) };
        try
        {
            if (!CredWriteW(ref c, 0)) throw new InvalidOperationException("Cannot save GitHub sign-in.");
        }
        finally { Marshal.ZeroFreeCoTaskMemUnicode(c.Blob); }
    }
}
