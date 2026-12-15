using System.Reflection;

namespace RB3toCON.Resources
{
  /// <summary>
  /// Provides access to binary and image resources embedded in the assembly.
  /// </summary>
  public static class EmbeddedResources
  {
    /// <summary>
    /// Gets the XK0 binary resource.
    /// </summary>
    public static byte[] XK0 => GetResource("XK0.bin");

    /// <summary>
    /// Gets the XK1 binary resource.
    /// </summary>
    public static byte[] XK1 => GetResource("XK1.bin");

    /// <summary>
    /// Gets the XK2 binary resource.
    /// </summary>
    public static byte[] XK2 => GetResource("XK2.bin");

    /// <summary>
    /// Gets the XK3 binary resource.
    /// </summary>
    public static byte[] XK3 => GetResource("XK3.bin");

    /// <summary>
    /// Gets the XK4 binary resource.
    /// </summary>
    public static byte[] XK4 => GetResource("XK4.bin");

    /// <summary>
    /// Gets the XK5 binary resource.
    /// </summary>
    public static byte[] XK5 => GetResource("XK5.bin");

    /// <summary>
    /// Gets the XK6 binary resource.
    /// </summary>
    public static byte[] XK6 => GetResource("XK6.bin");

    /// <summary>
    /// Gets the KV binary resource.
    /// </summary>
    public static byte[] KV => GetResource("KV.bin");

    /// <summary>
    /// Gets the Rockshelf image resource.
    /// </summary>
    public static byte[] RockshelfImage => GetResource("rockshelf.png");

    /// <summary>
    /// Retrieves an embedded resource from the executing assembly.
    /// </summary>
    /// <param name="fileName">The name of the embedded resource file.</param>
    /// <returns>The contents of the resource as a byte array.</returns>
    /// <exception cref="FileNotFoundException">
    /// Thrown when the specified embedded resource cannot be found.
    /// </exception>
    private static byte[] GetResource(string fileName)
    {
      string resourceName = $"RB3toCON.Resources.{fileName}";
      // foreach (string name in Assembly.GetExecutingAssembly().GetManifestResourceNames()) Console.WriteLine(name);
      using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName) ?? throw new FileNotFoundException(resourceName);
      using MemoryStream ms = new();
      stream.CopyTo(ms);
      return ms.ToArray();
    }
  }
}
