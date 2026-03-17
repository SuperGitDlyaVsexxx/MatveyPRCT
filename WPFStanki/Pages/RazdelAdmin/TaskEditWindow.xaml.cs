using System;
using System.Collections.Generic;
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
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelAdmin
{
    /// <summary>
    /// Логика взаимодействия для TaskEditWindow.xaml
    /// </summary>
    public partial class TaskEditWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly Models.Task _task;
        private readonly List<Operation> _operations;
        private readonly List<Machine> _machines;
        private readonly List<Operator> _operators;
        private readonly JsonSerializerOptions _jsonOptions;

        // Вспомогательный класс для отображения оператора
        public class OperatorDisplay
        {
            public int Id { get; set; }
            public string FullName { get; set; }
        }

        public TaskEditWindow(List<Operation> operations, List<Machine> machines,
                            List<Operator> operators, Models.Task task = null)
        {
            InitializeComponent();
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5118/api/") };
            _operations = operations;
            _machines = machines;
            _operators = operators;
            _task = task;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };

            Loaded += TaskEditWindow_Loaded;
        }

        private void TaskEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Заполняем ComboBox операциями
                OperationComboBox.ItemsSource = _operations;

                // Заполняем ComboBox станками
                MachineComboBox.ItemsSource = _machines.Where(c=>c.StatusActive).ToList();

                // Заполняем ComboBox операторами
                var operatorDisplay = _operators.Select(o => new OperatorDisplay
                {
                    Id = o.Id,
                    FullName = $"{o.Surname} {o.Name} {o.Patronymic}"
                }).ToList();
                OperatorComboBox.ItemsSource = operatorDisplay;

                // Устанавливаем значения по умолчанию для новых задач
                PlannedStartDatePicker.SelectedDate = DateTime.Now.Date;
                PlannedEndDatePicker.SelectedDate = DateTime.Now.Date.AddDays(1);

                if (_task != null)
                {
                    // Заполняем поля данными задачи
                    OperationComboBox.SelectedValue = _task.OperationId;
                    MachineComboBox.SelectedValue = _task.MachineId;
                    OperatorComboBox.SelectedValue = _task.OperatorId;

                    PlannedStartDatePicker.SelectedDate = _task.PlannedStart;
                    PlannedStartTimeTextBox.Text = _task.PlannedStart.Value.ToString("HH:mm");

                    PlannedEndDatePicker.SelectedDate = _task.PlannedEnd;
                    PlannedEndTimeTextBox.Text = _task.PlannedEnd.Value.ToString("HH:mm");

                    if (_task.ActualStart.HasValue)
                    {
                        ActualStartDatePicker.SelectedDate = _task.ActualStart.Value.Date;
                        ActualStartTimeTextBox.Text = _task.ActualStart.Value.ToString("HH:mm");
                    }

                    if (_task.ActualEnd.HasValue)
                    {
                        ActualEndDatePicker.SelectedDate = _task.ActualEnd.Value.Date;
                        ActualEndTimeTextBox.Text = _task.ActualEnd.Value.ToString("HH:mm");
                    }

                    PlannedQuantityTextBox.Text = _task.PlannedQuantity.ToString();
                    ActualQuantityTextBox.Text = _task.ActualQuantity.ToString();
                }
                else
                {
                    // Новая задача - устанавливаем значения по умолчанию
                    if (_operations.Count > 0) OperationComboBox.SelectedIndex = 0;
                    if (_machines.Count > 0) MachineComboBox.SelectedIndex = 0;
                    if (operatorDisplay.Count > 0) OperatorComboBox.SelectedIndex = 0;

                    PlannedQuantityTextBox.Text = "10";
                    ActualQuantityTextBox.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Парсим даты и время
                var plannedStart = ParseDateTime(PlannedStartDatePicker.SelectedDate, PlannedStartTimeTextBox.Text);
                var plannedEnd = ParseDateTime(PlannedEndDatePicker.SelectedDate, PlannedEndTimeTextBox.Text);
                var actualStart = ParseDateTime(ActualStartDatePicker.SelectedDate, ActualStartTimeTextBox.Text, true);
                var actualEnd = ParseDateTime(ActualEndDatePicker.SelectedDate, ActualEndTimeTextBox.Text, true);

                // Проверяем, что планируемое окончание после планируемого начала
                if (plannedEnd <= plannedStart)
                {
                    MessageBox.Show("Планируемое окончание должно быть позже планируемого начала", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var task = new Models.Task
                {
                    Id = _task?.Id ?? 0,
                    OperationId = (int)OperationComboBox.SelectedValue,
                    MachineId = (int)MachineComboBox.SelectedValue,
                    OperatorId = (int)OperatorComboBox.SelectedValue,
                    PlannedStart = plannedStart,
                    PlannedEnd = plannedEnd,
                    ActualStart = actualStart,
                    ActualEnd = actualEnd,
                    PlannedQuantity = int.Parse(PlannedQuantityTextBox.Text),
                    ActualQuantity = int.Parse(ActualQuantityTextBox.Text)
                };

                var json = JsonSerializer.Serialize(task, _jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                if (_task != null)
                {
                    // Обновление существующей задачи
                    var response = await _httpClient.PutAsync($"Task/{_task.Id}", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Ошибка HTTP {response.StatusCode}: {error}");
                    }
                }
                else
                {
                    // Создание новой задачи
                    var response = await _httpClient.PostAsync("Task", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Ошибка HTTP {response.StatusCode}: {error}");
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private DateTime? ParseDateTime(DateTime? date, string timeText, bool isOptional = false)
        {
            if (!date.HasValue)
            {
                if (isOptional)
                    return null;
                throw new Exception("Не указана дата");
            }

            if (string.IsNullOrWhiteSpace(timeText) && isOptional)
                return null;

            if (string.IsNullOrWhiteSpace(timeText))
                timeText = "00:00";

            var timeParts = timeText.Split(':');
            if (timeParts.Length != 2)
                throw new Exception($"Неверный формат времени: {timeText}");

            if (!int.TryParse(timeParts[0], out int hours) || hours < 0 || hours > 23)
                throw new Exception($"Неверный час: {timeParts[0]}");

            if (!int.TryParse(timeParts[1], out int minutes) || minutes < 0 || minutes > 59)
                throw new Exception($"Неверные минуты: {timeParts[1]}");

            return date.Value.AddHours(hours).AddMinutes(minutes);
        }

        private bool ValidateInput()
        {
            // Проверка операции
            if (OperationComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите операцию", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                OperationComboBox.Focus();
                return false;
            }

            // Проверка станка
            if (MachineComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите станок", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                MachineComboBox.Focus();
                return false;
            }

            // Проверка оператора
            if (OperatorComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите оператора", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                OperatorComboBox.Focus();
                return false;
            }

            // Проверка планируемого количества
            if (!int.TryParse(PlannedQuantityTextBox.Text, out int plannedQty) || plannedQty < 0)
            {
                MessageBox.Show("Введите корректное планируемое количество (неотрицательное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PlannedQuantityTextBox.Focus();
                PlannedQuantityTextBox.SelectAll();
                return false;
            }

            // Проверка фактического количества
            if (!int.TryParse(ActualQuantityTextBox.Text, out int actualQty) || actualQty < 0)
            {
                MessageBox.Show("Введите корректное фактическое количество (неотрицательное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ActualQuantityTextBox.Focus();
                ActualQuantityTextBox.SelectAll();
                return false;
            }

            return true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}