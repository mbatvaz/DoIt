using DoIt.Domain.Core.CategoryAgg.Data;
using DoIt.Domain.Core.CategoryAgg.DTOs;
using DoIt.Domain.Core.CategoryAgg.Entities;
using DoIt.Domain.Core.UserAgg.Entities;
using DoIt.Infra.DB.SqlServer.EF;
using Microsoft.EntityFrameworkCore;

namespace DoIt.Infra.DA.Refos.EF
{
    public class CategoryRepository(AppDbContext _db) : ICategoryRepository
    {
        public bool SetNewCategory(NewCategoryDTO category)
        {
            _db.Categories.Add(new Category()
            {
                Title = category.Title,
                UserId = category.UserId
            });
            return _db.SaveChanges() > 0;
        }

        public List<CategoryInfoDTO> GetAll(Guid userId)
        { 
            return _db.Categories.AsNoTracking()
                .Where(c => c.UserId == userId)
                .Select(c => new CategoryInfoDTO()
                {
                    Title = c.Title,
                    CategoryId = c.Id
                })
                .ToList();
        }

        public bool CategoriesIdExists(Guid id)
        {
            return _db.Categories.Any(c => c.Id == id);
        }

        public void DeleteCategory(Guid id, Guid userId)
        {
            _db.Categories.Where(c => c.Id == id && c.UserId == userId)
                .ExecuteDelete();
        }
    }
}
