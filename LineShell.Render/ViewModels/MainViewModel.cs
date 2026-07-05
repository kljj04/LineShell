using System.Collections.ObjectModel;
using System.Threading.Tasks;
using ReactiveUI;
using LineShell.Shell;
using LineShell.Utils;
using LineShell.Commands;

// Explicitly alias the UI Command to prevent naming conflicts with LineShell.Shell.ICommand
using WindowsICommand = System.Windows.Input.ICommand;

namespace LineShell.Render.ViewModels;

/// <summary>
/// The ViewModel that binds the ShellEngine logic to the Avalonia View.
/// </summary>
public class MainViewModel : ReactiveObject
{
    private readonly ShellEngine _engine;
    private string _inputCommand = string.Empty;

    /// <summary>
    /// Gets or sets the current raw command text typed by the user.
    /// </summary>
    public string InputCommand
    {
        get => _inputCommand;
        set => this.RaiseAndSetIfChanged(ref _inputCommand, value);
    }

    /// <summary>
    /// A reactive collection holding the history of shell outputs to be rendered on the screen.
    /// </summary>
    public ObservableCollection<ShellOutput> OutputLines { get; } = new();

    /// <summary>
    /// Command triggered when the user presses 'Enter' in the input box.
    /// </summary>
    public WindowsICommand SendCommand { get; }

    public MainViewModel()
    {
        // 1. Initialize the engine
        _engine = new ShellEngine();

        // 2. Register custom commands and the fallback system
        _engine.RegisterCommand(new EchoCommand());
        _engine.RegisterCommand(new HelpCommand(_engine));
        _engine.RegisterFallbackCommand(new PowerShellCommand());

        // 3. Set up the execution command linked to the View
        SendCommand = ReactiveCommand.CreateFromTask(ExecuteCurrentLineAsync);

        // Welcome message
        OutputLines.Add(new ShellOutput("Welcome to LineShell v1.0", "#4CAF50"));
        OutputLines.Add(new ShellOutput("Type 'help' to see available internal commands.", "#81D4FA"));
        OutputLines.Add(new ShellOutput(new string('-', 50), "#555555"));
    }

    private async Task ExecuteCurrentLineAsync()
    {
        var currentInput = InputCommand;
        if (string.IsNullOrWhiteSpace(currentInput)) return;

        // Echo the user's input back to the terminal screen first with a prompt symbol
        OutputLines.Add(new ShellOutput($"> {currentInput}", "#FFFF00"));

        // Clear the input box immediately for a snappy feel
        InputCommand = string.Empty;

        // Execute via engine
        var results = await _engine.ExecuteLineAsync(currentInput);

        // Append the results to the display history
        foreach (var line in results)
        {
            OutputLines.Add(line);
        }
    }
}