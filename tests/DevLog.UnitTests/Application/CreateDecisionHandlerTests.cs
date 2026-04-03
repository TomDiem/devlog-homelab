using DevLog.Application.Decisions;
using DevLog.Application.Decisions.Commands.Create;
using DevLog.Domain.Entities;
using DevLog.Domain.Enums;
using DevLog.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace DevLog.UnitTests.Application;

public class CreateDecisionHandlerTests
{
    private readonly IDecisionRepository _repo = Substitute.For<IDecisionRepository>();
    private readonly CreateDecisionHandler _handler;

    public CreateDecisionHandlerTests()
    {
        _handler = new CreateDecisionHandler(_repo);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsDecisionResponse()
    {
        var command = new CreateDecisionCommand(
            "Use SQLite",
            "Need embedded DB for dev",
            "Zero infra, instant setup",
            "DevLog",
            ["database"]);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Title.Should().Be("Use SQLite");
        result.Project.Should().Be("DevLog");
        result.Status.Should().Be(DecisionStatus.Proposed);
        result.Tags.Should().Contain("database");
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Handle_ValidCommand_CallsRepositoryAddAsync()
    {
        var command = new CreateDecisionCommand("T", "C", "R", "P", []);

        await _handler.Handle(command, CancellationToken.None);

        await _repo.Received(1).AddAsync(Arg.Any<Decision>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ValidCommand_StatusHistoryHasProposedEntry()
    {
        var command = new CreateDecisionCommand("T", "C", "R", "P", []);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.StatusHistory.Should().ContainSingle(s => s.Status == DecisionStatus.Proposed);
    }
}
