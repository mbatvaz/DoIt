using DoIt.Domain.Core.CategoryAgg.Data;
using DoIt.Domain.Core.CategoryAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Entities;
using System;

namespace DoIt.Domain.Core.CategoryAgg.Services
{
    public class CategoryServices(
        ICategoryRepository _categoryRepo) : ICategoryServices
    {
        public bool Add(NewCategoryDTO dto)
            => _categoryRepo.SetNewCategory(dto);

        public List<CategoryInfoDTO> List(Guid userId)
            => _categoryRepo.GetAll(userId);

        public bool CategoriesExists(Guid categoryId)
            => _categoryRepo.CategoriesIdExists(categoryId);

        public void Delete(Guid id, Guid userId)
            => _categoryRepo.DeleteCategory(id, userId);
    }
}
