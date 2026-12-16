using GitCommands;
using GitUI.Interops;
using GitUI.Properties;

namespace GitUI.Shells;

/// <summary>
///  Describes the Windows command processor.
/// </summary>
/// <remarks>
///  It does not support UNC paths as current directory, but falls back to the Windows directory. Hence a drive letter is needed for network paths.
/// </remarks>
public class CmdShell : ShellDescriptor
{
    private readonly Func<string, string?> _getMappedPath;

    public CmdShell()
        : this(NetworkDrive.GetMappedPath)
    {
    }

    internal CmdShell(Func<string, string?> getMappedPath)
    {
        _getMappedPath = getMappedPath;

        Name = "cmd";
        Icon = Images.cmd;

        ExecutableName = "cmd.exe";
        if (PathUtil.TryFindShellPath(ExecutableName, out string? exePath))
        {
            ExecutablePath = exePath;
            ExecutableCommandLine = exePath.Quote();
        }
    }

    public override string GetChangeDirCommand(string path)
        => GetDriveLetterPath(path) is string driveLetterPath
            ? $"cd /D {driveLetterPath.QuoteNE()}"
            : GetMapDriveAndChangeDirCommand(path);

    public override ShellStartInfo GetStartInfo(string workDir)
        => GetDriveLetterPath(workDir) is string driveLetterPath
            ? base.GetStartInfo(driveLetterPath)
            : new ShellStartInfo($"{ExecutableCommandLine} /K {GetMapDriveAndChangeDirCommand(workDir)}", Environment.SystemDirectory);

    private string? GetDriveLetterPath(string path)
        => NetworkDrive.IsUncPath(path) ? _getMappedPath(path) : path;

    private static string GetMapDriveAndChangeDirCommand(string path)
        => $"pushd {path.QuoteNE()}";
}
