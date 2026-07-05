using LineShell.Shell;
using LineShell.Utils;

namespace LineShell.Commands;

/// <summary>
/// A basic command that prints the input arguments back to the screen.
/// </summary>
public class EchoCommand : ICommand
{
    public string Name => "echo";
    public string Description => "Repeats the input string back to the console.";

    public Task<IEnumerable<ShellOutput>> ExecuteAsync(string[] args)
    {
        // Combine all split arguments back into a single string separated by spaces
        var resultText = string.Join(" ", args);
        
        // Wrap the text in the standard ShellOutput format (uses default color)
        IEnumerable<ShellOutput> output = new[] { new ShellOutput(resultText) };
        
        return Task.FromResult(output);
    }
}