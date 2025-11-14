using DoIt.Domain.Core.CategoryAgg.DTOs;

namespace DoIt.Domain.Core.CategoryAgg.Services
{
    public interface ICategoryServices
    {
        bool Add(NewCategoryDTO dto);

        List<CategoryInfoDTO> List(Guid userId);

        bool CategoriesExists(Guid categoryId);

        void Delete(Guid id, Guid userId);
    }
}
