using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.UserAgg.DTOs;

namespace DoIt.Domain.Core.UserAgg.AppServices
{
    public interface IUserAppServices
    {
        Result<bool> Register(NewUserDTO dto);

        Result<CurrentUserDataDTO> Authentication(AuthenticationDataDTO dto);
    }
}
