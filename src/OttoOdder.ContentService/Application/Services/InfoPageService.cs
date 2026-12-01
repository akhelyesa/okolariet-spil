using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Application.Services;

public class InfoPageService
{
    private readonly IInfoPageRepository _infoPageRepository;
    private readonly IQuizRepository _quizRepository;

    public InfoPageService(
        IInfoPageRepository infoPageRepository,
        IQuizRepository quizRepository)
    {
        _infoPageRepository = infoPageRepository;
        _quizRepository = quizRepository;
    }

    public Task<List<InfoPage>> GetAllAsync()
    {
        return _infoPageRepository.GetAllAsync();
    }

    public Task<InfoPage?> GetByIdAsync(Guid id)
    {
        return _infoPageRepository.GetByIdAsync(id);
    }

    public async Task<InfoPage> CreateAsync(InfoPage infoPage)
    {
        Trim(infoPage);
        await ValidateAsync(infoPage);

        await _infoPageRepository.AddAsync(infoPage);
        return infoPage;
    }

    public async Task UpdateAsync(InfoPage infoPage)
    {
        Trim(infoPage);
        await ValidateAsync(infoPage);

        await _infoPageRepository.UpdateAsync(infoPage);
    }

    public Task DeleteAsync(Guid id)
    {
        return _infoPageRepository.DeleteAsync(id);
    }

    // Fjerner mellemrum i enderne, så "  Titel  " bliver gemt som "Titel".
    private static void Trim(InfoPage infoPage)
    {
        infoPage.Title = infoPage.Title.Trim();
        infoPage.Text = infoPage.Text.Trim();
        infoPage.ImageUrl = infoPage.ImageUrl.Trim();
        infoPage.ButtonText = infoPage.ButtonText.Trim();
    }

    private async Task ValidateAsync(InfoPage infoPage)
    {
        if (string.IsNullOrWhiteSpace(infoPage.Title) || infoPage.Title.Length > 150)
        {
            throw new ArgumentException("Titlen skal være mellem 1 og 150 tegn.");
        }

        // Tomt billedfelt er tilladt. Et udfyldt felt skal være et http- eller https-link.
        // TryCreate tjekker, om teksten er et rigtigt link, uden at kaste en fejl.
        // Absolute betyder, at linket skal starte med http eller https 
        // out imageUri får det færdige link, hvis teksten kunne læses.
        if (!string.IsNullOrWhiteSpace(infoPage.ImageUrl))
        {
            var linkIsValid = Uri.TryCreate(infoPage.ImageUrl, UriKind.Absolute, out var imageUri)
                && (imageUri.Scheme == Uri.UriSchemeHttp
                    || imageUri.Scheme == Uri.UriSchemeHttps);

            if (!linkIsValid)
            {
                throw new ArgumentException("Billedlinket skal være et http- eller https-link.");
            }
        }

        var hasButtonText = !string.IsNullOrWhiteSpace(infoPage.ButtonText);
        var hasQuiz = infoPage.QuizId is not null && infoPage.QuizId != Guid.Empty;

        // Knappen består af begge dele: en tekst og en quiz.
        if (hasButtonText != hasQuiz)
        {
            throw new ArgumentException("Knappen skal have både en tekst og en quiz.");
        }

        if (!hasQuiz)
        {
            infoPage.QuizId = null;
            return;
        }

        var quiz = await _quizRepository.GetByIdAsync(infoPage.QuizId!.Value);

        if (quiz is null)
        {
            throw new ArgumentException("Quizzen findes ikke.");
        }
    }
}