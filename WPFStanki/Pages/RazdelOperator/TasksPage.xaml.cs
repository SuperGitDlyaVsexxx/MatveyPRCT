using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelOperator
{
    /// <summary>
    /// Логика взаимодействия для TasksPage.xaml
    /// </summary>
    public partial class TasksPage : Page
    {
        public ObservableCollection<Models.Task> Tasks { get; set; } = new ObservableCollection<Models.Task>();
        Operator _op;
        public TasksPage(Operator op)
        {
            InitializeComponent();
            DataContext = this; // Привязка к свойствам страницы
            Loaded += TasksPage_Loaded;
            _op = op;
        }

        private async void TasksPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTasksFromApiAsync();
        }

        private async System.Threading.Tasks.Task LoadTasksFromApiAsync()
        {
            try
            {
                var client = new HttpClient();
                var json = await client.GetStringAsync("http://localhost:5118/api/Task");
                var tasksList = JsonConvert.DeserializeObject<Models.Task[]>(json)?.ToList() ?? new List<Models.Task>();

                Tasks.Clear();
                foreach (var task in tasksList)
                {
                    if(task.OperatorId==_op.Id)
                        Tasks.Add(task);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задач: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ReloadButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadTasksFromApiAsync();
        }
        private void StartTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Models.Task task)
            {
                if (task.ActualEnd == null)
                {
                    var executionPage = new TaskExecutionPage(task.Id); // Ваша страница
                    NavigationService.Navigate(executionPage);
                }
                else {
                    MessageBox.Show("Данная задача уже завершена");
                }
            }
        }

        private async void CloseTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Models.Task task)
            {
                // Проверка условий для закрытия
                if (!CanCloseTask(task))
                {
                    return; // Закрытие запрещено
                }
                var result = MessageBox.Show($"Закрыть задачу {task.Id}?", "Подтверждение",
                                             MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    await UpdateTaskActualEndAsync(task);
                }
            }
        }
        private bool CanCloseTask(Models.Task task)
        {
            if (!task.ActualStart.HasValue)
            {
                MessageBox.Show("Нельзя закрыть задачу без фактического начала выполнения (ActualStart)!",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!task.ActualQuantity.HasValue || task.ActualQuantity <= 0)
            {
                MessageBox.Show("Нельзя закрыть задачу без фактического количества (ActualQuantity > 0)!",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Дополнительные проверки при необходимости
            if (task.ActualEnd.HasValue)
            {
                MessageBox.Show("Задача уже закрыта (ActualEnd установлен)!",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }

            return true;
        }
        private async System.Threading.Tasks.Task UpdateTaskActualEndAsync(Models.Task originalTask)
        {
            try
            {
                var client = new HttpClient();
                var updateTask = new Models.Task
                {
                    Id = originalTask.Id,
                    OperationId = originalTask.Operation.Id, // Извлеките из вложенных объектов вашей модели
                    MachineId = originalTask.Machine.Id,
                    OperatorId = originalTask.Operator.Id,
                    PlannedStart = originalTask.PlannedStart,
                    PlannedEnd = originalTask.PlannedEnd,
                    ActualStart = originalTask.ActualStart,
                    ActualEnd = DateTime.Now, // Текущее время для закрытия
                    PlannedQuantity = originalTask.PlannedQuantity,
                    ActualQuantity = originalTask.ActualQuantity
                }; 

                var json = JsonConvert.SerializeObject(updateTask);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"http://localhost:5118/api/Task/{originalTask.Id}", content);
                response.EnsureSuccessStatusCode();

                MessageBox.Show("Задача успешно обновлена и закрыта!");
                await LoadTasksFromApiAsync(); // Перезагрузка списка
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Ошибка HTTP: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
           
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Models.Task task)
            {
                var win = new TaskInfoWindow(task.Id);
                win.Owner = Window.GetWindow(this);
                win.ShowDialog();
            }
        }
    }
}
