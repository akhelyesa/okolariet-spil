using OttoOdder.Web.ApiClients;
using OttoOdder.Web.ApiClients.DTO.QuizDto;
using OttoOdder.Web.Components.Features.PlayQuiz.Models;

namespace OttoOdder.Web.Components.Features.PlayQuiz;

public class PlayQuizService : IPlayQuizService
{
    private readonly ContentApiClient _contentApi;

    public PlayQuizService(ContentApiClient contentApi)
    {
        _contentApi = contentApi;
    }

    public async Task<List<QuizDetail>> GetAllAsync()
    {
        var quizzes = await _contentApi.GetAllAsync();

        return quizzes
            .Select(q => new QuizDetail
            {
                Id = q.Id,
                Title = q.Title,
                Questions = []
            })
            .ToList();
    }

    public async Task<QuizDetail?> GetByIdAsync(Guid id)
    {
        var quiz = await _contentApi.GetByIdAsync(id);
        return quiz is null ? null : MapToQuizDetail(quiz);
    }

    private static QuizDetail MapToQuizDetail(QuizResponseDto quiz)
    {
        return new QuizDetail
        {
            Id = quiz.Id,
            Title = quiz.Title,
            Questions = quiz.Questions.Select(MapToQuestionDetail).ToList()
        };
    }

    private static QuestionDetail MapToQuestionDetail(QuestionResponseDto question)
    {
        return new QuestionDetail
        {
            Id = question.Id,
            Text = question.Text,
            FactText = question.FactText,
            Answers = question.Answers.Select(MapToAnswerOption).ToList()
        };
    }

    private static AnswerOption MapToAnswerOption(AnswerResponseDto answer)
    {
        return new AnswerOption
        {
            Id = answer.Id,
            Text = answer.Text,
            IsCorrect = answer.IsCorrect
        };
    }
}