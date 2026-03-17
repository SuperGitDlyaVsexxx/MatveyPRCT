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

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для RepairsListWindow.xaml
    /// </summary>
    public partial class RepairsListWindow : Window
    {
        public RepairsListWindow(List<Repair> repairs)
        {
            InitializeComponent();
            Title = "Список ремонтов";

            var dataGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                Margin = new Thickness(10),
                ItemsSource = repairs
            };

            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "ID",
                Binding = new Binding("Id")
            });
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Тип ремонта",
                Binding = new Binding("RepairType.Name")
            });
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Статус",
                Binding = new Binding("Status.Name")
            });
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Стоимость",
                Binding = new Binding("Cost")
            });
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Начало",
                Binding = new Binding("StartDate")
            });
            dataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Окончание",
                Binding = new Binding("EndDate")
            });

            Content = dataGrid;
        }
    }
}
