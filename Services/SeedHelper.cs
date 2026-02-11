using System.Security.Cryptography;
using System.Text;

namespace MusicStoreGenerator.Services;

public static class SeedHelper
{
    public static int Combine(params object[] parts)
    {
        using var sha = SHA256.Create();
        var input = string.Join('|', parts);
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));

        return BitConverter.ToInt32(hash, 0);
    }
}
