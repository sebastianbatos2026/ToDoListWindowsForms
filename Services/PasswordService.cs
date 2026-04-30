using System.Security.Cryptography;
using System.Text;

namespace ToDoList_WindowsForms.Services;

public static class PasswordService
{
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        var hash = HashPassword(password);
        return hash.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
    }
}
