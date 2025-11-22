using GastroMapWpf.Models;
using Supabase.Postgrest.Constants;

namespace GastroMapWpf.Services
{
    public static class UsuarioRepository
    {
        public static async Task<Usuario?> LoginAsync(string correo, string contrasena)
        {
            await SupabaseService.InitAsync();

            var result = await SupabaseService.Client
                .From<Usuario>()
                .Filter("correo", Operator.Equals, correo)
                .Filter("contrasena", Operator.Equals, contrasena)
                .Get();

            return result.Models.FirstOrDefault();
        }

        public static async Task<bool> RegisterAsync(Usuario user)
        {
            await SupabaseService.InitAsync();
            user.FechaRegistro = DateTime.UtcNow;

            var response = await SupabaseService.Client
                .From<Usuario>()
                .Insert(user);

            return response.Models.Any();
        }
    }
}
