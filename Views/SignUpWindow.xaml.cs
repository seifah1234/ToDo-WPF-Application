using System.Windows;
using ToDoList.Models;

namespace ToDoList.Views
{
    public partial class SignUpWindow : Window
    {
        public SignUpWindow()
        {
            InitializeComponent();
        }

        private void signUpBtn_Click(object sender, RoutedEventArgs e)
        {
            string username = usernameBox.Text;
            string password = passwordBox.Password;
            string confirmPass = confirmPasswordBox.Password;

            if (password == confirmPass)
            {
                App.Users.Add(new User { Name = username, Password = password });
                MessageBox.Show("Signup Done");
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            

        }

        private void loginLink_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
