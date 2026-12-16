namespace GitUI.Shells;

/// <summary>
///  Provides access to the available shell descriptors.
/// </summary>
public interface IShellProvider
{
    /// <summary>
    ///  Gets all available shell descriptors.
    /// </summary>
    /// <returns>A read-only list of shell descriptors.</returns>
    IReadOnlyList<IShellDescriptor> GetShells();

    /// <summary>
    ///  Gets the shell descriptor for the specified shell name, or the default shell if not found.
    /// </summary>
    /// <param name="name">The name of the shell to retrieve.</param>
    /// <returns>The matching <see cref="IShellDescriptor"/>, or the default shell if not found.</returns>
    IShellDescriptor GetShell(string? name);

    /// <summary>
    ///  Gets the command line and the directory for starting the specified shell type in the working directory.
    /// </summary>
    /// <param name="shellType">The name of the shell type.</param>
    /// <param name="workDir">The working directory path.</param>
    /// <returns>The start info for the shell, or for the default console command line as fallback.</returns>
    ShellStartInfo GetShellStartInfo(string? shellType, string workDir);
}
