using DoIt.Domain.Core.CategoryAgg.Entities;
using DoIt.Domain.Core.TaskAgg.Entities;
using DoIt.Domain.Core.UserAgg.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoIt.Infra.DB.SqlServer.EF.Configurations
{
    public class ToDoConfigurations : IEntityTypeConfiguration<ToDo>
    {
        public void Configure(EntityTypeBuilder<ToDo> builder)
        {
            builder.HasKey(t => t.Id);

            builder.HasOne<User>().WithMany().HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne<Category>().WithMany().HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(t => t.Title).IsRequired().HasMaxLength(50);
            builder.Property(t => t.Description).IsRequired().HasMaxLength(150);
            builder.Property(t => t.IsCompleted).HasDefaultValue(false);
            builder.Property(t => t.DueDate).IsRequired();
        }
    }
}
