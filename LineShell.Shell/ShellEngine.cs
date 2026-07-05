using LineShell.Utils;

namespace LineShell.Shell;

/// <summary>
/// The core engine responsible for managing and executing shell commands.
/// </summary>
public class ShellEngine
{
    private readonly Dictionary<string, ICommand> _commands = new(StringComparer.OrdinalIgnoreCase);
    private ICommand? _fallbackCommand;

    /// <summary>
    /// Registers a standard custom command.
    /// </summary>
    public void RegisterCommand(ICommand command)
    {
        _commands[command.Name] = command;
    }

    /// <summary>
    /// Registers a fallback command to handle unknown inputs (e.g., PowerShell integration).
    /// </summary>
    public void RegisterFallbackCommand(ICommand command)
    {
        _fallbackCommand = command;
    }

    /// <summary>
    /// Parses and executes a single input line asynchronously.
    /// </summary>
    /// <param name="input">The raw string input from the user.</param>
    /// <returns>A collection of ShellOutput results to display.</returns>
    public async Task<IEnumerable<ShellOutput>> ExecuteLineAsync(string input)
    {
        var tokens = CommandParser.Parse(input);
        if (tokens.Length == 0) return Array.Empty<ShellOutput>();

        var cmdName = tokens[0];
        var args = tokens.Skip(1).ToArray();

        // 1. Try to find and execute a registered custom command
        if (_commands.TryGetValue(cmdName, out var command))
        {
            try 
            { 
                return await command.ExecuteAsync(args); 
            }
            catch (Exception ex) 
            { 
                return new[] { new ShellOutput($"Error: {ex.Message}", "#FF4D4D") }; 
            }
        }

        // 2. Fallback to PowerShell or external process if no custom command matches
        if (_fallbackCommand != null)
        {
            return await _fallbackCommand.ExecuteAsync(new[] { input });
        }

        return new[] { new ShellOutput($"Unknown command: '{cmdName}'", "#FF8080") };
    }

    /// <summary>
    /// Retrieves all currently registered custom commands.
    /// </summary>
    public IEnumerable<ICommand> GetCommands() => _commands.Values;
}