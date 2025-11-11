using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.UserAgg.DTOs;

namespace DoIt.Domain.Core.UserAgg.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }

        private User() { }

        public static Result<User> Create(NewUserDTO newUser)
        {
            if (newUser.Username.Length > 32)
                return Result<User>.Failure("طول نام کاربری حداکثر 32 کاراکتر باید باشد");
            if (string.IsNullOrWhiteSpace(newUser.Username))
                return Result<User>.Failure("باید در نام کاربری مقداری وارد شود");
            if (string.IsNullOrWhiteSpace(newUser.PasswordHash))
                return Result<User>.Failure("باید در رمزعبور مقداری وارد شود");
            if (newUser.FirstName.Length > 32)
                return Result<User>.Failure("طول نام حداکثر باید 32 کاراکتر باشد");
            if (string.IsNullOrWhiteSpace(newUser.FirstName))
                return Result<User>.Failure("باید در نام مقداری وارد شود");
            if (newUser.LastName.Length > 32)
                return Result<User>.Failure("طول نام خانوادگی حداکثر باید 32 کاراکتر باشد");
            if (string.IsNullOrWhiteSpace(newUser.LastName))
                return Result<User>.Failure("باید در نام خانوادگی مقداری وارد شود");

            return Result<User>.Success(
                "کاربر با موفقیت ایجاد شد",
                new User
                { 
                    Username = newUser.Username,
                    PasswordHash = newUser.PasswordHash,
                    FirstName = newUser.FirstName,
                    LastName = newUser.LastName
                });
        }
    }
}
