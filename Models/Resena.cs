using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace GastroMapWpf.Models
{
    [Table("resenas")]
    public class Resena : BaseModel
    {
        [PrimaryKey("id")]
        public int Id { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("id_establecimiento")]
        public int IdEstablecimiento { get; set; }

        [Column("calificacion")]
        public int Calificacion { get; set; }

        [Column("comentario")]
        public string Comentario { get; set; } = string.Empty;

        [Column("fecha")]
        public DateTime Fecha { get; set; }

        // Campo calculado para mostrar en UI (rellenado vía join en el repo)
        public string NombreUsuario { get; set; } = string.Empty;
    }
}
