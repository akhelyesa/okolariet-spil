using Microsoft.EntityFrameworkCore;
using OttoOdder.StatisticService.Domain;

namespace OttoOdder.StatisticService.Infrastructure.Data;

public class StatisticsDbContext : DbContext
{
    public StatisticsDbContext(DbContextOptions<StatisticsDbContext> options)
        : base(options)
    {
    }

    public DbSet<QuizResult> QuizResults => Set<QuizResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QuizResult>()
            .Property(r => r.Id)
            .ValueGeneratedNever();
        
        modelBuilder.Entity<QuizResult>()
            .Property(r => r.Nickname)
            .HasMaxLength(50);

        modelBuilder.Entity<QuizResult>()
            .HasIndex(r => new { r.QuizId, r.CompletedAt });
    }
}