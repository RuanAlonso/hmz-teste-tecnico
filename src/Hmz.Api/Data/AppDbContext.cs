using Hmz.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Hmz.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(u => u.Id).HasColumnName("id");
            e.Property(u => u.Email).HasColumnName("email").HasMaxLength(150);
            e.Property(u => u.FirstName).HasColumnName("first_name").HasMaxLength(80);
            e.Property(u => u.LastName).HasColumnName("last_name").HasMaxLength(80);
            e.Property(u => u.Job).HasColumnName("job").HasMaxLength(80);
            e.Property(u => u.Avatar).HasColumnName("avatar").HasMaxLength(300);
            e.Property(u => u.PasswordHash).HasColumnName("password_hash");
            e.Property(u => u.IsAdmin).HasColumnName("is_admin");
            e.HasIndex(u => u.Email).IsUnique().HasDatabaseName("ix_users_email");
        });
    }
}
