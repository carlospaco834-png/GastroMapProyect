using System.Windows;
using System.Windows.Controls;
using GastroMapWpf.Models;
using GastroMapWpf.Services;

namespace GastroMapWpf.Views
{
    public partial class RegisterPage : Page
    {
        private readonly MainWindow _main;

        public RegisterPage(MainWindow main)
        {
            InitializeComponent();
            _main = main;
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            if (Pass1.Password != Pass2.Password)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NombreTextBox.Text) ||
                string.IsNullOrWhiteSpace(CorreoTextBox.Text) ||
                string.IsNullOrWhiteSpace(Pass1.Password))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            var usuario = new Usuario
            {
                Nombre = NombreTextBox.Text.Trim(),
                Correo = CorreoTextBox.Text.Trim(),
                Contrasena = Pass1.Password.Trim()
            };

            try
            {
                bool ok = await UsuarioRepository.RegisterAsync(usuario);
                if (ok)
                {
                    MessageBox.Show("Registro exitoso. Ahora inicia sesión.");
                    _main.Navigate(new LoginPage(_main));
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el usuario.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar: {ex.Message}");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            _main.Navigate(new LoginPage(_main));
        }
    }
}
