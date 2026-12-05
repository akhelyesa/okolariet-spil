using Microsoft.EntityFrameworkCore;
using OttoOdder.ContentService.Domain;
namespace OttoOdder.ContentService.Infrastructure.Data;

public class ContentDbContext : DbContext
{
    public ContentDbContext(DbContextOptions<ContentDbContext> options) : base(options)
    {
        
    }
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();


    public DbSet<InfoPage> InfoPages => Set<InfoPage>();
    public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();
    public DbSet<QuizSession> QuizSessions => Set<QuizSession>();

    public DbSet<WasteHierarchy> WasteHierarchies => Set<WasteHierarchy>();
    public DbSet<WasteHierarchyLevel> WasteHierarchyLevels => Set<WasteHierarchyLevel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Quiz>()
        .Property(q => q.Id)
        .ValueGeneratedNever();

        modelBuilder.Entity<Question>()
        .Property(q => q.Id)
        .ValueGeneratedNever();

        modelBuilder.Entity<Question>()
        .Property(q => q.RowVersion)
        .IsRowVersion();

        modelBuilder.Entity<Answer>()
        .Property(a => a.Id)
        .ValueGeneratedNever();

        modelBuilder.Entity<InfoPage>()
        .Property(i => i.Id)
        .ValueGeneratedNever();

        modelBuilder.Entity<WasteHierarchy>()
        .Property(hierarchy => hierarchy.Id)
        .ValueGeneratedNever();

        modelBuilder.Entity<WasteHierarchy>()
        .HasMany(hierarchy => hierarchy.Levels)
        .WithOne()
        .HasForeignKey(level => level.WasteHierarchyId)
         .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WasteHierarchyLevel>()
        .Property(level => level.Id)
        .ValueGeneratedNever();

        modelBuilder.Entity<QuizAnswer>()
        .Property(qa => qa.Id)
        .ValueGeneratedNever();

        modelBuilder.Entity<QuizSession>()
        .Property(qs => qs.Id)
        .ValueGeneratedNever();

        // En quiz har mange spørgsmål
        modelBuilder.Entity<Quiz>()
            .HasMany(q => q.Questions)
            .WithOne()
            .HasForeignKey(q => q.QuizId)
            .OnDelete(DeleteBehavior.Cascade);

        // Et spørgsmål har mange svarmuligheder
        modelBuilder.Entity<Question>()
            .HasMany(q => q.Answers)
            .WithOne()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        // En session tilhører en quiz.
        modelBuilder.Entity<QuizSession>()
            .HasOne<Quiz>()
            .WithMany()
            .HasForeignKey(s => s.QuizId)
            .OnDelete(DeleteBehavior.NoAction);

            
        // En quiz session har mange valgte svar
        modelBuilder.Entity<QuizSession>()
            .HasMany(qs => qs.SelectedAnswers)
            .WithOne()
            .HasForeignKey(qa => qa.QuizSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // EF skal arbejde gennem den private liste.
        modelBuilder.Entity<QuizSession>()
            .Navigation(s => s.SelectedAnswers)
            .HasField("_selected")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Et valgt svar henviser til et spørgsmål.
        modelBuilder.Entity<QuizAnswer>()
            .HasOne<Question>()
            .WithMany()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.NoAction);

        // Et valgt svar henviser til en svarmulighed.
        modelBuilder.Entity<QuizAnswer>()
            .HasOne<Answer>()
            .WithMany()
            .HasForeignKey(a => a.AnswerId)
            .OnDelete(DeleteBehavior.NoAction);

        // En kombination af quizsession og spørgsmål må kun forekomme én gang.
        modelBuilder.Entity<QuizAnswer>()
            .HasIndex(a => new { a.QuizSessionId, a.QuestionId })
            .IsUnique();

        
    }
}
