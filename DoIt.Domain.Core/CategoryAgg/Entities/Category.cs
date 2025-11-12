using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.TaskAgg.Entities;
using DoIt.Domain.Core.UserAgg.Entities;

namespace DoIt.Domain.Core.CategoryAgg.Entities
{
    public class Category : BaseEntity
    {
        public string Title { get; set; }
        public Guid UserId { get; set; }

        public User user { get; set; }
        public ICollection<ToDo> ToDos { get; set; }
    }
}
