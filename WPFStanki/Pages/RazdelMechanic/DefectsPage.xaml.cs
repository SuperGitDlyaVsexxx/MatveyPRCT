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
using LiveCharts;
using LiveCharts.Wpf;

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для DefectsPage.xaml
    /// </summary>
    public partial class DefectsPage : Page
    {
        private ApiService _apiService;
        private List<Defect> _defects;
        private List<Machine> _machines;

        public DefectsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += DefectsPage_Loaded;
        }
        private void BuildChart()
        {
            if (_defects == null) return;

            var defectsByMachine = _defects
                .GroupBy(d => d.Machine?.SerialNumber ?? "Неизвестно")
                .Select(g => new
                {
                    Machine = g.Key,
                    Total = g.Sum(d => d.Quantity)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            SeriesCollection series = new SeriesCollection();

            foreach (var item in defectsByMachine)
            {
                series.Add(new PieSeries
                {
                    Title = item.Machine,
                    Values = new ChartValues<int> { item.Total },
                    DataLabels = true
                });
            }

            DefectsChart.Series = series;
        }
        private async void DefectsPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDefects();
        }

        private async System.Threading.Tasks.Task LoadDefects()
        {
            try
            {
                _defects = await _apiService.GetAllAsync<Defect>("Defect");
                _machines = await _apiService.GetAllAsync<Machine>("Machine");
                List<Repair> repairs = await _apiService.GetAllAsync<Repair>("Repair");
                // Связываем дефекты с машинами
                foreach (var defect in _defects)
                {
                    defect.Machine = _machines.FirstOrDefault(m => m.Id == defect.MachineId);
                    defect.RepairsCount = repairs.Where(c=>c.DefectsId==defect.Id).Count();
                }

                DefectsGrid.ItemsSource = _defects;
                BuildChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadDefects();
        }

        private void AddRepair_Click(object sender, RoutedEventArgs e)
        {
            if (DefectsGrid.SelectedItem is Defect selectedDefect)
            {
                var repairWindow = new RepairEditWindow(_apiService, selectedDefect);
                if (repairWindow.ShowDialog() == true)
                {
                    MessageBox.Show("Ремонт добавлен успешно");
                    LoadDefects();
                }
            }
            else
            {
                MessageBox.Show("Выберите дефект");
            }
        }

        private async void ViewRepairs_Click(object sender, RoutedEventArgs e)
        {
            if (DefectsGrid.SelectedItem is Defect selectedDefect)
            {
                var repairs = await _apiService.GetRepairsByDefectIdAsync(selectedDefect.Id);

                var repairsWindow = new RepairsListWindow(repairs);
                repairsWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите дефект");
            }
        }
    }
}
