using System.Text.Json;

namespace RB3toCON.Library
{
  public static class Logger
  {

    /// <summary>
    /// Gets the JSON serializer options configured to produce indented output.
    /// </summary>
    public static readonly JsonSerializerOptions LogWithIndent = new() { WriteIndented = true };
    public static void Log(string message)
    {
      Console.WriteLine(message);
    }
    public static void Error(Exception e)
    {
      Console.BackgroundColor = ConsoleColor.Red;
      Console.ForegroundColor = ConsoleColor.Black;
      Console.Error.Write(" ERROR ");
      Console.ResetColor();
      Console.Error.Write($" {Logger.Italic(e.GetType().Name)}\n");
      Console.Error.WriteLine($"{e.Message}\n");

      Console.ForegroundColor = ConsoleColor.Red;
      Console.Error.WriteLine($"Program exited with status code 1.\n");
      Console.ResetColor();
    }
    public static string Bold(string text)
        => $"\x1b[1m{text}\x1b[22m";

    public static string Italic(string text)
        => $"\x1b[3m{text}\x1b[23m";

    public static string Underline(string text)
        => $"\x1b[4m{text}\x1b[24m";

    public static string Strikethrough(string text)
        => $"\x1b[9m{text}\x1b[29m";

    public static string Dim(string text)
        => $"\x1b[2m{text}\x1b[22m";
  }
}