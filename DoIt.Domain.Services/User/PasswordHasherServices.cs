using DoIt.Domain.Core.UserAgg.Services;
using System.Security.Cryptography;
using System.Text;

namespace DoIt.Domain.Services.User
{
    public class PasswordHasherServices : IPasswordHasherServices
    {
        public string GeneratePasswordHash(string input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            using var md5 = MD5.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = md5.ComputeHash(bytes);

            var sb = new StringBuilder(hash.Length * 2);
            foreach (var b in hash)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
