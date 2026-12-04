using Microsoft.EntityFrameworkCore;
using UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Dtos;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Persistence.PostgreSql.Config;

/// <summary>Contexto de EF Core. Mapea los DTO de tabla a las columnas del esquema (snake_case).</summary>
public sealed class UniversitiesDbContext(DbContextOptions<UniversitiesDbContext> options, PostgreSqlOptions settings)
    : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<UniversityEntity> Universities => Set<UniversityEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(settings.Schema);

        modelBuilder.Entity<UserEntity>(user =>
        {
            user.ToTable("users");
            user.HasKey(u => u.Id);
            user.Property(u => u.Id).HasColumnName("id");
            user.Property(u => u.Name).HasColumnName("name").HasMaxLength(100);
            user.Property(u => u.Email).HasColumnName("email").HasMaxLength(150);
            user.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(100);
            user.Property(u => u.Role).HasColumnName("role").HasMaxLength(20);
            user.Property(u => u.Status).HasColumnName("status").HasMaxLength(20);
            user.Property(u => u.CreatedAt).HasColumnName("created_at");
            user.Property(u => u.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<UniversityEntity>(university =>
        {
            university.ToTable("universities");
            university.HasKey(u => u.Id);
            university.Property(u => u.Id).HasColumnName("id");
            university.Property(u => u.Name).HasColumnName("name").HasMaxLength(100);
            university.Property(u => u.Category).HasColumnName("category").HasMaxLength(20);
            university.Property(u => u.Website).HasColumnName("website").HasMaxLength(150);
            university.Property(u => u.Rector).HasColumnName("rector").HasMaxLength(100);
            university.Property(u => u.Email).HasColumnName("email").HasMaxLength(150);
            university.Property(u => u.Access).HasColumnName("access").HasMaxLength(20);
            university.Property(u => u.Phone).HasColumnName("phone").HasMaxLength(10);
            university.Property(u => u.City).HasColumnName("city").HasMaxLength(100);
            university.Property(u => u.CareersCount).HasColumnName("careers_count");
            university.Property(u => u.CampusesCount).HasColumnName("campuses_count");
            university.Property(u => u.CreatedBy).HasColumnName("created_by");
            university.Property(u => u.CreatedAt).HasColumnName("created_at");
            university.Property(u => u.UpdatedAt).HasColumnName("updated_at");
            university.HasOne<UserEntity>()
                .WithMany()
                .HasForeignKey(u => u.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
