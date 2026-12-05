using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using OttoOdder.ContentService.API.Controllers;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class WasteHierarchyControllerTests
{
    // opret, tjek id'er, og at update rammer det rigtige.
    [Fact]
    public async Task Create_TwoNewLevels_AssignsDistinctIdsAndCanBeUpdated()
    {
        var repository = Substitute.For<IWasteHierarchyRepository>();
        WasteHierarchy? saved = null;
        repository.GetAllAsync().Returns([]);
        repository.AddAsync(Arg.Do<WasteHierarchy>(hierarchy => saved = hierarchy))
            .Returns(Task.CompletedTask);
        repository.UpdateAsync(Arg.Any<WasteHierarchy>()).Returns(Task.CompletedTask);

        var controller = new WasteHierarchyController(new WasteHierarchyService(repository));
        var dto = new SaveWasteHierarchyDto
        {
            Title = "Giv tingene en chance mere",
            IntroText = "Tryk på et trin. Otto viser dig, hvordan vi passer på ressourcerne.",
            Levels = [NewLevel("Forebyggelse"), NewLevel("Genanvendelse")]
        };

        Assert.IsType<CreatedAtActionResult>(await controller.Create(dto));
        Assert.NotNull(saved);
        Assert.Equal(2, saved.Levels.Select(level => level.Id).Distinct().Count());
        Assert.All(saved.Levels, level =>
        {
            Assert.NotEqual(Guid.Empty, level.Id);
            Assert.Equal(saved.Id, level.WasteHierarchyId);
        });

        var update = new SaveWasteHierarchyDto
        {
            Title = "Affaldshierarkiet",
            IntroText = saved.IntroText,
            Levels = saved.Levels.Select(level => new SaveWasteHierarchyLevelDto
            {
                Id = level.Id,
                Title = level.Title,
                SubTitleText = level.SubTitleText,
                Text = level.Text,
                Example = level.Example
            }).ToList()
        };

        Assert.IsType<NoContentResult>(await controller.Update(saved.Id, update));
        await repository.Received(1).UpdateAsync(Arg.Is<WasteHierarchy>(hierarchy =>
            hierarchy.Id == saved.Id &&
            hierarchy.Title == "Affaldshierarkiet" &&
            hierarchy.Levels.Select(level => level.Id)
                .SequenceEqual(saved.Levels.Select(level => level.Id))));
    }

    // Der må kun ligge ét hierarki i systemet
    [Fact]
    public async Task Create_WhenOneAlreadyExists_ReturnsBadRequest()
    {
        var repository = Substitute.For<IWasteHierarchyRepository>();
        repository.GetAllAsync().Returns([new WasteHierarchy("Findes allerede", "Tekst")]);
        var controller = new WasteHierarchyController(new WasteHierarchyService(repository));

        var result = await controller.Create(new SaveWasteHierarchyDto
        {
            Title = "Nyt hierarki",
            IntroText = "En intro",
            Levels = [NewLevel("Forebyggelse")]
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Der findes allerede et affaldshierarki.", badRequest.Value);
    }

    private static SaveWasteHierarchyLevelDto NewLevel(string title) => new()
    {
        Title = title,
        SubTitleText = "Tekst i bjælken",
        Text = "Otto forklarer trinnet.",
        Example = "Et konkret eksempel."
    };
}
