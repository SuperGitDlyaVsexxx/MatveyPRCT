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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelOperator
{
    /// <summary>
    /// Логика взаимодействия для TaskExecutionPage.xaml
    /// </summary>
    public partial class TaskExecutionPage : Page
    {
        private readonly int _taskId;
        private Models.Task _currentTask;
        private DispatcherTimer _timer;
        private int _workingTimeMin = 0;
        private readonly Frame _frame;

        public TaskExecutionPage(int taskId)
        {
            InitializeComponent();
            _taskId = taskId;
            Loaded += WorkSessionPage_Loaded;
        }

        private async void WorkSessionPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTaskDetailsAsync();
            UpdateActualStartAsync(); // Устанавливаем ActualStart при открытии
            StartTimer();
        }

        private async System.Threading.Tasks.Task LoadTaskDetailsAsync()
        {
            try
            {
                 var client = new HttpClient();
                var json = await client.GetStringAsync($"http://localhost:5118/api/Task/{_taskId}");
                _currentTask = JsonConvert.DeserializeObject<Models.Task>(json);

                // Привязка данных к элементам UI (TextBlocks, Labels)
                TaskIdTextBlock.Text = _currentTask.Id.ToString();
                MachineTextBlock.Text = _currentTask.Machine?.SerialNumber ?? "N/A";
                OperationTextBlock.Text = _currentTask.Operation?.Name ?? "N/A";
                PlEnTExtBlock.Text = _currentTask.PlannedEnd?.ToString("dd.MM.yyyy HH:mm") ?? "N/A";
                PlStTextBlock.Text = _currentTask.PlannedStart?.ToString("dd.MM.yyyy HH:mm") ?? "N/A";
                // ... остальные поля
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задачи: {ex.Message}");
            }
        }

        private void StartTimer()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += (s, e) =>
            {
                _workingTimeMin++;
                WorkingTimeTextBlock.Text = $"{_workingTimeMin} секунд";
            };
            _timer.Start();
        }

        private async System.Threading.Tasks.Task UpdateActualStartAsync()
        {
            await UpdateTaskAsync(task => task.ActualStart = DateTime.UtcNow);
        }

        private async System.Threading.Tasks.Task SaveAndCloseAsync()
        {
            _timer?.Stop();

            // Ввод ActualQuantity
            var quantityInput = PartTextBlock.Text;

            if (!int.TryParse(quantityInput, out int actualQuantity) || actualQuantity <= 0)
            {
                MessageBox.Show("Некорректное количество!");
                return;
            }

            _currentTask.ActualQuantity = actualQuantity;
            _currentTask.ActualEnd = DateTime.UtcNow;

            await UpdateTaskAsync(task => { /* поля уже обновлены */ });

            // Сохранить WorkSession
            await SaveWorkSessionAsync(actualQuantity);

            // Вернуться назад
            NavigationService.GoBack();
        }

        private async System.Threading.Tasks.Task UpdateTaskAsync(Action<Models.Task> updateAction)
        {
            updateAction(_currentTask);
             var client = new HttpClient();
            var json = JsonConvert.SerializeObject(_currentTask);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync($"http://localhost:5118/api/Task/{_taskId}", content);
        }

        private async System.Threading.Tasks.Task SaveWorkSessionAsync(int partsProduced)
        {
            var session = new WorkSession
            {
                TaskId = _taskId,
                WorkingTimeMin = _workingTimeMin,
                LoadPercentage = Convert.ToInt32(LoadTextBlock.Text), // Или из UI
                PartsProduced = partsProduced
            };

             var client = new HttpClient();
            var json = JsonConvert.SerializeObject(session);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("http://localhost:5118/api/WorkSession", content);
        }

        private void AddDowntimeButton_Click(object sender, RoutedEventArgs e)
        {
            var downtimeWindow = new DowntimeWindow(_taskId);
            downtimeWindow.ShowDialog();
        }

        private async void CompleteSessionButton_Click(object sender, RoutedEventArgs e)
        {
            await SaveAndCloseAsync();
        }
        private void AddDefectButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTask?.Machine?.Id > 0)
            {
                var defectWin = new DefectWindow(_currentTask.Machine.Id);
                defectWin.Owner = Window.GetWindow(this);
                if (defectWin.ShowDialog() == true)
                {
                    // Опционально: перезагрузить данные задачи
                    // await LoadTaskDetailsAsync();
                }
            }
            else
            {
                MessageBox.Show("ID машины не определен!");
            }
        }

    }
}
