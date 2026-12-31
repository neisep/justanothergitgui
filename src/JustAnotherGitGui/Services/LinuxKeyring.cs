using System.Runtime.InteropServices;

namespace JustAnotherGitGui.Services;

// Keep the same "application" attribute as secret-tool. Use the non-variadic
// libsecret API so a desktop with Secret Service needs no extra CLI package.
internal static class LinuxKeyring
{
    private const string Secret = "libsecret-1.so.0";
    private const string GLib = "libglib-2.0.so.0";

    public static Task<string?> Load(string target, CancellationToken ct) =>
        Run(target, ct, (attributes, cancel) =>
        {
            var password = secret_password_lookupv_sync(0, attributes, cancel, out var error);
            Check(error, ct);
            if (password == 0) return null;
            try { return Marshal.PtrToStringUTF8(password); }
            finally { secret_password_free(password); }
        });

    public static Task Save(string target, string json, CancellationToken ct) =>
        Run(target, ct, (attributes, cancel) =>
        {
            var stored = secret_password_storev_sync(0, attributes, 0, "Just Another Git GUI", json, cancel, out var error);
            Check(error, ct);
            if (!stored) throw new InvalidOperationException("Could not save GitHub sign-in.");
            return null;
        });

    public static Task Delete(string target, CancellationToken ct) =>
        Run(target, ct, (attributes, cancel) =>
        {
            var removed = secret_password_clearv_sync(0, attributes, cancel, out var error);
            Check(error, ct);
            if (!removed) throw new InvalidOperationException("Could not remove saved sign-in. Check that the keyring is unlocked.");
            return null;
        });

    private static void Check(nint error, CancellationToken ct)
    {
        if (error == 0) return;
        g_error_free(error);
        ct.ThrowIfCancellationRequested();
        throw new InvalidOperationException("Cannot access the GitHub sign-in. Check that the system keyring is running and unlocked.");
    }

    private static Task<string?> Run(string target, CancellationToken ct, Func<nint, nint, string?> operation) =>
        Task.Run(() =>
        {
            try
            {
                var cancel = g_cancellable_new();
                var attributes = g_hash_table_new(0, 0);
                var key = Marshal.StringToCoTaskMemUTF8("application");
                var value = Marshal.StringToCoTaskMemUTF8(target);
                try
                {
                    g_hash_table_insert(attributes, key, value);
                    using var registration = ct.Register(() => g_cancellable_cancel(cancel));
                    return operation(attributes, cancel);
                }
                finally
                {
                    g_object_unref(cancel);
                    g_hash_table_unref(attributes);
                    Marshal.FreeCoTaskMem(key);
                    Marshal.FreeCoTaskMem(value);
                }
            }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
            {
                throw new InvalidOperationException("Install libsecret and a Secret Service keyring to remember GitHub sign-ins.", ex);
            }
        }, ct);

    [DllImport(Secret)] private static extern nint secret_password_lookupv_sync(nint schema, nint attributes, nint cancel, out nint error);
    [DllImport(Secret)] private static extern bool secret_password_storev_sync(nint schema, nint attributes, nint collection,
        string label, string password, nint cancel, out nint error);
    [DllImport(Secret)] private static extern bool secret_password_clearv_sync(nint schema, nint attributes, nint cancel, out nint error);
    [DllImport(Secret)] private static extern void secret_password_free(nint password);
    [DllImport(GLib)] private static extern nint g_hash_table_new(nint hash, nint equal);
    [DllImport(GLib)] private static extern bool g_hash_table_insert(nint table, nint key, nint value);
    [DllImport(GLib)] private static extern void g_hash_table_unref(nint table);
    [DllImport(GLib)] private static extern void g_error_free(nint error);
    [DllImport("libgio-2.0.so.0")] private static extern nint g_cancellable_new();
    [DllImport("libgio-2.0.so.0")] private static extern void g_cancellable_cancel(nint cancel);
    [DllImport("libgobject-2.0.so.0")] private static extern void g_object_unref(nint obj);
}
