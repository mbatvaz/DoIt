
using DoIt.Domain.Core.TaskAgg.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoIt.Infra.DB.SqlServer.EF.Configurations
{
    public class ToDoConfigurations : IEntityTypeConfiguration<ToDo>
    {
        public void Configure(EntityTypeBuilder<ToDo> builder)
        {
            builder.HasKey(t => t.Id);


            builder.HasOne(t => t.user).WithMany(u => u.ToDos)
                .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.Category).WithMany(c => c.ToDos)
                .HasForeignKey(t => t.CategoryId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(t => t.Title).IsRequired().HasMaxLength(50).IsUnicode();
            builder.Property(t => t.Description).IsRequired().HasMaxLength(150).IsUnicode();
            builder.Property(t => t.IsCompleted).HasDefaultValue(false);
            builder.Property(t => t.DueDate).IsRequired();
        }
    }
}
