using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.CategoryAgg.AppServices;
using DoIt.Domain.Core.CategoryAgg.DTOs;
using DoIt.Domain.Core.CategoryAgg.Services;
using DoIt.Domain.Core.ToDoAgg.Services;

namespace DoIt.Domain.AppServices.Category
{
    public class CategoryAppServices(
        ICategoryServices _categoryServices,
        IToDoServices _toDoServices) : ICategoryAppServices
    {
        public Result<bool> AddNewCategory(NewCategoryDTO dto)
        {
            return _categoryServices.Add(dto)
                ? Result<bool>.Success("دسته بندی با موفقیت افزوده شد")
                : Result<bool>.Failure("دسته بندی افزوده نشد");
        }

        public List<CategoryInfoDTO> LoadCategoryList(Guid userId)
            => _categoryServices.List(userId);

        public Result<bool> Delete(Guid id, Guid userId)
        {
            if (_toDoServices.CategoryHasTasks(id, userId))
                return Result<bool>.Failure("ابتدا تمام کار های این دسته بندی را پاک کنید");
            
            _categoryServices.Delete(id, userId);

            return Result<bool>.Success("دسته بندی با موفقیت حذف شد");
        }
    }
}
