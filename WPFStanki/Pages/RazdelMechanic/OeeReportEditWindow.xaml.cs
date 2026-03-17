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
using Microsoft.Win32;
using WPFStanki.Models;
using WPFStanki.Models.Services;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace WPFStanki.Pages.RazdelMechanic
{
    /// <summary>
    /// Логика взаимодействия для OeeReportEditWindow.xaml
    /// </summary>
    public partial class OeeReportEditWindow : Window
    {
        private ApiService _apiService;
        private Machine _machine;

        public OeeReportEditWindow(ApiService apiService, Machine machine)
        {
            InitializeComponent();
            _apiService = apiService;
            _machine = machine;
            Loaded += OeeReportEditWindow_Loaded;
        }

        private void OeeReportEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            MachineInfoText.Text = $"Машина #{_machine.Id} - {_machine.Brand?.Name} ({_machine.SerialNumber})";
            ReportDatePicker.SelectedDate = DateTime.Now;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!decimal.TryParse(AvailabilityTextBox.Text, out decimal availability) ||
                    !decimal.TryParse(PerformanceTextBox.Text, out decimal performance) ||
                    !decimal.TryParse(QualityTextBox.Text, out decimal quality))
                {
                    MessageBox.Show("Введите корректные процентные значения");
                    return;
                }

                var report = new OeeReport
                {
                    MachineId = _machine.Id,
                    ReportDate = ReportDatePicker.SelectedDate.Value.Date,
                    AvailabilityPercentage = availability,
                    PerformancePercentage = performance,
                    QualityPercentage = quality,
                    OverallOee = (availability + performance + quality) / 3 // Пример расчета
                };

                bool success = await _apiService.AddOeeReportAsync(report);

                if (success)
                {
                    // Генерация Word отчета
                    GenerateWordReport(report);

                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении отчета");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void GenerateWordReport(OeeReport report)
        {
            try
            {

                var saveDialog = new SaveFileDialog
                {
                    Filter = "Word Documents (*.docx)|*.docx",
                    FileName = $"OEE_Report_{report.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.docx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    // Создаем документ Word
                    using (var doc = DocX.Create(saveDialog.FileName))
                    {
                        
                    // Заголовок
                    var title = doc.InsertParagraph("Отчет OEE");
                    title.FontSize(20).Bold().Alignment = Alignment.center;
                    doc.InsertParagraph();

                    // Информация об отчете
                    var info = doc.InsertParagraph($"Дата отчета: {report.ReportDate:dd.MM.yyyy}");
                    info.FontSize(12);
                    doc.InsertParagraph($"Машина: {_machine.Brand?.Name} ({_machine.SerialNumber})");
                    doc.InsertParagraph($"Год выпуска: {_machine.YearOfManufacture}");
                    doc.InsertParagraph($"Мощность: {_machine.PowerKW} кВт");
                    doc.InsertParagraph();

                    // Показатели
                    var table = doc.AddTable(5, 2);
                    table.Rows[0].Cells[0].Paragraphs[0].Append("Показатель");
                    table.Rows[0].Cells[1].Paragraphs[0].Append("Значение");

                    table.Rows[1].Cells[0].Paragraphs[0].Append("Доступность");
                    table.Rows[1].Cells[1].Paragraphs[0].Append($"{report.AvailabilityPercentage}%");

                    table.Rows[2].Cells[0].Paragraphs[0].Append("Производительность");
                    table.Rows[2].Cells[1].Paragraphs[0].Append($"{report.PerformancePercentage}%");

                    table.Rows[3].Cells[0].Paragraphs[0].Append("Качество");
                    table.Rows[3].Cells[1].Paragraphs[0].Append($"{report.QualityPercentage}%");

                    table.Rows[4].Cells[0].Paragraphs[0].Append("Общий OEE");
                    table.Rows[4].Cells[1].Paragraphs[0].Append($"{report.OverallOee}%");

                    doc.InsertTable(table);
                    doc.InsertParagraph();

                    // Сохранение
                    doc.Save();
                }
                    MessageBox.Show($"Отчет успешно сохранен:\n{saveDialog.FileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании Word отчета: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}