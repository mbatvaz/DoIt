namespace DoIt.Endpoint.WebApp.MVC.DataBase
{
    public class CurrentUser
    {
        public static Guid Id { get; private set; }
        public static string? Username { get; private set; }
        public static string? FullName { get; private set; }

        public static void Set(Guid id, string username, string fullName)
        {
            Id = id;
            Username = username;
            FullName = fullName;
        }

        public static void Clear()
        {
            Id = Guid.Empty;
            Username = null;
            FullName = null;
        }
    }
}
