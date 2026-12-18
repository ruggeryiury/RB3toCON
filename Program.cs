using CommandLine;
using CommandLine.Text;
using RB3toCON.ArgParser;
using RB3toCON.Core;

var parser = new Parser(settings => settings.HelpWriter = null);
var result = parser.ParseArguments<RB3toCONConverterOptions>(args);

return await result.MapResult(
  async options =>
  {
    // Check input file existence
    if (!File.Exists(options.RB3FilePath))
      throw new FileNotFoundException($"Provided Rock Band 3 Song Package file path does not exists.", options.RB3FilePath);

    // Assign a destination path if the path is not provided
    options.CONFilePath ??= Path.ChangeExtension(options.RB3FilePath, null);

    // Checks the existence of a file on the destination path and delete it since it will be overwritten
    if (File.Exists(options.CONFilePath))
      File.Delete(options.CONFilePath);

    using RB3File rb3 = new(options.RB3FilePath);
    await rb3.ConvertToSTFS(options.CONFilePath, options.PackageName, options.PackageDesc, options.PackageImg);
    return 0;
  },
  errors =>
  {
    var isError = !errors.IsHelp();
    ResourceManager.CleanTemporaryEntries();
    ArgParserHelp.PrintTitle(isError);

    if (args.Length == 0)
      ArgParserHelp.PrintNoArgs(isError);
    else if (isError)
    {
      var sentenceBuilder = SentenceBuilder.Create();
      foreach (Error error in errors)
        Console.Error.WriteLine($"ERROR: {sentenceBuilder.FormatError(error)}");
      Console.Error.WriteLine('\n');
    }

    ArgParserHelp.PrintRB3toCONConverterHelp(isError);

    return isError ? Task.FromResult(1) : Task.FromResult(0);
  }
);
