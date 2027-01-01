using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace MediCare;

public interface IUserAuthRepository
{
    string? GetPasswordHashByLogin(string login);
}

public class AuthService
{
    private const int AuthKeyBytesLength = 16; 

    private readonly IUserAuthRepository _repository;
    private readonly ConcurrentDictionary<string, string> _activeSessions = new();

    public AuthService(IUserAuthRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }
    public string? Login(string login, string haslo)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(haslo))
            return null;

        string normalizedLogin = login.Trim();
        string? storedPasswordHash = _repository.GetPasswordHashByLogin(normalizedLogin);

        if (string.IsNullOrWhiteSpace(storedPasswordHash))
            return null;

        if (!VerifyPassword(haslo, storedPasswordHash))
            return null;

        string authKey = GenerateAuthKey();
        _activeSessions[authKey] = normalizedLogin;

        return authKey;
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        string inputHash = Convert.ToHexString(bytes);

        return string.Equals(inputHash, storedHash, StringComparison.OrdinalIgnoreCase);
    }

    private static string GenerateAuthKey()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(AuthKeyBytesLength);
        return Convert.ToHexString(randomBytes);
    }
}
