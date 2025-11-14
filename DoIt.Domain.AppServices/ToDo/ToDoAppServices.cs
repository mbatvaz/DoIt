using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.CategoryAgg.Services;
using DoIt.Domain.Core.ToDoAgg.AppServices;
using DoIt.Domain.Core.ToDoAgg.DTOs;
using DoIt.Domain.Core.ToDoAgg.Services;

namespace DoIt.Domain.AppServices.ToDo
{
    public class ToDoAppServices(
        ICategoryServices _categoryServices,
        IToDoServices _toDoServices) : IToDoAppServices
    {
        public Result<bool> Add(NewToDoDTO dto)
        {
            if(!_categoryServices.CategoriesExists(dto.CategoryId))
                return Result<bool>.Failure("دسته بندی وارد شده معتبر نیست");
            return _toDoServices.Add(dto)
                ? Result<bool>.Success("کار جدید با موفقیت ایجاد شد")
                : Result<bool>.Failure("کار جدید ایجاد نشد");
        } 

        public List<ToDoInfoDTO> LoadToDoList(ToDoFilterDTO dto)
            => _toDoServices.List(dto);

        public void Complete(Guid id, Guid userId)
            => _toDoServices.Complete(id, userId);

        public void Delete(Guid id, Guid userId)
            => _toDoServices.Delete(id, userId);
    }
}
