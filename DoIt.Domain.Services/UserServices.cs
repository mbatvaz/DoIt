using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.UserAgg.Data;
using DoIt.Domain.Core.UserAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Services;

namespace DoIt.Domain.Services
{
    public class UserServices(
        IUserRepository userRepo) 
        : IUserServices
    {
        public bool UsernameExists(string username) 
            => userRepo.IsUsernameAvailable(username);

        public bool AddNewUser(NewUserDTO newUser)
            => userRepo.SetNewUser(newUser);

        public CurrentUserDataDTO? Authenticate(AuthenticationDataDTO authenticationData)
            => userRepo.UserExists(authenticationData);
    }
}
