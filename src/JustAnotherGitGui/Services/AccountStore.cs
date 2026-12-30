using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace JustAnotherGitGui.Services;

public interface IAccountStore
{
    Task<Account?> Load(CancellationToken ct);
    Task Save(Account account, CancellationToken ct);
    Task Delete(CancellationToken ct);
}

// The .NET client has a separate credential so sign-out leaves the Rust session intact.
public sealed class AccountStore : IAccountStore
{
    private const string Target = "justanothergitgui-dotnet";

    public async Task<Account?> Load(CancellationToken ct = default)
    {
        var json = OperatingSystem.IsWindows()
            ? await Task.Run(ReadCredential, ct)
            : await LinuxKeyring.Load(Target, ct);
        ct.ThrowIfCancellationRequested();
        if (json == null) return null;
        Account? account;
        try { account = JsonSerializer.Deserialize(json, GitHubJson.Default.Account); }
        catch (JsonException) { throw new InvalidDataException("Invalid saved account. Sign in again."); }
        if (string.IsNullOrWhiteSpace(account?.Login) || string.IsNullOrWhiteSpace(account.Token))
            throw new InvalidDataException("Invalid saved account. Sign in again.");
        return account;
    }

    public Task Save(Account account, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(account, GitHubJson.Default.Account);
        return OperatingSystem.IsWindows()
            ? Task.Run(() => WriteCredential(json), ct)
            : LinuxKeyring.Save(Target, json, ct);
    }

    public Task Delete(CancellationToken ct = default) => OperatingSystem.IsWindows()
        ? Task.Run(DeleteCredential, ct)
        : LinuxKeyring.Delete(Target, ct);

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

    private const int NotFound = 1168;

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool CredWriteW(ref Credential credential, uint flags);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    private static extern bool CredReadW(string target, uint type, uint flags, out IntPtr credential);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    private static extern bool CredDeleteW(string target, uint type, uint flags);
    [DllImport("advapi32.dll")] private static extern void CredFree(IntPtr buffer);

    private static void DeleteCredential()
    {
        if (!CredDeleteW(Target, 1, 0) && Marshal.GetLastPInvokeError() != NotFound)
            throw new InvalidOperationException("Could not remove saved sign-in.");
    }

    private static string? ReadCredential()
    {
        if (!CredReadW(Target, 1, 0, out var ptr))
        {
            if (Marshal.GetLastPInvokeError() == NotFound) return null;
            throw new InvalidOperationException("Cannot read GitHub sign-in from Windows Credential Manager.");
        }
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
