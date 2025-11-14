using DoIt.Domain.Core.CategoryAgg.DTOs;

namespace DoIt.Domain.Core.CategoryAgg.Data
{
    public interface ICategoryRepository
    {
        bool SetNewCategory(NewCategoryDTO category);

        List<CategoryInfoDTO> GetAll(Guid userId);

        bool CategoriesIdExists(Guid id);

        void DeleteCategory(Guid id, Guid userId);
    }
}
