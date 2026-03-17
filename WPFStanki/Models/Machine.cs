using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace WPFStanki.Models
{
    public class Machine
    {
        [JsonIgnore]
        private string _photoPath;
        [JsonIgnore]
        private BitmapImage _photoImage;

        public int Id { get; set; }
        public int BrandId { get; set; }
        public int YearOfManufacture { get; set; }

        public string PhotoPath
        {
            get => _photoPath;
            set
            {
                _photoPath = value;
                LoadPhotoImage(); // Загружаем изображение при установке пути
            }
        }

        public string SerialNumber { get; set; }
        public bool StatusActive { get; set; }
        public decimal PowerKW { get; set; }
        public virtual Brand Brand { get; set; }

        [JsonIgnore]
        public int? DefectsCount { get; set; }

        // Изображение для отображения в UI
        [JsonIgnore]
        public BitmapImage PhotoImage
        {
            get
            {
                // Ленивая загрузка изображения
                if (_photoImage == null)
                {
                    LoadPhotoImage();
                }
                return _photoImage;
            }
            set => _photoImage = value;
        }

        // Конструктор по умолчанию
        public Machine()
        {
            // Пустой конструктор для сериализации
        }

        // Метод для загрузки изображения
        private void LoadPhotoImage()
        {
            try
            {
                if (string.IsNullOrEmpty(_photoPath))
                {
                    // Устанавливаем заглушку
                    _photoImage = LoadNoPhotoImage();
                    return;
                }

                string fullPath = GetFullImagePath(_photoPath);

                if (File.Exists(fullPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(fullPath);
                    bitmap.EndInit();
                    bitmap.Freeze(); // Замораживаем для многопоточного доступа
                    _photoImage = bitmap;
                }
                else
                {
                    // Если файл не найден, устанавливаем заглушку
                    _photoImage = LoadNoPhotoImage();
                }
            }
            catch (Exception ex)
            {
                // При ошибке устанавливаем заглушку
                Console.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
                _photoImage = LoadNoPhotoImage();
            }
        }

        // Метод для получения полного пути к изображению
        private string GetFullImagePath(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return null;

            // Пытаемся найти файл в разных местах
            var possiblePaths = new List<string>();

            // 1. Как есть (относительный или абсолютный путь)
            possiblePaths.Add(imagePath);

            // 2. Относительный путь из папки Images
            if (!Path.IsPathRooted(imagePath))
            {
                // Пробуем разные варианты базовых путей
                var basePaths = new[]
                {
                    AppDomain.CurrentDomain.BaseDirectory,
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."), // Для отладки в Visual Studio
                    Environment.CurrentDirectory,
                    Directory.GetCurrentDirectory()
                };

                foreach (var basePath in basePaths)
                {
                    // Добавляем путь как есть
                    possiblePaths.Add(Path.Combine(basePath, imagePath));

                    // Добавляем путь с папкой Images
                    possiblePaths.Add(Path.Combine(basePath, "Images", Path.GetFileName(imagePath)));

                    // Если путь содержит Images/, обрабатываем его
                    if (imagePath.StartsWith("Images/") || imagePath.StartsWith("Images\\"))
                    {
                        var relativePath = imagePath.Replace("/", "\\").Replace("Images\\", "");
                        possiblePaths.Add(Path.Combine(basePath, "Images", relativePath));
                    }
                }
            }

            // Ищем первый существующий файл
            foreach (var path in possiblePaths)
            {
                try
                {
                    var fullPath = Path.GetFullPath(path);
                    if (File.Exists(fullPath))
                    {
                        return fullPath;
                    }
                }
                catch
                {
                    // Пропускаем некорректные пути
                }
            }

            return null; // Файл не найден
        }

        // Метод для загрузки фото-заглушки
        private BitmapImage LoadNoPhotoImage()
        {
            try
            {
                // Проверяем разные возможные расположения файла no_photo.png
                var possiblePaths = new[]
                {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "no_photo.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Images", "no_photo.png"), // Для отладки
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "no_photo.png"),
                    Path.Combine(Environment.CurrentDirectory, "Images", "no_photo.png"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Images", "no_photo.png"),
                    // Добавляем путь к стандартным иконкам Windows
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "no_photo.png")
                };

                foreach (var path in possiblePaths)
                {
                    try
                    {
                        var fullPath = Path.GetFullPath(path);
                        if (File.Exists(fullPath))
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.UriSource = new Uri(fullPath);
                            bitmap.EndInit();
                            bitmap.Freeze();
                            return bitmap;
                        }
                    }
                    catch
                    {
                        // Пропускаем некорректные пути
                    }
                }

                // Если файл не найден, создаем простую заглушку программно
                return CreatePlaceholderImage();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки заглушки: {ex.Message}");
                return CreatePlaceholderImage();
            }
        }

        // Метод для создания программной заглушки
        private BitmapImage CreatePlaceholderImage()
        {
            try
            {
                // Создаем изображение 100x100 с текстом "Нет фото"
                var drawingVisual = new System.Windows.Media.DrawingVisual();
                using (var drawingContext = drawingVisual.RenderOpen())
                {
                    // Рисуем серый фон
                    drawingContext.DrawRectangle(
                        System.Windows.Media.Brushes.LightGray,
                        null,
                        new System.Windows.Rect(0, 0, 100, 100));

                    // Рисуем рамку
                    drawingContext.DrawRectangle(
                        null,
                        new System.Windows.Media.Pen(System.Windows.Media.Brushes.DarkGray, 1),
                        new System.Windows.Rect(0.5, 0.5, 99, 99));

                    // Добавляем текст
                    var text = new System.Windows.Media.FormattedText(
                        "Нет фото",
                        System.Globalization.CultureInfo.CurrentCulture,
                        System.Windows.FlowDirection.LeftToRight,
                        new System.Windows.Media.Typeface("Arial"),
                        10,
                        System.Windows.Media.Brushes.Gray,
                        System.Windows.Media.VisualTreeHelper.GetDpi(drawingVisual).PixelsPerDip);

                    drawingContext.DrawText(text,
                        new System.Windows.Point(50 - text.Width / 2, 45 - text.Height / 2));
                }

                // Рендерим визуальный элемент в битмап
                var renderTarget = new RenderTargetBitmap(100, 100, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
                renderTarget.Render(drawingVisual);

                // Конвертируем в BitmapImage
                var bitmapImage = new BitmapImage();
                var bitmapEncoder = new PngBitmapEncoder();
                bitmapEncoder.Frames.Add(BitmapFrame.Create(renderTarget));

                using (var stream = new MemoryStream())
                {
                    bitmapEncoder.Save(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = stream;
                    bitmapImage.EndInit();
                    bitmapImage.Freeze();
                }

                return bitmapImage;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания заглушки: {ex.Message}");
                // В случае ошибки возвращаем пустой BitmapImage
                return new BitmapImage();
            }
        }

        // Метод для принудительного обновления изображения
        public void RefreshPhotoImage()
        {
            LoadPhotoImage();
        }

        // Дополнительный метод для отладки
        public string GetPhotoDebugInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"PhotoPath: {_photoPath}");

            if (!string.IsNullOrEmpty(_photoPath))
            {
                var fullPath = GetFullImagePath(_photoPath);
                sb.AppendLine($"FullPath: {fullPath}");
                sb.AppendLine($"File exists: {File.Exists(fullPath)}");
            }

            sb.AppendLine($"PhotoImage is null: {_photoImage == null}");
            return sb.ToString();
        }
    }
}