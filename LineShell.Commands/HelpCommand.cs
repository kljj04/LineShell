using LineShell.Shell;
using LineShell.Utils;

namespace LineShell.Commands;

/// <summary>
/// A command that displays all available custom commands and their descriptions.
/// </summary>
public class HelpCommand : ICommand
{
    private readonly ShellEngine _engine;

    public string Name => "help";
    public string Description => "Displays the list of all available custom commands.";

    /// <summary>
    /// Initializes a new instance of HelpCommand with the reference to the ShellEngine.
    /// </summary>
    public HelpCommand(ShellEngine engine)
    {
        _engine = engine;
    }

    public Task<IEnumerable<ShellOutput>> ExecuteAsync(string[] args)
    {
        var outputs = new List<ShellOutput>
        {
            new ShellOutput("=== LineShell Available Commands ===", "#4CAF50"),
            new ShellOutput("") // Empty line for spacing
        };

        foreach (var cmd in _engine.GetCommands())
        {
            // Format command name with fixed width for neat alignment
            // Command name in light blue (#81D4FA), description in default color
            outputs.Add(new ShellOutput($"  {cmd.Name,-10}", "#81D4FA"));
            outputs.Add(new ShellOutput($" - {cmd.Description}"));
        }

        return Task.FromResult<IEnumerable<ShellOutput>>(outputs);
    }
}