using GastroMapWpf.Models;
using Supabase.Postgrest.Constants;

namespace GastroMapWpf.Services
{
    public static class ResenaRepository
    {
        public static async Task<List<Resena>> GetByEstablecimientoAsync(int idEstablecimiento)
        {
            await SupabaseService.InitAsync();

            var result = await SupabaseService.Client
                .From<Resena>()
                .Filter("id_establecimiento", Operator.Equals, idEstablecimiento)
                .Order("fecha", Ordering.Descending)
                .Get();

            return result.Models.ToList();
        }
    }
}
