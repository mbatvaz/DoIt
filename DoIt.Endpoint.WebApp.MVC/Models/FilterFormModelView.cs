namespace DoIt.Endpoint.WebApp.MVC.Models
{
    public class FilterFormModelView
    {
        public string? SearchInput { get; set; }
        public Guid CategoryId { get; set; }
        public string? sortBy { get; set; }
        public string FilterStatus { get; set; }
    }
}
