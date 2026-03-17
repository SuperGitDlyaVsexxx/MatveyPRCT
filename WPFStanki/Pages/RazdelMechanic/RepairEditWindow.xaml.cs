using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Primitives;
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
using Newtonsoft.Json;
using WPFStanki.Models;
using WPFStanki.Models.Services;

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для RepairEditWindow.xaml
    /// </summary>
    public partial class RepairEditWindow : Window
    {
        private ApiService _apiService;
        private Defect _defect;
        private List<RepairType> _repairTypes;
        private List<Status> _statuses;
        private List<Operator> _technicians;

        public RepairEditWindow(ApiService apiService, Defect defect)
        {
            InitializeComponent();
            _apiService = apiService;
            _defect = defect;
            Loaded += RepairEditWindow_Loaded;
        }

        private async void RepairEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            DefectInfoText.Text = $"Дефект #{_defect.Id} - {_defect.DefectType} (Машина: {_defect.Machine?.SerialNumber})";

            // Загружаем данные для комбобоксов
            _repairTypes = await _apiService.GetAllAsync<RepairType>("RepairType");
            _statuses = await _apiService.GetAllAsync<Status>("Status");
            _technicians = await _apiService.GetAllAsync<Operator>("Operator");

            RepairTypeCombo.ItemsSource = _repairTypes;
            StatusCombo.ItemsSource = _statuses;
            TechnicianCombo.ItemsSource = _technicians;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!decimal.TryParse(CostTextBox.Text, out decimal cost))
                {
                    MessageBox.Show("Введите корректную стоимость");
                    return;
                }

                var repair = new Repair
                {
                    DefectsId = _defect.Id,
                    RepairTypeId = (RepairTypeCombo.SelectedItem as RepairType)?.Id,
                    StatusId = (StatusCombo.SelectedItem as Status)?.Id,
                    TechnicianId = (TechnicianCombo.SelectedItem as Operator)?.Id,
                    Cost = cost,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddHours(2), // Пример расчета
                    DurationHours = 2 // Пример
                };

                bool success = await _apiService.AddRepairAsync(repair);

                if (success)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении ремонта");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}