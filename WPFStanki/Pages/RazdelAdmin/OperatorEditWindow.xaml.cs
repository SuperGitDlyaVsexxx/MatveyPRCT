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
using Newtonsoft.Json;
using WPFStanki.Models;

namespace WPFStanki.Pages.RazdelAdmin
{
    /// <summary>
    /// Логика взаимодействия для OperatorEditWindow.xaml
    /// </summary>
    public partial class OperatorEditWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly Operator _operator;
        private readonly List<Post> _posts;
        private const string BaseUrl = "http://localhost:5118/api/";

        public OperatorEditWindow(List<Post> posts, Operator oper = null)
        {
            InitializeComponent();
            _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5118/api/") };
            _posts = posts;
            _operator = oper;

            Loaded += OperatorEditWindow_Loaded;
        }

        private void OperatorEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Заполняем ComboBox должностями
                PostComboBox.ItemsSource = _posts;

                if (_operator != null)
                {
                    // Заполняем поля данными оператора
                    SurnameTextBox.Text = _operator.Surname;
                    NameTextBox.Text = _operator.Name;
                    PatronymicTextBox.Text = _operator.Patronymic;
                    LoginTextBox.Text = _operator.Login;
                    PasswordTextBox.Text = _operator.Password;
                    PostComboBox.SelectedValue = _operator.PostId;
                }
                else
                {
                    // Новый оператор - выбираем первую должность по умолчанию
                    if (_posts.Count > 0)
                    {
                        PostComboBox.SelectedIndex = 0;
                    }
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
                var oper = new Operator
                {
                    Id = _operator?.Id ?? 0,
                    Surname = SurnameTextBox.Text.Trim(),
                    Name = NameTextBox.Text.Trim(),
                    Patronymic = PatronymicTextBox.Text.Trim(),
                    Login = LoginTextBox.Text.Trim(),
                    Password = PasswordTextBox.Text,
                    PostId = (int)PostComboBox.SelectedValue
                };

                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                var json = System.Text.Json.JsonSerializer.Serialize(oper, jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                if (_operator != null)
                {
                    // Обновление существующего оператора
                    var response = await _httpClient.PutAsync($"Operator/{_operator.Id}", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"Ошибка HTTP: {response.StatusCode}");
                    }
                }
                else
                {
                    // Создание нового оператора
                    var response = await _httpClient.PostAsync("Operator", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"Ошибка HTTP: {response.StatusCode}");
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
       

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(SurnameTextBox.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                SurnameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                LoginTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PasswordTextBox.Focus();
                return false;
            }

            if (PostComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите должность", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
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
