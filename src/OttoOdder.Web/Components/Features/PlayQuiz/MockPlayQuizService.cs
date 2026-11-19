using OttoOdder.Web.Components.Features.PlayQuiz.Models;

namespace OttoOdder.Web.Components.Features.PlayQuiz;

public class MockPlayQuizService : IPlayQuizService
{
    public static readonly Guid AffaldssorteringId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid GenbrugId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public Task<List<QuizDetail>> GetAllAsync()
    {
        return Task.FromResult(GetQuizzes());
    }

    public Task<QuizDetail?> GetByIdAsync(Guid id)
    {
        var quiz = GetQuizzes().FirstOrDefault(q => q.Id == id);
        return Task.FromResult(quiz);
    }

    private static List<QuizDetail> GetQuizzes()
    {
        return
        [
            new QuizDetail
            {
                Id = AffaldssorteringId,
                Title = "Affaldssortering",
                Description = "Find ud af, hvad der hører hvor",
                Questions =
                [
                    new QuestionDetail
                    {
                        Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                        Text = "Hvor smider du en brugt pizzabakke med madrester?",
                        FactText = "Pizzabakker med madrester hører til restaffald, fordi maden gør papir/pap svært at genanvende.",
                        Answers =
                        [
                            new AnswerOption
                            {
                                Id = Guid.Parse("a1111111-1111-1111-1111-111111111111"),
                                Text = "Pap",
                                IsCorrect = false
                            },
                            new AnswerOption
                            {
                                Id = Guid.Parse("a2222222-2222-2222-2222-222222222222"),
                                Text = "Restaffald",
                                IsCorrect = true
                            },
                            new AnswerOption
                            {
                                Id = Guid.Parse("a3333333-3333-3333-3333-333333333333"),
                                Text = "Madaffald",
                                IsCorrect = false
                            }
                        ]
                    },
                    new QuestionDetail
                    {
                        Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                        Text = "Hvor hører en tom dåse hen?",
                        FactText = "Metaldåser kan genanvendes igen og igen, når de sorteres som metal.",
                        Answers =
                        [
                            new AnswerOption
                            {
                                Id = Guid.Parse("b1111111-1111-1111-1111-111111111111"),
                                Text = "Metal",
                                IsCorrect = true
                            },
                            new AnswerOption
                            {
                                Id = Guid.Parse("b2222222-2222-2222-2222-222222222222"),
                                Text = "Restaffald",
                                IsCorrect = false
                            },
                            new AnswerOption
                            {
                                Id = Guid.Parse("b3333333-3333-3333-3333-333333333333"),
                                Text = "Glas",
                                IsCorrect = false
                            },
                            new AnswerOption
                            {
                                Id = Guid.Parse("b4444444-4444-4444-4444-444444444444"),
                                Text = "Plast",
                                IsCorrect = false
                            }
                        ]
                    }
                ]
            },
            new QuizDetail
            {
                Id = GenbrugId,
                Title = "Genbrug",
                Description = "Giv tingene et nyt liv",
                Questions =
                [
                    new QuestionDetail
                    {
                        Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                        Text = "Hvad betyder genbrug?",
                        FactText = "Genbrug er, når en ting bruges igen i samme form, fx tøj videre til en anden.",
                        Answers =
                        [
                            new AnswerOption
                            {
                                Id = Guid.Parse("c1111111-1111-1111-1111-111111111111"),
                                Text = "At smide ting ud",
                                IsCorrect = false
                            },
                            new AnswerOption
                            {
                                Id = Guid.Parse("c2222222-2222-2222-2222-222222222222"),
                                Text = "At bruge ting igen",
                                IsCorrect = true
                            },
                            new AnswerOption
                            {
                                Id = Guid.Parse("c3333333-3333-3333-3333-333333333333"),
                                Text = "At brænde affald",
                                IsCorrect = false
                            }
                        ]
                    }
                ]
            }
        ];
    }
}