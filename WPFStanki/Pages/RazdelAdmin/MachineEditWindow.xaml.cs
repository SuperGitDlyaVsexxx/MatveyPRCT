using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.IO;
using System.Net.Http.Headers;
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelAdmin
{
    /// <summary>
    /// Логика взаимодействия для MachineEditWindow.xaml
    /// </summary>
    public partial class MachineEditWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly Machine _machine;
        private readonly List<Brand> _brands;
        private readonly JsonSerializerOptions _jsonOptions;
        private string _selectedPhotoPath;
        private string _originalPhotoPath;

        public MachineEditWindow(List<Brand> brands, Machine machine = null)
        {
            InitializeComponent();
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5118/api/") };
            _brands = brands;
            _machine = machine;
            _selectedPhotoPath = null;
            _originalPhotoPath = null;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };

            Loaded += MachineEditWindow_Loaded;
        }

        private void MachineEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Заполняем ComboBox брендами
                BrandComboBox.ItemsSource = _brands;

                if (_machine != null)
                {
                    // Заполняем поля данными станка
                    BrandComboBox.SelectedValue = _machine.BrandId;
                    YearTextBox.Text = _machine.YearOfManufacture.ToString();
                    SerialNumberTextBox.Text = _machine.SerialNumber;
                    StatusActiveCheckBox.IsChecked = _machine.StatusActive;
                    PowerTextBox.Text = _machine.PowerKW.ToString("F2");

                    // Загружаем фото, если оно есть
                    if (!string.IsNullOrEmpty(_machine.PhotoPath))
                    {
                        _originalPhotoPath = _machine.PhotoPath;
                        UpdatePhotoDisplay(_machine.PhotoPath);
                    }
                }
                else
                {
                    // Новый станок - устанавливаем значения по умолчанию
                    if (_brands.Count > 0)
                    {
                        BrandComboBox.SelectedIndex = 0;
                    }
                    StatusActiveCheckBox.IsChecked = true;
                    PowerTextBox.Text = "1.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*",
                Title = "Выберите фото станка"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedPhotoPath = openFileDialog.FileName;
                UpdatePhotoDisplay(_selectedPhotoPath);
            }
        }

        private void RemovePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            _selectedPhotoPath = null;
            _originalPhotoPath = null;
            ClearPhotoDisplay();
        }

        private void UpdatePhotoDisplay(string imagePath)
        {
            try
            {
                if (File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(imagePath);
                    bitmap.EndInit();

                    PhotoPreviewImage.Source = bitmap;
                    PhotoPathTextBlock.Text = System.IO.Path.GetFileName(imagePath);
                    RemovePhotoButton.Visibility = Visibility.Visible;
                }
                else if (imagePath.StartsWith("Images/") || imagePath.StartsWith("Images\\"))
                {
                    // Попытка загрузить из папки проекта
                    var projectImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", imagePath);
                    if (File.Exists(projectImagePath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.UriSource = new Uri(projectImagePath);
                        bitmap.EndInit();

                        PhotoPreviewImage.Source = bitmap;
                        PhotoPathTextBlock.Text = System.IO.Path.GetFileName(imagePath);
                        RemovePhotoButton.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        ClearPhotoDisplay();
                    }
                }
                else
                {
                    ClearPhotoDisplay();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ClearPhotoDisplay();
            }
        }

        private void ClearPhotoDisplay()
        {
            PhotoPreviewImage.Source = null;
            PhotoPathTextBlock.Text = "Файл не выбран";
            RemovePhotoButton.Visibility = Visibility.Collapsed;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Копируем фото в папку проекта, если выбрано новое
                string photoFileName = null;

                if (!string.IsNullOrEmpty(_selectedPhotoPath) && File.Exists(_selectedPhotoPath))
                {
                    // Генерируем уникальное имя файла
                    var fileExtension = System.IO.Path.GetExtension(_selectedPhotoPath);
                    photoFileName = $"{Guid.NewGuid()}{fileExtension}";

                    // Определяем путь к папке Images в проекте
                    var projectFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory);
                    var imagesFolder = System.IO.Path.Combine(projectFolder, "Images");

                    // Создаем папку Images, если её нет
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    // Копируем файл
                    var destinationPath = System.IO.Path.Combine(imagesFolder, photoFileName);
                    File.Copy(_selectedPhotoPath, destinationPath, true);

                    // Сохраняем относительный путь для БД
                    photoFileName = $"{photoFileName}";
                }
                else if (!string.IsNullOrEmpty(_originalPhotoPath) && _selectedPhotoPath == null)
                {
                    // Используем старое фото, если новое не выбрано и старое не удалено
                    photoFileName = _originalPhotoPath;
                }

                var machine = new Machine
                {
                    Id = _machine?.Id ?? 0,
                    BrandId = (int)BrandComboBox.SelectedValue,
                    YearOfManufacture = int.Parse(YearTextBox.Text),
                    SerialNumber = SerialNumberTextBox.Text.Trim(),
                    StatusActive = StatusActiveCheckBox.IsChecked ?? false,
                    PowerKW = decimal.Parse(PowerTextBox.Text),
                    PhotoPath = photoFileName
                };

                var json = JsonSerializer.Serialize(machine, _jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                if (_machine != null)
                {
                    // Обновление существующего станка
                    var response = await _httpClient.PutAsync($"Machine/{_machine.Id}", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Ошибка HTTP {response.StatusCode}: {error}");
                    }
                }
                else
                {
                    // Создание нового станка
                    var response = await _httpClient.PostAsync("Machine", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Ошибка HTTP {response.StatusCode}: {error}");
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            // Проверка бренда
            if (BrandComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите бренд", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                BrandComboBox.Focus();
                return false;
            }

            // Проверка года выпуска
            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1900 || year > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Введите корректный год выпуска (1900 - текущий год)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                YearTextBox.Focus();
                YearTextBox.SelectAll();
                return false;
            }

            // Проверка серийного номера
            if (string.IsNullOrWhiteSpace(SerialNumberTextBox.Text))
            {
                MessageBox.Show("Введите серийный номер", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                SerialNumberTextBox.Focus();
                return false;
            }

            // Проверка мощности
            if (!decimal.TryParse(PowerTextBox.Text, out decimal power) || power <= 0)
            {
                MessageBox.Show("Введите корректную мощность (положительное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PowerTextBox.Focus();
                PowerTextBox.SelectAll();
                return false;
            }

            return true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}