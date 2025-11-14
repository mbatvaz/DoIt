using DoIt.Domain.Core.ToDoAgg.DTOs;

namespace DoIt.Domain.Core.ToDoAgg.Services
{
    public interface IToDoServices
    {
        bool Add(NewToDoDTO dto);

        List<ToDoInfoDTO> List(ToDoFilterDTO dto);

        void Complete(Guid id, Guid userId);

        void Delete(Guid id, Guid userId);

        bool CategoryHasTasks(Guid categoryId, Guid userId);
    }
}
