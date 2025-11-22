using System.Linq;
using System.Windows.Controls;
using GastroMapWpf.Models;
using GastroMapWpf.Services;

namespace GastroMapWpf.Views
{
    public partial class DetailPage : Page
    {
        private readonly MainWindow _main;
        private readonly Establecimiento _establecimiento;
        private readonly Usuario _usuario;

        public DetailPage(MainWindow main, Establecimiento establecimiento, Usuario usuario)
        {
            InitializeComponent();
            _main = main;
            _establecimiento = establecimiento;
            _usuario = usuario;

            CargarDatos();
            CargarResenas();
        }

        private void CargarDatos()
        {
            NombreLocalText.Text = _establecimiento.Nombre;
            CategoriaPrecioText.Text = $"{_establecimiento.Categoria} · {_establecimiento.Precio}";
            RatingText.Text = _establecimiento.CalificacionPromedio.ToString("0.0");
            DireccionText.Text = _establecimiento.Direccion;
            HorarioText.Text = _establecimiento.Horario;
            PrecioNivelText.Text = "Medio";
        }

        private async void CargarResenas()
        {
            var resenas = await ResenaRepository.GetByEstablecimientoAsync(_establecimiento.Id);

            // TODO: mapear NombreUsuario haciendo join con tabla usuarios si quieres
            ResenasList.ItemsSource = resenas;

            if (resenas.Count == 0)
            {
                ResumenResenasText.Text = "Todavía no hay reseñas. ¡Sé el primero en opinar!";
                return;
            }

            var promedio = resenas.Average(r => r.Calificacion);
            var positivas = resenas.Count(r => r.Calificacion >= 4);
            var porcentajePositivas = positivas * 100.0 / resenas.Count;

            if (porcentajePositivas > 70 && promedio >= 4)
                ResumenResenasText.Text = "La mayoría de los usuarios tiene opiniones muy positivas sobre este lugar, destacando calidad y experiencia general.";
            else if (promedio >= 3)
                ResumenResenasText.Text = "Las reseñas son variadas, pero en general los clientes salen satisfechos.";
            else
                ResumenResenasText.Text = "Las reseñas muestran oportunidades de mejora en servicio o calidad.";
        }
    }
}
