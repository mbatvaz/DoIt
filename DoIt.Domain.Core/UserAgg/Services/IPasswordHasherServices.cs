namespace DoIt.Domain.Core.UserAgg.Services
{
    public interface IPasswordHasherServices
    {
        string GeneratePasswordHash(string input);
    }
}
