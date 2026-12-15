using SkiaSharp;

namespace RB3toCON.Utils
{
  public static class ImageProcessor
  {
    public static byte[] ProcessImage(string inputPath)
    {
      using var original = SKBitmap.Decode(inputPath) ?? throw new InvalidOperationException("Failed to decode image.");

      const int targetSize = 96;

      SKBitmap? resized = null;

      try
      {
        SKBitmap bitmapToEncode = original;

        // Resize only if the image isn't already 96x96.
        if (original.Width != targetSize || original.Height != targetSize)
        {
          resized = new SKBitmap(targetSize, targetSize, SKColorType.Rgba8888, SKAlphaType.Premul);

          using var canvas = new SKCanvas(resized);

          canvas.Clear(SKColors.Black);

          float scale = Math.Min((float)targetSize / original.Width, (float)targetSize / original.Height);

          float width = original.Width * scale;
          float height = original.Height * scale;

          float x = (targetSize - width) / 2;
          float y = (targetSize - height) / 2;

          var destination = new SKRect(x, y, x + width, y + height);

          canvas.DrawBitmap(original, destination, new SKSamplingOptions(SKCubicResampler.Mitchell));

          bitmapToEncode = resized;
        }

        // Encode as PNG regardless of the original format.
        using var image = SKImage.FromBitmap(bitmapToEncode);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        return data.ToArray();
      }
      finally
      {
        resized?.Dispose();
      }
    }

    public static void ProcessImage(string inputPath, string outputPath)
    {
      using var original = SKBitmap.Decode(inputPath) ?? throw new InvalidOperationException("Failed to decode image.");

      const int targetSize = 96;

      SKBitmap? resized = null;

      try
      {
        SKBitmap bitmapToEncode = original;

        // Resize only if the image isn't already 96x96.
        if (original.Width != targetSize || original.Height != targetSize)
        {
          resized = new SKBitmap(targetSize, targetSize, SKColorType.Rgba8888, SKAlphaType.Premul);

          using var canvas = new SKCanvas(resized);

          canvas.Clear(SKColors.Black);

          float scale = Math.Min((float)targetSize / original.Width, (float)targetSize / original.Height);

          float width = original.Width * scale;
          float height = original.Height * scale;

          float x = (targetSize - width) / 2;
          float y = (targetSize - height) / 2;

          var destination = new SKRect(x, y, x + width, y + height);

          canvas.DrawBitmap(original, destination, new SKSamplingOptions(SKCubicResampler.Mitchell));

          bitmapToEncode = resized;
        }

        // Encode as PNG regardless of the original format.
        using var image = SKImage.FromBitmap(bitmapToEncode);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        using var stream = File.Create(outputPath);
        data.SaveTo(stream);
      }
      finally
      {
        resized?.Dispose();
      }
    }
  }
}
