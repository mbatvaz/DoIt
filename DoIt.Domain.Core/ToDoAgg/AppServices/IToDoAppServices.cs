using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.ToDoAgg.DTOs;

namespace DoIt.Domain.Core.ToDoAgg.AppServices
{
    public interface IToDoAppServices
    {
        Result<bool> Add(NewToDoDTO dto);
        List<ToDoInfoDTO> LoadToDoList(ToDoFilterDTO dto);
        void Complete(Guid id, Guid userId);
        void Delete(Guid id, Guid userId);

    }
}
