using System.Collections.Concurrent;
using System.Security.Cryptography;
using SemestrovkaDD.Data;
using SemestrovkaDD.Models;

namespace SemestrovkaDD.Services;

public static class Passwords
{
    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210_000, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256$210000${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
    public static bool Verify(string password, string encoded)
    {
        try { var p=encoded.Split('$');if(p.Length!=4||p[0]!="pbkdf2-sha256")return false;var salt=Convert.FromBase64String(p[2]);var expected=Convert.FromBase64String(p[3]);var actual=Rfc2898DeriveBytes.Pbkdf2(password,salt,int.Parse(p[1]),HashAlgorithmName.SHA256,expected.Length);return CryptographicOperations.FixedTimeEquals(actual,expected); }
        catch { return false; }
    }
}

public static class Sessions
{
    private static readonly ConcurrentDictionary<string, UserAccount> Active = new();
    public static string Create(UserAccount user) { var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));Active[token]=user;return token; }
    public static UserAccount? Find(string? token) => token != null && Active.TryGetValue(token,out var user) ? user : null;
    public static void Remove(string? token) { if(token!=null)Active.TryRemove(token,out _); }
}
