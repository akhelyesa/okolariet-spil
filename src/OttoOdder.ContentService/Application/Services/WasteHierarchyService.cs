using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Application.Services;

public class WasteHierarchyService
{
    private readonly IWasteHierarchyRepository _wasteHierarchyRepository;

    public WasteHierarchyService(IWasteHierarchyRepository wasteHierarchyRepository)
    {
        _wasteHierarchyRepository = wasteHierarchyRepository;
    }

    public async Task<List<WasteHierarchy>> GetAllAsync()
    {
        var pages = await _wasteHierarchyRepository.GetAllAsync();

        foreach (var page in pages)
        {
            page.Levels = page.Levels
                .OrderBy(level => level.StepNumber)
                .ToList();
        }

        return pages;
    }

    public async Task<WasteHierarchy?> GetByIdAsync(Guid id)
    {
        var hierarchy = await _wasteHierarchyRepository.GetByIdAsync(id);

        if (hierarchy is not null)
        {
            hierarchy.Levels = hierarchy.Levels
                .OrderBy(level => level.StepNumber)
                .ToList();
        }

        return hierarchy;
    }

    public async Task<WasteHierarchy> CreateAsync(WasteHierarchy hierarchy)
    {
        Trim(hierarchy);
        Validate(hierarchy);

        var existing = await _wasteHierarchyRepository.GetAllAsync();
        if (existing.Count > 0)
        {
            throw new ArgumentException("Der findes allerede et affaldshierarki.");
        }

        await _wasteHierarchyRepository.AddAsync(hierarchy);
        return hierarchy;
    }

    public async Task UpdateAsync(WasteHierarchy hierarchy)
    {
        Trim(hierarchy);
        Validate(hierarchy);

        await _wasteHierarchyRepository.UpdateAsync(hierarchy);
    }

    private static void Trim(WasteHierarchy hierarchy)
    {
        hierarchy.Title = hierarchy.Title.Trim();
        hierarchy.IntroText = hierarchy.IntroText.Trim();

        foreach (var level in hierarchy.Levels)
        {
            level.Title = level.Title.Trim();
            level.SubTitleText = level.SubTitleText.Trim();
            level.Text = level.Text.Trim();
            level.Example = level.Example.Trim();
        }
    }

    private static void Validate(WasteHierarchy hierarchy)
    {
        RequireTitle(hierarchy.Title, "Titlen");
        RequireText(hierarchy.IntroText, "Introteksten");

        if (hierarchy.Levels.Count == 0)
        {
            throw new ArgumentException("Affaldshierarkiet skal have mindst ét trin.");
        }

        if (hierarchy.Levels.Count > 5)
        {
            throw new ArgumentException("Affaldshierarkiet må højst have fem trin.");
        }

        for (var index = 0; index < hierarchy.Levels.Count; index++)
        {
            var level = hierarchy.Levels[index];
            var step = index + 1;

            RequireTitle(level.Title, $"Titlen på trin {step}");
            RequireTitle(level.SubTitleText, $"Teksten i bjælken på trin {step}");
            RequireText(level.Text, $"Teksten på trin {step}");
            RequireText(level.Example, $"Eksemplet på trin {step}");
        }
    }

    private static void RequireTitle(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 150)
        {
            throw new ArgumentException($"{name} skal være mellem 1 og 150 tegn.");
        }
    }

    private static void RequireText(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{name} må ikke være tom.");
        }
    }
}