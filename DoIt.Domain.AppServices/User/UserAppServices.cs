using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.UserAgg.AppServices;
using DoIt.Domain.Core.UserAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Services;

namespace DoIt.Domain.AppServices.User
{
    public class UserAppServices(
        IUserServices _userServices,
        IPasswordHasherServices _passwordHasher) : IUserAppServices
    {
        public Result<bool> Register(NewUserDTO dto)
        {
            if(_userServices.UsernameExists(dto.Username))
                return Result<bool>.Failure("نام کاربری دیگری وارد کنید");
            
            dto.PasswordHash = _passwordHasher.GeneratePasswordHash(dto.PasswordHash);
            
            return _userServices.AddNewUser(dto) 
                ? Result<bool>.Success("کاربر با موفقیت ایجاد شد") 
                : Result<bool>.Failure("کاربر ایجاد نشد");
        }

        public Result<CurrentUserDataDTO> Authentication(AuthenticationDataDTO dto)
        {
            dto.Password = _passwordHasher.GeneratePasswordHash(dto.Password);
            var result = _userServices.Authenticate(dto);

            return result is null 
                ? Result<CurrentUserDataDTO>.Failure("نام کاربری یا رمز عبور شما اشتباه است") 
                : Result<CurrentUserDataDTO>.Success("شما وارد شدید", result);
        }
    }
}
