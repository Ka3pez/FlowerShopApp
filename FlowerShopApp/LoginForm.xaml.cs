using System;
using System.Threading.Tasks;
using System.Windows;
using FlowerShopApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowerShopApp
{
    public partial class LoginForm : Window
    {
        public static User? CurrentUser { get; set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtLogin.Text.Trim();
            string pass = pwdPass.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(pass))
            {
                ShowError("Введите Email и Пароль!");
                return;
            }

            btnLogin.IsEnabled = false;

            try
            {
                // Короткоживущий контекст: не держим соединение с БД
                // на всё время существования окна.
                await using var context = new OnlineFlowerStoreContext();

                User? user = await context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Email == email);

                // Пароль сравниваем в C#: SQL Server по умолчанию
                // сравнивает строки без учёта регистра.
                if (user != null && string.Equals(user.Password, pass, StringComparison.Ordinal))
                {
                    CurrentUser = user;

                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    Close();
                }
                else
                {
                    ShowError("Неверный Email или Пароль!");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка БД:\n{ex.GetBaseException().Message}");
            }
            finally
            {
                btnLogin.IsEnabled = true;
            }
        }

        private void ShowError(string message)
        {
            lblError.Content = message;
            lblError.Visibility = Visibility.Visible;
        }
    }
}
