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
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelAdmin
{
    /// <summary>
    /// Логика взаимодействия для PartEditWindow.xaml
    /// </summary>
    public partial class PartEditWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly Part _part;
        private readonly JsonSerializerOptions _jsonOptions;

        public PartEditWindow(Part part = null)
        {
            InitializeComponent();
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5118/api/") };
            _part = part;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };

            Loaded += PartEditWindow_Loaded;
        }

        private void PartEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_part != null)
                {
                    // Заполняем поля данными детали
                    NameTextBox.Text = _part.Name;
                    SpecificationTextBox.Text = _part.Specification;
                    MaterialTextBox.Text = _part.Material;
                    TimeTextBox.Text = _part.StandardTimeMin.ToString("F2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var part = new Part
                {
                    Id = _part?.Id ?? 0,
                    Name = NameTextBox.Text.Trim(),
                    Specification = SpecificationTextBox.Text.Trim(),
                    Material = MaterialTextBox.Text.Trim(),
                    StandardTimeMin = int.Parse(TimeTextBox.Text)
                };

                var json = JsonSerializer.Serialize(part, _jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                if (_part != null)
                {
                    // Обновление существующей детали
                    var response = await _httpClient.PutAsync($"Part/{_part.Id}", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Ошибка HTTP {response.StatusCode}: {error}");
                    }
                }
                else
                {
                    // Создание новой детали
                    var response = await _httpClient.PostAsync("Part", content);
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
            // Проверка наименования
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите наименование детали", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return false;
            }

            // Проверка спецификации
            if (string.IsNullOrWhiteSpace(SpecificationTextBox.Text))
            {
                MessageBox.Show("Введите спецификацию", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                SpecificationTextBox.Focus();
                return false;
            }

            // Проверка материала
            if (string.IsNullOrWhiteSpace(MaterialTextBox.Text))
            {
                MessageBox.Show("Введите материал", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                MaterialTextBox.Focus();
                return false;
            }

            // Проверка времени
            if (!decimal.TryParse(TimeTextBox.Text, out decimal time) || time <= 0)
            {
                MessageBox.Show("Введите корректное время (положительное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TimeTextBox.Focus();
                TimeTextBox.SelectAll();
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