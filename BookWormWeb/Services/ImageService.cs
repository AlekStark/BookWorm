using SkiaSharp;

namespace BookWormWeb.Services;

public class ImageService
{
    /// <summary>
    /// Сжимает изображение до квадратного размера sideSize и возвращает base64 data-URI.
    /// Используется для аватаров.
    /// </summary>
    public string ToBase64DataUri(Stream imageStream, int sideSize = 256, int quality = 80)
    {
        imageStream.Position = 0;

        using var original = SKBitmap.Decode(imageStream);
        if (original == null)
            throw new InvalidDataException("Файл не является изображением");

        // 1. Квадратный кроп по центру
        var side = Math.Min(original.Width, original.Height);
        var cropX = (original.Width - side) / 2;
        var cropY = (original.Height - side) / 2;

        using var cropped = new SKBitmap(side, side);
        using (var canvas = new SKCanvas(cropped))
        {
            var source = new SKRect(cropX, cropY, cropX + side, cropY + side);
            var dest = new SKRect(0, 0, side, side);
            canvas.DrawBitmap(original, source, dest, SKSamplingOptions.Default);
        }

        // 2. Уменьшение до sideSize × sideSize
        using var resized = cropped.Resize(
            new SKImageInfo(sideSize, sideSize), SKSamplingOptions.Default);
        if (resized == null)
            throw new InvalidDataException("Не удалось изменить размер изображения");

        // 3. Кодирование в JPEG и base64
        using var image = SKImage.FromBitmap(resized);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, quality);
        if (data == null)
            throw new InvalidDataException("Не удалось закодировать изображение");

        return $"data:image/jpeg;base64,{Convert.ToBase64String(data.ToArray())}";
    }

    /// <summary>
    /// Сжимает изображение для обложки книги: уменьшает до заданной ширины
    /// с сохранением пропорций и возвращает JPEG-байты для хранения в БД.
    /// </summary>
    public byte[] CompressToJpeg(Stream imageStream, int maxWidth = 400, int quality = 80)
    {
        imageStream.Position = 0;

        using var original = SKBitmap.Decode(imageStream);
        if (original == null)
            throw new InvalidDataException("Файл не является изображением");

        // Если картинка уже уже лимита — просто пережимаем без растягивания
        var targetWidth = Math.Min(original.Width, maxWidth);
        var targetHeight = (int)((long)original.Height * targetWidth / original.Width);

        using var resized = original.Resize(
            new SKImageInfo(targetWidth, targetHeight), SKSamplingOptions.Default);
        if (resized == null)
            throw new InvalidDataException("Не удалось изменить размер изображения");

        using var image = SKImage.FromBitmap(resized);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, quality);
        if (data == null)
            throw new InvalidDataException("Не удалось закодировать изображение");

        return data.ToArray();
    }
}
