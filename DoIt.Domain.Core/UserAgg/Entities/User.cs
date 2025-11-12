using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.CategoryAgg.Entities;
using DoIt.Domain.Core.TaskAgg.Entities;
using DoIt.Domain.Core.UserAgg.DTOs;

namespace DoIt.Domain.Core.UserAgg.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
        public ICollection<Category> Categories { get; set; }
        public ICollection<ToDo> ToDos { get; set; }
    }
}
