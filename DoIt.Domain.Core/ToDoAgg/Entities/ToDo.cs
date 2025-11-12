using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.CategoryAgg.Entities;
using DoIt.Domain.Core.UserAgg.Entities;

namespace DoIt.Domain.Core.TaskAgg.Entities
{
    public class ToDo : BaseEntity
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public Guid CategoryId { get; set; }
        public Guid UserId { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        public Category Category { get; set; }
        public User user { get; set; }
    }
}
