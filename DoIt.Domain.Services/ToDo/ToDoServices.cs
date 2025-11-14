using DoIt.Domain.Core.ToDoAgg.Data;
using DoIt.Domain.Core.ToDoAgg.DTOs;
using DoIt.Domain.Core.ToDoAgg.Services;

namespace DoIt.Domain.Services.ToDo
{
    public class ToDoServices(
        IToDoRepository _toDoRepo) : IToDoServices
    {
        public bool Add(NewToDoDTO dto)
            => _toDoRepo.SetNew(dto);

        public List<ToDoInfoDTO> List(ToDoFilterDTO dto)
            => _toDoRepo.GetFiltered(dto);

        public void Complete(Guid id, Guid userId)
            => _toDoRepo.SetComplete(id, userId);

        public void Delete(Guid id, Guid userId)
            => _toDoRepo.Delete(id, userId);

        public bool CategoryHasTasks(Guid categoryId, Guid userId)
            => _toDoRepo.AnyToDosInCategory(categoryId, userId);
    }
}
