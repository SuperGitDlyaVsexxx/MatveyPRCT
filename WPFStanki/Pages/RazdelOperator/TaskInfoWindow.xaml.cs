using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelOperator
{
    /// <summary>
    /// Логика взаимодействия для TaskInfoWindow.xaml
    /// </summary>
    public partial class TaskInfoWindow : Window
    {
        private readonly int _taskId;
        private readonly HttpClient _client = new HttpClient();
        private TaskDetailsViewModel _vm = new TaskDetailsViewModel();

        public TaskInfoWindow(int taskId)
        {
            InitializeComponent();
            _taskId = taskId;
            DataContext = _vm;
            Loaded += TaskInfoWindow_Loaded;
        }

        private async void TaskInfoWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadAllDataAsync();
        }

        private async System.Threading.Tasks.Task LoadAllDataAsync()
        {
            try
            {
                // 1. Задача
                var taskJson = await _client.GetStringAsync($"http://localhost:5118/api/Task/{_taskId}");
                Models.Task task = JsonConvert.DeserializeObject<Models.Task>(taskJson);
                _vm.Task = task;

                // 2. WorkSessions для задачи (адаптируйте URL под ваш API)
                var wsJson = await _client.GetStringAsync($"http://localhost:5118/tasks/{_taskId}");
                var sessions = JsonConvert.DeserializeObject<List<WorkSession>>(wsJson);
                _vm.WorkSessions = sessions;

                // 3. Downtime для всех WorkSessions  
                var allDowntimes = new List<Downtime>();
                foreach (var s in sessions)
                {
                    // Предположительный маршрут: ?sessionId=
                    var dtJson = await _client.GetStringAsync($"http://localhost:5118/WorkSession/{s.Id}");
                    var dts = JsonConvert.DeserializeObject<List<Downtime>>(dtJson);

                    allDowntimes.AddRange(dts);
                }
                _vm.Downtimes = allDowntimes;

                // Обновить привязки
                DataContext = null;
                DataContext = _vm;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки информации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обновить при нажатии кнопки
        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadAllDataAsync();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // При выборе WorkSession показываем только его Downtime
        private void SessionsList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (SessionsList.SelectedItem is WorkSession session)
            {
                var sessionDowntimes = _vm.Downtimes
                    .Where(d => d.SessionId == session.Id)
                    .ToList();
                DowntimesList.ItemsSource = sessionDowntimes;
            }
            else
            {
                DowntimesList.ItemsSource = null;
            }
        }
    }
}
