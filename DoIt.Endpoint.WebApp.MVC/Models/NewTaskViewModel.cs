namespace DoIt.Endpoint.WebApp.MVC.Models
{
    public class NewTaskViewModel
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime Deadline { get; set; } = DateTime.Now.AddDays(1);
        public Guid CategoryId { get; set; }
    }
}
