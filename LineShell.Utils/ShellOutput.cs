namespace LineShell.Utils;

/// <summary>
/// The standard output format used by all LineShell modules to render text on the screen.
/// </summary>
/// <param name="Text">The string content to be displayed.</param>
/// <param name="Color">The hex color code (e.g., "#FFFFFF"), or null for the default color.</param>
public record ShellOutput(string Text, string? Color = null);