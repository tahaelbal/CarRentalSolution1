using System.Windows;

namespace CarRental.BackOffice
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (username == "admin" && password == "admin123")
            {
                
                MainWindow main = new MainWindow();
                Application.Current.MainWindow = main;
                main.Show();

                this.Close(); 
            }
            else
            {
                MessageBox.Show("Identifiants incorrects.", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
