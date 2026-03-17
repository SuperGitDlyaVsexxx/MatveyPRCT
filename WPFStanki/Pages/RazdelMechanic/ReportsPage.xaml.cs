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
    /// Логика взаимодействия для ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Page
    {
        private ApiService _apiService;
        private List<OeeReport> _reports;

        public ReportsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += ReportsPage_Loaded;
        }

        private async void ReportsPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadReports();
        }

        private async System.Threading.Tasks.Task LoadReports()
        {
            try
            {
                _reports = await _apiService.GetAllAsync<OeeReport>("OeeReport");

                var machines = await _apiService.GetAllAsync<Machine>("Machine");

                foreach (var report in _reports)
                {
                    report.Machine = machines.FirstOrDefault(m => m.Id == report.MachineId);
                }

                ReportsGrid.ItemsSource = _reports;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }
    }
}