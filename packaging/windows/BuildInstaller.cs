#:property PublishAot=false
// Build from the portable archive so that both packages contain exactly the same client.
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run --file packaging/windows/BuildInstaller.cs -- <win-x64.zip>");
    return 1;
}

var zip = Path.GetFullPath(args[0]);
var output = Path.Combine(Path.GetDirectoryName(zip)!, "JustAnotherGitGui-win-x64-Setup.exe");
if (string.Equals(zip, output, StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("The input archive must be separate from the setup executable.");
    return 1;
}
var work = Directory.CreateTempSubdirectory("jagg-nsis-");
try
{
    var app = Path.Combine(work.FullName, "app");
    ZipFile.ExtractToDirectory(zip, app);
    using (var exe = new PEReader(File.OpenRead(Path.Combine(app, "JustAnotherGitGui.exe"))))
        if (exe.PEHeaders.CoffHeader.Machine != Machine.Amd64)
            throw new InvalidDataException("Expected a Windows x64 executable.");

    foreach (var name in new[] { "JustAnotherGitGui.dll", "JustAnotherGitGui.runtimeconfig.json",
                                 "JustAnotherGitGui.deps.json", "coreclr.dll", "hostfxr.dll" })
        if (!File.Exists(Path.Combine(app, name)))
            throw new InvalidDataException($"Missing {name} in the self-contained Windows package.");

    File.Copy("LICENSE", Path.Combine(app, "LICENSE.txt"));

    // Compile an exact removal list into the uninstaller. Never recursively delete an install directory.
    using (var list = new StreamWriter(Path.Combine(work.FullName, "remove.nsh"), false, Encoding.UTF8))
    {
        var directories = new List<string>();
        foreach (var path in Directory.EnumerateFileSystemEntries(app, "*", SearchOption.AllDirectories)
                                      .OrderDescending(StringComparer.Ordinal))
        {
            var relative = Path.GetRelativePath(app, path).Replace('/', '\\');
            if (!Regex.IsMatch(Path.GetFileName(path), @"\A[\w. +\-]*[\w+\-]\z") ||
                relative.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase) ||
                relative.Equals("Uninstall.exe", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Unexpected path in Windows package: {relative}");
            if (Directory.Exists(path))
                directories.Add(relative);
            else
                list.WriteLine($"Delete \"$INSTDIR\\{relative}\"");
        }
        list.WriteLine("IfErrors failed");
        // Remove children before parents. Non-empty directories belong to the user.
        foreach (var directory in directories)
            list.WriteLine($"RMDir \"$INSTDIR\\{directory}\"");
    }

    var compiler = new ProcessStartInfo("makensis")
    {
        WorkingDirectory = work.FullName,
        ArgumentList = { "-V2", "-WX", "-NOCD", "-INPUTCHARSET", "UTF8", Path.GetFullPath("packaging/windows/Installer.nsi") }
    };
    using var process = Process.Start(compiler)!;
    process.WaitForExit();
    if (process.ExitCode != 0)
        return process.ExitCode;

    File.Move(Path.Combine(work.FullName, Path.GetFileName(output)), output, overwrite: true);
    Console.WriteLine(output);
    return 0;
}
catch (Exception error) when (error is IOException or InvalidDataException or BadImageFormatException
                              or UnauthorizedAccessException or Win32Exception)
{
    Console.Error.WriteLine($"Could not build the installer. {error.Message}");
    return 1;
}
finally
{
    work.Delete(recursive: true);
}
