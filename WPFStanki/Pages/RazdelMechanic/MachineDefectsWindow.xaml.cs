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
using System.Windows.Shapes;
using WPFStanki.Models;
using WPFStanki.Models.Services;

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для MachineDefectsWindow.xaml
    /// </summary>
    public partial class MachineDefectsWindow : Window
    {
        private ApiService _apiService;
        private Machine _machine;
        private DataGrid defectsGrid;

        public MachineDefectsWindow(ApiService apiService, Machine machine)
        {
            InitializeComponent();
            _apiService = apiService;
            _machine = machine;
            Title = $"Дефекты машины {machine.SerialNumber}";

            InitializeComponents();
            LoadDefects();
        }

        private void InitializeComponents()
        {
            defectsGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                Margin = new Thickness(10)
            };

            defectsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "ID",
                Binding = new Binding("Id")
            });
            defectsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Тип дефекта",
                Binding = new Binding("DefectType")
            });
            defectsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Количество",
                Binding = new Binding("Quantity")
            });

            Content = defectsGrid;
        }

        private async void LoadDefects()
        {
            var defects = await _apiService.GetDefectsByMachineIdAsync(_machine.Id);
            defectsGrid.ItemsSource = defects;
        }
    }

    
}