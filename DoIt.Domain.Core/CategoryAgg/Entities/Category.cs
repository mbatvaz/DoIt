using DoIt.Domain.Core._CommentAgg.Entities;

namespace DoIt.Domain.Core.CategoryAgg.Entities
{
    public class Category : BaseEntity
    {
        public string Title { get; private set; }

        private Category() { }

        public static Result<Category> Create(string title)
        {
            if(title.Length > 24 )
                return Result<Category>.Failure("طول عنوان دسته بندی حداکثر 24 کاراکتر باید باشد");
            
            var newCategory = new Category() { Title = title };

            return Result<Category>.Success(
                "دسته بندی با موفقیت ایجاد شد",
                newCategory
                );
        }
    }
}
