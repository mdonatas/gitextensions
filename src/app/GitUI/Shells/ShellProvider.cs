using ConEmu.WinForms;

namespace GitUI.Shells;

public class ShellProvider : IShellProvider
{
    private static IShellDescriptor DefaultShell = new BashShell();
    private static readonly IShellDescriptor[] Shells = [DefaultShell, new CmdShell(), new PwshShell(), new PowerShellShell()];

    public IReadOnlyList<IShellDescriptor> GetShells() => Shells;

    public IShellDescriptor GetShell(string? name) => Shells.FirstOrDefault(s => s.Name == name) ?? DefaultShell;

    public ShellStartInfo GetShellStartInfo(string? shellType, string workDir)
    {
        IShellDescriptor shell = GetShell(shellType);

        if (!shell.HasExecutable || shell.ExecutableCommandLine is null)
        {
            // Fallback to default if ExecutableCommandLine is not set
            return new ShellStartInfo(ConEmuConstants.DefaultConsoleCommandLine, workDir);
        }

        return shell.GetStartInfo(workDir);
    }
}
