using Supabase;

namespace GastroMapWpf.Services
{
    public static class SupabaseService
    {
        private static Client? _client;

        public static async Task InitAsync()
        {
            if (_client != null) return;

            var options = new SupabaseOptions
            {
                AutoConnectRealtime = false
            };

            _client = new Client(
                "https://annxjkdsyseajrxpafqi.supabase.co",
                "sb_publishable_QyHtUjhV7ymTExHw_gvzDg_6tGuRHQs",
                options
            );

            await _client.InitializeAsync();
        }

        public static Client Client =>
            _client ?? throw new InvalidOperationException("Supabase client not initialized");
    }
}
