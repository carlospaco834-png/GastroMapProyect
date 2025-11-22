using GastroMapWpf.Models;
using Supabase.Postgrest.Constants;

namespace GastroMapWpf.Services
{
    public static class EstablecimientoRepository
    {
        public static async Task<List<Establecimiento>> GetPopularesAsync()
        {
            await SupabaseService.InitAsync();

            var result = await SupabaseService.Client
                .From<Establecimiento>()
                .Order("calificacion_promedio", Ordering.Descending)
                .Limit(10)
                .Get();

            return result.Models.ToList();
        }

        public static async Task<List<Establecimiento>> SearchAsync(string texto)
        {
            await SupabaseService.InitAsync();

            if (string.IsNullOrWhiteSpace(texto))
                return await GetPopularesAsync();

            var result = await SupabaseService.Client
                .From<Establecimiento>()
                .Filter("nombre", Operator.ILike, $"%{texto}%")
                .Get();

            return result.Models.ToList();
        }
    }
}
