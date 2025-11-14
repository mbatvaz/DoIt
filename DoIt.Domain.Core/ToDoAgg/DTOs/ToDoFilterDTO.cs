namespace DoIt.Domain.Core.ToDoAgg.DTOs
{
    public class ToDoFilterDTO
    {
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public string FilterStatus { get; set; }
        public string? SearchInput { get; set; }
        public string? sortBy { get; set; }
    }
}
