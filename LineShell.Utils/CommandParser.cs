namespace LineShell.Utils;

public static class CommandParser
{
    /// <summary>
    /// Parses a single raw input string into an array of string tokens.
    /// </summary>
    /// <param name="input">The raw command line input from the user.</param>
    /// <returns>An array of tokens split by space, or an empty array if input is empty.</returns>
    public static string[] Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return Array.Empty<string>();
        
        // TODO: Handle double quotes for paths or arguments with spaces in the future.
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}