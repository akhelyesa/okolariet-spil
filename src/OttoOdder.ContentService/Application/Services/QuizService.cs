using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Application.Services;

public class QuizService
{
    private readonly IQuizRepository _quizRepository;

    public QuizService(IQuizRepository quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public Task<List<Quiz>> GetAllAsync()
    {
        return _quizRepository.GetAllAsync();
    }

    public Task<Quiz?> GetByIdAsync(Guid id)
    {
        return _quizRepository.GetByIdAsync(id);
    }

    public async Task<Quiz> CreateAsync(Quiz quiz)
    {
        Validate(quiz);

        quiz.Title = quiz.Title.Trim(); // Trim whitespace from the title
        await _quizRepository.AddAsync(quiz);
        return quiz;
    }

    public async Task UpdateAsync(Quiz quiz)
    {
        Validate(quiz);

        quiz.Title = quiz.Title.Trim(); // Trim whitespace from the title
        await _quizRepository.UpdateAsync(quiz);
    }

    public async Task DeleteAsync(Guid id)
    {

        await _quizRepository.DeleteAsync(id);
    }

    private void Validate(Quiz quiz)
    {
        if(string.IsNullOrWhiteSpace(quiz.Title) || quiz.Title.Length > 150)
        {
            throw new ArgumentException("Titlen skal være mellem 1 og 150 tegn."); // Kaster en undtagelse, hvis titlen er tom eller længere end 150 tegn.
        }

        if (!Enum.IsDefined(quiz.Difficulty))
        {
            throw new ArgumentException("Ugyldigt sværhedsgrad."); // Kaster en undtagelse, hvis sværhedsgraden ikke er defineret i DifficultyLevel enum.
        }

        if(quiz.IsActive && quiz.Questions.Count == 0)
        {
            throw new ArgumentException("En aktiv quiz skal have mindst ét spørgsmål."); // Kaster en undtagelse, hvis quizzen er aktiv, men ikke har nogen spørgsmål.
        }

        foreach (var question in quiz.Questions)
        {
            if(string.IsNullOrWhiteSpace(question.Text))
            {
                throw new ArgumentException("Spørgsmålsteksten må ikke være tom."); // Kaster en undtagelse, hvis spørgsmålet er tomt.
            }

            if(string.IsNullOrWhiteSpace(question.FactText))
            {
                throw new ArgumentException("Faktateksten må ikke være tom."); // Kaster en undtagelse, hvis faktateksten er tom.
            }

            if(question.Answers.Count < 2 || question.Answers.Count > 4)
            {
                throw new ArgumentException("Et spørgsmål skal have mellem 2 og 4 svarmuligheder."); // Kaster en undtagelse, hvis spørgsmålet har mindre end to eller mere end fire svarmuligheder.
            }

            foreach (var answer in question.Answers)
            {
                if(string.IsNullOrWhiteSpace(answer.Text))
                {
                    throw new ArgumentException("Svarteksten må ikke være tom."); // Kaster en undtagelse, hvis svaret er tomt.
                }
            }

            var correctAnswersCount = question.Answers.Count(a => a.IsCorrect);

            if(correctAnswersCount != 1)
            {
                throw new ArgumentException("Et spørgsmål skal have præcis ét korrekt svar."); // Kaster en undtagelse, hvis spørgsmålet ikke har præcis ét korrekt svar.
            }   

        }
        
    }

}
