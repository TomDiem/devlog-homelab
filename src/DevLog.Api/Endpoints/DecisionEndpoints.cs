using DevLog.Application.Decisions.Commands.Create;
using DevLog.Application.Decisions.Commands.UpdateStatus;
using DevLog.Application.Decisions.Queries.GetById;
using DevLog.Application.Decisions.Queries.List;
using DevLog.Domain.Enums;
using MediatR;

namespace DevLog.Api.Endpoints;

public static class DecisionEndpoints
{
    public static void MapDecisionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/decisions").WithTags("Decisions");

        group.MapPost("/", async (CreateDecisionCommand command, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return Results.CreatedAtRoute("GetDecision", new { id = result.Id }, result);
        })
        .WithName("CreateDecision")
        ;

        group.MapGet("/", async (
            ISender sender,
            CancellationToken ct,
            DecisionStatus? status = null,
            string? tag = null,
            string? project = null) =>
        {
            var result = await sender.Send(new ListDecisionsQuery(status, tag, project), ct);
            return Results.Ok(result);
        })
        .WithName("ListDecisions")
        ;

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetDecisionQuery(id), ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetDecision")
        ;

        group.MapPatch("/{id:guid}/status", async (
            Guid id,
            UpdateStatusRequest body,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new UpdateStatusCommand(id, body.NewStatus, body.Reason), ct);
            return Results.Ok(result);
        })
        .WithName("UpdateDecisionStatus")
        ;

        group.MapGet("/{id:guid}/timeline", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var decision = await sender.Send(new GetDecisionQuery(id), ct);
            return decision is null ? Results.NotFound() : Results.Ok(decision.StatusHistory);
        })
        .WithName("GetDecisionTimeline")
        ;
    }
}

public record UpdateStatusRequest(DecisionStatus NewStatus, string? Reason);
