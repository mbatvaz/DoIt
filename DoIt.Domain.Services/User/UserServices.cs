using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.UserAgg.Data;
using DoIt.Domain.Core.UserAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Services;

namespace DoIt.Domain.Services.User
{
    public class UserServices(
        IUserRepository _userRepo) 
        : IUserServices
    {
        public bool UsernameExists(string username) 
            => _userRepo.IsUsernameAvailable(username);

        public bool AddNewUser(NewUserDTO newUser)
            => _userRepo.SetNewUser(newUser);

        public CurrentUserDataDTO? Authenticate(AuthenticationDataDTO authenticationData)
            => _userRepo.UserExists(authenticationData);
    }
}
