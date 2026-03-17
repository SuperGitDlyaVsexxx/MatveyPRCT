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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Newtonsoft.Json;
using WPFStanki.Models;
using System.IO;
using Microsoft.Win32;
using System.Globalization;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;
using System.ComponentModel;

namespace WPFStanki.Pages.RazdelAdmin
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : System.Windows.Controls.Page
    {
        // Коллекции для фильтрации
        private ICollectionView _operatorsView;
        private ICollectionView _tasksView;
        private ICollectionView _machinesView;
        private ICollectionView _partsView;

        // Тексты поиска
        private string _operatorSearch = "";
        private string _taskSearch = "";
        private string _machineSearch = "";
        private string _partSearch = "";

        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5118/api/";
        private readonly JsonSerializerOptions _jsonOptions;

        // Справочники
        private List<Post> _posts = new List<Post>();
        private List<Brand> _brands = new List<Brand>();
        private List<Operation> _operations = new List<Operation>();
        private List<Machine> _machines = new List<Machine>();
        private List<Operator> _operators = new List<Operator>();

        // Singleton для доступа к справочникам
        private static AdminPage _instance;
        public static AdminPage Instance => _instance;

        public AdminPage()
        {
            _instance = this;
            InitializeComponent();
            _httpClient = new HttpClient { BaseAddress = new Uri(BaseUrl) };
            Loaded += MainWindow_Loaded;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await LoadReferenceDataAsync();
                await RefreshAllDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadReferenceDataAsync()
        {
            var tasks = new List<System.Threading.Tasks.Task>
            {
                LoadPostsAsync(),
                LoadBrandsAsync(),
                LoadOperationsAsync(),
                LoadMachinesAsync(),
                LoadOperatorsAsync()
            };

            await System.Threading.Tasks.Task.WhenAll(tasks);
        }

        private async System.Threading.Tasks.Task RefreshAllDataAsync()
        {
            await RefreshOperatorsAsync();
            await RefreshTasksAsync();
            await RefreshMachinesAsync();
            await RefreshPartsAsync();
        }

        // Методы загрузки справочников (исправленные)
        private async System.Threading.Tasks.Task LoadPostsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Post");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _posts = System.Text.Json.JsonSerializer.Deserialize<List<Post>>(json, _jsonOptions) ?? new List<Post>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadBrandsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Brand");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _brands = System.Text.Json.JsonSerializer.Deserialize<List<Brand>>(json, _jsonOptions) ?? new List<Brand>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки брендов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadOperationsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Operation");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _operations = System.Text.Json.JsonSerializer.Deserialize<List<Operation>>(json, _jsonOptions) ?? new List<Operation>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки операций: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadMachinesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Machine");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _machines = System.Text.Json.JsonSerializer.Deserialize<List<Machine>>(json, _jsonOptions) ?? new List<Machine>();

                    // Загружаем связанные данные о брендах
                    foreach (var machine in _machines)
                    {
                        machine.Brand = _brands.FirstOrDefault(b => b.Id == machine.BrandId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки станков: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async System.Threading.Tasks.Task RefreshMachinesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Machine");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var machines = System.Text.Json.JsonSerializer.Deserialize<List<Machine>>(json, _jsonOptions) ?? new List<Machine>();

                    // Загружаем связанные данные о брендах
                    foreach (var machine in machines)
                    {
                        machine.Brand = _brands.FirstOrDefault(b => b.Id == machine.BrandId);

                        // Если PhotoImage не загрузилось автоматически, принудительно обновляем
                        if (machine.PhotoImage == null && !string.IsNullOrEmpty(machine.PhotoPath))
                        {
                            machine.RefreshPhotoImage();
                        }

                        // Для отладки можно вывести информацию о фото
                        // Console.WriteLine(machine.GetPhotoDebugInfo());
                    }

                    MachinesGrid.ItemsSource = machines;
                    _machinesView = CollectionViewSource.GetDefaultView(MachinesGrid.ItemsSource);
                    _machinesView.Filter = FilterMachines;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки станков: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async System.Threading.Tasks.Task LoadOperatorsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Operator");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    _operators = System.Text.Json.JsonSerializer.Deserialize<List<Operator>>(json, _jsonOptions) ?? new List<Operator>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки операторов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Методы обновления данных
        private async System.Threading.Tasks.Task RefreshOperatorsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Operator");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var operators = System.Text.Json.JsonSerializer.Deserialize<List<Operator>>(json, _jsonOptions) ?? new List<Operator>();

                    // Загружаем связанные данные о должностях
                    foreach (var oper in operators)
                    {
                        oper.Post = _posts.FirstOrDefault(p => p.Id == oper.PostId);
                    }
                    OperatorsGrid.ItemsSource = operators;
                    _operatorsView = CollectionViewSource.GetDefaultView(OperatorsGrid.ItemsSource);
                    _operatorsView.Filter = FilterOperators;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки операторов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task RefreshTasksAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Task");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var tasks = System.Text.Json.JsonSerializer.Deserialize<List<Models.Task>>(json, _jsonOptions) ?? new List<Models.Task>();

                    // Загружаем связанные данные
                    foreach (var task in tasks)
                    {
                        task.Operation = _operations.FirstOrDefault(o => o.Id == task.OperationId);
                        task.Machine = _machines.FirstOrDefault(m => m.Id == task.MachineId);
                        task.Operator = _operators.FirstOrDefault(o => o.Id == task.OperatorId);
                    }
                    TasksGrid.ItemsSource = tasks;
                }
                _tasksView = CollectionViewSource.GetDefaultView(TasksGrid.ItemsSource);
                _tasksView.Filter = FilterTasks;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задач: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //private async System.Threading.Tasks.Task RefreshMachinesAsync()
        //{
        //    try
        //    {
        //        var response = await _httpClient.GetAsync("Machine");
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var json = await response.Content.ReadAsStringAsync();
        //            var machines = System.Text.Json.JsonSerializer.Deserialize<List<Machine>>(json, _jsonOptions) ?? new List<Machine>();

        //            // Загружаем связанные данные о брендах
        //            foreach (var machine in machines)
        //            {
        //                machine.Brand = _brands.FirstOrDefault(b => b.Id == machine.BrandId);
        //            }
        //            MachinesGrid.ItemsSource = machines;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка загрузки станков: {ex.Message}", "Ошибка",
        //            MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}

        private async System.Threading.Tasks.Task RefreshPartsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Part");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var parts = System.Text.Json.JsonSerializer.Deserialize<List<Part>>(json, _jsonOptions) ?? new List<Part>();
                    PartsGrid.ItemsSource = parts;
                }
                _partsView = CollectionViewSource.GetDefaultView(PartsGrid.ItemsSource);
                _partsView.Filter = FilterParts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчики кнопок операторов
        private void AddOperatorBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OperatorEditWindow(_posts);
            if (dialog.ShowDialog() == true)
            {
                RefreshOperatorsAsync();
            }
        }

        private void EditOperatorBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OperatorsGrid.SelectedItem is Operator selected)
            {
                var dialog = new OperatorEditWindow(_posts, selected);
                if (dialog.ShowDialog() == true)
                {
                    RefreshOperatorsAsync();
                }
            }
            else
            {
                MessageBox.Show("Выберите оператора для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeleteOperatorBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OperatorsGrid.SelectedItem is Operator selected)
            {
                var result = MessageBox.Show($"Удалить оператора {selected.Surname} {selected.Name}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"Operator/{selected.Id}");
                        if (response.IsSuccessStatusCode)
                        {
                            await RefreshOperatorsAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка удаления: {response.StatusCode}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void RefreshOperatorsBtn_Click(object sender, RoutedEventArgs e)
        {
            await RefreshOperatorsAsync();
        }

        // Обработчики кнопок задач
        private void AddTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TaskEditWindow(_operations, _machines, _operators);
            if (dialog.ShowDialog() == true)
            {
                RefreshTasksAsync();
            }
        }
        private void OperatorSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _operatorSearch = (sender as TextBox)?.Text ?? "";
            _operatorsView?.Refresh();
        }

        private void TaskSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _taskSearch = (sender as TextBox)?.Text ?? "";
            _tasksView?.Refresh();
        }

        private void MachineSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _machineSearch = (sender as TextBox)?.Text ?? "";
            _machinesView?.Refresh();
        }

        private void PartSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _partSearch = (sender as TextBox)?.Text ?? "";
            _partsView?.Refresh();
        }
        private void EditTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            if (TasksGrid.SelectedItem is Models.Task selected)
            {
                var dialog = new TaskEditWindow(_operations, _machines, _operators, selected);
                if (dialog.ShowDialog() == true)
                {
                    RefreshTasksAsync();
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private bool FilterOperators(object obj)
        {
            if (obj is Operator op)
            {
                return FuzzyMatch(op.Surname, _operatorSearch) ||
                       FuzzyMatch(op.Name, _operatorSearch);
            }
            return true;
        }

        private bool FilterTasks(object obj)
        {
            if (obj is Models.Task task)
            {
                return FuzzyMatch(task.Operation?.Name, _taskSearch) ||
                       FuzzyMatch(task.Operator?.Surname, _taskSearch);
            }
            return true;
        }

        private bool FilterMachines(object obj)
        {
            if (obj is Machine machine)
            {
                return FuzzyMatch(machine.SerialNumber, _machineSearch) ||
                       FuzzyMatch(machine.Brand?.Name, _machineSearch);
            }
            return true;
        }

        private bool FilterParts(object obj)
        {
            if (obj is Part part)
            {
                return FuzzyMatch(part.Name, _partSearch);
            }
            return true;
        }
        private async void DeleteTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            if (TasksGrid.SelectedItem is Models.Task selected)
            {
                var result = MessageBox.Show($"Удалить задачу ID {selected.Id}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"Task/{selected.Id}");
                        if (response.IsSuccessStatusCode)
                        {
                            await RefreshTasksAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка удаления: {response.StatusCode}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Новая кнопка для экспорта в Excel с использованием OpenXML
        private async void ExportExcelBtn_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                // Загружаем задачи
                var response = await _httpClient.GetAsync("Task");
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Ошибка загрузки задач: {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync();
                var tasks = System.Text.Json.JsonSerializer.Deserialize<List<Models.Task>>(json, _jsonOptions) ?? new List<Models.Task>();

                if (tasks.Count == 0)
                {
                    MessageBox.Show("Нет данных для формирования отчета", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Загружаем связанные данные
                await LoadReferenceDataForExport(tasks);

                // Создаем диалог сохранения файла
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*",
                    FileName = $"Занятость_станков_{DateTime.Now:yyyy-MM-dd_HH-mm}.xlsx",
                    Title = "Сохранить отчет Excel"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    // Создаем Excel файл с использованием OpenXML
                    GenerateExcelReportWithOpenXml(tasks, saveFileDialog.FileName);

                    MessageBox.Show($"Отчет успешно сохранен:\n{saveFileDialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Открываем файл в Excel
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch
                    {
                        // Игнорируем ошибки открытия файла
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadReferenceDataForExport(List<Models.Task> tasks)
        {
            // Загружаем станки
            var machinesResponse = await _httpClient.GetAsync("Machine");
            if (machinesResponse.IsSuccessStatusCode)
            {
                var machinesJson = await machinesResponse.Content.ReadAsStringAsync();
                var allMachines = System.Text.Json.JsonSerializer.Deserialize<List<Machine>>(machinesJson, _jsonOptions) ?? new List<Machine>();

                // Загружаем бренды
                var brandsResponse = await _httpClient.GetAsync("Brand");
                if (brandsResponse.IsSuccessStatusCode)
                {
                    var brandsJson = await brandsResponse.Content.ReadAsStringAsync();
                    var brands = System.Text.Json.JsonSerializer.Deserialize<List<Brand>>(brandsJson, _jsonOptions) ?? new List<Brand>();

                    // Связываем станки с брендами
                    foreach (var machine in allMachines)
                    {
                        machine.Brand = brands.FirstOrDefault(b => b.Id == machine.BrandId);
                    }

                    // Связываем задачи со станками
                    foreach (var task in tasks)
                    {
                        task.Machine = allMachines.FirstOrDefault(m => m.Id == task.MachineId);
                    }
                }
            }

            // Загружаем операторов
            var operatorsResponse = await _httpClient.GetAsync("Operator");
            if (operatorsResponse.IsSuccessStatusCode)
            {
                var operatorsJson = await operatorsResponse.Content.ReadAsStringAsync();
                var operators = System.Text.Json.JsonSerializer.Deserialize<List<Operator>>(operatorsJson, _jsonOptions) ?? new List<Operator>();

                // Связываем задачи с операторами
                foreach (var task in tasks)
                {
                    task.Operator = operators.FirstOrDefault(o => o.Id == task.OperatorId);
                }
            }

            // Загружаем операции
            var operationsResponse = await _httpClient.GetAsync("Operation");
            if (operationsResponse.IsSuccessStatusCode)
            {
                var operationsJson = await operationsResponse.Content.ReadAsStringAsync();
                var operations = System.Text.Json.JsonSerializer.Deserialize<List<Operation>>(operationsJson, _jsonOptions) ?? new List<Operation>();

                // Связываем задачи с операциями
                foreach (var task in tasks)
                {
                    task.Operation = operations.FirstOrDefault(o => o.Id == task.OperationId);
                }
            }
        }

    
        private void GenerateExcelReportWithOpenXml1(List<Models.Task> tasks, string filePath)
        {
            try
            {
                // Создаем новую книгу Excel
                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
                {
                    // Добавляем рабочую книгу
                    WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    // Добавляем листы
                    Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                    // Лист 1: Сводный отчет
                    WorksheetPart summaryWorksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    summaryWorksheetPart.Worksheet = new Worksheet(new SheetData());
                    Sheet summarySheet = new Sheet()
                    {
                        Id = workbookPart.GetIdOfPart(summaryWorksheetPart),
                        SheetId = 1,
                        Name = "Сводный отчет"
                    };
                    sheets.Append(summarySheet);

                    // Заполняем лист данными (простая версия)
                    FillSheetSimple(summaryWorksheetPart.Worksheet, tasks);

                    // Сохраняем изменения
                    workbookPart.Workbook.Save();
                }
            }
            catch (Exception ex)
            {
                // Если не получилось с OpenXML, создаем CSV как запасной вариант
                MessageBox.Show($"Не удалось создать Excel файл. Будет создан CSV файл.\n{ex.Message}",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);

                string csvPath = System.IO.Path.ChangeExtension(filePath, ".csv");
                GenerateCsvReport(tasks, csvPath);
            }
        }
        private void GenerateExcelReportWithOpenXml(List<Models.Task> tasks, string filePath)
        {
            // Создаем новую книгу Excel
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                // Добавляем рабочую книгу
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                // Добавляем стили
                WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylesPart.Stylesheet = GenerateSimpleStyleSheet();
                stylesPart.Stylesheet.Save();

                // Добавляем листы
                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                // Лист 1: Сводный отчет
                WorksheetPart summaryWorksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                summaryWorksheetPart.Worksheet = new Worksheet(new SheetData());
                Sheet summarySheet = new Sheet()
                {
                    Id = workbookPart.GetIdOfPart(summaryWorksheetPart),
                    SheetId = 1,
                    Name = "Сводный отчет"
                };
                sheets.Append(summarySheet);

                // Лист 2: Детальный отчет
                WorksheetPart detailWorksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                detailWorksheetPart.Worksheet = new Worksheet(new SheetData());
                Sheet detailSheet = new Sheet()
                {
                    Id = workbookPart.GetIdOfPart(detailWorksheetPart),
                    SheetId = 2,
                    Name = "Детальный отчет"
                };
                sheets.Append(detailSheet);

                // Лист 3: Статистика
                WorksheetPart statsWorksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                statsWorksheetPart.Worksheet = new Worksheet(new SheetData());
                Sheet statsSheet = new Sheet()
                {
                    Id = workbookPart.GetIdOfPart(statsWorksheetPart),
                    SheetId = 3,
                    Name = "Статистика"
                };
                sheets.Append(statsSheet);

                // Заполняем листы
                FillSummarySheetSimple(summaryWorksheetPart.Worksheet, tasks);
                FillDetailSheetSimple(detailWorksheetPart.Worksheet, tasks);
                FillStatsSheetSimple(statsWorksheetPart.Worksheet, tasks);

                // Сохраняем изменения
                workbookPart.Workbook.Save();
            }
        }

        private void FillSummarySheetSimple(Worksheet worksheet, List<Models.Task> tasks)
        {
            SheetData sheetData = worksheet.GetFirstChild<SheetData>();
            uint rowIndex = 1;

            // Заголовок отчета (просто большая ячейка)
            var titleRow = new Row { RowIndex = rowIndex++ };
            titleRow.Append(CreateCell("Отчет по занятости станков", CellValues.String, 1U));
            sheetData.Append(titleRow);

            var dateRow = new Row { RowIndex = rowIndex++ };
            dateRow.Append(CreateCell($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}", CellValues.String, 2U));
            sheetData.Append(dateRow);

            rowIndex++; // Пустая строка

            // Группировка задач по станкам
            var tasksByMachine = tasks
                .Where(t => t.Machine != null && t.PlannedStart.HasValue && t.PlannedEnd.HasValue)
                .GroupBy(t => t.Machine)
                .OrderBy(g => g.Key?.Brand?.Name)
                .ThenBy(g => g.Key?.SerialNumber)
                .ToList();

            foreach (var machineGroup in tasksByMachine)
            {
                var machine = machineGroup.Key;

                // Заголовок станка
                var machineHeaderRow = new Row { RowIndex = rowIndex++ };
                machineHeaderRow.Append(CreateCell($"Станок: {machine?.Brand?.Name} {machine?.SerialNumber}",
                    CellValues.String, 3U));
                sheetData.Append(machineHeaderRow);

                // Заголовки столбцов
                var headerRow = new Row { RowIndex = rowIndex++ };
                headerRow.Append(
                    CreateCell("№", CellValues.String, 4U),
                    CreateCell("Операция", CellValues.String, 4U),
                    CreateCell("Оператор", CellValues.String, 4U),
                    CreateCell("Начало", CellValues.String, 4U),
                    CreateCell("Окончание", CellValues.String, 4U),
                    CreateCell("Длительность (ч)", CellValues.String, 4U),
                    CreateCell("Статус", CellValues.String, 4U)
                );
                sheetData.Append(headerRow);

                // Задачи для станка
                int taskNumber = 1;
                double totalHours = 0;

                foreach (var task in machineGroup.OrderBy(t => t.PlannedStart))
                {
                    var taskRow = new Row { RowIndex = rowIndex++ };

                    double duration = 0;
                    if (task.PlannedStart.HasValue && task.PlannedEnd.HasValue)
                    {
                        duration = (task.PlannedEnd.Value - task.PlannedStart.Value).TotalHours;
                        totalHours += duration;
                    }

                    string status = "Запланировано";
                    if (task.ActualQuantity > 0)
                    {
                        status = task.ActualQuantity >= task.PlannedQuantity ? "Выполнено" : "В работе";
                    }

                    uint statusStyle = 5U; // По умолчанию для "Запланировано"
                    if (status == "Выполнено") statusStyle = 6U;
                    else if (status == "В работе") statusStyle = 7U;

                    taskRow.Append(
                        CreateCell(taskNumber.ToString(), CellValues.Number),
                        CreateCell(task.Operation?.Name ?? "Не указано", CellValues.String),
                        CreateCell(task.Operator?.Surname ?? "Не указано", CellValues.String),
                        CreateCell(task.PlannedStart?.ToString("dd.MM.yyyy HH:mm"), CellValues.String),
                        CreateCell(task.PlannedEnd?.ToString("dd.MM.yyyy HH:mm"), CellValues.String),
                        CreateCell(Math.Round(duration, 2).ToString(), CellValues.Number),
                        CreateCell(status, CellValues.String, statusStyle)
                    );
                    sheetData.Append(taskRow);
                    taskNumber++;
                }

                // Итого для станка
                var totalRow = new Row { RowIndex = rowIndex++ };
                totalRow.Append(
                    CreateCell("", CellValues.String),
                    CreateCell("", CellValues.String),
                    CreateCell("", CellValues.String),
                    CreateCell("", CellValues.String),
                    CreateCell("Итого часов:", CellValues.String, 1U),
                    CreateCell(Math.Round(totalHours, 2).ToString(), CellValues.Number, 1U),
                    CreateCell("", CellValues.String)
                );
                sheetData.Append(totalRow);

                rowIndex++; // Пустая строка
            }
        }

        private void FillDetailSheetSimple(Worksheet worksheet, List<Models.Task> tasks)
        {
            SheetData sheetData = worksheet.GetFirstChild<SheetData>();
            uint rowIndex = 1;

            // Заголовок отчета
            var titleRow = new Row { RowIndex = rowIndex++ };
            titleRow.Append(CreateCell("Детальный отчет по задачам", CellValues.String, 1U));
            sheetData.Append(titleRow);

            rowIndex++; // Пустая строка

            // Заголовки столбцов
            var headerRow = new Row { RowIndex = rowIndex++ };
            headerRow.Append(
                CreateCell("ID", CellValues.String, 4U),
                CreateCell("Станок", CellValues.String, 4U),
                CreateCell("Бренд", CellValues.String, 4U),
                CreateCell("Операция", CellValues.String, 4U),
                CreateCell("Оператор", CellValues.String, 4U),
                CreateCell("План. начало", CellValues.String, 4U),
                CreateCell("План. окончание", CellValues.String, 4U),
                CreateCell("Длит. (ч)", CellValues.String, 4U),
                CreateCell("План. кол-во", CellValues.String, 4U),
                CreateCell("Факт. кол-во", CellValues.String, 4U),
                CreateCell("Статус", CellValues.String, 4U)
            );
            sheetData.Append(headerRow);

            // Данные
            foreach (var task in tasks.OrderBy(t => t.PlannedStart))
            {
                var detailRow = new Row { RowIndex = rowIndex++ };

                double duration = 0;
                if (task.PlannedStart.HasValue && task.PlannedEnd.HasValue)
                {
                    duration = (task.PlannedEnd.Value - task.PlannedStart.Value).TotalHours;
                }

                string status = "Запланировано";
                if (task.ActualQuantity > 0)
                {
                    status = task.ActualQuantity >= task.PlannedQuantity ? "Выполнено" : "В работе";
                }

                uint statusStyle = 5U; // По умолчанию для "Запланировано"
                if (status == "Выполнено") statusStyle = 6U;
                else if (status == "В работе") statusStyle = 7U;

                detailRow.Append(
                    CreateCell(task.Id.ToString(), CellValues.Number),
                    CreateCell(task.Machine?.SerialNumber ?? "Не указано", CellValues.String),
                    CreateCell(task.Machine?.Brand?.Name ?? "Не указано", CellValues.String),
                    CreateCell(task.Operation?.Name ?? "Не указано", CellValues.String),
                    CreateCell(task.Operator?.Surname ?? "Не указано", CellValues.String),
                    CreateCell(task.PlannedStart?.ToString("dd.MM.yyyy HH:mm"), CellValues.String),
                    CreateCell(task.PlannedEnd?.ToString("dd.MM.yyyy HH:mm"), CellValues.String),
                    CreateCell(Math.Round(duration, 2).ToString(), CellValues.Number),
                    CreateCell(task.PlannedQuantity.ToString(), CellValues.Number),
                    CreateCell(task.ActualQuantity.ToString(), CellValues.Number),
                    CreateCell(status, CellValues.String, statusStyle)
                );
                sheetData.Append(detailRow);
            }
        }

        private void FillStatsSheetSimple(Worksheet worksheet, List<Models.Task> tasks)
        {
            SheetData sheetData = worksheet.GetFirstChild<SheetData>();
            uint rowIndex = 1;

            // Заголовок отчета
            var titleRow = new Row { RowIndex = rowIndex++ };
            titleRow.Append(CreateCell("Статистика занятости станков", CellValues.String, 1U));
            sheetData.Append(titleRow);

            rowIndex++; // Пустая строка

            // Рассчитываем статистику
            var tasksByMachine = tasks
                .Where(t => t.Machine != null && t.PlannedStart.HasValue && t.PlannedEnd.HasValue)
                .GroupBy(t => t.Machine)
                .ToList();

            var activeMachines = tasksByMachine.Count;
            var totalTasks = tasks.Count;
            var completedTasks = tasks.Count(t => t.ActualQuantity >= t.PlannedQuantity);
            var inProgressTasks = tasks.Count(t => t.ActualQuantity > 0 && t.ActualQuantity < t.PlannedQuantity);
            var plannedTasks = tasks.Count(t => t.ActualQuantity == 0);

            // Заголовки
            var headerRow = new Row { RowIndex = rowIndex++ };
            headerRow.Append(
                CreateCell("Показатель", CellValues.String, 1U),
                CreateCell("Значение", CellValues.String, 1U)
            );
            sheetData.Append(headerRow);

            // Данные статистики
            var statsData = new Dictionary<string, string>
    {
        { "Всего станков в работе", activeMachines.ToString() },
        { "Всего задач", totalTasks.ToString() },
        { "Выполнено задач", completedTasks.ToString() },
        { "Задач в работе", inProgressTasks.ToString() },
        { "Запланировано задач", plannedTasks.ToString() },
        { "Процент выполнения", (totalTasks > 0 ? Math.Round((double)completedTasks / totalTasks * 100, 1) : 0).ToString() + "%" },
        { "Дата отчета", DateTime.Now.ToString("dd.MM.yyyy") }
    };

            foreach (var stat in statsData)
            {
                var statRow = new Row { RowIndex = rowIndex++ };
                statRow.Append(
                    CreateCell(stat.Key, CellValues.String),
                    CreateCell(stat.Value, CellValues.String)
                );
                sheetData.Append(statRow);
            }
        }

        
        private Stylesheet GenerateSimpleStyleSheet()
        {
            Stylesheet styleSheet = new Stylesheet();

            // Шрифты
            DocumentFormat.OpenXml.Spreadsheet.Fonts fonts = new DocumentFormat.OpenXml.Spreadsheet.Fonts();
            fonts.Append(new Font()); // Шрифт по умолчанию
            fonts.Append(new Font(new DocumentFormat.OpenXml.Spreadsheet.Bold(), new FontSize() { Val = 16 })); // Большой жирный
            fonts.Append(new Font(new DocumentFormat.OpenXml.Spreadsheet.Italic(), new FontSize() { Val = 12 })); // Наклонный
            fonts.Append(new Font(new DocumentFormat.OpenXml.Spreadsheet.Bold(), new Color() { Rgb = "FFFFFF" })); // Белый жирный

            // Заливки
            Fills fills = new Fills();
            fills.Append(new Fill()); // По умолчанию
            fills.Append(new Fill(new PatternFill() { PatternType = PatternValues.Gray125 })); // Серый
            fills.Append(new Fill(new PatternFill(new ForegroundColor() { Rgb = "F2F2F2" })
            { PatternType = PatternValues.Solid })); // Светло-серый
            fills.Append(new Fill(new PatternFill(new ForegroundColor() { Rgb = "007BFF" })
            { PatternType = PatternValues.Solid })); // Синий
            fills.Append(new Fill(new PatternFill(new ForegroundColor() { Rgb = "17A2B8" })
            { PatternType = PatternValues.Solid })); // Голубой
            fills.Append(new Fill(new PatternFill(new ForegroundColor() { Rgb = "28A745" })
            { PatternType = PatternValues.Solid })); // Зеленый
            fills.Append(new Fill(new PatternFill(new ForegroundColor() { Rgb = "FFC107" })
            { PatternType = PatternValues.Solid })); // Желтый

            // Границы
            Borders borders = new Borders();
            borders.Append(new DocumentFormat.OpenXml.Spreadsheet.Border()); // По умолчанию
            borders.Append(new DocumentFormat.OpenXml.Spreadsheet.Border(
                new LeftBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                new RightBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                new TopBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                new BottomBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                new DiagonalBorder()));

            // Форматы ячеек
            CellFormats cellFormats = new CellFormats();
            cellFormats.Append(new CellFormat()); // По умолчанию
            cellFormats.Append(new CellFormat { FontId = 1, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center } });
            cellFormats.Append(new CellFormat { FontId = 2 });
            cellFormats.Append(new CellFormat { FontId = 0, FillId = 2, BorderId = 1 });
            cellFormats.Append(new CellFormat { FontId = 3, FillId = 3, BorderId = 1, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center } });
            cellFormats.Append(new CellFormat { FontId = 0, FillId = 4, BorderId = 1, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center } });
            cellFormats.Append(new CellFormat { FontId = 0, FillId = 5, BorderId = 1, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center } });
            cellFormats.Append(new CellFormat { FontId = 0, FillId = 6, BorderId = 1, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center } });

            styleSheet.Append(fonts);
            styleSheet.Append(fills);
            styleSheet.Append(borders);
            styleSheet.Append(cellFormats);

            return styleSheet;
        }
        private void FillSheetSimple(Worksheet worksheet, List<Models.Task> tasks)
        {
            SheetData sheetData = worksheet.GetFirstChild<SheetData>();
            int rowIndex = 1;

            // Заголовок
            var titleRow = new Row();
            titleRow.Append(new Cell(new CellValue("Отчет по занятости станков")));
            sheetData.Append(titleRow);

            var dateRow = new Row();
            dateRow.Append(new Cell(new CellValue($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")));
            sheetData.Append(dateRow);

            sheetData.Append(new Row()); // Пустая строка

            // Группировка по станкам
            var tasksByMachine = tasks
                .Where(t => t.Machine != null)
                .GroupBy(t => t.Machine)
                .OrderBy(g => g.Key?.Brand?.Name)
                .ThenBy(g => g.Key?.SerialNumber)
                .ToList();

            foreach (var machineGroup in tasksByMachine)
            {
                var machine = machineGroup.Key;

                // Заголовок станка
                var machineRow = new Row();
                machineRow.Append(new Cell(new CellValue($"Станок: {machine?.Brand?.Name} {machine?.SerialNumber}")));
                sheetData.Append(machineRow);

                // Заголовки столбцов
                var headerRow = new Row();
                headerRow.Append(
                    new Cell(new CellValue("№")),
                    new Cell(new CellValue("Операция")),
                    new Cell(new CellValue("Оператор")),
                    new Cell(new CellValue("Начало")),
                    new Cell(new CellValue("Окончание")),
                    new Cell(new CellValue("Статус"))
                );
                sheetData.Append(headerRow);

                // Задачи
                int taskNumber = 1;
                foreach (var task in machineGroup.OrderBy(t => t.PlannedStart))
                {
                    var taskRow = new Row();

                    string status = "Запланировано";
                    if (task.ActualQuantity > 0)
                    {
                        status = task.ActualQuantity >= task.PlannedQuantity ? "Выполнено" : "В работе";
                    }

                    taskRow.Append(
                        new Cell(new CellValue(taskNumber.ToString())),
                        new Cell(new CellValue(task.Operation?.Name ?? "Не указано")),
                        new Cell(new CellValue(task.Operator?.Surname ?? "Не указано")),
                        new Cell(new CellValue(task.PlannedStart?.ToString("dd.MM.yyyy HH:mm") ?? "")),
                        new Cell(new CellValue(task.PlannedEnd?.ToString("dd.MM.yyyy HH:mm") ?? "")),
                        new Cell(new CellValue(status))
                    );
                    sheetData.Append(taskRow);
                    taskNumber++;
                }

                sheetData.Append(new Row()); // Пустая строка
            }
        }

        // Метод для создания CSV (как запасной вариант)
        private void GenerateCsvReport(List<Models.Task> tasks, string filePath)
        {
            var csv = new StringBuilder();

            csv.AppendLine("Отчет по занятости станков");
            csv.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            csv.AppendLine();

            // Группировка по станкам
            var tasksByMachine = tasks
                .Where(t => t.Machine != null)
                .GroupBy(t => t.Machine)
                .OrderBy(g => g.Key?.Brand?.Name)
                .ThenBy(g => g.Key?.SerialNumber)
                .ToList();

            foreach (var machineGroup in tasksByMachine)
            {
                var machine = machineGroup.Key;

                csv.AppendLine($"Станок: {machine?.Brand?.Name} {machine?.SerialNumber}");
                csv.AppendLine("№;Операция;Оператор;Начало;Окончание;Статус");

                int taskNumber = 1;
                foreach (var task in machineGroup.OrderBy(t => t.PlannedStart))
                {
                    string status = "Запланировано";
                    if (task.ActualQuantity > 0)
                    {
                        status = task.ActualQuantity >= task.PlannedQuantity ? "Выполнено" : "В работе";
                    }

                    csv.AppendLine(
                        $"{taskNumber};" +
                        $"{EscapeCsv(task.Operation?.Name ?? "Не указано")};" +
                        $"{EscapeCsv(task.Operator?.Surname ?? "Не указано")};" +
                        $"{task.PlannedStart?.ToString("dd.MM.yyyy HH:mm")};" +
                        $"{task.PlannedEnd?.ToString("dd.MM.yyyy HH:mm")};" +
                        $"{EscapeCsv(status)}");

                    taskNumber++;
                }

                csv.AppendLine();
            }

            File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
        }

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n"))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
        private void FillDetailSheet(SheetData sheetData, List<Models.Task> tasks)
        {
            uint rowIndex = 1;

            // Заголовок отчета
            sheetData.AppendChild(CreateMergedRow(rowIndex++, 1, 11, "Детальный отчет по задачам", 2U));

            rowIndex++; // Пустая строка

            // Заголовки столбцов
            var headerRow = new Row { RowIndex = rowIndex++ };
            headerRow.Append(
                CreateCell("ID", CellValues.String, 4U),
                CreateCell("Станок", CellValues.String, 4U),
                CreateCell("Бренд", CellValues.String, 4U),
                CreateCell("Операция", CellValues.String, 4U),
                CreateCell("Оператор", CellValues.String, 4U),
                CreateCell("План. начало", CellValues.String, 4U),
                CreateCell("План. окончание", CellValues.String, 4U),
                CreateCell("Длит. (ч)", CellValues.String, 4U),
                CreateCell("План. кол-во", CellValues.String, 4U),
                CreateCell("Факт. кол-во", CellValues.String, 4U),
                CreateCell("Статус", CellValues.String, 4U)
            );
            sheetData.AppendChild(headerRow);

            // Данные
            foreach (var task in tasks.OrderBy(t => t.PlannedStart))
            {
                var detailRow = new Row { RowIndex = rowIndex++ };

                double duration = 0;
                if (task.PlannedStart.HasValue && task.PlannedEnd.HasValue)
                {
                    duration = (task.PlannedEnd.Value - task.PlannedStart.Value).TotalHours;
                }

                string status = "Запланировано";
                if (task.ActualQuantity > 0)
                {
                    status = task.ActualQuantity >= task.PlannedQuantity ? "Выполнено" : "В работе";
                }

                uint statusStyle = 5U; // По умолчанию для "Запланировано"
                if (status == "Выполнено") statusStyle = 6U;
                else if (status == "В работе") statusStyle = 7U;

                detailRow.Append(
                    CreateCell(task.Id.ToString(), CellValues.Number),
                    CreateCell(task.Machine?.SerialNumber ?? "Не указано", CellValues.String),
                    CreateCell(task.Machine?.Brand?.Name ?? "Не указано", CellValues.String),
                    CreateCell(task.Operation?.Name ?? "Не указано", CellValues.String),
                    CreateCell(task.Operator?.Surname ?? "Не указано", CellValues.String),
                    CreateCell(task.PlannedStart?.ToString("dd.MM.yyyy HH:mm"), CellValues.String),
                    CreateCell(task.PlannedEnd?.ToString("dd.MM.yyyy HH:mm"), CellValues.String),
                    CreateCell(Math.Round(duration, 2).ToString(), CellValues.Number),
                    CreateCell(task.PlannedQuantity.ToString(), CellValues.Number),
                    CreateCell(task.ActualQuantity.ToString(), CellValues.Number),
                    CreateCell(status, CellValues.String, statusStyle)
                );
                sheetData.AppendChild(detailRow);
            }
        }

        private void FillStatsSheet(SheetData sheetData, List<Models.Task> tasks)
        {
            uint rowIndex = 1;

            // Заголовок отчета
            sheetData.AppendChild(CreateMergedRow(rowIndex++, 1, 2, "Статистика занятости станков", 2U));

            rowIndex++; // Пустая строка

            // Рассчитываем статистику
            var tasksByMachine = tasks
                .Where(t => t.Machine != null && t.PlannedStart.HasValue && t.PlannedEnd.HasValue)
                .GroupBy(t => t.Machine)
                .ToList();

            var activeMachines = tasksByMachine.Count;
            var totalTasks = tasks.Count;
            var completedTasks = tasks.Count(t => t.ActualQuantity >= t.PlannedQuantity);
            var inProgressTasks = tasks.Count(t => t.ActualQuantity > 0 && t.ActualQuantity < t.PlannedQuantity);
            var plannedTasks = tasks.Count(t => t.ActualQuantity == 0);

            // Заголовки
            var headerRow = new Row { RowIndex = rowIndex++ };
            headerRow.Append(
                CreateCell("Показатель", CellValues.String, 1U),
                CreateCell("Значение", CellValues.String, 1U)
            );
            sheetData.AppendChild(headerRow);

            // Данные статистики
            var statsData = new Dictionary<string, string>
            {
                { "Всего станков в работе", activeMachines.ToString() },
                { "Всего задач", totalTasks.ToString() },
                { "Выполнено задач", completedTasks.ToString() },
                { "Задач в работе", inProgressTasks.ToString() },
                { "Запланировано задач", plannedTasks.ToString() },
                { "Процент выполнения", (totalTasks > 0 ? Math.Round((double)completedTasks / totalTasks * 100, 1) : 0).ToString() + "%" },
                { "Дата отчета", DateTime.Now.ToString("dd.MM.yyyy") }
            };

            foreach (var stat in statsData)
            {
                var statRow = new Row { RowIndex = rowIndex++ };
                statRow.Append(
                    CreateCell(stat.Key, CellValues.String),
                    CreateCell(stat.Value, CellValues.String)
                );
                sheetData.AppendChild(statRow);
            }
        }

        private Row CreateMergedRow(uint rowIndex, uint startColumn, uint endColumn, string text, uint styleIndex = 0)
        {
            var row = new Row { RowIndex = rowIndex };
            var cell = CreateCell(text, CellValues.String, styleIndex);

            // Создаем объединенные ячейки
            cell.CellReference = GetExcelColumnName(startColumn) + rowIndex;

            // Добавляем объединение ячеек
            MergeCells mergeCells;
            if (row.Elements<MergeCells>().Count() > 0)
            {
                mergeCells = row.Elements<MergeCells>().First();
            }
            else
            {
                mergeCells = new MergeCells();
                row.InsertAfter(mergeCells, row.Elements<SheetData>().First());
            }

            mergeCells.Append(new MergeCell()
            {
                Reference = $"{GetExcelColumnName(startColumn)}{rowIndex}:{GetExcelColumnName(endColumn)}{rowIndex}"
            });

            row.Append(cell);
            return row;
        }

        private Cell CreateCell(string text, CellValues dataType, uint styleIndex = 0)
        {
            return new Cell
            {
                CellValue = new CellValue(text),
                DataType = new EnumValue<CellValues>(dataType),
                StyleIndex = styleIndex
            };
        }

        private string GetExcelColumnName(uint columnNumber)
        {
            uint dividend = columnNumber;
            string columnName = string.Empty;

            while (dividend > 0)
            {
                uint modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }

            return columnName;
        }

        private Stylesheet GenerateStyleSheet()
        {
            Stylesheet styleSheet = new Stylesheet();

            // Форматы чисел
            NumberingFormats numberingFormats = new NumberingFormats();
            numberingFormats.Append(new NumberingFormat()
            {
                NumberFormatId = 164,
                FormatCode = StringValue.FromString("dd.MM.yyyy HH:mm")
            });

            // Шрифты
            DocumentFormat.OpenXml.Spreadsheet.Fonts fonts = new DocumentFormat.OpenXml.Spreadsheet.Fonts();
            // Шрифт по умолчанию
            fonts.Append(new Font()
            {
                FontSize = new FontSize() { Val = 11 },
                FontName = new FontName() { Val = "Calibri" }
            });
            // Шрифт для заголовков
            fonts.Append(new Font()
            {
                FontSize = new FontSize() { Val = 16 },
                FontName = new FontName() { Val = "Calibri" },
                Bold = new DocumentFormat.OpenXml.Spreadsheet.Bold()
            });
            // Шрифт для подзаголовков
            fonts.Append(new Font()
            {
                FontSize = new FontSize() { Val = 12 },
                FontName = new FontName() { Val = "Calibri" },
                Italic = new DocumentFormat.OpenXml.Spreadsheet.Italic()
            });
            // Шрифт для заголовков таблиц
            fonts.Append(new Font()
            {
                FontSize = new FontSize() { Val = 11 },
                FontName = new FontName() { Val = "Calibri" },
                Bold = new DocumentFormat.OpenXml.Spreadsheet.Bold(),
                Color = new Color() { Rgb = "FFFFFF" }
            });

            // Заливки
            Fills fills = new Fills();
            // Заполнение по умолчанию
            fills.Append(new Fill()
            {
                PatternFill = new PatternFill() { PatternType = PatternValues.None }
            });
            // Серый фон
            fills.Append(new Fill()
            {
                PatternFill = new PatternFill()
                {
                    PatternType = PatternValues.Solid,
                    ForegroundColor = new ForegroundColor() { Rgb = "F2F2F2" },
                    BackgroundColor = new BackgroundColor() { Indexed = 64 }
                }
            });
            // Синий фон для заголовков
            fills.Append(new Fill()
            {
                PatternFill = new PatternFill()
                {
                    PatternType = PatternValues.Solid,
                    ForegroundColor = new ForegroundColor() { Rgb = "007BFF" },
                    BackgroundColor = new BackgroundColor() { Indexed = 64 }
                }
            });
            // Зеленый фон для статуса "Выполнено"
            fills.Append(new Fill()
            {
                PatternFill = new PatternFill()
                {
                    PatternType = PatternValues.Solid,
                    ForegroundColor = new ForegroundColor() { Rgb = "28A745" },
                    BackgroundColor = new BackgroundColor() { Indexed = 64 }
                }
            });
            // Желтый фон для статуса "В работе"
            fills.Append(new Fill()
            {
                PatternFill = new PatternFill()
                {
                    PatternType = PatternValues.Solid,
                    ForegroundColor = new ForegroundColor() { Rgb = "FFC107" },
                    BackgroundColor = new BackgroundColor() { Indexed = 64 }
                }
            });
            // Голубой фон для статуса "Запланировано"
            fills.Append(new Fill()
            {
                PatternFill = new PatternFill()
                {
                    PatternType = PatternValues.Solid,
                    ForegroundColor = new ForegroundColor() { Rgb = "17A2B8" },
                    BackgroundColor = new BackgroundColor() { Indexed = 64 }
                }
            });

            // Границы
            Borders borders = new Borders();
            // Граница по умолчанию
            borders.Append(new DocumentFormat.OpenXml.Spreadsheet.Border()
            {
                LeftBorder = new LeftBorder(),
                RightBorder = new RightBorder(),
                TopBorder = new TopBorder(),
                BottomBorder = new BottomBorder(),
                DiagonalBorder = new DiagonalBorder()
            });
            // Граница с тонкой линией
            borders.Append(new DocumentFormat.OpenXml.Spreadsheet.Border()
            {
                LeftBorder = new LeftBorder() { Style = BorderStyleValues.Thin },
                RightBorder = new RightBorder() { Style = BorderStyleValues.Thin },
                TopBorder = new TopBorder() { Style = BorderStyleValues.Thin },
                BottomBorder = new BottomBorder() { Style = BorderStyleValues.Thin }
            });

            // Стили ячеек
            CellFormats cellFormats = new CellFormats();
            // Стиль по умолчанию
            cellFormats.Append(new CellFormat()
            {
                FontId = 0,
                FillId = 0,
                BorderId = 0,
                FormatId = 0
            });
            // Стиль для жирного текста
            cellFormats.Append(new CellFormat()
            {
                FontId = 1,
                FillId = 0,
                BorderId = 0,
                FormatId = 0,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center }
            });
            // Стиль для подзаголовков
            cellFormats.Append(new CellFormat()
            {
                FontId = 2,
                FillId = 0,
                BorderId = 0,
                FormatId = 0,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center }
            });
            // Стиль для заголовков таблиц (синий фон)
            cellFormats.Append(new CellFormat()
            {
                FontId = 3,
                FillId = 2,
                BorderId = 1,
                FormatId = 0,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center }
            });
            // Стиль для текста с серым фоном
            cellFormats.Append(new CellFormat()
            {
                FontId = 0,
                FillId = 1,
                BorderId = 1,
                FormatId = 0
            });
            // Стиль для статуса "Запланировано" (голубой)
            cellFormats.Append(new CellFormat()
            {
                FontId = 0,
                FillId = 5,
                BorderId = 1,
                FormatId = 0,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center }
            });
            // Стиль для статуса "Выполнено" (зеленый)
            cellFormats.Append(new CellFormat()
            {
                FontId = 0,
                FillId = 3,
                BorderId = 1,
                FormatId = 0,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center }
            });
            // Стиль для статуса "В работе" (желтый)
            cellFormats.Append(new CellFormat()
            {
                FontId = 0,
                FillId = 4,
                BorderId = 1,
                FormatId = 0,
                Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center }
            });

            styleSheet.Append(numberingFormats);
            styleSheet.Append(fonts);
            styleSheet.Append(fills);
            styleSheet.Append(borders);
            styleSheet.Append(cellFormats);

            return styleSheet;
        }

        private async void RefreshTasksBtn_Click(object sender, RoutedEventArgs e)
        {
            await RefreshTasksAsync();
        }

        // Обработчики кнопок станков
        private void AddMachineBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new MachineEditWindow(_brands);
            if (dialog.ShowDialog() == true)
            {
                RefreshMachinesAsync();
            }
        }

        private void EditMachineBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MachinesGrid.SelectedItem is Machine selected)
            {
                var dialog = new MachineEditWindow(_brands, selected);
                if (dialog.ShowDialog() == true)
                {
                    RefreshMachinesAsync();
                }
            }
            else
            {
                MessageBox.Show("Выберите станок для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeleteMachineBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MachinesGrid.SelectedItem is Machine selected)
            {
                var result = MessageBox.Show($"Удалить станок {selected.SerialNumber}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"Machine/{selected.Id}");
                        if (response.IsSuccessStatusCode)
                        {
                            await RefreshMachinesAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка удаления: {response.StatusCode}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Обработчик двойного клика для увеличения фото
        private void MachinesGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (MachinesGrid.SelectedItem is Machine selectedMachine && selectedMachine.PhotoImage != null)
            {
                try
                {
                    // Открываем окно с увеличенным фото
                    var viewer = new PhotoViewerWindow(selectedMachine.PhotoImage);
                    viewer.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии фото: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void RefreshMachinesBtn_Click(object sender, RoutedEventArgs e)
        {
            await RefreshMachinesAsync();
        }

        // Обработчики кнопок деталей
        private void AddPartBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PartEditWindow();
            if (dialog.ShowDialog() == true)
            {
                RefreshPartsAsync();
            }
        }

        private void EditPartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PartsGrid.SelectedItem is Part selected)
            {
                var dialog = new PartEditWindow(selected);
                if (dialog.ShowDialog() == true)
                {
                    RefreshPartsAsync();
                }
            }
            else
            {
                MessageBox.Show("Выберите деталь для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeletePartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PartsGrid.SelectedItem is Part selected)
            {
                var result = MessageBox.Show($"Удалить деталь {selected.Name}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var response = await _httpClient.DeleteAsync($"Part/{selected.Id}");
                        if (response.IsSuccessStatusCode)
                        {
                            await RefreshPartsAsync();
                        }
                        else
                        {
                            MessageBox.Show($"Ошибка удаления: {response.StatusCode}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private async void RefreshPartsBtn_Click(object sender, RoutedEventArgs e)
        {
            await RefreshPartsAsync();
        }

        // Вспомогательный метод для настройки колонок
        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            // Можно настроить отображение колонок здесь
        }
        private int LevenshteinDistance(string s, string t)
        {
            if (string.IsNullOrEmpty(s)) return t.Length;
            if (string.IsNullOrEmpty(t)) return s.Length;

            int[,] d = new int[s.Length + 1, t.Length + 1];

            for (int i = 0; i <= s.Length; i++)
                d[i, 0] = i;

            for (int j = 0; j <= t.Length; j++)
                d[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;

                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost
                    );
                }
            }

            return d[s.Length, t.Length];
        }

        private bool FuzzyMatch(string source, string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return true;

            source = source?.ToLower() ?? "";
            search = search.ToLower();

            if (source.Contains(search))
                return true;

            return LevenshteinDistance(source, search) <= 2;
        }
    }

    // Конвертер для даты
    public class DateTimeToStringConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                return dateTime.ToString("dd.MM.yyyy HH:mm");
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Вспомогательные классы для работы с OpenXML
    public static class OpenXmlExtensions
    {
        public static void AppendCell(this Row row, string text, CellValues dataType, uint styleIndex = 0)
        {
            row.Append(new Cell
            {
                CellValue = new CellValue(text),
                DataType = new EnumValue<CellValues>(dataType),
                StyleIndex = styleIndex
            });
        }
    }

    // Упрощенный класс для создания Excel без сложной логики
    public static class SimpleExcelCreator
    {
        public static void CreateSimpleReport(List<Models.Task> tasks, string filePath)
        {
            using (SpreadsheetDocument document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet(new SheetData());

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
                Sheet sheet = new Sheet()
                {
                    Id = workbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = "Отчет по станкам"
                };
                sheets.Append(sheet);

                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                // Заголовок
                var titleRow = new Row();
                titleRow.AppendCell("Отчет по занятости станков", CellValues.String);
                sheetData.Append(titleRow);

                var dateRow = new Row();
                dateRow.AppendCell($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}", CellValues.String);
                sheetData.Append(dateRow);

                sheetData.Append(new Row()); // Пустая строка

                // Заголовки таблицы
                var headerRow = new Row();
                headerRow.AppendCell("ID", CellValues.String);
                headerRow.AppendCell("Станок", CellValues.String);
                headerRow.AppendCell("Операция", CellValues.String);
                headerRow.AppendCell("Оператор", CellValues.String);
                headerRow.AppendCell("Начало", CellValues.String);
                headerRow.AppendCell("Окончание", CellValues.String);
                headerRow.AppendCell("Статус", CellValues.String);
                sheetData.Append(headerRow);

                // Данные
                foreach (var task in tasks)
                {
                    var row = new Row();
                    row.AppendCell(task.Id.ToString(), CellValues.Number);
                    row.AppendCell(task.Machine?.SerialNumber ?? "Не указано", CellValues.String);
                    row.AppendCell(task.Operation?.Name ?? "Не указано", CellValues.String);
                    row.AppendCell(task.Operator?.Surname ?? "Не указано", CellValues.String);
                    row.AppendCell(task.PlannedStart?.ToString("dd.MM.yyyy HH:mm"), CellValues.String);
                    row.AppendCell(task.PlannedEnd?.ToString("dd.MM.yyyy HH:mm"), CellValues.String);

                    string status = "Запланировано";
                    if (task.ActualQuantity > 0)
                    {
                        status = task.ActualQuantity >= task.PlannedQuantity ? "Выполнено" : "В работе";
                    }
                    row.AppendCell(status, CellValues.String);

                    sheetData.Append(row);
                }

                workbookPart.Workbook.Save();
            }
        }


    }
}