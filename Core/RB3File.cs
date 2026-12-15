using System.Text;
using System.Text.Json.Serialization;
using Nautilus.x360;
using RB3toCON.Resources;
using RB3toCON.Utils;

namespace RB3toCON.Core
{
  /// <summary>
  /// <i>A class that represents a Rock Band 3 Song Package file.</i><br/><br/>
  ///
  /// Once instantiated, it also initializes a <c>FileStream</c> and <c>BinaryReader</c> instances pointing to the file
  /// to parse its contents in memory.<br/><br/>
  ///
  /// The overlying instances stays active until you dispose of the variable on the scope it's initialized.
  /// </summary>
  public class RB3File : IDisposable
  {
    #region Consts
    /// <summary>
    /// The size of the song entry padding (12 bytes).
    /// </summary>
    public static readonly int SONG_ENTRY_PADDING_LENGTH = 0x0c;
    #endregion

    /// <summary>
    /// The path to the working RB3 file.
    /// </summary>
    public string FilePath { get; private set; }

    /// <summary>
    /// A <c>FileStream</c> instance pointing to the working RB3 file.
    /// </summary>
    private FileStream Stream { get; set; }

    /// <summary>
    /// A <c>BinaryReader</c> instance pointing to the working RB3 file.
    /// </summary>
    private BinaryReader Reader { get; set; }
    private bool _Disposed = true;

    private bool IsDisposed()
    {
      return _Disposed;
    }

    #region Public
    /// <summary>
    /// An object with parsed values from the RB3 file header.
    /// </summary>
    public RB3FileHeader Header { get; init; }

    /// <summary>
    /// An array of objects with parsed data for each song entry on the RB3 file.
    /// </summary>
    public List<RB3FileSongEntry> Entries { get; init; } = [];
    #endregion


    #region Constructor
    /// <summary>
    /// <i>A class that represents a Rock Band 3 Song Package file.</i><br/><br/>
    ///
    /// Once instantiated, it also initializes a <c>FileStream</c> and <c>BinaryReader</c> instances pointing to the file
    /// to parse its contents in memory.<br/><br/>
    ///
    /// The overlying instances stays active until you dispose of the variable on the scope it's initialized.
    /// </summary>
    /// <param name="filePath">The path to a valid RB3 file.</param>
    /// <exception cref="NotSupportedException">If the RB3 file contains total or partial encrypted contents.</exception>
    public RB3File(string filePath)
    {
      FilePath = filePath;
      Stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
      Reader = new BinaryReader(Stream, Encoding.UTF8);
      _Disposed = false;
      Header = ParseHeader();

      if (Header.PackageEncryptionType != RB3FilePkgEncryptionType.Decrypted)
        throw new NotSupportedException("Can't create CON files out of unencrypted RB3 song files.");
      Entries = ParseSongEntries(Header);
    }

    #endregion
    /// <summary>
    /// Parses the RB3 file header.
    /// </summary>
    /// <returns>An object with parsed values from the RB3 file header.</returns>
    /// <exception cref="InvalidDataException">If the file signature and contents are invalid.</exception>
    public RB3FileHeader ParseHeader()
    {
      Stream.Seek(0x00, SeekOrigin.Begin);
      var magic = Encoding.UTF8.GetString(Reader.ReadBytes(3));
      if (magic != "RB3")
        throw new InvalidDataException("Provided Rock Band 3 Song Package file is an invalid RB3 file.");

      var header = new RB3FileHeader
      {
        Magic = magic,
        FileVersion = Reader.ReadByte(),
        SongsCount = Reader.ReadUInt16(),
        DTAFileLength = UIntReaderExtra.ReadUInt24(Reader),
        DescriptionLength = UIntReaderExtra.ReadUInt24(Reader),
        ThumbnailLength = UIntReaderExtra.ReadUInt24(Reader),
        FilesFormat = (RB3FileFilesFormat)Reader.ReadByte(),
        CreatorThumbnailLength = Reader.ReadUInt16(),
        NameLength = Reader.ReadByte(),
        FolderNameLength = Reader.ReadByte(),
        CreatorNameLength = Reader.ReadByte(),
        PackageInstallationType = (RB3FilePkgInstallationType)Reader.ReadByte(),
        PackageSourceType = (RB3FilePkgSource)Reader.ReadByte(),
        PackageEncryptionType = (RB3FilePkgEncryptionType)Reader.ReadByte(),
        PackageCategory = (RB3FilePkgCategory)Reader.ReadByte(),
        CreationHour = Reader.ReadByte(),
        CreationMinute = Reader.ReadByte(),
        CreationSecond = Reader.ReadByte(),
        CreationYear = Reader.ReadUInt16(),
        CreationMonth = Reader.ReadByte(),
        CreationDay = Reader.ReadByte(),
        SongDataOffset = Reader.ReadUInt32(),
        PackageSize = UIntReaderExtra.ReadUInt48(Reader),
        RMSCharterID = Reader.ReadBytes(0x0c),
        RMSSongID = Reader.ReadBytes(0x0c),
        RMSSongVersion = Reader.ReadUInt16(),
        PackageHash = [],
      };

      Stream.Seek(0x1e0, SeekOrigin.Begin);
      header.PackageHash = Reader.ReadBytes(0x20);

      return header;
    }

    /// <summary>
    /// Parses and returns an array with objects representing the song entries from the RB3 file.
    /// </summary>
    /// <param name="header">An object with parsed values from the RB3 file header.</param>
    /// <returns>An array of objects with parsed data for each song entry on the RB3 file.</returns>
    public List<RB3FileSongEntry> ParseSongEntries(RB3FileHeader header)
    {
      List<RB3FileSongEntry> entries = [];
      Stream.Seek(0x200, SeekOrigin.Begin);

      for (var i = 0; i < header.SongsCount; i++)
      {
        var entry = new RB3FileSongEntry
        {
          SongInternalName = Encoding.ASCII.GetString(Reader.ReadBytes(0x2a)).TrimEnd('\0'),
          DataOffset = Reader.ReadUInt64(),
          MOGGFileLength = Reader.ReadUInt32(),
          MIDIFileLength = Reader.ReadUInt32(),
          ArtworkFileLength = Reader.ReadUInt32(),
          MILOFileLength = Reader.ReadUInt32(),
          PANFileLength = UIntReaderExtra.ReadUInt24(Reader),
          USRFileLength = UIntReaderExtra.ReadUInt24(Reader),
          VNNFileLength = UIntReaderExtra.ReadUInt24(Reader),
          VOCFileLength = UIntReaderExtra.ReadUInt24(Reader),
          XVOCABFileLength = UIntReaderExtra.ReadUInt24(Reader),
          WeightsFileLength = UIntReaderExtra.ReadUInt24(Reader),
        };

        Stream.Seek(SONG_ENTRY_PADDING_LENGTH, SeekOrigin.Current);
        entries.Add(entry);
      }

      return entries;
    }

    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
    /// </summary>
    public void Dispose()
    {
      Reader.Close();
      _Disposed = true;
      GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Returns the package name used by the RB3 file.
    /// </summary>
    public string GetPackageName()
    {
      if (Header.NameLength == 0)
        return "";
      Stream.Seek(0x200 + (Header.SongsCount * 0x60), SeekOrigin.Begin);
      return Encoding.UTF8.GetString(Reader.ReadBytes(Header.NameLength));
    }

    /// <summary>
    /// Returns the default package folder name used by the RB3 file.
    /// </summary>
    public string GetDefaultPackageFolderName()
    {
      if (Header.FolderNameLength == 0)
        return "";
      Stream.Seek(0x200 + (Header.SongsCount * 0x60) + Header.NameLength, SeekOrigin.Begin);
      return Encoding.UTF8.GetString(Reader.ReadBytes(Header.FolderNameLength));
    }

    /// <summary>
    /// Returns the package creator name of the RB3 file. Returns an empty string if no creator name were settled for the RB3 file.
    /// </summary>
    public string GetPackageCreatorName()
    {
      if (Header.CreatorNameLength == 0)
        return "";
      Stream.Seek(0x200 + (Header.SongsCount * 0x60) + Header.NameLength + Header.FolderNameLength, SeekOrigin.Begin);
      return Encoding.UTF8.GetString(Reader.ReadBytes(Header.CreatorNameLength));
    }

    /// <summary>
    /// Returns a <c>byte[]</c> with the package DTA file contents. Returns an empty array if there's no DTA file embedded to the song package.
    /// </summary>
    public byte[] GetDTAFileBytes()
    {
      if (Header.DTAFileLength == 0)
        return [];
      Stream.Seek(0x200 + (Header.SongsCount * 0x60) + Header.NameLength + Header.FolderNameLength + Header.CreatorNameLength, SeekOrigin.Begin);
      return Reader.ReadBytes(checked((int)Header.DTAFileLength));
    }

    /// <summary>
    /// Asynchronously streams the package DTA file contents to an output path. The operation won't be performed if there's no DTA file embedded to the song package.
    /// </summary>
    /// <param name="outputPath">The output path of the DTA file contents.</param>
    public async Task StreamDTAFileBytes(string outputPath)
    {
      if (Header.DTAFileLength == 0)
        return;
      await StreamCopy.CopyStreamRangeAsync(Stream, outputPath, 0x200 + (Header.SongsCount * 0x60) + Header.NameLength + Header.FolderNameLength + Header.CreatorNameLength, Header.DTAFileLength);
    }

    /// <summary>
    /// Returns a <c>byte[]</c> with the description (Markdown) file contents. Returns an empty array if there's no description file embedded to the song package.
    /// </summary>
    public byte[] GetDescriptionFileBytes()
    {
      if (Header.DescriptionLength == 0)
        return [];
      Stream.Seek(0x200 + (Header.SongsCount * 0x60) + Header.NameLength + Header.FolderNameLength + Header.CreatorNameLength + Header.DTAFileLength, SeekOrigin.Begin);
      return Reader.ReadBytes(checked((int)Header.DescriptionLength));
    }

    /// <summary>
    /// Returns a <c>byte[]</c> with the package thumbnail file contents. Returns an empty array if there's no thumbnail file embedded to the song package.
    /// </summary>
    public byte[] GetThumbnailFileBytes()
    {
      if (Header.ThumbnailLength == 0)
        return [];
      Stream.Seek(0x200 + (Header.SongsCount * 0x60) + Header.NameLength + Header.FolderNameLength + Header.CreatorNameLength + Header.DTAFileLength + Header.DescriptionLength, SeekOrigin.Begin);
      return Reader.ReadBytes(checked((int)Header.ThumbnailLength));
    }

    /// <summary>
    /// Returns a <c>byte[]</c> with the package creator thumbnail file contents. Returns an empty array if there's no creator thumbnail file embedded to the song package.
    /// </summary>
    public byte[] GetCreatorThumbnailFileBytes()
    {
      if (Header.CreatorThumbnailLength == 0)
        return [];
      Stream.Seek(0x200 + (Header.SongsCount * 0x60) + Header.NameLength + Header.FolderNameLength + Header.CreatorNameLength + Header.DTAFileLength + Header.DescriptionLength + Header.ThumbnailLength, SeekOrigin.Begin);
      return Reader.ReadBytes(checked((int)Header.CreatorThumbnailLength));
    }

    /// <summary>
    /// Returns the offset of a specific file from a song entry.
    /// </summary>
    /// <param name="entry">An object representing a song entry from the RB3 file.</param>
    /// <param name="fileType">The file type you want to get the offset from.</param>
    /// <exception cref="ArgumentException">If an unknown value is requested to calculate</exception>
    public int CalculateRelOffsetFromSongEntry(RB3FileSongEntry entry, FileExtractionTypes fileType)
    {
      switch (fileType)
      {
        case FileExtractionTypes.MOGG:
        {
          return 0;
        }
        case FileExtractionTypes.MIDI:
        {
          return (int)entry.MOGGFileLength;
        }
        case FileExtractionTypes.Artwork:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength);
        }
        case FileExtractionTypes.MILO:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength + entry.ArtworkFileLength);
        }
        case FileExtractionTypes.PAN:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength + entry.ArtworkFileLength + entry.MILOFileLength);
        }
        case FileExtractionTypes.USR:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength + entry.ArtworkFileLength + entry.MILOFileLength + entry.PANFileLength);
        }
        case FileExtractionTypes.VNN:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength + entry.ArtworkFileLength + entry.MILOFileLength + entry.PANFileLength + entry.USRFileLength);
        }
        case FileExtractionTypes.VOC:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength + entry.ArtworkFileLength + entry.MILOFileLength + entry.PANFileLength + entry.USRFileLength + entry.VNNFileLength);
        }
        case FileExtractionTypes.XVOCAB:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength + entry.ArtworkFileLength + entry.MILOFileLength + entry.PANFileLength + entry.USRFileLength + entry.VNNFileLength + entry.VOCFileLength);
        }
        case FileExtractionTypes.Weights:
        {
          return (int)(entry.MOGGFileLength + entry.MIDIFileLength + entry.ArtworkFileLength + entry.MILOFileLength + entry.PANFileLength + entry.USRFileLength + entry.VNNFileLength + entry.VOCFileLength + entry.XVOCABFileLength);
        }
        default:
          throw new ArgumentException("Unknown value for file extraction type.");
      }
    }

    /// <summary>
    /// Extracts the texture file of a specific song from the RB3 file to an output path.
    /// The texture file can be exchanged to both Xbox 360 and PS3 format.
    /// Returns <c>false</c> if the provided songname doesn't resolve to any song inside
    /// the song package.
    /// </summary>
    /// <param name="songname">The internal songname of the song.</param>
    /// <param name="format">The output format of the texture file.</param>
    /// <param name="outputPath">The output path of the extracted texture file.</param>
    public async Task<bool> StreamSongArtwork(string songname, RB3FileFilesFormat format, string outputPath)
    {
      // Use the generic StreamSongFile method if the
      if (format == Header.FilesFormat)
      {
        return await StreamSongFile(songname, FileExtractionTypes.Artwork, outputPath);
      }
      var entryI = Entries.FindIndex(entry => entry.SongInternalName == songname);
      if (entryI == -1)
        return false;

      var entry = Entries[entryI];

      var offset = Header.SongDataOffset + checked((long)entry.DataOffset + CalculateRelOffsetFromSongEntry(entry, FileExtractionTypes.Artwork));

      await using var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 0x14000, useAsync: true);
      Stream.Seek(offset, SeekOrigin.Begin);

      await StreamCopy.CopyStreamAsync(Stream, outStream, 0x20);
      Stream.Seek(offset + 0x20, SeekOrigin.Begin);
      await StreamCopy.CopyAndSwap16Async(Stream, outStream, entry.ArtworkFileLength - 0x20);

      return true;
    }

    /// <summary>
    /// Extracts a specific file from a song inside the song package. Returns <c>false</c> if the provided songname doesn't resolve to any song inside
    /// the song package.
    /// </summary>
    /// <param name="songname"></param>
    /// <param name="fileType"></param>
    /// <param name="outputPath"></param>
    /// <returns></returns>
    /// <exception cref="Exception">If</exception>
    public async Task<bool> StreamSongFile(string songname, FileExtractionTypes fileType, string outputPath)
    {
      var entryI = Entries.FindIndex(entry => entry.SongInternalName == songname);
      if (entryI == -1)
        return false;

      var entry = Entries[entryI];
      long offset = Header.SongDataOffset;
      long length = 0L;

      offset += checked((long)entry.DataOffset + CalculateRelOffsetFromSongEntry(entry, fileType));
      Stream.Seek(offset, SeekOrigin.Begin);
      switch (fileType)
      {
        case FileExtractionTypes.MOGG:
        {
          length = entry.MOGGFileLength;
          break;
        }
        case FileExtractionTypes.MIDI:
        {
          length = entry.MIDIFileLength;
          break;
        }
        case FileExtractionTypes.Artwork:
        {
          length = entry.ArtworkFileLength;
          break;
        }
        case FileExtractionTypes.MILO:
        {
          length = entry.MILOFileLength;
          break;
        }
        case FileExtractionTypes.PAN:
        {
          length = entry.PANFileLength;
          break;
        }
        case FileExtractionTypes.USR:
        {
          length = entry.USRFileLength;
          break;
        }
        case FileExtractionTypes.VNN:
        {
          length = entry.VNNFileLength;
          break;
        }
        case FileExtractionTypes.VOC:
        {
          length = entry.VOCFileLength;
          break;
        }
        case FileExtractionTypes.XVOCAB:
        {
          length = entry.XVOCABFileLength;
          break;
        }
        case FileExtractionTypes.Weights:
        {
          length = entry.WeightsFileLength;
          break;
        }
        default:
          throw new NotSupportedException("Unknown value for file extraction type.");
      }
      await StreamCopy.CopyStreamRangeAsync(Stream, outputPath, offset, length);

      return true;
    }

    /// <summary>
    /// Extracts the file contents of the song package file formatted to Xbox 360 CON contents.
    /// </summary>
    /// <param name="extractionPath">A folder path where the contents will be extracted.</param>
    public async Task ExtractToSTFS(string extractionPath)
    {
      if (!Directory.Exists(extractionPath))
        Directory.CreateDirectory(extractionPath);
      else
      {
        foreach (var file in Directory.GetFiles(extractionPath))
          File.Delete(file);
      }

      // Stars as 1 due to the DTA.
      var fileCount = Entries.Aggregate(1, (acc, current) =>
      {
        int count = 0;
        if (current.MOGGFileLength > 0)
          count++;
        if (current.MIDIFileLength > 0)
          count++;
        if (current.ArtworkFileLength > 0)
          count++;
        if (current.MILOFileLength > 0)
          count++;
        if (current.PANFileLength > 0)
          count++;
        if (current.USRFileLength > 0)
          count++;
        if (current.VNNFileLength > 0)
          count++;
        if (current.VOCFileLength > 0)
          count++;
        if (current.XVOCABFileLength > 0)
          count++;
        if (current.WeightsFileLength > 0)
          count++;

        return acc + count;
      });

      var i = 1;
      Directory.CreateDirectory(Path.Combine(extractionPath, "songs"));
      Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"songs.dta\"");
      await StreamDTAFileBytes(Path.Combine(extractionPath, "songs/songs.dta"));

      foreach (var entry in Entries)
      {
        Directory.CreateDirectory(Path.Combine(extractionPath, $"songs/{entry.SongInternalName}"));
        Directory.CreateDirectory(Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/gen"));

        if (entry.MOGGFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.mogg\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.MOGG, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/{entry.SongInternalName}.mogg"));
        }
        if (entry.MIDIFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.mid\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.MIDI, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/{entry.SongInternalName}.mid"));
        }
        if (entry.ArtworkFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}_keep.png_xbox\"");
          await StreamSongArtwork(entry.SongInternalName, RB3FileFilesFormat.Xbox360, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/gen/{entry.SongInternalName}_keep.png_xbox"));
        }
        if (entry.MILOFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.milo_xbox\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.MILO, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/gen/{entry.SongInternalName}.milo_xbox"));
        }
        if (entry.PANFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.pan\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.PAN, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/{entry.SongInternalName}.pan"));
        }
        if (entry.USRFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.usr\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.USR, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/{entry.SongInternalName}.usr"));
        }
        if (entry.VNNFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.vnn\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.VNN, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/{entry.SongInternalName}.vnn"));
        }
        if (entry.VOCFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.voc\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.VOC, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/{entry.SongInternalName}.voc"));
        }
        if (entry.XVOCABFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}.xvocab\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.XVOCAB, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/{entry.SongInternalName}.xvocab"));
        }
        if (entry.WeightsFileLength > 0)
        {
          Console.WriteLine($"Extracting file [{i++}/{fileCount}] \"{entry.SongInternalName}_weights.bin\"");
          await StreamSongFile(entry.SongInternalName, FileExtractionTypes.Weights, Path.Combine(extractionPath, $"songs/{entry.SongInternalName}/gen/{entry.SongInternalName}_weights.bin"));
        }
      }
    }

    /// <summary>
    /// Converts the Rock Band 3 Song Package file into a Xbox 360 CON file.
    /// </summary>
    /// <param name="outputPath">The output path of the created Xbox 360 CON file.</param>
    /// <param name="packageName"><c>OPTIONAL</c> The package name displayed on the Xbox 360 CON file.</param>
    /// <param name="packageDesc"><c>OPTIONAL</c> The package description displayed on the Xbox 360 CON file.</param>
    /// <param name="packageImgPath"><c>OPTIONAL</c> The path to a custom package image to be displayed on the Xbox dashboard.</param>
    /// <exception cref="Exception">When the created CON file can't be unlocked.</exception>
    public async Task ConvertToSTFS(string outputPath, string? packageName, string? packageDesc, string? packageImgPath)
    {
      if (File.Exists(outputPath))
        File.Delete(outputPath);
      List<string> allSongnames = [.. Entries.Select(entry => entry.SongInternalName)];

      // Creates a new temporary path to extract all the RB3 file contents
      string tempDir = Path.Combine(Path.GetTempPath(), Path.ChangeExtension(Path.GetRandomFileName(), null));

      // Extracts all RB3 file contents to the temporary file and adds it to ResourceManager to be deleted at the end of the file
      await ExtractToSTFS(tempDir);
      ResourceManager.AddFolder(tempDir);

      // Creates a new instance of the STFS creator
      CreateSTFS stfs = new();

      // Creates the first folder "songs" and assign the extracted DTA to the STFS file system.
      stfs.AddFolder("songs");
      stfs.AddFile(Path.Combine(tempDir, "songs/songs.dta"), "songs/songs.dta");

      // Now, let's iterate through all entries from the RB3 file and
      // Add its files and folders
      foreach (var entry in Entries)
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

      Console.WriteLine($"Writing CON file \"{outputPath}\"...");

      stfs.HeaderData.ContentImageBinary = EmbeddedResources.RockshelfImage;
      if (packageImgPath != null)
        stfs.HeaderData.PackageImageBinary = ImageProcessor.ProcessImage(packageImgPath);
      else
        stfs.HeaderData.PackageImageBinary = EmbeddedResources.RockshelfImage;
      stfs.HeaderData.TitleID = 0x45410914;
      stfs.HeaderData.Publisher = "";
      stfs.HeaderData.Title_Package = "Rock Band 3";
      stfs.HeaderData.SetLanguage(Languages.English);
      stfs.HeaderData.Title_Display = packageName ?? GetPackageName();
      stfs.HeaderData.Description = packageDesc ?? "";
      stfs.STFSType = STFSType.Type0;
      stfs.HeaderData.MakeAnonymous();
      stfs.HeaderData.ThisType = PackageType.SavedGame;
      var signature = new RSAParams(Path.Combine(AppContext.BaseDirectory, "Resources", "KV.bin"));
      var xy = new STFSPackage(stfs, signature, outputPath);
      xy.CloseIO();

      if (!CONUnlocker.UnlockCON(outputPath))
        throw new Exception("There was an error unlocking CON file.");
      ResourceManager.CleanTemporaryEntries();
    }
  }

  #region Types

  public class RB3FileHeader
  {
    public required string Magic { get; init; }
    public required uint FileVersion { get; init; }
    public required ushort SongsCount { get; init; }
    public required uint DTAFileLength { get; init; }
    public required uint DescriptionLength { get; init; }
    public required uint ThumbnailLength { get; init; }
    public required RB3FileFilesFormat FilesFormat { get; init; }
    public required ushort CreatorThumbnailLength { get; init; }
    public required byte NameLength { get; init; }
    public required byte FolderNameLength { get; init; }
    public required byte CreatorNameLength { get; init; }
    public required RB3FilePkgInstallationType PackageInstallationType { get; init; }
    public required RB3FilePkgSource PackageSourceType { get; init; }
    public required RB3FilePkgEncryptionType PackageEncryptionType { get; init; }
    public required RB3FilePkgCategory PackageCategory { get; init; }
    public required byte CreationHour { get; init; }
    public required byte CreationMinute { get; init; }
    public required byte CreationSecond { get; init; }
    public required ushort CreationYear { get; init; }
    public required byte CreationMonth { get; init; }
    public required byte CreationDay { get; init; }
    public required uint SongDataOffset { get; init; }
    public required ulong PackageSize { get; init; }

    [JsonConverter(typeof(HexByteArrayConverter))]
    public required byte[] RMSCharterID { get; init; }

    [JsonConverter(typeof(HexByteArrayConverter))]
    public required byte[] RMSSongID { get; init; }
    public required ushort RMSSongVersion { get; init; }

    [JsonConverter(typeof(HexByteArrayConverter))]
    public required byte[] PackageHash { get; set; }
  }

  public class RB3FileSongEntry
  {
    public required string SongInternalName { get; set; }
    public required ulong DataOffset { get; set; }
    public required uint MOGGFileLength { get; set; }
    public required uint MIDIFileLength { get; set; }
    public required uint ArtworkFileLength { get; set; }
    public required uint MILOFileLength { get; set; }
    public required uint PANFileLength { get; set; }
    public required uint USRFileLength { get; set; }
    public required uint VNNFileLength { get; set; }
    public required uint VOCFileLength { get; set; }
    public required uint XVOCABFileLength { get; set; }
    public required uint WeightsFileLength { get; set; }
  }
  #endregion

  #region Enums
  public enum RB3FileFilesFormat : byte
  {
    Xbox360,
    PS3,
  }

  public enum RB3FilePkgInstallationType : byte
  {
    Rockshelf,
    Other,
  }

  public enum RB3FilePkgSource : byte
  {
    Merged,
    STFS,
    PKG,
  }

  public enum RB3FilePkgEncryptionType : byte
  {
    Unknown,
    Encrypted,
    Decrypted,
    Mixed,
  }

  public enum RB3FilePkgCategory : byte
  {
    Other,
    Author,
    ArtistOrBand,
    FullAlbum,
    Singles,
    RockBand,
    GuitarHero,
    Official,
    Unofficial,
    Themed,
    Seasonal,
    Debug,
  }

  public enum FileExtractionTypes
  {
    MOGG,
    MIDI,
    Artwork,
    MILO,
    PAN,
    USR,
    VNN,
    VOC,
    XVOCAB,
    Weights,
  }
  #endregion;
}
