using System.Reflection;

namespace RB3toCON.Library
{
  public static class ByteLibrary
  {
    public static byte[] XK0 => GetResource("XK0.bin");
    public static byte[] XK1 => GetResource("XK1.bin");
    public static byte[] XK2 => GetResource("XK2.bin");
    public static byte[] XK3 => GetResource("XK3.bin");
    public static byte[] XK4 => GetResource("XK4.bin");
    public static byte[] XK5 => GetResource("XK5.bin");
    public static byte[] XK6 => GetResource("XK6.bin");
    public static byte[] KV => GetResource("KV.bin");
    public static byte[] RockshelfImage => GetResource("rockshelf.png");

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