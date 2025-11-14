using DoIt.Domain.Core.ToDoAgg.Data;
using DoIt.Domain.Core.ToDoAgg.DTOs;
using DoIt.Domain.Core.ToDoAgg.Services;

namespace DoIt.Domain.Services
{
    public class ToDoServices(
        IToDoRepository toDoRepo) : IToDoServices
    {
        public bool Add(NewToDoDTO dto)
            => toDoRepo.SetNew(dto);

        public List<ToDoInfoDTO> List(ToDoFilterDTO dto)
            => toDoRepo.GetFiltered(dto);

        public void Complete(Guid id, Guid userId)
            => toDoRepo.SetComplete(id, userId);

        public void Delete(Guid id, Guid userId)
            => toDoRepo.Delete(id, userId);

        public bool CategoryHasTasks(Guid categoryId, Guid userId)
            => toDoRepo.AnyToDosInCategory(categoryId, userId);
    }
}
