using System.Net;
using System.Net.Http.Json;
using DevLog.Application.Decisions;
using DevLog.Application.Decisions.Commands.Create;
using DevLog.Domain.Enums;
using FluentAssertions;

namespace DevLog.IntegrationTests;

public class DecisionEndpointsTests(DevLogWebApplicationFactory factory)
    : IClassFixture<DevLogWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CreateDecisionCommand BuildCommand(string title = "Use SQLite", string project = "DevLog") =>
        new(title, "Need embedded DB", "Zero infra overhead", project, ["database", "sqlite"]);

    // ── POST ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task POST_decisions_Returns201WithBody()
    {
        var response = await _client.PostAsJsonAsync("/api/decisions", BuildCommand());

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<DecisionResponse>();
        body!.Title.Should().Be("Use SQLite");
        body.Status.Should().Be(DecisionStatus.Proposed);
        body.Tags.Should().Contain("database");
        response.Headers.Location!.ToString().Should().Contain("/api/decisions/");
    }

    [Fact]
    public async Task POST_decisions_InvalidBody_Returns400()
    {
        var invalid = new { Title = "", Context = "x", Rationale = "x", Project = "x", Tags = Array.Empty<string>() };

        var response = await _client.PostAsJsonAsync("/api/decisions", invalid);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ── GET by id ────────────────────────────────────────────────────────

    [Fact]
    public async Task GET_decisions_id_ExistingId_Returns200()
    {
        var created = await CreateDecisionAsync();

        var response = await _client.GetAsync($"/api/decisions/{created.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<DecisionResponse>();
        body!.Id.Should().Be(created.Id);
    }

    [Fact]
    public async Task GET_decisions_id_UnknownId_Returns404()
    {
        var response = await _client.GetAsync($"/api/decisions/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ── GET list ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GET_decisions_ReturnsAll()
    {
        await CreateDecisionAsync("Decision A", "ProjectX");
        await CreateDecisionAsync("Decision B", "ProjectX");

        var response = await _client.GetAsync("/api/decisions?project=ProjectX");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<DecisionResponse>>();
        body!.Count.Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task GET_decisions_FilterByStatus_ReturnsOnlyMatching()
    {
        await CreateDecisionAsync("Filter Test", "FilterProject");

        var response = await _client.GetAsync("/api/decisions?status=Proposed&project=FilterProject");
        var body = await response.Content.ReadFromJsonAsync<List<DecisionResponse>>();

        body!.Should().OnlyContain(d => d.Status == DecisionStatus.Proposed);
    }

    // ── PATCH status ──────────────────────────────────────────────────────

    [Fact]
    public async Task PATCH_status_ValidTransition_Returns200WithNewStatus()
    {
        var created = await CreateDecisionAsync();

        var response = await _client.PatchAsJsonAsync(
            $"/api/decisions/{created.Id}/status",
            new { NewStatus = DecisionStatus.Accepted, Reason = "approved" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<DecisionResponse>();
        body!.Status.Should().Be(DecisionStatus.Accepted);
    }

    [Fact]
    public async Task PATCH_status_InvalidTransition_Returns422()
    {
        var created = await CreateDecisionAsync();

        // Proposed → Deprecated is invalid
        var response = await _client.PatchAsJsonAsync(
            $"/api/decisions/{created.Id}/status",
            new { NewStatus = DecisionStatus.Deprecated, Reason = (string?)null });

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    // ── GET timeline ─────────────────────────────────────────────────────

    [Fact]
    public async Task GET_timeline_ExistingId_ReturnsStatusHistory()
    {
        var created = await CreateDecisionAsync();

        var response = await _client.GetAsync($"/api/decisions/{created.Id}/timeline");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<List<StatusChangeResponse>>();
        body!.Should().ContainSingle(s => s.Status == DecisionStatus.Proposed);
    }

    // ── helpers ───────────────────────────────────────────────────────────

    private async Task<DecisionResponse> CreateDecisionAsync(string title = "Test Decision", string project = "TestProject")
    {
        var response = await _client.PostAsJsonAsync("/api/decisions", BuildCommand(title, project));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<DecisionResponse>())!;
    }
}
