using DevLog.Application.Decisions.Commands.UpdateStatus;
using DevLog.Domain.Entities;
using DevLog.Domain.Enums;
using DevLog.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace DevLog.UnitTests.Application;

public class UpdateStatusHandlerTests
{
    private readonly IDecisionRepository _repo = Substitute.For<IDecisionRepository>();
    private readonly UpdateStatusHandler _handler;

    public UpdateStatusHandlerTests()
    {
        _handler = new UpdateStatusHandler(_repo);
    }

    private static Decision BuildProposedDecision()
    {
        return Decision.Create("T", "C", "R", "P", []);
    }

    [Fact]
    public async Task Handle_ValidTransition_ReturnsUpdatedResponse()
    {
        var decision = BuildProposedDecision();
        _repo.GetByIdAsync(decision.Id, Arg.Any<CancellationToken>()).Returns(decision);

        var result = await _handler.Handle(
            new UpdateStatusCommand(decision.Id, DecisionStatus.Accepted, "approved"),
            CancellationToken.None);

        result.Status.Should().Be(DecisionStatus.Accepted);
        result.StatusHistory.Should().Contain(s => s.Status == DecisionStatus.Accepted && s.Reason == "approved");
    }

    [Fact]
    public async Task Handle_ValidTransition_CallsUpdateAsync()
    {
        var decision = BuildProposedDecision();
        _repo.GetByIdAsync(decision.Id, Arg.Any<CancellationToken>()).Returns(decision);

        await _handler.Handle(
            new UpdateStatusCommand(decision.Id, DecisionStatus.Accepted, null),
            CancellationToken.None);

        await _repo.Received(1).UpdateAsync(decision, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DecisionNotFound_ThrowsKeyNotFoundException()
    {
        _repo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Decision?)null);

        var act = () => _handler.Handle(
            new UpdateStatusCommand(Guid.NewGuid(), DecisionStatus.Accepted, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_InvalidTransition_ThrowsInvalidOperationException()
    {
        var decision = BuildProposedDecision();
        _repo.GetByIdAsync(decision.Id, Arg.Any<CancellationToken>()).Returns(decision);

        // Proposed → Deprecated is invalid
        var act = () => _handler.Handle(
            new UpdateStatusCommand(decision.Id, DecisionStatus.Deprecated, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Cannot transition*");
    }
}
