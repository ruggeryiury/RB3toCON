using System.Text.Json;
using System.Text.Json.Serialization;

namespace RB3toCON.Utils
{
  public class AppUtils
  {
    public static readonly JsonSerializerOptions LogWithIndent = new() { WriteIndented = true };

    public static string Base64ToHexString(string base64Str)
    {
      return Convert.ToHexString(Convert.FromBase64String(base64Str)).ToLowerInvariant();
    }
    public static string ByteArrayToHexString(byte[] byteArray)
    {
      return Convert.ToHexString(byteArray).ToLowerInvariant();
    }
    public class HexByteArrayConverter : JsonConverter<byte[]>
    {
      public override byte[] Read(
          ref Utf8JsonReader reader,
          Type typeToConvert,
          JsonSerializerOptions options)
      {
        string hex = reader.GetString()!;

        return Convert.FromHexString(hex.Replace("0x", ""));
      }

      public override void Write(
          Utf8JsonWriter writer,
          byte[] value,
          JsonSerializerOptions options)
      {
        writer.WriteStringValue(
            Convert.ToHexString(value).ToLowerInvariant()
        );
      }
    }
    public static uint ReadUInt24(BinaryReader reader)
    {
      byte[] bytes = reader.ReadBytes(3);

      if (bytes.Length != 3)
        throw new EndOfStreamException();

      return (uint)(
          bytes[0] |
          (bytes[1] << 8) |
          (bytes[2] << 16)
      );
    }

    public static ulong ReadUInt48(BinaryReader reader)
    {
      byte[] bytes = reader.ReadBytes(6);

      if (bytes.Length != 6)
        throw new EndOfStreamException();

      return (ulong)(
          bytes[0] |
          (bytes[1] << 8) |
          (bytes[2] << 16) |
          (bytes[3] << 24) |
          (bytes[4] << 32) |
          (bytes[5] << 40)
      );
    }

    public static async Task CopyStreamRangeAsync(
    Stream source,
    string destinationPath,
    long sourceOffset,
    long length)
    {
      source.Position = sourceOffset;

      if (File.Exists(destinationPath)) File.Delete(destinationPath);

      await using var destination = new FileStream(
          destinationPath,
          FileMode.Create,
          FileAccess.Write,
          FileShare.None,
          bufferSize: 0x14000,
          useAsync: true
      );


      byte[] buffer = new byte[0x14000];

      while (length > 0)
      {
        int bytesToRead = (int)Math.Min(buffer.Length, length);

        int bytesRead = await source.ReadAsync(
            buffer.AsMemory(0, bytesToRead)
        );

        if (bytesRead == 0)
          throw new EndOfStreamException();

        await destination.WriteAsync(
            buffer.AsMemory(0, bytesRead)
        );

        length -= bytesRead;
      }
    }


    /// <summary>
    /// Unlocks STFS package to show as a full song in-game.
    /// </summary>
    /// <param name="file_path">Full path to the CON or LIVE file</param>
    /// <returns></returns>
    public static bool UnlockCON(string file_path)
    {
      try
      {
        var bw = new BinaryWriter(File.Open(file_path, FileMode.Open, FileAccess.ReadWrite));
        bw.BaseStream.Seek(567L, SeekOrigin.Begin);
        bw.Write(0x01);
        bw.Dispose();
        return true;
      }
      catch
      {
        return false;
      }
    }

    public static async Task CopyStreamAsync(
    Stream source,
    Stream destination,
    long length)
    {
      byte[] buffer = new byte[0x14000];

      while (length > 0)
      {
        int bytesToRead = (int)Math.Min(buffer.Length, length);

        await source.ReadExactlyAsync(buffer.AsMemory(0, bytesToRead));
        await destination.WriteAsync(buffer.AsMemory(0, bytesToRead));

        length -= bytesToRead;
      }
    }

    public static async Task CopyAndSwap16Async(
    Stream source,
    Stream destination,
    long length)
    {
      if (length % 2 != 0) throw new ArgumentException("The buffer length must be even for 16-bit swapping.", nameof(length));
      byte[] buffer = new byte[0x14000];

      while (length > 0)
      {
        int bytesToRead = (int)Math.Min(buffer.Length, length);

        await source.ReadExactlyAsync(buffer.AsMemory(0, bytesToRead));

        // Swap adjacent bytes.
        int processLength = bytesToRead & ~1;

        for (int i = 0; i < processLength; i += 2)
        {
          (buffer[i], buffer[i + 1]) = (buffer[i + 1], buffer[i]);
        }

        await destination.WriteAsync(buffer.AsMemory(0, bytesToRead));

        length -= bytesToRead;
      }
    }
  }
}