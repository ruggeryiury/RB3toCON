using CommandLine;
using Nautilus.x360;
using RB3toCON.Library;
using RB3toCON.Utils;
using RB3toCON.RB3File;

static async Task InitRB3toCON(ArgumentParserOptions options)
{
  try
  {
    if (!File.Exists(options.RB3FilePath)) throw new FileNotFoundException($"Provided Rock Band 3 Song Package file path ({options.RB3FilePath}) does not exists.", options.RB3FilePath);

    if (options.CONFilePath != null)
    {
      if (File.Exists(options.CONFilePath))
      {
        File.Delete(options.CONFilePath);
      }
    }
    else options.CONFilePath ??= Path.ChangeExtension(options.RB3FilePath, null);

    using RB3File rb3 = new(options.RB3FilePath);

    List<string> allSongnames = [.. rb3.Entries.Select(entry => entry.SongInternalName)];

    string tempDir = Path.Combine(Path.GetTempPath(), Path.ChangeExtension(Path.GetRandomFileName(), null));
    await rb3.ExtractToSTFS(tempDir);
    MyResources.AddFolder(tempDir);

    CreateSTFS stfs = new();
    stfs.AddFolder("songs");
    stfs.AddFile(Path.Combine(tempDir, "songs/songs.dta"), "songs/songs.dta");

    foreach (var entry in rb3.Entries)
    {
      stfs.AddFolder($"songs/{entry.SongInternalName}");
      stfs.AddFolder($"songs/{entry.SongInternalName}/gen");

      List<(string RealPath, string IntRelativePath)> files = [];

      if (entry.MOGGFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/{entry.SongInternalName}.mogg";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.MIDIFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/{entry.SongInternalName}.mid";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.ArtworkFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/gen/{entry.SongInternalName}_keep.png_xbox";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.MILOFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/gen/{entry.SongInternalName}.milo_xbox";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.PANFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/{entry.SongInternalName}.pan";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.USRFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/{entry.SongInternalName}.usr";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.VNNFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/{entry.SongInternalName}.vnn";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.VOCFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/{entry.SongInternalName}.voc";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.XVOCABFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/{entry.SongInternalName}.xvocab";
        files.Add((Path.Combine(tempDir, path), path));
      }
      if (entry.WeightsFileLength > 0)
      {
        string path = $"songs/{entry.SongInternalName}/gen/{entry.SongInternalName}_weights.bin";
        files.Add((Path.Combine(tempDir, path), path));
      }
      foreach (var (realPath, relPath) in files)
      {
        stfs.AddFile(realPath, relPath);
      }
    }

    Console.WriteLine($"Writing CON file \"{options.CONFilePath}\"");

    stfs.HeaderData.ContentImageBinary = ByteLibrary.RockshelfImage;
    stfs.HeaderData.PackageImageBinary = ByteLibrary.RockshelfImage;
    stfs.HeaderData.TitleID = 0x45410914;
    stfs.HeaderData.Publisher = "";
    stfs.HeaderData.Title_Package = "Rock Band 3";
    stfs.HeaderData.SetLanguage(Languages.English);
    stfs.HeaderData.Title_Display = rb3.GetPackageName();
    stfs.HeaderData.Description = "Creating using Rockshelf. https://github.com/ruggeryiury/rockshelf";
    stfs.STFSType = STFSType.Type0;
    stfs.HeaderData.MakeAnonymous();
    stfs.HeaderData.ThisType = PackageType.SavedGame;
    var signature = new RSAParams(Path.Combine(AppContext.BaseDirectory, "Resources", "KV.bin"));
    var xy = new STFSPackage(stfs, signature, options.CONFilePath);
    xy.CloseIO();

    if (!AppUtils.UnlockCON(options.CONFilePath))
    {
      throw new Exception("There was an error unlocking CON file.");
    }

    MyResources.CleanTemporaryEntries();
  }
  catch (Exception e)
  {
    MyResources.CleanTemporaryEntries();
    ExceptionsFallback(e);
  }
}

static void NotParsedFallback(string[] args, IEnumerable<Error> errors)
{
  Console.WriteLine("RB3toCON v1.0.0");
  Console.WriteLine("To show help: -h / --help\n");

  if (args.Length == 0)
  {
    Console.Error.WriteLine("Error:");
    Console.Error.WriteLine("No arguments provided");
    Environment.Exit(1);
  }
  else if (args.Contains("--help") || args.Contains("-h"))
  {
    Console.WriteLine("ARGUMENTS:");
    Console.WriteLine("(pos. arg 1)          | RB3FilePath");
    Console.WriteLine("Path                  | The path to the RB3 file to be converted.\n");
    Console.WriteLine("(pos. arg 2)          | CONFilePath");
    Console.WriteLine("Path                  | The path to the Xbox 360 CON file to be created.");
    Environment.Exit(0);
  }

  foreach (var err in errors)
  {
    Console.Error.WriteLine(err);
  }
}

static void ExceptionsFallback(Exception e)
{
  Console.Error.WriteLine("RB3toCON v1.0.0");
  Console.Error.WriteLine("To show help: -h / --help\n");
  Logger.Error(e);
  Environment.Exit(1);
}

var parser = new Parser(configuration => configuration.HelpWriter = null);
var result = parser.ParseArguments<ArgumentParserOptions>(args);

await result.WithParsedAsync(InitRB3toCON);
result.WithNotParsed(errors => NotParsedFallback(args, errors));

class ArgumentParserOptions
{
  [Value(0, MetaName = "RB3FilePath", Required = true)]
  public required string RB3FilePath { get; set; }
  [Value(1, MetaName = "CONFilePath", Required = false)]
  public string? CONFilePath { get; set; }
}