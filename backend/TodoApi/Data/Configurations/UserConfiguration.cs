using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoApi.Data.Entities;

namespace TodoApi.Data.Configurations;


public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("Users");

        entity.HasKey(u => u.Id);
        entity.Property(u => u.Id)
            .ValueGeneratedOnAdd();


        entity.Property(u => u.PublicId)
            .IsRequired();

        entity.HasIndex(u => u.PublicId)
            .IsUnique()
            .HasDatabaseName("IX_Users_PublicId");

        entity.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        entity.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("IX_Users_Email");

        entity.Property(u => u.PasswordHash)
            .IsRequired();

        entity.Property(u => u.CreatedAtUtc)
            .IsRequired();

        entity.HasMany(u => u.Tasks)
            .WithOne(t => t.Owner)
            .HasForeignKey(t => t.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
