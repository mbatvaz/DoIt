namespace DoIt.Domain.Core.UserAgg.DTOs
{
    public class CurrentUserDataDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
    }
}
