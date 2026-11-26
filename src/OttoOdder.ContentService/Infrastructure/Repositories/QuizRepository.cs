using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;
using OttoOdder.ContentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace OttoOdder.ContentService.Infrastructure.Repositories;


public class QuizRepository : IQuizRepository
{
    private readonly ContentDbContext _context;

    public QuizRepository(ContentDbContext context)
    {
        _context = context;
    }

    public Task<List<Quiz>> GetAllAsync()
    {
        return _context.Quizzes
        .AsNoTracking()
        .OrderBy(q => q.Title)
        .ToListAsync();
    }

    public Task<Quiz?> GetByIdAsync(Guid Id)
    {
        return _context.Quizzes
        .AsNoTracking()
        .Include(q => q.Questions)
        .ThenInclude(q => q.Answers)
        .SingleOrDefaultAsync(q => q.Id == Id);
    }

    public async Task AddAsync(Quiz quiz)
    {
        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Quiz quiz)
{
    var existingQuiz = await _context.Quizzes
        .Include(q => q.Questions)
            .ThenInclude(q => q.Answers)
        .SingleOrDefaultAsync(q => q.Id == quiz.Id);

    if (existingQuiz is null)
    {
        throw new KeyNotFoundException(
            "Quizzen findes ikke.");
    }

    // Kun eksisterende ID'er skal være unikke.
    // Flere nye spørgsmål kan alle have Guid.Empty.
    var questionIds = quiz.Questions
        .Where(q => q.Id != Guid.Empty)
        .Select(q => q.Id)
        .ToList();

    if (questionIds.Distinct().Count() != questionIds.Count)
    {
        throw new ArgumentException(
            "Samme spørgsmål-ID må kun forekomme én gang.");
    }

    // Kontrollér ID'er, før vi ændrer de gemte objekter.
    foreach (var question in quiz.Questions)
    {
        var existingQuestion = existingQuiz.Questions
            .SingleOrDefault(q => q.Id == question.Id);

        if (question.Id != Guid.Empty && existingQuestion is null)
        {
            throw new ArgumentException(
                "Spørgsmålet tilhører ikke denne quiz.");
        }

        var answerIds = question.Answers
            .Where(a => a.Id != Guid.Empty)
            .Select(a => a.Id)
            .ToList();

        if (answerIds.Distinct().Count() != answerIds.Count)
        {
            throw new ArgumentException(
                "Samme svar-ID må kun forekomme én gang.");
        }

        foreach (var answer in question.Answers)
        {
            if (answer.Id == Guid.Empty)
            {
                continue;
            }

            if (existingQuestion is null ||
                !existingQuestion.Answers.Any(a => a.Id == answer.Id))
            {
                throw new ArgumentException(
                    "Svarmuligheden tilhører ikke dette spørgsmål.");
            }
        }
    }

    existingQuiz.Title = quiz.Title;
    existingQuiz.IsActive = quiz.IsActive;
    existingQuiz.Difficulty = quiz.Difficulty;

    // Slet eksisterende spørgsmål, som er udeladt.
    var questionsToDelete = existingQuiz.Questions
        .Where(q => !questionIds.Contains(q.Id))
        .ToList();

    _context.Questions.RemoveRange(questionsToDelete);

    foreach (var question in quiz.Questions)
    {
        // Opret et nyt spørgsmål med nye svar.
        if (question.Id == Guid.Empty)
        {
            var newQuestion = new Question(
                existingQuiz.Id,
                question.Text,
                question.FactText);

            foreach (var answer in question.Answers)
            {
                newQuestion.Answers.Add(new Answer(
                    newQuestion.Id,
                    answer.Text,
                    answer.IsCorrect));
            }

            existingQuiz.Questions.Add(newQuestion);
            _context.Questions.Add(newQuestion);

            continue;
        }

        // Rediger et eksisterende spørgsmål.
        var existingQuestion = existingQuiz.Questions
            .Single(q => q.Id == question.Id);

        existingQuestion.Text = question.Text;
        existingQuestion.FactText = question.FactText;
        _context.Entry(existingQuestion)
        .Property(q => q.RowVersion)
        .OriginalValue = question.RowVersion;

        var answerIds = question.Answers
            .Where(a => a.Id != Guid.Empty)
            .Select(a => a.Id)
            .ToList();

        // Slet eksisterende svar, som er udeladt.
        var answersToDelete = existingQuestion.Answers
            .Where(a => !answerIds.Contains(a.Id))
            .ToList();

        _context.Answers.RemoveRange(answersToDelete);

        foreach (var answer in question.Answers)
        {
            if (answer.Id == Guid.Empty)
            {
                var newAnswer = new Answer(
                    existingQuestion.Id,
                    answer.Text,
                    answer.IsCorrect);

                existingQuestion.Answers.Add(newAnswer);
                _context.Answers.Add(newAnswer);
            }
            else
            {
                var existingAnswer = existingQuestion.Answers
                    .Single(a => a.Id == answer.Id);

                existingAnswer.Text = answer.Text;
                existingAnswer.IsCorrect = answer.IsCorrect;
            }
        }
    }

    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateException ex)
        when (ex.InnerException is SqlException { Number: 547 })
    {
        throw new InvalidOperationException(
            "Ændringen kunne ikke gemmes. Et spørgsmål eller svar, " +
            "der forsøges slettet, bruges i spilhistorikken.",
            ex);
    }
    catch (DbUpdateConcurrencyException ex)
    {
        throw new InvalidOperationException(
                "Spørgsmålet er ændret af en anden. Hent quizzen igen, og gem derefter.",
            ex);

    }
}

   public async Task DeleteAsync(Guid id)
{
    var quiz = await _context.Quizzes
        .SingleOrDefaultAsync(q => q.Id == id);

    if (quiz is null)
    {
        throw new KeyNotFoundException(
            "Quizzen findes ikke.");
    }

    _context.Quizzes.Remove(quiz);

    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateException ex)
        when (ex.InnerException is SqlException { Number: 547 })
    {
        throw new InvalidOperationException(
            "Quizzen kan ikke slettes, fordi den er knyttet til spilhistorik.",
            ex);
    }
}
}