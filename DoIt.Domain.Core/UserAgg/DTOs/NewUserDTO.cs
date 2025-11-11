namespace DoIt.Domain.Core.UserAgg.DTOs
{
    public class NewUserDTO
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
