using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GastroMapWpf.Models;
using GastroMapWpf.Services;

namespace GastroMapWpf.Views
{
    public partial class LoginPage : Page
    {
        private readonly MainWindow _main;

        public LoginPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            var correo = EmailTextBox.Text.Trim();
            var pass = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Ingresa correo y contraseña.");
                return;
            }

            try
            {
                Usuario? user = await UsuarioRepository.LoginAsync(correo, pass);
                if (user != null)
                {
                    _main.Navigate(new ExplorePage(_main, user));
                }
                else
                {
                    MessageBox.Show("Correo o contraseña incorrectos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}");
            }
        }

        private void GoRegister_Click(object sender, MouseButtonEventArgs e)
        {
            _main.Navigate(new RegisterPage(_main));
        }
    }
}
