using Npgsql;

namespace GameHub
{
    public class Veritabani
    {
        private readonly string baglantiMetni =
            
        public NpgsqlConnection BaglantiOlustur()
        {
            return new NpgsqlConnection(baglantiMetni);
        }
    }
}
