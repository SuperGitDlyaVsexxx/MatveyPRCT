using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Newtonsoft.Json;
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelOperator
{
    /// <summary>
    /// Логика взаимодействия для DefectWindow.xaml
    /// </summary>
    public partial class DefectWindow : Window
    {
        private readonly int _machineId;

        public DefectWindow(int machineId)
        {
            InitializeComponent();
            _machineId = machineId;
            InitializeControls();
        }

        private void InitializeControls()
        {
            MachineIdHeader.Text = $"Дефект для машины ID: {_machineId}";

            // Заполнить ComboBox типами дефектов
            DefectTypeComboBox.Items.Add("Поломка инструмента");
            DefectTypeComboBox.Items.Add("Износ");
            DefectTypeComboBox.Items.Add("Сбой электроники");
            DefectTypeComboBox.Items.Add("Загрязнение");
            DefectTypeComboBox.Items.Add("Другое");

            if (DefectTypeComboBox.Items.Count > 0)
                DefectTypeComboBox.SelectedIndex = 0;

            QuantityTextBox.Text = "1";
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(DefectTypeComboBox.Text?.Trim()))
            {
                MessageBox.Show("Выберите тип дефекта!", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть числом > 0!", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityTextBox.Focus();
                return;
            }

            var defect = new Defect
            {
                MachineId = _machineId,
                DefectType = DefectTypeComboBox.Text.Trim(),
                Quantity = quantity
            };

            try
            {
                var client = new HttpClient();
                var json = JsonConvert.SerializeObject(defect);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("http://localhost:5118/api/Defect", content);
                response.EnsureSuccessStatusCode();

                MessageBox.Show("Дефект успешно добавлен!", "Успех",
                               MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Ошибка API: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

   
}
