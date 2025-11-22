using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace GastroMapWpf.Models
{
    [Table("establecimientos")]
    public class Establecimiento : BaseModel
    {
        [PrimaryKey("id")]
        public int Id { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("direccion")]
        public string Direccion { get; set; } = string.Empty;

        [Column("horario")]
        public string Horario { get; set; } = string.Empty;

        [Column("precio")]
        public string Precio { get; set; } = string.Empty;

        [Column("categoria")]
        public string Categoria { get; set; } = string.Empty;

        [Column("imagen_url")]
        public string ImagenUrl { get; set; } = string.Empty;

        [Column("calificacion_promedio")]
        public double CalificacionPromedio { get; set; }

        [Column("distancia_km")]
        public double DistanciaKm { get; set; }
    }
}
