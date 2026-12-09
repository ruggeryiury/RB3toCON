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
    [Option('n', "package-name", Default = null)]
    public string? PackageName { get; set; }
    /// <summary>
    /// The package title displayed on the CON file.
    /// </summary>
    [Option('d', "package-desc", Default = null)]
    public string? PackageDesc { get; set; }
  }

  public class ArgParserHelp
  {
    public static void PrintRB3toCONConverterHelp()
    {
      Console.WriteLine("USAGE:");
      Console.WriteLine("-o --output                        | (OPTIONAL)");
      Console.WriteLine("Directory (path)                   | The output directory where the contents will be extracted.\n");

      Console.WriteLine("POSITIONAL ARGUMENTS");
      Console.WriteLine("RB3FilePath                        | (REQUIRED)");
      Console.WriteLine("File (path)                        | The Rock Band 3 Song Package file to be converted.\n");

      Console.WriteLine("CONFilePath                        | (OPTIONAL)");
      Console.WriteLine("File (path)                        | The destination path of the converted Xbox 360 CON file.\n");
    }
  }
}