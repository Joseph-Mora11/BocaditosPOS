using System.Security.Cryptography;
using System.Text;

namespace BakeryPOS.Data.Servicios;

internal static class HashContrasena
{
    private const int Iteraciones = 600_000;

    public static string Crear(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(contrasena), sal, Iteraciones, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256:{Iteraciones}:{Convert.ToBase64String(sal)}:{Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string contrasena, string hashAlmacenado)
    {
        var partes = hashAlmacenado.Split(':');
        if (partes.Length != 4 || partes[0] != "pbkdf2-sha256" ||
            !int.TryParse(partes[1], out var iteraciones) || iteraciones <= 0)
        {
            return false;
        }

        try
        {
            var sal = Convert.FromBase64String(partes[2]);
            var hashEsperado = Convert.FromBase64String(partes[3]);
            var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(contrasena), sal, iteraciones,
                HashAlgorithmName.SHA256, hashEsperado.Length);
            return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
