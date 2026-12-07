namespace RB3toCON.Resources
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

    private readonly static List<string> TemporaryFiles = [];
    private readonly static List<string> TemporaryFolders = [];

    public static void AddFile(string file)
    {
      TemporaryFiles.Add(file);
    }
    public static void AddFile(List<string> file)
    {
      foreach (var f in file)
      {
        TemporaryFiles.Add(f);
      }
    }
    public static void AddFolder(string file)
    {
      TemporaryFolders.Add(file);
    }
    public static void AddFolder(List<string> file)
    {
      foreach (var f in file)
      {
        TemporaryFolders.Add(f);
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
          if (File.Exists(temp)) File.Delete(temp);
        }
        TemporaryFiles.Clear();
      }
      if (TemporaryFolders.Count > 0)
      {
        foreach (var temp in TemporaryFolders)
        {
          if (Directory.Exists(temp)) Directory.Delete(temp, true);
        }
        TemporaryFolders.Clear();
      }
    }
  }
}