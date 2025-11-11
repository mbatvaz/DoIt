namespace DoIt.Domain.Core.TaskAgg.DTOs
{
    public class NewTaskDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid CategoryId { get; set; }
        public Guid UserId { get; set; }
        public DateTime DueDate { get; set; }
    }
}
