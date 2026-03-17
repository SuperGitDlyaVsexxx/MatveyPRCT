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
    /// Логика взаимодействия для DowntimeWindow.xaml
    /// </summary>
    public partial class DowntimeWindow : Window
    {
        private readonly int _taskId;

        public DowntimeWindow(int taskId)
        {
            InitializeComponent();
            _taskId = taskId;
        }

        private async void SaveDowntimeButton_Click(object sender, RoutedEventArgs e)
        {
            var downtime = new Downtime
            {
                SessionId = _taskId, // Или текущая сессия
                Reason = ReasonTextBox.Text,
                DurationMin = int.TryParse(DurationTextBox.Text, out int duration) ? duration : 0
            };

            if (string.IsNullOrEmpty(downtime.Reason) || downtime.DurationMin <= 0)
            {
                MessageBox.Show("Заполните причину и длительность!");
                return;
            }

            try
            {
                 var client = new HttpClient();
                var json = JsonConvert.SerializeObject(downtime);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PostAsync("http://localhost:5118/api/Downtime", content);

                MessageBox.Show("Простой добавлен!");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
