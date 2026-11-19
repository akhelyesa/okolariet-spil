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

        if(existingQuiz == null)
        {
            throw new KeyNotFoundException($"Quiz med Id {quiz.Id} findes ikke.");
        }

        if (quiz.Questions.Count != existingQuiz.Questions.Count)
        {
            throw new ArgumentException("Send alle eksisterende spørgsmål ved redigering.");
        }

        if (quiz.Questions.Select(q => q.Id).Distinct().Count()
        != quiz.Questions.Count)
        {
            throw new ArgumentException($"Der er duplikerede spørgsmål i quizzen med Id {quiz.Id}.");
        }

        foreach (var question in quiz.Questions)
        {
            var existingQuestion = existingQuiz.Questions
            .SingleOrDefault(q => q.Id == question.Id);

            if(existingQuestion == null)
            {
                throw new ArgumentException($"Spørgsmål med Id {question.Id} findes ikke.");
            }

            if (question.Answers.Count != existingQuestion.Answers.Count)
            {
            throw new ArgumentException("Send alle eksisterende svarmuligheder ved redigering.");
            }

            foreach (var answer in question.Answers)
            {
                if(!existingQuestion.Answers.Any(a => a.Id == answer.Id))
                {
                    throw new ArgumentException($"Svar med Id {answer.Id} findes ikke.");
                }
            }

            if(question.Answers.Select(a => a.Id).Distinct().Count() != question.Answers.Count)
            {
                throw new ArgumentException($"Der er duplikerede svarmuligheder i spørgsmålet med Id {question.Id}.");
            }
        }

        existingQuiz.Title = quiz.Title;
        existingQuiz.IsActive = quiz.IsActive;
        existingQuiz.Difficulty = quiz.Difficulty;

        foreach (var question in quiz.Questions)
    {
        var existingQuestion = existingQuiz.Questions
            .Single(q => q.Id == question.Id);

        existingQuestion.Text = question.Text;
        existingQuestion.FactText = question.FactText;

        foreach (var answer in question.Answers)
        {
            var existingAnswer = existingQuestion.Answers
                .Single(a => a.Id == answer.Id);

            existingAnswer.Text = answer.Text;
            existingAnswer.IsCorrect = answer.IsCorrect;
        }
    }

        await _context.SaveChangesAsync();
        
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