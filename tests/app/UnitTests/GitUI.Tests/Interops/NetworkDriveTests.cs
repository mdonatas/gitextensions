using GitUI.Interops;

namespace GitUITests.Interops;

public sealed class NetworkDriveTests
{
    private static readonly (string Drive, string Share)[] _mappedDrives =
    [
        ("V:", @"\\server\share"),
        ("W:", @"\\Server\share\nested\"),
        ("Z:", @"\\server\home"),
    ];

    [TestCase(@"\\server\share", @"V:\")]
    [TestCase(@"\\server\share\", @"V:\")]
    [TestCase(@"\\SERVER\Share\My Repo\", @"V:\My Repo\")]
    [TestCase(@"\\server\share\nested\repo", @"W:\repo", @"V:\nested\repo")]
    [TestCase(@"\\server\share\nested2\repo", @"V:\nested2\repo")]
    [TestCase(@"\\server\home\repo", @"Z:\repo")]
    [TestCase(@"\\server\share2\repo")]
    [TestCase(@"\\other\share\repo")]
    public void GetMappedPaths_should_return_paths_on_matching_drives_with_closest_first(string uncPath, params string[] expected)
    {
        NetworkDrive.GetMappedPaths(uncPath, _mappedDrives).Should().Equal(expected);
    }

    [TestCase(@"\\server\share\repo", true)]
    [TestCase(@"\\wsl$\Ubuntu\home", true)]
    [TestCase(@"\\?\C:\repo", false)]
    [TestCase(@"\\.\C:\repo", false)]
    [TestCase(@"C:\repo", false)]
    [TestCase("", false)]
    public void IsUncPath_should_return_expected(string path, bool expected)
    {
        NetworkDrive.IsUncPath(path).Should().Be(expected);
    }
}
