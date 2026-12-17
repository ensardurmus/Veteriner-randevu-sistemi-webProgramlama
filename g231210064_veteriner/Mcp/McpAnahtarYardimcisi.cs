using System.Security.Cryptography;
using System.Text;

namespace g231210064_veteriner.Mcp
{
    public static class McpAnahtarYardimcisi
    {
        // Tahmin edilemez, rastgele bir anahtar üretir (32 bayt = 64 onaltılık karakter)
        public static string Uret()
        {
            return "vet_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        }

        // Anahtarın SHA-256 özetini hesaplar. Veritabanında bu saklanır.
        public static string Ozetle(string anahtar)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(anahtar)));
        }
    }
}