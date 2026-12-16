using GitUI.Shells;

namespace GitUITests.Shells;

public sealed class CmdShellTests
{
    private const string LocalPath = @"C:\Projects\My Repo\";
    private const string MappedPath = @"W:\stack\My Repo\";
    private const string UncPath = @"\\server\share\stack\My Repo\";

    [Test]
    public void GetChangeDirCommand_should_change_drive_for_local_path()
    {
        CmdShell shell = new(GetUnexpectedMappedPath);

        shell.GetChangeDirCommand(LocalPath).Should().Be($@"cd /D ""{LocalPath}""");
    }

    [Test]
    public void GetChangeDirCommand_should_use_mapped_drive_for_unc_path()
    {
        CmdShell shell = new(GetMappedPath);

        shell.GetChangeDirCommand(UncPath).Should().Be($@"cd /D ""{MappedPath}""");
    }

    [Test]
    public void GetChangeDirCommand_should_map_drive_for_unc_path_without_mapped_drive()
    {
        CmdShell shell = new(_ => null);

        shell.GetChangeDirCommand(UncPath).Should().Be($@"pushd ""{UncPath}""");
    }

    [Test]
    public void GetStartInfo_should_start_in_local_path()
    {
        CmdShell shell = new(GetUnexpectedMappedPath);

        shell.GetStartInfo(LocalPath).Should().Be(new ShellStartInfo(shell.ExecutableCommandLine!, LocalPath));
    }

    [Test]
    public void GetStartInfo_should_start_in_mapped_drive_for_unc_path()
    {
        CmdShell shell = new(GetMappedPath);

        shell.GetStartInfo(UncPath).Should().Be(new ShellStartInfo(shell.ExecutableCommandLine!, MappedPath));
    }

    [Test]
    public void GetStartInfo_should_map_drive_for_unc_path_without_mapped_drive()
    {
        CmdShell shell = new(_ => null);

        shell.GetStartInfo(UncPath).Should().Be(new ShellStartInfo($@"{shell.ExecutableCommandLine} /K pushd ""{UncPath}""", Environment.SystemDirectory));
    }

    private static string? GetMappedPath(string path)
    {
        path.Should().Be(UncPath);
        return MappedPath;
    }

    private static string? GetUnexpectedMappedPath(string path)
        => throw new InvalidOperationException($"Unexpected lookup of {path}");
}
