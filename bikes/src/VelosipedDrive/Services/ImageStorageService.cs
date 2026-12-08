using System.Diagnostics;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace VelosipedDrive.Services
{
    /// <summary>
    /// Управляет загрузкой, масштабированием до 300x200 пикселей, сохранением и удалением изображений товаров.
    /// </summary>
    public static class ImageStorageService
    {
        private const int MaxImageWidth = 300;
        private const int MaxImageHeight = 200;
        private static readonly string ImagesFolderPath = Path.Combine(AppContext.BaseDirectory, "images");
        private static readonly HashSet<string> ProtectedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "picture.png",
            "icon.png",
            "icon.jpg",
            "icon.ico"
        };

        /// <summary>
        /// Возвращает абсолютный путь к ресурсному файлу в каталоге images приложения.
        /// </summary>
        /// <param name="fileName">Имя файла внутри каталога images.</param>
        /// <returns>Полный путь к файлу.</returns>
        public static string GetResourceFilePath(string fileName)
        {
            return Path.Combine(ImagesFolderPath, fileName);
        }

        /// <summary>
        /// Загружает изображение в память без блокировки файла на диске.
        /// </summary>
        /// <param name="relativeOrFullPath">Относительный или полный путь к изображению.</param>
        /// <returns>Замороженный объект BitmapImage либо заглушка picture.png.</returns>
        public static BitmapImage LoadProductBitmap(string? relativeOrFullPath)
        {
            string? fullPath = ResolveExistingPath(relativeOrFullPath);
            if (fullPath == null)
            {
                fullPath = ResolveExistingPath("images/picture.png");
            }

            if (fullPath == null)
            {
                return new BitmapImage();
            }

            return LoadBitmapFromDiskUnbuffered(fullPath);
        }

        /// <summary>
        /// Загружает изображение логотипа или ресурса по имени файла в папке images.
        /// </summary>
        /// <param name="fileName">Имя файла в папке images.</param>
        /// <returns>Загруженное изображение BitmapImage.</returns>
        public static BitmapImage LoadAppImage(string fileName)
        {
            string path = GetResourceFilePath(fileName);
            if (!File.Exists(path))
            {
                return new BitmapImage();
            }

            return LoadBitmapFromDiskUnbuffered(path);
        }

        /// <summary>
        /// Загружает выбранный файл, ограничивает его размер рамками 300x200 пикселей и сохраняет в папку приложения.
        /// </summary>
        /// <param name="sourceFilePath">Путь к исходному изображению, выбранному администратором.</param>
        /// <returns>Относительный путь для сохранения в базе данных.</returns>
        public static string SaveResizedProductImage(string sourceFilePath)
        {
            Directory.CreateDirectory(ImagesFolderPath);

            BitmapImage sourceBitmap = LoadBitmapFromDiskUnbuffered(sourceFilePath);
            BitmapSource finalBitmap = ResizeWithinBounds(sourceBitmap, MaxImageWidth, MaxImageHeight);

            Debug.Assert(finalBitmap.PixelWidth <= MaxImageWidth, "Ширина сохраняемого изображения не должна превышать 300 px.");
            Debug.Assert(finalBitmap.PixelHeight <= MaxImageHeight, "Высота сохраняемого изображения не должна превышать 200 px.");

            string extension = Path.GetExtension(sourceFilePath).ToLowerInvariant();
            bool saveAsPng = extension == ".png";
            string targetExtension = saveAsPng ? ".png" : ".jpg";
            string targetFileName = $"product_{Guid.NewGuid():N}{targetExtension}";
            string targetFullPath = Path.Combine(ImagesFolderPath, targetFileName);

            using (FileStream stream = new FileStream(targetFullPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                BitmapEncoder encoder = saveAsPng ? new PngBitmapEncoder() : CreateJpegEncoder();
                encoder.Frames.Add(BitmapFrame.Create(finalBitmap));
                encoder.Save(stream);
            }

            DiagnosticsLogger.LogInformation($"Сохранено новое изображение товара ({finalBitmap.PixelWidth}x{finalBitmap.PixelHeight}): {targetFileName}");
            return $"images/{targetFileName}";
        }

        /// <summary>
        /// Удаляет старое изображение товара с диска, если оно не является системным ресурсом и не используется другими товарами.
        /// </summary>
        /// <param name="relativePath">Относительный путь к удаляемому изображению.</param>
        /// <param name="isStillReferencedElsewhere">Признак того, что путь используется другим товаром в БД.</param>
        public static void DeleteOldImageIfUnused(string? relativePath, bool isStillReferencedElsewhere)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || isStillReferencedElsewhere)
            {
                return;
            }

            string? fullPath = ResolveExistingPath(relativePath);
            if (fullPath == null)
            {
                return;
            }

            string fileName = Path.GetFileName(fullPath);
            if (ProtectedFiles.Contains(fileName))
            {
                return;
            }

            try
            {
                File.Delete(fullPath);
                DiagnosticsLogger.LogInformation($"Удалено устаревшее изображение товара: {fileName}");
            }
            catch (IOException ex)
            {
                DiagnosticsLogger.LogWarning($"Не удалось удалить старый файл изображения {fileName}: {ex.Message}");
            }
        }

        private static string? ResolveExistingPath(string? relativeOrFullPath)
        {
            if (string.IsNullOrWhiteSpace(relativeOrFullPath))
            {
                return null;
            }

            if (Path.IsPathRooted(relativeOrFullPath) && File.Exists(relativeOrFullPath))
            {
                return relativeOrFullPath;
            }

            string normalized = relativeOrFullPath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            string baseCandidate = Path.Combine(AppContext.BaseDirectory, normalized);
            if (File.Exists(baseCandidate))
            {
                return baseCandidate;
            }

            string imagesCandidate = Path.Combine(ImagesFolderPath, Path.GetFileName(normalized));
            if (File.Exists(imagesCandidate))
            {
                return imagesCandidate;
            }

            return null;
        }

        // CacheOption = OnLoad закрывает файловый поток сразу после чтения, позволяя удалять старые фото при замене.
        private static BitmapImage LoadBitmapFromDiskUnbuffered(string fullPath)
        {
            BitmapImage bitmap = new BitmapImage();
            using (FileStream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
            }

            bitmap.Freeze();
            return bitmap;
        }

        private static BitmapSource ResizeWithinBounds(BitmapSource source, int maxWidth, int maxHeight)
        {
            if (source.PixelWidth <= maxWidth && source.PixelHeight <= maxHeight)
            {
                return source;
            }

            double scaleX = (double)maxWidth / source.PixelWidth;
            double scaleY = (double)maxHeight / source.PixelHeight;
            double scale = Math.Min(scaleX, scaleY);

            TransformedBitmap scaled = new TransformedBitmap(source, new ScaleTransform(scale, scale));
            scaled.Freeze();
            return scaled;
        }

        private static BitmapEncoder CreateJpegEncoder()
        {
            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.QualityLevel = 88;
            return encoder;
        }
    }
}
