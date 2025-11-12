using DoIt.Domain.Core.UserAgg.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoIt.Infra.DB.SqlServer.EF.Configurations
{
    public class UserConfigurations : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.HasIndex(u => u.Username).IsUnique();

            builder.Property(u => u.Username).IsRequired().HasMaxLength(32);
            builder.Property(u => u.FirstName).IsRequired().HasMaxLength(32).IsUnicode();
            builder.Property(u => u.LastName).IsRequired().HasMaxLength(32).IsUnicode();
            builder.Property(u => u.PasswordHash).IsRequired();
        }
    }
}
