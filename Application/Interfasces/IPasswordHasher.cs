using Domain.Entity;

namespace Application.Interfasces
{
    public enum PasswordCheckResult
    {
        Failed,
        Success,
        SuccessRehashNeeded
    }

    public interface IPasswordHasher
    {
        string Hash(User user, string password);
        PasswordCheckResult Verify(User user, string password);
    }
}
