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
using WPFStanki.Models;
using WPFStanki.Pages.RazdelAdmin;
using WPFStanki.Pages.RazdelMechanic;
using WPFStanki.Pages.RazdelOperator;

namespace WPFStanki.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private static readonly HttpClient client = new HttpClient();
        private const string API_URL = "http://localhost:5118/api/Operator/login";

        public AuthPage()
        {
            InitializeComponent();
            client.Timeout = TimeSpan.FromSeconds(30);
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Показываем индикацию загрузки
                btnLogin.IsEnabled = false;
                lblStatus.Text = "Проверка...";
                lblStatus.Foreground = System.Windows.Media.Brushes.Blue;

                // Проверка заполнения полей
                if (string.IsNullOrWhiteSpace(txtLogin.Text))
                {
                    lblStatus.Text = "Введите логин!";
                    lblStatus.Foreground = System.Windows.Media.Brushes.Red;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    lblStatus.Text = "Введите пароль!";
                    lblStatus.Foreground = System.Windows.Media.Brushes.Red;
                    return;
                }

                // Создаем модель запроса
                var loginData = new
                {
                    login = txtLogin.Text.Trim(),
                    password = txtPassword.Password
                };

                // Отправляем POST запрос
                string json = JsonConvert.SerializeObject(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(API_URL, content);

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    var obj = JsonConvert.DeserializeObject<Newtonsoft.Json.Linq.JObject>(responseContent);
                    bool success = (bool)obj["success"];
                    if (success)
                    {
                        var userToken = obj["user"];
                        var user = userToken.ToObject<Operator>();   // Operator – ваша модель
                        lblStatus.Text = $"Добро пожаловать, {user.Name}!";
                        lblStatus.Foreground = Brushes.Green;
                        if(user.PostId==1)
                            NavigationService.Navigate(new TasksPage(user));
                        if (user.PostId == 2)
                            NavigationService.Navigate(new AdminPage());
                        if(user.PostId >2 )
                            NavigationService.Navigate(new MechanicPage());
                    }
                  
                }
                else
                {
                    lblStatus.Text = "Ошибка авторизации!";
                    lblStatus.Foreground = Brushes.Red;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Ошибка: {ex.Message}";
                lblStatus.Foreground = System.Windows.Media.Brushes.Red;
            }
            finally
            {
                btnLogin.IsEnabled = true;
            }
        }

    }
}
