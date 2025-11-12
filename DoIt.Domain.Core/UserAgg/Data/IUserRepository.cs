using DoIt.Domain.Core.UserAgg.DTOs;

namespace DoIt.Domain.Core.UserAgg.Data
{
    public interface IUserRepository
    {
        bool IsUsernameAvailable(string username);

        bool SetNewUser(NewUserDTO user);

        CurrentUserDataDTO? UserExists(AuthenticationDataDTO data);

    }
}
