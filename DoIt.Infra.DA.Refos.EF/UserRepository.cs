using DoIt.Domain.Core.UserAgg.Data;
using DoIt.Domain.Core.UserAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Entities;
using DoIt.Infra.DB.SqlServer.EF;
using Microsoft.EntityFrameworkCore;

namespace DoIt.Infra.DA.Refos.EF
{
    public class UserRepository(AppDbContext _db) : IUserRepository
    {
        public bool IsUsernameAvailable(string username)
        {
            return _db.Users.Any(u => u.Username == username);
        }

        public bool SetNewUser(NewUserDTO user)
        {
            _db.Users.Add(new User()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username,
                PasswordHash = user.PasswordHash
            });
            return _db.SaveChanges() > 0;
        }

        public CurrentUserDataDTO? UserExists(AuthenticationDataDTO data)
        {
            return _db.Users
                .AsNoTracking()
                .Where(u => u.Username == data.Username 
                            && u.PasswordHash == data.Password)
                .Select(u => new CurrentUserDataDTO()
                {
                    Id = u.Id,
                    Username = u.Username,
                    FullName = u.FirstName + " " + u.LastName
                }).SingleOrDefault();
        }
    }
}
