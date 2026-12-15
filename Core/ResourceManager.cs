namespace RB3toCON.Core
{
  /// <summary>
  /// <i>A class with static properties and methods to manage the applcation resources.</i><br/><br/>
  ///
  /// This class includes the path lists <c>TemporaryFiles</c> and <c>TemporaryFolders</c>. You're able to add one or more files/folders
  /// paths using the <c>AddFile()</c> / <c>AddFolder()</c> methods.<br/><br/>
  ///
  /// You can dispose of all files and folders using the <c>CleanTemporaryEntries()</c> method.
  /// </summary>
  public static class ResourceManager
  {
    /// <summary>
    /// A list with temporary file paths to be deleted.
    /// </summary>
    private static readonly List<string> TemporaryFiles = [];

    /// <summary>
    /// A list of temporary folder paths to be deleted. These folders will be deleted recursively.
    /// </summary>
    private static readonly List<string> TemporaryFolders = [];

    /// <summary>
    /// Adds a single file to the temporary file list.
    /// </summary>
    /// <param name="file">The temporary file path to be added.</param>
    public static void AddFile(string file)
    {
      TemporaryFiles.Add(file);
    }

    /// <summary>
    /// Adds a list of files to the temporary file list.
    /// </summary>
    /// <param name="files">The temporary files path to be added.</param>
    public static void AddFile(List<string> files)
    {
      foreach (var file in files)
      {
        TemporaryFiles.Add(file);
      }
    }

    /// <summary>
    /// Adds a single folder to the temporary folder list.
    /// </summary>
    /// <param name="folder">The temporary folder path to be added.</param>
    public static void AddFolder(string folder)
    {
      TemporaryFolders.Add(folder);
    }

    /// <summary>
    /// Adds a list of folders to the temporary folder list.
    /// </summary>
    /// <param name="folders">The temporary folders path to be added.</param>
    public static void AddFolder(List<string> folders)
    {
      foreach (var folder in folders)
      {
        TemporaryFolders.Add(folder);
      }
    }

    /// <summary>
    /// Deletes all temporary files and folders added to their list throughout the application.
    /// </summary>
    public static void CleanTemporaryEntries()
    {
      if (TemporaryFolders.Count > 0)
      {
        foreach (var temp in TemporaryFiles)
        {
          if (File.Exists(temp))
            File.Delete(temp);
        }
        TemporaryFiles.Clear();
      }
      if (TemporaryFolders.Count > 0)
      {
        foreach (var temp in TemporaryFolders)
        {
          if (Directory.Exists(temp))
            Directory.Delete(temp, true);
        }
        TemporaryFolders.Clear();
      }
    }
  }
}
