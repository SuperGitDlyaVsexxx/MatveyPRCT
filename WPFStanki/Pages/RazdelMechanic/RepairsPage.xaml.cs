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
using Microsoft.Win32;
using WPFStanki.Models;
using WPFStanki.Models.Services;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для RepairsPage.xaml
    /// </summary>
    public partial class RepairsPage : Page
    {
        private ApiService _apiService;
        private List<Repair> _repairs;

        public RepairsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            Loaded += RepairsPage_Loaded;
        }

        private async void RepairsPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadRepairs();
        }

        private async System.Threading.Tasks.Task LoadRepairs()
        {
            try
            {
                // Показать индикатор загрузки
                LoadingOverlay.Visibility = Visibility.Visible;

                _repairs = await _apiService.GetAllAsync<Repair>("Repair");

                // Загружаем связанные данные
                var defects = await _apiService.GetAllAsync<Defect>("Defect");
                var repairTypes = await _apiService.GetAllAsync<RepairType>("RepairType");
                var statuses = await _apiService.GetAllAsync<Status>("Status");
                var operators = await _apiService.GetAllAsync<Operator>("Operator");
                var machines = await _apiService.GetAllAsync<Machine>("Machine");

                // Связываем данные
                foreach (var repair in _repairs)
                {
                    repair.Defects = defects.FirstOrDefault(d => d.Id == repair.DefectsId);
                    repair.RepairType = repairTypes.FirstOrDefault(rt => rt.Id == repair.RepairTypeId);
                    repair.Status = statuses.FirstOrDefault(s => s.Id == repair.StatusId);
                    repair.Technician = operators.FirstOrDefault(o => o.Id == repair.TechnicianId);

                    // Если у дефекта есть машина, связываем её
                    if (repair.Defects != null)
                    {
                        repair.Defects.Machine = machines.FirstOrDefault(m => m.Id == repair.Defects.MachineId);
                    }
                }

                RepairsGrid.ItemsSource = _repairs;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Скрыть индикатор загрузки
                LoadingOverlay.Visibility = Visibility.Collapsed;
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadRepairs();
        }

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (RepairsGrid.SelectedItem is Repair selectedRepair)
            {
                // Показать детали ремонта
                var details = $"Детали ремонта #{selectedRepair.Id}\n\n" +
                             $"Тип ремонта: {selectedRepair.RepairType?.Name}\n" +
                             $"Статус: {selectedRepair.Status?.Name}\n" +
                             $"Техник: {selectedRepair.Technician?.FullName}\n" +
                             $"Стоимость: {selectedRepair.Cost:C2}\n" +
                             $"Продолжительность: {selectedRepair.DurationHours} часов\n" +
                             $"Дефект: {selectedRepair.Defects?.DefectType}\n" +
                             $"Машина: {selectedRepair.Defects?.Machine?.SerialNumber}";

                MessageBox.Show(details, "Детали ремонта",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите ремонт для просмотра деталей",
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void ExportToWord_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_repairs == null || !_repairs.Any())
                {
                    MessageBox.Show("Нет данных для экспорта", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Создаем диалоговое окно для сохранения файла
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Word Documents (*.docx)|*.docx",
                    FileName = $"Отчет_по_ремонтам_{DateTime.Now:yyyyMMdd_HHmmss}.docx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    // Создаем документ Word
                    using (var doc = DocX.Create(saveDialog.FileName))
                    {
                        // Заголовок документа
                        var title = doc.InsertParagraph("Отчет по ремонтам");
                        title.FontSize(18);
                        title.Bold();
                        title.Alignment = Alignment.center;
                        doc.InsertParagraph();

                        // Информация о генерации отчета
                        var info = doc.InsertParagraph($"Отчет сгенерирован: {DateTime.Now:dd.MM.yyyy HH:mm}");
                        info.FontSize(10);
                        info.Italic();
                        doc.InsertParagraph();

                        // Создаем таблицу
                        var table = doc.AddTable(_repairs.Count + 1, 8); // +1 для заголовков

                        // Заголовки столбцов
                        table.Rows[0].Cells[0].Paragraphs[0].Append("ID");
                        table.Rows[0].Cells[1].Paragraphs[0].Append("Дефект");
                        table.Rows[0].Cells[2].Paragraphs[0].Append("Тип ремонта");
                        table.Rows[0].Cells[3].Paragraphs[0].Append("Статус");
                        table.Rows[0].Cells[4].Paragraphs[0].Append("Техник");
                        table.Rows[0].Cells[5].Paragraphs[0].Append("Стоимость");
                        table.Rows[0].Cells[6].Paragraphs[0].Append("Начало");
                        table.Rows[0].Cells[7].Paragraphs[0].Append("Окончание");

                        // Заполняем таблицу данными
                        for (int i = 0; i < _repairs.Count; i++)
                        {
                            var repair = _repairs[i];

                            table.Rows[i + 1].Cells[0].Paragraphs[0].Append(repair.Id.ToString());
                            table.Rows[i + 1].Cells[1].Paragraphs[0].Append(repair.Defects?.DefectType ?? "-");
                            table.Rows[i + 1].Cells[2].Paragraphs[0].Append(repair.RepairType?.Name ?? "-");
                            table.Rows[i + 1].Cells[3].Paragraphs[0].Append(repair.Status?.Name ?? "-");
                            table.Rows[i + 1].Cells[4].Paragraphs[0].Append(repair.Technician?.FullName ?? "-");
                            table.Rows[i + 1].Cells[5].Paragraphs[0].Append(repair.Cost?.ToString("C2") ?? "-");
                            table.Rows[i + 1].Cells[6].Paragraphs[0].Append(
                                repair.StartDate?.ToString("dd.MM.yyyy HH:mm") ?? "-");
                            table.Rows[i + 1].Cells[7].Paragraphs[0].Append(
                                repair.EndDate?.ToString("dd.MM.yyyy HH:mm") ?? "-");
                        }

                        // Вставляем таблицу в документ
                        doc.InsertTable(table);
                        doc.InsertParagraph();

                        // Статистика
                        var stats = doc.InsertParagraph("Статистика:");
                        stats.FontSize(12);
                        stats.Bold();
                        doc.InsertParagraph();

                        var totalCost = _repairs.Where(r => r.Cost.HasValue).Sum(r => r.Cost.Value);
                        var completedRepairs = _repairs.Count(r => r.Status?.Name == "Завершен");
                        var inProgressRepairs = _repairs.Count(r => r.Status?.Name == "В процессе");

                        doc.InsertParagraph($"Всего ремонтов: {_repairs.Count}");
                        doc.InsertParagraph($"Завершено: {completedRepairs}");
                        doc.InsertParagraph($"В процессе: {inProgressRepairs}");
                        doc.InsertParagraph($"Общая стоимость: {totalCost:C2}");
                        doc.InsertParagraph($"Средняя стоимость: {(totalCost / _repairs.Count):C2}");

                        // Сохраняем документ
                        doc.Save();
                    }

                    MessageBox.Show($"Отчет успешно сохранен:\n{saveDialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Word: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}