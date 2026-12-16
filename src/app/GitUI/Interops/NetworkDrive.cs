using Windows.Win32;
using Windows.Win32.Foundation;

namespace GitUI.Interops;

/// <summary>
///  Provides access to the drive letters which are mapped to network shares.
/// </summary>
internal static class NetworkDrive
{
    private const string DevicePathPrefix = @"\\.\";
    private const string ExtendedPathPrefix = @"\\?\";
    private const string UncPathPrefix = @"\\";

    /// <summary>
    ///  Converts a UNC path to the same path on a mapped network drive.
    /// </summary>
    /// <param name="uncPath">The UNC path.</param>
    /// <returns>The existing path starting with a drive letter or <see langword="null"/> if there is no suitable mapped drive.</returns>
    public static string? GetMappedPath(string uncPath)
    {
        // The drive might be disconnected or its share might be reported wrongly by the network provider
        return GetMappedPaths(uncPath, GetMappedDrives()).FirstOrDefault(Directory.Exists);
    }

    internal static IEnumerable<string> GetMappedPaths(string uncPath, IEnumerable<(string Drive, string Share)> mappedDrives)
    {
        foreach ((string drive, string mappedShare) in mappedDrives.OrderByDescending(mappedDrive => mappedDrive.Share.Length))
        {
            string share = mappedShare.TrimEnd(Path.DirectorySeparatorChar);
            if (uncPath.StartsWith(share, StringComparison.OrdinalIgnoreCase)
                && (uncPath.Length == share.Length || uncPath[share.Length] == Path.DirectorySeparatorChar))
            {
                yield return $"{drive}{Path.DirectorySeparatorChar}{uncPath[share.Length..].TrimStart(Path.DirectorySeparatorChar)}";
            }
        }
    }

    /// <summary>
    ///  Indicates whether the path denotes a network location without a drive letter.
    /// </summary>
    public static bool IsUncPath(string path)
        => path.StartsWith(UncPathPrefix, StringComparison.Ordinal)
            && !path.StartsWith(DevicePathPrefix, StringComparison.Ordinal)
            && !path.StartsWith(ExtendedPathPrefix, StringComparison.Ordinal);

    private static IEnumerable<(string Drive, string Share)> GetMappedDrives()
    {
        foreach (DriveInfo driveInfo in DriveInfo.GetDrives())
        {
            if (driveInfo.DriveType != DriveType.Network)
            {
                continue;
            }

            string drive = driveInfo.Name.TrimEnd(Path.DirectorySeparatorChar);
            if (GetShare(drive) is string share)
            {
                yield return (drive, share);
            }
        }
    }

    private static string? GetShare(string drive)
    {
        const int maxLength = 1024;
        Span<char> share = stackalloc char[maxLength];
        uint length = maxLength;

        return PInvoke.WNetGetConnection(drive, share, ref length) == WIN32_ERROR.NO_ERROR
            ? share[..share.IndexOf('\0')].ToString()
            : null;
    }
}
