using CommandLine;

namespace RB3toCON.ArgParser
{
  public sealed class RB3toCONConverterOptions
  {
    /// <summary>
    /// The Rock Band 3 Song Package file to be converted.
    /// </summary>
    [Value(0, MetaName = "RB3FilePath", Required = true)]
    public required string RB3FilePath { get; set; }

    /// <summary>
    /// The destination path of the converted Xbox 360 CON file.
    /// </summary>
    [Value(1, MetaName = "CONFilePath")]
    public string? CONFilePath { get; set; }

    /// <summary>
    /// The package title displayed on the CON file.
    /// </summary>
    [Option('n', "package-name")]
    public string? PackageName { get; set; }

    /// <summary>
    /// The package description displayed on the CON file.
    /// </summary>
    [Option('d', "package-desc")]
    public string? PackageDesc { get; set; }

    /// <summary>
    /// The path to a custom package image to be displayed on the Xbox dashboard.
    /// </summary>
    [Option('i', "package-img")]
    public string? PackageImg { get; set; }
  }

  public static class ArgParserHelp
  {
    public static void PrintTitle(bool asError = false)
    {
      var text = "RB3toCON v1.0\nTo show help: -h / --help\n";
      if (asError)
        Console.Error.WriteLine(text);
      else
        Console.WriteLine(text);
    }

    public static void PrintNoArgs(bool asError = false)
    {
      var text = "ERROR: No arguments provided\n";
      if (asError)
        Console.Error.WriteLine(text);
      else
        Console.WriteLine(text);
    }

    public static void PrintRB3toCONConverterHelp(bool asError = false)
    {
      List<string> paragraphs =
      [
        "USAGE:",
        "-n --package-name                  | (OPTIONAL)",
        "String                             | The package title displayed on the CON file.\n",
        "-d --package-desc                  | (OPTIONAL)",
        "String                             | The package description displayed on the CON file.\n",
        "-i --package-img                   | (OPTIONAL)",
        "File (path)                        | The path to a custom package image to be displayed on the Xbox dashboard.\n",
        "POSITIONAL ARGUMENTS",
        "RB3FilePath                        | (REQUIRED)",
        "File (path)                        | The Rock Band 3 Song Package file to be converted.\n",
        "CONFilePath                        | (OPTIONAL)",
        "File (path)                        | The destination path of the converted Xbox 360 CON file.\n",
      ];

      foreach (var p in paragraphs)
      {
        if (asError)
        {
          Console.Error.WriteLine(p);
        }
        else
        {
          Console.WriteLine(p);
        }
      }
    }
  }
}
