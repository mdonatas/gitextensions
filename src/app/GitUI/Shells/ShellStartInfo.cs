namespace GitUI.Shells;

/// <summary>
///  Describes how to start an interactive shell in a working directory.
/// </summary>
/// <param name="CommandLine">The command line which starts the shell.</param>
/// <param name="StartupDirectory">The directory to start the process in. It differs from the working directory if the shell does not support that directly.</param>
public readonly record struct ShellStartInfo(string CommandLine, string StartupDirectory);
