using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.CategoryAgg.DTOs;

namespace DoIt.Domain.Core.CategoryAgg.Entities
{
    public class Category : BaseEntity
    {
        public string Title { get; private set; }
        public Guid UserId { get; private set; }

        private Category() { }

        public static Result<Category> Create(NewCategoryDTO newCategory)
        {
            if(newCategory.Title.Length > 32 )
                return Result<Category>.Failure("طول عنوان دسته بندی حداکثر 32 کاراکتر باید باشد");
            if(string.IsNullOrWhiteSpace(newCategory.Title))
                return Result<Category>.Failure("باید در عنوان دسته بندی مقداری وارد شود");

            return Result<Category>.Success(
                "دسته بندی با موفقیت ایجاد شد",
                new Category()
                {
                    Title = newCategory.Title,
                    UserId = newCategory.UserId
                }
                );
        }
    }
}
