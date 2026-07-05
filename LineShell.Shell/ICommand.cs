using LineShell.Utils;

namespace LineShell.Shell;

/// <summary>
/// Defines the contract that all LineShell commands must implement.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// Gets the name of the command (e.g., "echo", "help").
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the description of the command to be shown in the help menu.
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Executes the command asynchronously with the provided arguments.
    /// </summary>
    /// <param name="args">The arguments passed to the command.</param>
    /// <returns>A collection of ShellOutput to be rendered on the screen.</returns>
    Task<IEnumerable<ShellOutput>> ExecuteAsync(string[] args);
}