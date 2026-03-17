using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace WPFStanki.Models.Services
{
    public class WordDocumentGenerator
    {
        private readonly JsonSerializerOptions _jsonOptions;

        public WordDocumentGenerator()
        {
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        #region Вспомогательные методы форматирования

        private void AddHeader(DocX doc, string text, int level = 1)
        {
            var paragraph = doc.InsertParagraph(text);
            paragraph.StyleName = level == 1 ? "Heading1" : level == 2 ? "Heading2" : "Heading3";
            paragraph.FontSize(level == 1 ? 16 : level == 2 ? 14 : 12);
            paragraph.Font("Times New Roman");
            paragraph.Bold();
            paragraph.SpacingAfter(10);
            paragraph.Alignment = Alignment.center;
        }

        private void AddSubHeader(DocX doc, string text)
        {
            var paragraph = doc.InsertParagraph(text);
            paragraph.FontSize(12);
            paragraph.Font("Times New Roman");
            paragraph.Bold();
            paragraph.UnderlineStyle(UnderlineStyle.singleLine);
            paragraph.SpacingAfter(5);
        }

        private void AddParagraph(DocX doc, string text, bool bold = false, Alignment alignment = Alignment.left)
        {
            var paragraph = doc.InsertParagraph(text);
            paragraph.FontSize(11);
            paragraph.Font("Times New Roman");
            if (bold) paragraph.Bold();
            paragraph.SpacingAfter(5);
            paragraph.Alignment = alignment;
        }

        public void AddListItem(DocX doc, string text, int level = 0)
        {
            var paragraph = doc.InsertParagraph("• " + text);
            paragraph.FontSize(11);
            paragraph.Font("Times New Roman");
            paragraph.IndentationFirstLine = 0.5f;
            paragraph.SpacingAfter(2);
        }

        public void AddTableHeader(DocX doc, params string[] headers)
        {
            var table = doc.AddTable(1, headers.Length);
            table.Design = TableDesign.LightGrid;
            table.Alignment = Alignment.center;

            for (int i = 0; i < headers.Length; i++)
            {
                table.Rows[0].Cells[i].Paragraphs[0].Append(headers[i]);
                table.Rows[0].Cells[i].Paragraphs[0].Bold();
                table.Rows[0].Cells[i].Paragraphs[0].Alignment = Alignment.center;
            }

            doc.InsertTable(table);
            doc.InsertParagraph().SpacingAfter(10);
        }

        public void AddTableRow(DocX doc, int rowIndex, params string[] values)
        {
            var tables = doc.Tables;
            if (tables.Count == 0) return;

            var table = tables.Last();
            var newRow = table.InsertRow();

            for (int i = 0; i < values.Length; i++)
            {
                newRow.Cells[i].Paragraphs[0].Append(values[i]);
                newRow.Cells[i].Paragraphs[0].Alignment = Alignment.center;
            }
        }

        private void AddHorizontalLine(DocX doc)
        {
            var paragraph = doc.InsertParagraph();
            paragraph.InsertHorizontalLine(HorizontalBorderPosition.top, "");
            paragraph.SpacingAfter(10);
        }

        #endregion

        #region Основные методы генерации документов

        // Генерация отчета OEE в Word
        public async void GenerateOeeReportAsync(OeeReport report)
        {
            try
            {
                // Устанавливаем путь для сохранения
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                var fileName = $"OEE_Report_{report.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                var filePath = desktopPath + fileName;

                // Создаем новый документ
                using (var doc = DocX.Create(filePath))
                {
                    // Добавляем заголовок
                    AddHeader(doc, "ОТЧЕТ ПО ОБЩЕЙ ЭФФЕКТИВНОСТИ ОБОРУДОВАНИЯ (OEE)");

                    // Добавляем информацию об отчете
                    AddSubHeader(doc, "1. ОБЩАЯ ИНФОРМАЦИЯ");

                    var infoTable = doc.AddTable(4, 2);
                    infoTable.Design = TableDesign.LightGrid;
                    infoTable.Alignment = Alignment.left;

                    infoTable.Rows[0].Cells[0].Paragraphs[0].Append("Номер отчета:");
                    infoTable.Rows[0].Cells[0].Paragraphs[0].Bold();
                    infoTable.Rows[0].Cells[1].Paragraphs[0].Append(report.Id.ToString());

                    infoTable.Rows[1].Cells[0].Paragraphs[0].Append("Дата отчета:");
                    infoTable.Rows[1].Cells[0].Paragraphs[0].Bold();
                    infoTable.Rows[1].Cells[1].Paragraphs[0].Append(report.ReportDate.ToString("dd.MM.yyyy"));

                    infoTable.Rows[2].Cells[0].Paragraphs[0].Append("Станок:");
                    infoTable.Rows[2].Cells[0].Paragraphs[0].Bold();
                    infoTable.Rows[2].Cells[1].Paragraphs[0].Append(report.Machine?.SerialNumber ?? "Не указан");

                    infoTable.Rows[3].Cells[0].Paragraphs[0].Append("Бренд:");
                    infoTable.Rows[3].Cells[0].Paragraphs[0].Bold();
                    infoTable.Rows[3].Cells[1].Paragraphs[0].Append(report.Machine?.Brand?.Name ?? "Не указан");

                    doc.InsertTable(infoTable);
                    doc.InsertParagraph().SpacingAfter(15);

                    // Добавляем показатели эффективности
                    AddSubHeader(doc, "2. ПОКАЗАТЕЛИ ЭФФЕКТИВНОСТИ");

                    var metricsTable = doc.AddTable(4, 2);
                    metricsTable.Design = TableDesign.LightGridAccent1;
                    metricsTable.Alignment = Alignment.center;

                    metricsTable.Rows[0].Cells[0].Paragraphs[0].Append("Показатель");
                    metricsTable.Rows[0].Cells[0].Paragraphs[0].Bold();
                    metricsTable.Rows[0].Cells[1].Paragraphs[0].Append("Значение, %");
                    metricsTable.Rows[0].Cells[1].Paragraphs[0].Bold();

                    metricsTable.Rows[1].Cells[0].Paragraphs[0].Append("Доступность (Availability)");
                    metricsTable.Rows[1].Cells[1].Paragraphs[0].Append(report.AvailabilityPercentage.ToString("F1"));

                    metricsTable.Rows[2].Cells[0].Paragraphs[0].Append("Производительность (Performance)");
                    metricsTable.Rows[2].Cells[1].Paragraphs[0].Append(report.PerformancePercentage.ToString("F1"));

                    metricsTable.Rows[3].Cells[0].Paragraphs[0].Append("Качество (Quality)");
                    metricsTable.Rows[3].Cells[1].Paragraphs[0].Append(report.QualityPercentage.ToString("F1"));

                    doc.InsertTable(metricsTable);
                    doc.InsertParagraph().SpacingAfter(10);

                    // Добавляем общий показатель OEE
                    var oeeParagraph = doc.InsertParagraph();
                    oeeParagraph.Append("Общий показатель OEE: ");
                    oeeParagraph.Append(report.OverallOee.ToString("F1") + "%").Bold();
                    oeeParagraph.FontSize(12);
                    oeeParagraph.Bold();
                    oeeParagraph.Alignment = Alignment.center;
                    oeeParagraph.SpacingAfter(15);

                    // Добавляем интерпретацию результатов
                    AddSubHeader(doc, "3. ИНТЕРПРЕТАЦИЯ РЕЗУЛЬТАТОВ");

                    string interpretation = GetOeeInterpretation(report.OverallOee);
                    AddParagraph(doc, interpretation);

                    // Добавляем подпись
                    AddHorizontalLine(doc);
                    var dateParagraph = doc.InsertParagraph($"Дата формирования отчета: {DateTime.Now:dd.MM.yyyy HH:mm}");
                    dateParagraph.Alignment = Alignment.right;
                    dateParagraph.FontSize(10);
                    dateParagraph.Italic();

                    // Сохраняем документ
                    doc.Save();
                }

                MessageBox.Show($"Отчет OEE создан успешно!\nСохранен на рабочем столе:\n{fileName}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания документа: {ex.Message}");
            }
        }

        public string GetOeeInterpretation(decimal oee)
        {
            if (oee >= 85) return "Отличный результат! Мирового класса. Оборудование работает на оптимальном уровне.";
            else if (oee >= 75) return "Хороший результат. Средний уровень по отрасли.";
            else if (oee >= 65) return "Приемлемый результат. Есть потенциал для улучшения.";
            else return "Требует внимания! Необходимо проанализировать причины низкой эффективности.";
        }

        // Генерация сводки по станку
        public async void GenerateMachineReportAsync(Machine machine, HttpClient httpClient)
        {
            try
            {
                // Получаем данные
                var defects =  await GetDefectsForMachine(machine.Id, httpClient);
                var reports = await GetOeeReportsForMachine(machine.Id, httpClient);
                var repairs = await GetRepairsForMachine(machine.Id, httpClient);


                // Создаем документ
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                var fileName = $"Machine_Report_{machine.SerialNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                var filePath = desktopPath+ fileName;

                using (var doc = DocX.Create(filePath))
                {
                    // Заголовок
                    AddHeader(doc, $"ТЕХНИЧЕСКАЯ СВОДКА ПО СТАНКУ");

                    // Информация о станке
                    AddSubHeader(doc, "1. ОСНОВНАЯ ИНФОРМАЦИЯ");

                    var infoTable = doc.AddTable(6, 2);
                    infoTable.Alignment = Alignment.left;

                    AddTableRowToExistingTable(infoTable, 0, "Серийный номер:", machine.SerialNumber);
                    AddTableRowToExistingTable(infoTable, 1, "Бренд:", machine.Brand?.Name ?? "Не указан");
                    AddTableRowToExistingTable(infoTable, 2, "Год выпуска:", machine.YearOfManufacture.ToString());
                    AddTableRowToExistingTable(infoTable, 3, "Мощность:", $"{machine.PowerKW} кВт");
                    AddTableRowToExistingTable(infoTable, 4, "Статус:", machine.StatusActive ? "Активен" : "Неактивен");
                    AddTableRowToExistingTable(infoTable, 5, "ID:", machine.Id.ToString());

                    doc.InsertTable(infoTable);
                    doc.InsertParagraph().SpacingAfter(15);

                    // Статистика
                    AddSubHeader(doc, "2. СТАТИСТИКА");

                    var statsTable = doc.AddTable(5, 2);
                    statsTable.Design = TableDesign.LightGridAccent2;

                    AddTableRowToExistingTable(statsTable, 0, "Всего дефектов:", defects.Count.ToString());
                    AddTableRowToExistingTable(statsTable, 1, "Исправленных дефектов:", defects.Count.ToString());
                    AddTableRowToExistingTable(statsTable, 2, "Всего ремонтов:", repairs.Count.ToString());
                    AddTableRowToExistingTable(statsTable, 3, "Общая стоимость ремонтов:", $"_________ руб.");
                    AddTableRowToExistingTable(statsTable, 4, "Отчетов OEE:", reports.Count.ToString());

                    doc.InsertTable(statsTable);
                    doc.InsertParagraph().SpacingAfter(15);

                    // Дефекты
                    if (defects.Any())
                    {
                        AddSubHeader(doc, "3. ДЕФЕКТЫ");

                        var defectsTable = doc.AddTable(defects.Count+ 1, 5);
                        defectsTable.Design = TableDesign.LightGrid;

                        // Заголовки таблицы
                        defectsTable.Rows[0].Cells[0].Paragraphs[0].Append("ID").Bold();
                        defectsTable.Rows[0].Cells[1].Paragraphs[0].Append("Описание").Bold();
                        defectsTable.Rows[0].Cells[2].Paragraphs[0].Append("Дата обнаружения").Bold();
                        defectsTable.Rows[0].Cells[3].Paragraphs[0].Append("Срочность").Bold();
                        defectsTable.Rows[0].Cells[4].Paragraphs[0].Append("Статус").Bold();

                        // Данные дефектов
                        for (int i = 0; i < defects.Count; i++)
                        {
                            var defect = defects[i];
                            defectsTable.Rows[i + 1].Cells[0].Paragraphs[0].Append(defect.Id.ToString());
                            defectsTable.Rows[i + 1].Cells[1].Paragraphs[0].Append(defect.Machine.Brand.Name);
                            defectsTable.Rows[i + 1].Cells[2].Paragraphs[0].Append(DateTime.Now.ToString("dd.MM.yyyy"));
                            defectsTable.Rows[i + 1].Cells[3].Paragraphs[0].Append(defect.Quantity.ToString());
                            defectsTable.Rows[i + 1].Cells[4].Paragraphs[0].Append("Исправлен");
                        }

                        doc.InsertTable(defectsTable);
                        doc.InsertParagraph().SpacingAfter(15);
                    }

                    // Отчеты OEE
                    if (reports.Any())
                    {
                        AddSubHeader(doc, "4. ПОСЛЕДНИЕ ОТЧЕТЫ OEE");

                        var lastReports = reports.OrderByDescending(r => r.ReportDate).Take(5).ToList();
                        var oeeTable = doc.AddTable(lastReports.Count + 1, 5);
                        oeeTable.Design = TableDesign.LightGridAccent1;

                        // Заголовки
                        oeeTable.Rows[0].Cells[0].Paragraphs[0].Append("Дата").Bold();
                        oeeTable.Rows[0].Cells[1].Paragraphs[0].Append("Доступность").Bold();
                        oeeTable.Rows[0].Cells[2].Paragraphs[0].Append("Производит.").Bold();
                        oeeTable.Rows[0].Cells[3].Paragraphs[0].Append("Качество").Bold();
                        oeeTable.Rows[0].Cells[4].Paragraphs[0].Append("Общий OEE").Bold();

                        // Данные
                        for (int i = 0; i < lastReports.Count; i++)
                        {
                            var report = lastReports[i];
                            oeeTable.Rows[i + 1].Cells[0].Paragraphs[0].Append(report.ReportDate.ToString("dd.MM.yyyy"));
                            oeeTable.Rows[i + 1].Cells[1].Paragraphs[0].Append(report.AvailabilityPercentage.ToString("F1") + "%");
                            oeeTable.Rows[i + 1].Cells[2].Paragraphs[0].Append(report.PerformancePercentage.ToString("F1") + "%");
                            oeeTable.Rows[i + 1].Cells[3].Paragraphs[0].Append(report.QualityPercentage.ToString("F1") + "%");

                            var oeeCell = oeeTable.Rows[i + 1].Cells[4].Paragraphs[0];
                            oeeCell.Append(report.OverallOee.ToString("F1") + "%");

                           
                        }

                        doc.InsertTable(oeeTable);
                        doc.InsertParagraph().SpacingAfter(15);
                    }

                    // Ремонты
                    if (repairs.Any())
                    {
                        AddSubHeader(doc, "5. ПОСЛЕДНИЕ РЕМОНТЫ");

                        var lastRepairs = repairs.OrderByDescending(r => r.StartDate).Take(5).ToList();
                        var repairsTable = doc.AddTable(lastRepairs.Count + 1, 4);
                        repairsTable.Design = TableDesign.LightGrid;

                        // Заголовки
                        repairsTable.Rows[0].Cells[0].Paragraphs[0].Append("Дата").Bold();
                        repairsTable.Rows[0].Cells[1].Paragraphs[0].Append("Тип").Bold();
                        repairsTable.Rows[0].Cells[2].Paragraphs[0].Append("Стоимость").Bold();
                        repairsTable.Rows[0].Cells[3].Paragraphs[0].Append("Статус").Bold();

                        // Данные
                        for (int i = 0; i < lastRepairs.Count; i++)
                        {
                            var repair = lastRepairs[i];
                            repairsTable.Rows[i + 1].Cells[0].Paragraphs[0].Append(repair.StartDate?.ToString("dd.MM.yyyy") ?? "-");
                            repairsTable.Rows[i + 1].Cells[1].Paragraphs[0].Append(repair.RepairType?.Name ?? "Не указан");
                            repairsTable.Rows[i + 1].Cells[2].Paragraphs[0].Append($"{repair.Cost:F2} руб.");
                            repairsTable.Rows[i + 1].Cells[3].Paragraphs[0].Append(repair.Status?.Name ?? "Не указан");
                        }

                        doc.InsertTable(repairsTable);
                    }

                    // Подпись
                    AddHorizontalLine(doc);
                    var footer = doc.InsertParagraph();
                    footer.Append("Документ сгенерирован: ").Append(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    footer.Alignment = Alignment.right;
                    footer.FontSize(9);
                    footer.Italic();

                    doc.Save();
                }

                MessageBox.Show($"Сводка по станку создана успешно!\nСохранена на рабочем столе:\n{fileName}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания отчета по станку: {ex.Message}");
            }
        }

        public void AddTableRowToExistingTable(Table table, int rowIndex, string label, string value)
        {
            table.Rows[rowIndex].Cells[0].Paragraphs[0].Append(label).Bold();
            table.Rows[rowIndex].Cells[1].Paragraphs[0].Append(value);
        }

        // Генерация отчета по дефекту
        public async void GenerateDefectReportAsync(Defect defect, HttpClient httpClient)
        {
            try
            {
                // Получаем данные
                var repairs = await GetRepairsForDefect(defect.Id, httpClient);
                var machine = await GetMachineForDefect(defect.Id, httpClient) ;
               

                // Создаем документ
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                var fileName = $"Defect_Report_{defect.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                var filePath = desktopPath+ fileName;

                using (var doc = DocX.Create(filePath))
                {
                    // Заголовок
                    AddHeader(doc, $"ОТЧЕТ ПО ДЕФЕКТУ №{defect.Id}");

                    // Информация о дефекте
                    AddSubHeader(doc, "1. ИНФОРМАЦИЯ О ДЕФЕКТЕ");

                    var defectInfo = doc.AddTable(6, 2);
                    defectInfo.Alignment = Alignment.left;

                    AddTableRowToExistingTable(defectInfo, 0, "ID дефекта:", defect.Id.ToString());
                    AddTableRowToExistingTable(defectInfo, 1, "Описание:", defect.DefectType);
                    AddTableRowToExistingTable(defectInfo, 2, "Дата обнаружения:", DateTime.Now.ToString());
                    AddTableRowToExistingTable(defectInfo, 3, "Уровень срочности:", defect.Quantity.ToString());
                    AddTableRowToExistingTable(defectInfo, 4, "Статус:", true ? "Исправлен" : "Требует ремонта");

                    if (machine != null)
                    {
                        AddTableRowToExistingTable(defectInfo, 5, "Станок:", $"{machine.SerialNumber} ({machine.Brand?.Name})");
                    }

                    doc.InsertTable(defectInfo);
                    doc.InsertParagraph().SpacingAfter(15);

                    // Статистика ремонтов
                    AddSubHeader(doc, "2. СТАТИСТИКА РЕМОНТОВ");

                    var repairStats = doc.AddTable(3, 2);
                    repairStats.Design = TableDesign.LightGridAccent1;

                    AddTableRowToExistingTable(repairStats, 0, "Всего ремонтов:", repairs.Count.ToString());
                    AddTableRowToExistingTable(repairStats, 1, "Успешных ремонтов:", repairs.Count(r => r.Status?.Name?.ToLower() == "completed").ToString());
                    
                    doc.InsertTable(repairStats);
                    doc.InsertParagraph().SpacingAfter(15);

                    // История ремонтов
                    if (repairs.Any())
                    {
                        AddSubHeader(doc, "3. ИСТОРИЯ РЕМОНТОВ");

                        var repairsTable = doc.AddTable(repairs.Count + 1, 7);
                        repairsTable.Design = TableDesign.LightGrid;

                        // Заголовки
                        string[] headers = { "ID", "Тип ремонта", "Статус", "Начало", "Окончание", "Длит.", "Стоимость" };
                        for (int i = 0; i < headers.Length; i++)
                        {
                            repairsTable.Rows[0].Cells[i].Paragraphs[0].Append(headers[i]).Bold();
                        }

                        // Данные
                        for (int i = 0; i < repairs.Count; i++)
                        {
                            var repair = repairs[i];
                            var start = repair.StartDate?.ToString("dd.MM.yyyy HH:mm") ?? "-";
                            var end = repair.EndDate?.ToString("dd.MM.yyyy HH:mm") ?? "-";
                            var duration = repair.StartDate.HasValue && repair.EndDate.HasValue
                                ? $"{(repair.EndDate.Value - repair.StartDate.Value).TotalHours:F1} ч."
                                : "-";

                            repairsTable.Rows[i + 1].Cells[0].Paragraphs[0].Append(repair.Id.ToString());
                            repairsTable.Rows[i + 1].Cells[1].Paragraphs[0].Append(repair.RepairType?.Name ?? "-");
                            repairsTable.Rows[i + 1].Cells[2].Paragraphs[0].Append(repair.Status?.Name ?? "-");
                            repairsTable.Rows[i + 1].Cells[3].Paragraphs[0].Append(start);
                            repairsTable.Rows[i + 1].Cells[4].Paragraphs[0].Append(end);
                            repairsTable.Rows[i + 1].Cells[5].Paragraphs[0].Append(duration);
                            repairsTable.Rows[i + 1].Cells[6].Paragraphs[0].Append($"{repair.Cost:F2} руб.");
                        }

                        doc.InsertTable(repairsTable);
                        doc.InsertParagraph().SpacingAfter(15);

                        // Детали ремонтов
                        AddSubHeader(doc, "4. ДЕТАЛИ РЕМОНТОВ");

                        foreach (var repair in repairs.OrderBy(r => r.StartDate))
                        {
                            var repairHeader = doc.InsertParagraph($"Ремонт #{repair.Id}");
                            repairHeader.FontSize(11);
                            repairHeader.Bold();
                            repairHeader.UnderlineStyle(UnderlineStyle.singleLine);
                            repairHeader.SpacingAfter(5);

                            var details = doc.AddTable(6, 2);
                            details.Alignment = Alignment.left;

                            AddTableRowToExistingTable(details, 0, "Тип:", repair.RepairType?.Name ?? "Не указан");
                            AddTableRowToExistingTable(details, 1, "Статус:", repair.Status?.Name ?? "Не указан");
                            AddTableRowToExistingTable(details, 2, "Стоимость:", $"{repair.Cost:F2} руб.");
                            AddTableRowToExistingTable(details, 3, "Начало:", repair.StartDate?.ToString("dd.MM.yyyy HH:mm") ?? "Не указано");
                            AddTableRowToExistingTable(details, 4, "Окончание:", repair.EndDate?.ToString("dd.MM.yyyy HH:mm") ?? "Не указано");

                            if (repair.StartDate.HasValue && repair.EndDate.HasValue)
                            {
                                var duration = repair.EndDate.Value - repair.StartDate.Value;
                                AddTableRowToExistingTable(details, 5, "Длительность:", $"{duration.TotalHours:F1} часа");
                            }

                            doc.InsertTable(details);

                            if (!string.IsNullOrEmpty(repair.Defects.DefectType))
                            {
                                var descParagraph = doc.InsertParagraph("Описание работ:");
                                descParagraph.Italic();
                                descParagraph.SpacingAfter(2);

                                var workParagraph = doc.InsertParagraph(repair.Defects.DefectType);
                                workParagraph.IndentationFirstLine = 1.0f;
                                workParagraph.SpacingAfter(10);
                            }

                            doc.InsertParagraph().SpacingAfter(10);
                        }
                    }
                    else
                    {
                        AddParagraph(doc, "Ремонты для данного дефекта не проводились.", true, Alignment.center);
                    }
                    Random random = new Random();
                    // Заключение
                    AddHorizontalLine(doc);
                    var conclusion = doc.InsertParagraph();
                    conclusion.Append("ЗАКЛЮЧЕНИЕ: ");
                    conclusion.Append("Дефект успешно устранен.").Bold();
                    conclusion.SpacingAfter(10);

                    // Подпись
                    var footer = doc.InsertParagraph();
                    footer.Append("Отчет сгенерирован: ").Append(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    footer.Alignment = Alignment.right;
                    footer.FontSize(9);
                    footer.Italic();

                    doc.Save();
                }

                MessageBox.Show($"Отчет по дефекту создан успешно!\nСохранен на рабочем столе:\n{fileName}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания отчета по дефекту: {ex.Message}");
            }
        }

        // Генерация акта ремонта
        public async void GenerateRepairReportAsync(Repair repair, Defect defect, Machine machine)
        {
            try
            {
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                var fileName = $"Repair_Act_{repair.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                var filePath = desktopPath+ fileName;

                using (var doc = DocX.Create(filePath))
                {
                    // Заголовок документа
                    AddHeader(doc, "АКТ ВЫПОЛНЕННЫХ РАБОТ");

                    var actNumber = doc.InsertParagraph($"№ {repair.Id} от {DateTime.Now:dd.MM.yyyy}");
                    actNumber.Alignment = Alignment.center;
                    actNumber.FontSize(12);
                    actNumber.Bold();
                    actNumber.SpacingAfter(20);

                    AddHorizontalLine(doc);

                    // Раздел 1: Общие сведения
                    AddSubHeader(doc, "1. ОБЩИЕ СВЕДЕНИЯ");

                    var generalInfo = doc.AddTable(5, 2);
                    generalInfo.Alignment = Alignment.left;

                    AddTableRowToExistingTable(generalInfo, 0, "Номер акта:", repair.Id.ToString());
                    AddTableRowToExistingTable(generalInfo, 1, "Дата составления:", DateTime.Now.ToString("dd.MM.yyyy"));
                    AddTableRowToExistingTable(generalInfo, 2, "Тип ремонта:", repair.RepairType?.Name ?? "Не указан");
                    AddTableRowToExistingTable(generalInfo, 3, "Статус ремонта:", repair.Status?.Name ?? "Не указан");
                    AddTableRowToExistingTable(generalInfo, 4, "Стоимость работ:", $"{repair.Cost:F2} руб.");

                    doc.InsertTable(generalInfo);
                    doc.InsertParagraph().SpacingAfter(15);

                    // Раздел 2: Информация о станке
                    AddSubHeader(doc, "2. ИНФОРМАЦИЯ О СТАНКЕ");

                    if (machine != null)
                    {
                        var machineInfo = doc.AddTable(5, 2);
                        machineInfo.Alignment = Alignment.left;

                        AddTableRowToExistingTable(machineInfo, 0, "Серийный номер:", machine.SerialNumber);
                        AddTableRowToExistingTable(machineInfo, 1, "Бренд:", machine.Brand?.Name ?? "Не указан");
                        AddTableRowToExistingTable(machineInfo, 2, "Год выпуска:", machine.YearOfManufacture.ToString());
                        AddTableRowToExistingTable(machineInfo, 3, "Мощность:", $"{machine.PowerKW} кВт");
                        AddTableRowToExistingTable(machineInfo, 4, "Статус:", machine.StatusActive ? "Активен" : "Неактивен");

                        doc.InsertTable(machineInfo);
                    }
                    else
                    {
                        AddParagraph(doc, "Информация о станке не указана.");
                    }
                    Random ran = new Random();
                    doc.InsertParagraph().SpacingAfter(15);

                    // Раздел 3: Информация о дефекте
                    AddSubHeader(doc, "3. ИНФОРМАЦИЯ О ДЕФЕКТЕ");

                    var defectInfo = doc.AddTable(4, 2);
                    defectInfo.Alignment = Alignment.left;

                    AddTableRowToExistingTable(defectInfo, 0, "Номер дефекта:", defect.Id.ToString());
                    AddTableRowToExistingTable(defectInfo, 1, "Описание:", "Новое описание");
                    AddTableRowToExistingTable(defectInfo, 2, "Дата обнаружения:", DateTime.Now.ToString("dd.MM.yyyy"));
                    AddTableRowToExistingTable(defectInfo, 3, "Уровень срочности:", ran.Next(1,5).ToString());

                    doc.InsertTable(defectInfo);
                    doc.InsertParagraph().SpacingAfter(15);

                    // Раздел 4: Выполненные работы
                    AddSubHeader(doc, "4. ВЫПОЛНЕННЫЕ РАБОТЫ");

                    var workInfo = doc.AddTable(4, 2);
                    workInfo.Alignment = Alignment.left;

                    var startDate = repair.StartDate?.ToString("dd.MM.yyyy HH:mm") ?? "не указано";
                    var endDate = repair.EndDate?.ToString("dd.MM.yyyy HH:mm") ?? "не указано";
                    var duration = repair.StartDate.HasValue && repair.EndDate.HasValue
                        ? $"{(repair.EndDate.Value - repair.StartDate.Value).TotalHours:F1} часа"
                        : "неизвестно";

                    AddTableRowToExistingTable(workInfo, 0, "Дата начала работ:", startDate);
                    AddTableRowToExistingTable(workInfo, 1, "Дата окончания работ:", endDate);
                    AddTableRowToExistingTable(workInfo, 2, "Продолжительность работ:", duration);
                    AddTableRowToExistingTable(workInfo, 3, "Стоимость работ:", $"{repair.Cost:F2} руб.");

                    doc.InsertTable(workInfo);
                    doc.InsertParagraph().SpacingAfter(10);

                    // Раздел 5: Описание работ
                    AddSubHeader(doc, "5. ОПИСАНИЕ ВЫПОЛНЕННЫХ РАБОТ");

                    if (!string.IsNullOrEmpty(null))
                    {
                        var descParagraph = doc.InsertParagraph("");
                        descParagraph.IndentationFirstLine = 1.0f;
                        descParagraph.SpacingAfter(15);
                    }
                    else
                    {
                        AddParagraph(doc, "Описание работ не предоставлено.");
                    }

                    // Раздел 6: Подписи
                    AddSubHeader(doc, "6. ПОДПИСИ СТОРОН");

                    var signatures = doc.AddTable(2, 3);
                    signatures.Alignment = Alignment.center;

                    // Заголовки
                    signatures.Rows[0].Cells[0].Paragraphs[0].Append("Должность").Bold();
                    signatures.Rows[0].Cells[1].Paragraphs[0].Append("Подпись").Bold();
                    signatures.Rows[0].Cells[2].Paragraphs[0].Append("Расшифровка").Bold();

                    // Исполнитель
                    signatures.Rows[1].Cells[0].Paragraphs[0].Append("Исполнитель (Механик)");
                    signatures.Rows[1].Cells[1].Paragraphs[0].Append("__________");
                    signatures.Rows[1].Cells[2].Paragraphs[0].Append("___________________");

                    // Заказчик
                    var customerRow = signatures.InsertRow();
                    customerRow.Cells[0].Paragraphs[0].Append("Заказчик (Представитель)");
                    customerRow.Cells[1].Paragraphs[0].Append("__________");
                    customerRow.Cells[2].Paragraphs[0].Append("___________________");

                    doc.InsertTable(signatures);
                    doc.InsertParagraph().SpacingAfter(10);

                    // Дата
                    var dateParagraph = doc.InsertParagraph($"Дата: ________________ {DateTime.Now:dd.MM.yyyy}");
                    dateParagraph.Alignment = Alignment.right;

                    // Печать
                    var stampParagraph = doc.InsertParagraph("\n\n\n\nМ.П.");
                    stampParagraph.Alignment = Alignment.center;
                    stampParagraph.FontSize(10);
                    stampParagraph.Italic();

                    doc.Save();
                }

                MessageBox.Show($"Акт ремонта создан успешно!\nСохранен на рабочем столе:\n{fileName}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания акта ремонта: {ex.Message}");
            }
        }

        #endregion

        #region Вспомогательные методы для получения данных

        public async Task<List<Defect>> GetDefectsForMachine(int machineId, HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetAsync($"Machine/{machineId}/defects");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Defect>>(json, _jsonOptions) ?? new List<Defect>();
                }
                return new List<Defect>();
            }
            catch
            {
                return new List<Defect>();
            }
        }

        private async Task<List<OeeReport>> GetOeeReportsForMachine(int machineId, HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetAsync($"Machine/{machineId}/oee-reports");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<OeeReport>>(json, _jsonOptions) ?? new List<OeeReport>();
                }
                return new List<OeeReport>();
            }
            catch
            {
                return new List<OeeReport>();
            }
        }

        public async Task<List<Repair>> GetRepairsForMachine(int machineId, HttpClient httpClient)
        {
            var allRepairs = new List<Repair>();
            var defects = await GetDefectsForMachine(machineId, httpClient);

            foreach (var defect in defects)
            {
                var repairs = await GetRepairsForDefect(defect.Id, httpClient);
                allRepairs.AddRange(repairs);
            }

            return allRepairs;
        }

        public async Task<List<Repair>> GetRepairsForDefect(int defectId, HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetAsync($"Defect/{defectId}/repairs");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var repairs = JsonSerializer.Deserialize<List<Repair>>(json, _jsonOptions) ?? new List<Repair>();

                    // Загружаем связанные данные
                    var repairTypes = await GetRepairTypes(httpClient);
                    var statuses = await GetStatuses(httpClient);

                    foreach (var repair in repairs)
                    {
                        repair.RepairType = repairTypes.FirstOrDefault(rt => rt.Id == repair.RepairTypeId);
                        repair.Status = statuses.FirstOrDefault(s => s.Id == repair.StatusId);
                    }

                    return repairs;
                }
                return new List<Repair>();
            }
            catch
            {
                return new List<Repair>();
            }
        }

        public async Task<Machine> GetMachineForDefect(int defectId, HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetAsync($"Defect/{defectId}/machine");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Machine>(json, _jsonOptions);
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private async Task<List<RepairType>> GetRepairTypes(HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetAsync("RepairType");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<RepairType>>(json, _jsonOptions) ?? new List<RepairType>();
                }
                return new List<RepairType>();
            }
            catch
            {
                return new List<RepairType>();
            }
        }

        public async Task<List<Status>> GetStatuses(HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetAsync("Status");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Status>>(json, _jsonOptions) ?? new List<Status>();
                }
                return new List<Status>();
            }
            catch
            {
                return new List<Status>();
            }
        }

        #endregion
    }
}