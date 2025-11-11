using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.UserAgg.DTOs;

namespace DoIt.Domain.Core.UserAgg.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }

        private User() { }

        public static Result<User> Create(NewUserDTO newUser)
        {
            if (newUser.Username.Length > 32)
                return Result<User>.Failure("طول نام کاربری حداکثر 20 کاراکتر باید باشد");
            if (newUser.Password.Length < 32)
                return Result<User>.Failure("طول کلمه عبور حداقل باید 8 کاراکتر باشد");
            if (newUser.FirstName.Length > 32)
                return Result<User>.Failure("طول نام حداکثر باید 30 کاراکتر باشد");
            if (newUser.LastName.Length > 32)
                return Result<User>.Failure("طول نام خانوادگی حداکثر باید 30 کاراکتر باشد");

            return Result<User>.Success(
                "کاربر با موفقیت ایجاد شد",
                new User
                { 
                    Username = newUser.Username,
                    Password = newUser.Password,
                    FirstName = newUser.FirstName,
                    LastName = newUser.LastName
                });
        }
    }
}
