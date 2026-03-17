using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPFStanki.Models;
using WPFStanki.Models.Services;

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для MachinesPage.xaml
    /// </summary>
    public partial class MachinesPage : Page
    {
        private ApiService _apiService;
        private List<Machine> _machines;
        private List<Brand> _brands;

        public MachinesPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += MachinesPage_Loaded;
        }

        private async void MachinesPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadMachines();
        }

        private async System.Threading.Tasks.Task LoadMachines()
        {
            try
            {
                _machines = await _apiService.GetAllAsync<Machine>("Machine");
                _brands = await _apiService.GetAllAsync<Brand>("Brand");

                // Связываем машины с брендами
                foreach (var machine in _machines)
                {
                    machine.Brand = _brands.FirstOrDefault(b => b.Id == machine.BrandId);
                }

                MachinesGrid.ItemsSource = _machines;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadMachines();
        }

        private void ViewDefects_Click(object sender, RoutedEventArgs e)
        {
            if (MachinesGrid.SelectedItem is Machine selectedMachine)
            {
                var defectsWindow = new MachineDefectsWindow(_apiService, selectedMachine);
                defectsWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите машину");
            }
        }

        private void CreateReport_Click(object sender, RoutedEventArgs e)
        {
            if (MachinesGrid.SelectedItem is Machine selectedMachine)
            {
                var reportWindow = new OeeReportEditWindow(_apiService, selectedMachine);
                if (reportWindow.ShowDialog() == true)
                {
                    MessageBox.Show("Отчет создан успешно");
                }
            }
            else
            {
                MessageBox.Show("Выберите машину");
            }
        }
    }
}