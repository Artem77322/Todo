using System.Windows;

namespace Desktop
{
    public partial class LogInWindow : Window
    {
        public LogInWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Временно: просто сообщение (в ЛР2 сделаем нормальную проверку)
            MessageBox.Show("Функция входа будет реализована в ЛР2");
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow regWindow = new RegistrationWindow();
            regWindow.Show();
            this.Close();
        }
    }
}