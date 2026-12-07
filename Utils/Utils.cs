using System.Text.Json;
using System.Text.Json.Serialization;

namespace RB3toCON.Library
{
  /// <summary>
  /// Provides conversion methods for byte arrays and hexadecimal strings.
  /// </summary>
  public static class ByteAndArrayConverter
  {
    /// <summary>
    /// Converts a Base64-encoded string into a lowercase hexadecimal string.
    /// </summary>
    /// <param name="base64Str">The Base64-encoded string to convert.</param>
    /// <returns>The hexadecimal representation of the decoded Base64 data.</returns>
    /// <exception cref="FormatException">
    /// Thrown when the input is not a valid Base64-encoded string.
    /// </exception>
    public static string Base64ToHexString(string base64Str)
    {
      return Convert.ToHexString(Convert.FromBase64String(base64Str)).ToLowerInvariant();
    }
    /// <summary>
    /// Converts a byte array into a lowercase hexadecimal string.
    /// </summary>
    /// <param name="byteArray">The byte array to convert.</param>
    /// <returns>A hexadecimal representation of the provided bytes.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the provided byte array is null.
    /// </exception>
    public static string ByteArrayToHexString(byte[] byteArray)
    {
      return Convert.ToHexString(byteArray).ToLowerInvariant();
    }
  }

  /// <summary>
  /// Provides JSON serialization and deserialization support for hexadecimal byte arrays.
  /// </summary>
  public class HexByteArrayConverter : JsonConverter<byte[]>
  {
    /// <summary>
    /// Reads a hexadecimal string from JSON and converts it into a byte array.
    /// </summary>
    /// <param name="reader">The JSON reader used to read the hexadecimal string.</param>
    /// <param name="typeToConvert">The type being converted.</param>
    /// <param name="options">The JSON serializer options.</param>
    /// <returns>The byte array represented by the hexadecimal string.</returns>
    /// <exception cref="FormatException">
    /// Thrown when the hexadecimal string contains invalid characters or an invalid format.
    /// </exception>
    public override byte[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
      string hex = reader.GetString()!;

      return Convert.FromHexString(hex.Replace("0x", "", StringComparison.OrdinalIgnoreCase));
    }
    /// <summary>
    /// Converts a byte array into a lowercase hexadecimal string and writes it to JSON.
    /// </summary>
    /// <param name="writer">The JSON writer used to write the hexadecimal string.</param>
    /// <param name="value">The byte array to serialize.</param>
    /// <param name="options">The JSON serializer options.</param>
    public override void Write(Utf8JsonWriter writer, byte[] value, JsonSerializerOptions options)
    {
      writer.WriteStringValue(Convert.ToHexString(value).ToLowerInvariant());
    }
  }
  /// <summary>
  /// Provides additional methods for reading unsigned integers of non-standard sizes.
  /// </summary>
  public static class UIntReaderExtra
  {
    /// <summary>
    /// Reads a 24-bit unsigned integer from a binary reader using little-endian byte order.
    /// </summary>
    /// <param name="reader">The binary reader to read from.</param>
    /// <returns>The 24-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">
    /// Thrown when fewer than three bytes are available in the stream.
    /// </exception>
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
    /// <summary>
    /// Reads a 48-bit unsigned integer from a binary reader using little-endian byte order.
    /// </summary>
    /// <param name="reader">The binary reader to read from.</param>
    /// <returns>The 48-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">
    /// Thrown when fewer than six bytes are available in the stream.
    /// </exception>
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
  }
  /// <summary>
  /// Provides asynchronous methods for copying data between streams.
  /// </summary>
  public static class StreamCopy
  {
    /// <summary>
    /// Copies a specified range of bytes from a source stream into a destination file.
    /// </summary>
    /// <param name="source">The source stream to read from.</param>
    /// <param name="destinationPath">The full path of the destination file.</param>
    /// <param name="sourceOffset">The byte offset in the source stream where copying begins.</param>
    /// <param name="length">The number of bytes to copy.</param>
    /// <returns>A task representing the asynchronous copy operation.</returns>
    /// <exception cref="EndOfStreamException">
    /// Thrown when the source stream ends before the requested number of bytes is copied.
    /// </exception>
    public static async Task CopyStreamRangeAsync(Stream source, string destinationPath, long sourceOffset, long length)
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
    /// Copies a specified number of bytes from one stream to another asynchronously.
    /// </summary>
    /// <param name="source">The source stream to read from.</param>
    /// <param name="destination">The destination stream to write to.</param>
    /// <param name="length">The number of bytes to copy.</param>
    /// <returns>A task representing the asynchronous copy operation.</returns>
    /// <exception cref="EndOfStreamException">
    /// Thrown when the source stream does not contain enough bytes to complete the operation.
    /// </exception>
    public static async Task CopyStreamAsync(Stream source, Stream destination, long length)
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
    /// <summary>
    /// Copies a specified number of bytes between streams while swapping every adjacent
    /// pair of bytes (16-bit byte order conversion).
    /// </summary>
    /// <param name="source">The source stream to read from.</param>
    /// <param name="destination">The destination stream to write to.</param>
    /// <param name="length">The number of bytes to copy. Must be an even number.</param>
    /// <returns>A task representing the asynchronous copy and byte-swapping operation.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the specified length is not divisible by two.
    /// </exception>
    /// <exception cref="EndOfStreamException">
    /// Thrown when the source stream does not contain enough bytes to complete the operation.
    /// </exception>
    public static async Task CopyAndSwap16Async(Stream source, Stream destination, long length)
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
  /// <summary>
  /// Provides utilities for unlocking Xbox STFS packages.
  /// </summary>
  public static class CONUnlocker
  {

    /// <summary>
    /// Unlocks an STFS package (CON or LIVE) by modifying its unlock flag,
    /// allowing the content to appear as a full song in-game.
    /// </summary>
    /// <param name="file_path">The full path to the CON or LIVE package file.</param>
    /// <returns>
    /// <see langword="true"/> if the package was successfully modified;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool UnlockCON(string file_path)
    {
      try
      {
        using var bw = new BinaryWriter(File.Open(file_path, FileMode.Open, FileAccess.ReadWrite));
        bw.BaseStream.Seek(0x0237, SeekOrigin.Begin);
        bw.Write(0x01);
        return true;
      }
      catch
      {
        return false;
      }
    }
  }
}