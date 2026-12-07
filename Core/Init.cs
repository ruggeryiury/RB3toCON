using CommandLine;
using Nautilus.x360;
using RB3toCON.Internals;
using RB3toCON.Resources;
using RB3toCON.Library;
using RB3toCON.RB3;

namespace RB3toCON.Init
{
  internal static class Init
  {

    internal static async Task AsyncParsedFallback(ArgumentParserOptions options)
    {
      // Validate arguments
      var (isValid, results) = ArgumentParser.ValidateArgs(options);
      if (!isValid) throw new ArgumentException(results[0].ErrorMessage);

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
        if (File.Exists(options.CONFilePath)) File.Delete(options.CONFilePath);
      }

      using RB3File rb3 = new(options.RB3FilePath);

      List<string> allSongnames = [.. rb3.Entries.Select(entry => entry.SongInternalName)];

      // Creates a new temporary path to extract all the RB3 file contents
      string tempDir = Path.Combine(Path.GetTempPath(), Path.ChangeExtension(Path.GetRandomFileName(), null));

      // Extracts all RB3 file contents to the temporary file and adds it to ResourceManager to be deleted at the end of the file
      await rb3.ExtractToSTFS(tempDir);
      ResourceManager.AddFolder(tempDir);

      // Creates a new instance of the STFS creator
      CreateSTFS stfs = new();

      // Creates the first folder "songs" and assign the extracted DTA to the STFS file system.
      stfs.AddFolder("songs");
      stfs.AddFile(Path.Combine(tempDir, "songs/songs.dta"), "songs/songs.dta");

      // Now, let's iterate through all entries from the RB3 file and 
      // Add its files and folders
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

      Console.WriteLine($"Writing CON file \"{options.CONFilePath}\"...");

      stfs.HeaderData.ContentImageBinary = EmbeddedResources.RockshelfImage;
      stfs.HeaderData.PackageImageBinary = EmbeddedResources.RockshelfImage;
      stfs.HeaderData.TitleID = 0x45410914;
      stfs.HeaderData.Publisher = "";
      stfs.HeaderData.Title_Package = "Rock Band 3";
      stfs.HeaderData.SetLanguage(Languages.English);
      stfs.HeaderData.Title_Display = options.PackageName ?? rb3.GetPackageName();
      stfs.HeaderData.Description = "Creating using Rockshelf. https://github.com/ruggeryiury/rockshelf";
      stfs.STFSType = STFSType.Type0;
      stfs.HeaderData.MakeAnonymous();
      stfs.HeaderData.ThisType = PackageType.SavedGame;
      var signature = new RSAParams(Path.Combine(AppContext.BaseDirectory, "Resources", "KV.bin"));
      var xy = new STFSPackage(stfs, signature, options.CONFilePath);
      xy.CloseIO();

      if (!CONUnlocker.UnlockCON(options.CONFilePath)) throw new Exception("There was an error unlocking CON file.");

      Console.WriteLine($"Writing CON file \"{options.CONFilePath}\"...");
      ResourceManager.CleanTemporaryEntries();

    }
    internal static void NotParsedFallback(string[] args, IEnumerable<Error> errors)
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
        Console.WriteLine("Path                  | The path to the RB3 file to be converted.");
        Console.WriteLine("                      |");
        Console.WriteLine("(pos. arg 2)          | CONFilePath");
        Console.WriteLine("Path (OPTIONAL)       | The path to the Xbox 360 CON file to be created.");
        Console.WriteLine("                      | If empty, the CON file will be created with the");
        Console.WriteLine("                      | same RB3 file name (with no extension).");
        Console.WriteLine("                      |");
        Console.WriteLine("-n --package-name     | A custom name for the CON package. Defaults to");
        Console.WriteLine("String (OPTIONAL)     | the package name used on the RB3 file.");
        Console.WriteLine("                      |");
        Console.WriteLine("-d --package-desc     | A custom name for the CON package description.");
        Console.WriteLine("String (OPTIONAL)     |");
        Console.WriteLine("");
        Environment.Exit(0);
      }

      foreach (var err in errors) Console.Error.WriteLine(err);
      Environment.Exit(1);
    }
    internal static void ExceptionsFallback(Exception e)
    {
      ResourceManager.CleanTemporaryEntries();
      Console.Error.WriteLine("RB3toCON v1.0.0");
      Console.Error.WriteLine("To show help: -h / --help\n");
      Logger.Error(e);
      Environment.Exit(1);
    }
  }
}