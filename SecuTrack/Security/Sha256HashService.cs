using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;


namespace SecuTrack.Security;

public class Sha256HashService : IHashService
{
    public string Hash(string password)
    {
        // Salt aleatorio de 16 bytes
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = CalcularHash(password, salt);
        // Formato: saltBase64:hashBase64
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string password, string hashGuardado)
    {
        var partes = hashGuardado.Split(':');
        if (partes.Length != 2) return false;

        var salt = Convert.FromBase64String(partes[0]);
        var hashEsperado = Convert.FromBase64String(partes[1]);
        var hashCalculado = CalcularHash(password, salt);

        return CryptographicOperations.FixedTimeEquals(hashEsperado, hashCalculado);
    }

    private static byte[] CalcularHash(string password, byte[] salt)
    {
        using var sha = SHA256.Create();
        var combinado = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();
        return sha.ComputeHash(combinado);
    }
}