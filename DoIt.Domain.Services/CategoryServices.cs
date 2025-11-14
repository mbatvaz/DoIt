using DoIt.Domain.Core.CategoryAgg.Data;
using DoIt.Domain.Core.CategoryAgg.DTOs;
using DoIt.Domain.Core.CategoryAgg.Services;
using DoIt.Domain.Core.UserAgg.Entities;
using System;

namespace DoIt.Domain.Services
{
    public class CategoryServices(
        ICategoryRepository categoryRepo) : ICategoryServices
    {
        public bool Add(NewCategoryDTO dto)
            => categoryRepo.SetNewCategory(dto);

        public List<CategoryInfoDTO> List(Guid userId)
            => categoryRepo.GetAll(userId);

        public bool CategoriesExists(Guid categoryId)
            => categoryRepo.CategoriesIdExists(categoryId);

        public void Delete(Guid id, Guid userId)
            => categoryRepo.DeleteCategory(id, userId);
    }
}
