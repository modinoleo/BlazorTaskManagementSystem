using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Infrastructure
{
    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> configuration) 
        {

            configuration.ToTable("TaskItem");
            configuration.HasKey("Id");
            configuration.Property(e => e.Title).HasMaxLength(100);
            configuration.Property(e => e.Description).HasMaxLength(500);
        }

    }
}
