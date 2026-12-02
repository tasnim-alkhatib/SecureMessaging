using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace SecureMessaging;

public enum CipherAlgorithm : byte
{
    AES = 1,
    DES = 2
}

public static class CryptoService
{
    private const int Pbkdf2Iterations = 100_000;

    // Fixed salt keeps both sides in sync (acceptable for a course demo)
    private static readonly byte[] Salt = Encoding.UTF8.GetBytes("SecureMessaging.Salt.v1");

    // Output layout: [IV][ciphertext]
    public static byte[] Encrypt(string plainText, CipherAlgorithm algorithm, string password)
    {
        using SymmetricAlgorithm cipher = CreateCipher(algorithm, password);

        byte[] iv = RandomNumberGenerator.GetBytes(cipher.BlockSize / 8);
        byte[] encrypted = cipher.EncryptCbc(Encoding.UTF8.GetBytes(plainText), iv);

        return [.. iv, .. encrypted];
    }

    public static string Decrypt(byte[] payload, CipherAlgorithm algorithm, string password)
    {
        using SymmetricAlgorithm cipher = CreateCipher(algorithm, password);

        int ivSize = cipher.BlockSize / 8;
        if (payload.Length <= ivSize)
            throw new CryptographicException("Payload is too short.");

        byte[] plain = cipher.DecryptCbc(payload.AsSpan(ivSize), payload.AsSpan(0, ivSize));
        return Encoding.UTF8.GetString(plain);
    }

    // Returns the time (ms) needed to encrypt the given amount of random data
    public static long Benchmark(CipherAlgorithm algorithm, int sizeInBytes)
    {
        using SymmetricAlgorithm cipher = CreateCipher(algorithm, "benchmark");
        byte[] iv = RandomNumberGenerator.GetBytes(cipher.BlockSize / 8);

        cipher.EncryptCbc(new byte[1024], iv); // warm-up

        byte[] data = RandomNumberGenerator.GetBytes(sizeInBytes);
        var watch = Stopwatch.StartNew();
        cipher.EncryptCbc(data, iv);
        return watch.ElapsedMilliseconds;
    }

    private static SymmetricAlgorithm CreateCipher(CipherAlgorithm algorithm, string password)
    {
        SymmetricAlgorithm cipher = algorithm == CipherAlgorithm.AES ? Aes.Create() : DES.Create();
        int keySize = algorithm == CipherAlgorithm.AES ? 32 : 8; // AES-256 / DES-64

        cipher.Key = Rfc2898DeriveBytes.Pbkdf2(
            password, Salt, Pbkdf2Iterations, HashAlgorithmName.SHA256, keySize);

        return cipher;
    }
}
