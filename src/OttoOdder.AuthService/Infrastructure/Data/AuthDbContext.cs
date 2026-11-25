using OttoOdder.AuthService.Domain;
using Microsoft.EntityFrameworkCore;
namespace OttoOdder.AuthService.Infrastructure.Data;

public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<LoginAttempt> LoginAttempts => Set<LoginAttempt>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);

            entity.Property(user => user.Id)
                .ValueGeneratedNever();

            entity.Property(user => user.Username)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(user => user.Username)
                .IsUnique();

            entity.Property(user => user.PasswordHash)
                .IsRequired();

            entity.Property(user => user.Role)
                .IsRequired()
                .HasMaxLength(50);
        });
        
        modelBuilder.Entity<LoginAttempt>(entity =>
        {
            entity.HasKey(attempt => attempt.Id);

            entity.Property(attempt => attempt.Id)
                .ValueGeneratedNever();

            entity.Property(attempt => attempt.Username)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(attempt => attempt.FailureReason)
                .HasMaxLength(200);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(attempt => attempt.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
