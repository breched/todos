using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoApi.Data.Entities;

namespace TodoApi.Data.Configurations;

public class TodoTaskConfiguration : IEntityTypeConfiguration<TodoTask>
{
    public void Configure(EntityTypeBuilder<TodoTask> entity)
    {
        entity.ToTable("Tasks");
        entity.HasKey(t => t.Id);
        entity.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        entity.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(t => t.Description)
            .HasMaxLength(2000);

        entity.Property(t => t.OwnerId)
            .IsRequired();
            
        entity.HasIndex(t => new { t.OwnerId, t.CreatedAtUtc })
            .HasDatabaseName("IX_Tasks_OwnerId_CreatedAtUtc");

    }
}
