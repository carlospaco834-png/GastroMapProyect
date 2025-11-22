using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GastroMapWpf.Models;
using GastroMapWpf.Services;

namespace GastroMapWpf.Views
{
    public partial class ExplorePage : Page
    {
        private readonly MainWindow _main;
        private readonly Usuario _usuario;

        public ExplorePage(MainWindow main, Usuario usuario)
        {
            InitializeComponent();
            _main = main;
            _usuario = usuario;
            LoadPopulares();
        }

        private async void LoadPopulares()
        {
            try
            {
                var populares = await EstablecimientoRepository.GetPopularesAsync();
                LocalesList.ItemsSource = populares;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar locales: {ex.Message}");
            }
        }

        private async void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            try
            {
                var texto = SearchBox.Text.Trim();
                var result = await EstablecimientoRepository.SearchAsync(texto);
                LocalesList.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la búsqueda: {ex.Message}");
            }
        }

        private void LocalesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LocalesList.SelectedItem is Establecimiento est)
            {
                _main.Navigate(new DetailPage(_main, est, _usuario));
            }
        }
    }
}
