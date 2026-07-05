using System.Diagnostics;
using LineShell.Shell;
using LineShell.Utils;

namespace LineShell.Commands;

/// <summary>
/// A fallback command that forwards unrecognized inputs to the actual Windows PowerShell.
/// </summary>
public class PowerShellCommand : ICommand
{
    // Used internally as an identifier for the fallback system
    public string Name => "powershell_fallback";
    public string Description => "Executes native system commands via PowerShell.";

    public async Task<IEnumerable<ShellOutput>> ExecuteAsync(string[] args)
    {
        // Re-combine tokens into the original full command line string
        var rawCommand = string.Join(" ", args);
        if (string.IsNullOrWhiteSpace(rawCommand)) return Array.Empty<ShellOutput>();

        var outputs = new List<ShellOutput>();

        try
        {
            using var process = new Process();
            process.StartInfo.FileName = "powershell.exe";
            
            // -NoProfile: Prevents loading the user profile for faster execution
            // -Command: Executes the following string as a PowerShell command
            process.StartInfo.Arguments = $"-NoProfile -Command \"{rawCommand}\"";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.Start();

            // Read the stdout and stderr asynchronously
            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            // Capture standard success output
            if (!string.IsNullOrEmpty(output))
            {
                outputs.Add(new ShellOutput(output));
            }

            // Capture error output and style it in red (#FF4D4D)
            if (!string.IsNullOrEmpty(error))
            {
                outputs.Add(new ShellOutput(error, "#FF4D4D"));
            }
        }
        catch (Exception ex)
        {
            outputs.Add(new ShellOutput($"PowerShell Execution Error: {ex.Message}", "#FF4D4D"));
        }

        return outputs;
    }
}