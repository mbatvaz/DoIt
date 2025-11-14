using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.UserAgg.DTOs;

namespace DoIt.Domain.Core.UserAgg.Services
{
    public interface IUserServices
    {
        bool UsernameExists(string username);

        bool AddNewUser(NewUserDTO newUser);

        CurrentUserDataDTO? Authenticate(AuthenticationDataDTO authenticationData);
    }
}
