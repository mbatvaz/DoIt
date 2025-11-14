using DoIt.Domain.Core.CategoryAgg.Entities;
using DoIt.Domain.Core.UserAgg.Entities;

namespace DoIt.Domain.Core.ToDoAgg.DTOs
{
    public class ToDoInfoDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public string CategoryTitle { get; set; }
        public DateTime DueDate { get; set; }
    }
}
