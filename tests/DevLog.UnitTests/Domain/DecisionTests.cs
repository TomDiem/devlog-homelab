using DevLog.Domain.Entities;
using DevLog.Domain.Enums;
using FluentAssertions;

namespace DevLog.UnitTests.Domain;

public class DecisionTests
{
    private static Decision BuildDecision() =>
        Decision.Create("Use PostgreSQL", "Need persistent storage", "Scales well", "Trivel", ["database", "infra"]);

    [Fact]
    public void Create_SetsInitialValues()
    {
        var d = BuildDecision();

        d.Title.Should().Be("Use PostgreSQL");
        d.Status.Should().Be(DecisionStatus.Proposed);
        d.Tags.Should().BeEquivalentTo(["database", "infra"]);
        d.StatusHistory.Should().ContainSingle(s => s.Status == DecisionStatus.Proposed);
        d.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void Create_NormalizesTagsToLowercase()
    {
        var d = Decision.Create("T", "C", "R", "P", ["  DATABASE  ", "INFRA"]);
        d.Tags.Should().BeEquivalentTo(["database", "infra"]);
    }

    [Theory]
    [InlineData(DecisionStatus.Proposed, DecisionStatus.Accepted)]
    [InlineData(DecisionStatus.Accepted, DecisionStatus.Deprecated)]
    [InlineData(DecisionStatus.Accepted, DecisionStatus.Superseded)]
    public void TransitionTo_ValidTransition_Succeeds(DecisionStatus from, DecisionStatus to)
    {
        var d = BuildDecision();
        if (from != DecisionStatus.Proposed)
            d.TransitionTo(DecisionStatus.Accepted);

        var result = d.TransitionTo(to, "reason");

        result.IsSuccess.Should().BeTrue();
        d.Status.Should().Be(to);
        d.StatusHistory.Should().Contain(s => s.Status == to && s.Reason == "reason");
    }

    [Theory]
    [InlineData(DecisionStatus.Proposed, DecisionStatus.Deprecated)]
    [InlineData(DecisionStatus.Proposed, DecisionStatus.Superseded)]
    [InlineData(DecisionStatus.Deprecated, DecisionStatus.Accepted)]
    [InlineData(DecisionStatus.Superseded, DecisionStatus.Accepted)]
    public void TransitionTo_InvalidTransition_Fails(DecisionStatus from, DecisionStatus to)
    {
        var d = BuildDecision();
        if (from == DecisionStatus.Deprecated)
        {
            d.TransitionTo(DecisionStatus.Accepted);
            d.TransitionTo(DecisionStatus.Deprecated);
        }
        else if (from == DecisionStatus.Superseded)
        {
            d.TransitionTo(DecisionStatus.Accepted);
            d.TransitionTo(DecisionStatus.Superseded);
        }

        var result = d.TransitionTo(to);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotBeNullOrEmpty();
        d.Status.Should().Be(from);
    }

    [Fact]
    public void TransitionTo_AddsEntryToStatusHistory()
    {
        var d = BuildDecision();

        d.TransitionTo(DecisionStatus.Accepted, "approved by team");

        d.StatusHistory.Should().HaveCount(2);
        d.StatusHistory.Last().Status.Should().Be(DecisionStatus.Accepted);
        d.StatusHistory.Last().Reason.Should().Be("approved by team");
    }

    [Fact]
    public void MarkSupersededBy_SetsSupersededByIdAndTransitions()
    {
        var d = BuildDecision();
        d.TransitionTo(DecisionStatus.Accepted);
        var newId = Guid.NewGuid();

        d.MarkSupersededBy(newId);

        d.Status.Should().Be(DecisionStatus.Superseded);
        d.SupersededById.Should().Be(newId);
    }

    [Fact]
    public void TerminalState_Deprecated_CannotTransition()
    {
        var d = BuildDecision();
        d.TransitionTo(DecisionStatus.Accepted);
        d.TransitionTo(DecisionStatus.Deprecated);

        var result = d.TransitionTo(DecisionStatus.Accepted);

        result.IsFailure.Should().BeTrue();
    }
}
