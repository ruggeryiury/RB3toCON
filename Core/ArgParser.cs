using CommandLine;
using System.ComponentModel.DataAnnotations;

namespace RB3toCON.Internals
{
  internal sealed class ArgumentParserOptions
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
    [StringLength(0x80)]
    public string? PackageName { get; set; }
    /// <summary>
    /// The package title displayed on the CON file.
    /// </summary>
    [Option('d', "package-desc", Default = null)]
    [StringLength(0x80)]
    public string? PackageDesc { get; set; }
  }
  public static class ArgumentParser
  {

    internal static (bool isValid, List<ValidationResult> results) ValidateArgs(ArgumentParserOptions options)
    {
      var results = new List<ValidationResult>();
      bool isValid = Validator.TryValidateObject(options, new ValidationContext(options), results, validateAllProperties: true);
      return (isValid, results);
    }
  }
}