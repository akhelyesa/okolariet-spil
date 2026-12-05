using NSubstitute;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class WasteHierarchyServiceTests
{
    // Admin kan komme til at sende mellemrum med. De skal ikke gemmes.
    [Fact]
    public async Task CreateAsync_TrimsTextsAndAddsHierarchy()
    {
        var repository = Substitute.For<IWasteHierarchyRepository>();
        repository.GetAllAsync().Returns([]);
        WasteHierarchy? saved = null;
        repository.AddAsync(Arg.Do<WasteHierarchy>(hierarchy => saved = hierarchy))
            .Returns(Task.CompletedTask);

        var service = new WasteHierarchyService(repository);
        var hierarchy = NewHierarchy("  Giv tingene en chance mere  ", "  Tryk på et trin.  ");
        hierarchy.Levels.Add(NewLevel(hierarchy.Id, "  Forebyggelse  "));

        await service.CreateAsync(hierarchy);

        Assert.NotNull(saved);
        Assert.Equal("Giv tingene en chance mere", saved.Title);
        Assert.Equal("Tryk på et trin.", saved.IntroText);
        Assert.Equal("Forebyggelse", saved.Levels[0].Title);
        await repository.Received(1).AddAsync(hierarchy);
    }

    [Fact]
    public async Task CreateAsync_WhenOneAlreadyExists_Throws()
    {
        var repository = Substitute.For<IWasteHierarchyRepository>();
        repository.GetAllAsync().Returns([new WasteHierarchy("Findes allerede", "Tekst")]);
        var service = new WasteHierarchyService(repository);
        var hierarchy = NewHierarchy("Nyt", "Intro");
        hierarchy.Levels.Add(NewLevel(hierarchy.Id, "Forebyggelse"));

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(hierarchy));
        Assert.Equal("Der findes allerede et affaldshierarki.", ex.Message);
        await repository.DidNotReceive().AddAsync(Arg.Any<WasteHierarchy>());
    }

    [Fact]
    public async Task CreateAsync_WithoutLevels_Throws()
    {
        var repository = Substitute.For<IWasteHierarchyRepository>();
        var service = new WasteHierarchyService(repository);
        var hierarchy = NewHierarchy("Titel", "Intro");

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(hierarchy));
        Assert.Equal("Affaldshierarkiet skal have mindst ét trin.", ex.Message);
    }

    // Pyramiden er max 5 trin
    [Fact]
    public async Task CreateAsync_WithMoreThanFiveLevels_Throws()
    {
        var repository = Substitute.For<IWasteHierarchyRepository>();
        var service = new WasteHierarchyService(repository);
        var hierarchy = NewHierarchy("Titel", "Intro");
        for (var i = 0; i < 6; i++)
        {
            hierarchy.Levels.Add(NewLevel(hierarchy.Id, $"Trin {i + 1}"));
        }

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(hierarchy));
        Assert.Equal("Affaldshierarkiet må højst have fem trin.", ex.Message);
    }

    // Repo kan levere trin i vilkårlig rækkefølge. Play-siden skal have dem oppefra og ned.
    [Fact]
    public async Task GetAllAsync_OrdersLevelsByStepNumber()
    {
        var hierarchy = NewHierarchy("Titel", "Intro");
        hierarchy.Levels.Add(NewLevel(hierarchy.Id, "Nederst", stepNumber: 2));
        hierarchy.Levels.Add(NewLevel(hierarchy.Id, "Øverst", stepNumber: 1));

        var repository = Substitute.For<IWasteHierarchyRepository>();
        repository.GetAllAsync().Returns([hierarchy]);
        var service = new WasteHierarchyService(repository);

        var pages = await service.GetAllAsync();

        Assert.Equal(["Øverst", "Nederst"], pages[0].Levels.Select(level => level.Title));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_EmptyTitle_Throws(string title)
    {
        var repository = Substitute.For<IWasteHierarchyRepository>();
        var service = new WasteHierarchyService(repository);
        var hierarchy = NewHierarchy(title, "Intro");
        hierarchy.Levels.Add(NewLevel(hierarchy.Id, "Forebyggelse"));

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(hierarchy));
        Assert.Equal("Titlen skal være mellem 1 og 150 tegn.", ex.Message);
    }

    private static WasteHierarchy NewHierarchy(string title, string introText)
        => new(title, introText);

    private static WasteHierarchyLevel NewLevel(Guid hierarchyId, string title, int stepNumber = 1)
        => new(hierarchyId, stepNumber, title, "Tekst i bjælken", "Otto forklarer trinnet.", "Et konkret eksempel.");
}