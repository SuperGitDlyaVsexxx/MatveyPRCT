using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.Remoting.Contexts;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Newtonsoft.Json;
using WPFStanki.Models;
using WPFStanki.Models.Services;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для MechanicPage.xaml
    /// </summary>
    public partial class MechanicPage : Page
    {
        private ApiService _apiService;

        public MechanicPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            Loaded += MechanicPage_Loaded;
        }

        private void MechanicPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Загружаем страницы в каждый фрейм
            MachinesFrame.Navigate(new MachinesPage(_apiService));
            DefectsFrame.Navigate(new DefectsPage(_apiService));
            RepairsFrame.Navigate(new RepairsPage(_apiService));
            ReportsFrame.Navigate(new ReportsPage(_apiService));
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
