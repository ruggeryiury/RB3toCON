using CommandLine;
using CommandLine.Text;
using RB3toCON.ArgParser;
using RB3toCON.Core;

var parser = new Parser(settings => settings.HelpWriter = null);
var result = parser.ParseArguments<RB3toCONConverterOptions>(args);

return await result.MapResult(
  async (RB3toCONConverterOptions options) =>
  {
    // Check input file existence
    if (!File.Exists(options.RB3FilePath)) throw new FileNotFoundException($"Provided Rock Band 3 Song Package file path ({options.RB3FilePath}) does not exists.", options.RB3FilePath);

    if (options.CONFilePath != null)
    {
      // Checks the existence of a file on the destination path and delete it since it will be overwritten
      if (File.Exists(options.CONFilePath)) File.Delete(options.CONFilePath);
    }
    else
    {
      // Assign a destination path if the path is not provided
      options.CONFilePath ??= Path.ChangeExtension(options.RB3FilePath, null);
    }

    using RB3File rb3 = new(options.RB3FilePath);
    return await rb3.ConvertToSTFS(options.CONFilePath, options.PackageName, options.PackageDesc);
  },
  errors =>
  {
    ResourceManager.CleanTemporaryEntries();
    Console.WriteLine("RB3toCON v1.0\nTo show help: -h / --help\n");

    if (args.Length == 0)
    {
      Console.WriteLine("ERROR: No arguments provided\n");
      ArgParserHelp.PrintRB3toCONConverterHelp();
    }
    else if (errors.IsHelp())
    {
      ArgParserHelp.PrintRB3toCONConverterHelp();
      return Task.FromResult(0);
    }
    else
    {
      var sentenceBuilder = SentenceBuilder.Create();
      foreach (Error error in errors) Console.Error.WriteLine($"ERROR: {sentenceBuilder.FormatError(error)}");
      Console.WriteLine('\n');

      ArgParserHelp.PrintRB3toCONConverterHelp();
    }

    return Task.FromResult(1);
  }
);