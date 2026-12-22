using System.Windows;

namespace FlowerShopApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Запускаем окно авторизации первым.
            // StartupUri в App.xaml удалён, иначе создавались два окна LoginForm.
            var loginWindow = new LoginForm();
            MainWindow = loginWindow;
            loginWindow.Show();
        }
    }
}