using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Files.Commands.SaveChanges;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.DTOs.Files;
using StepByStepCoding.Options;
using StepByStepCoding.Persistence;

namespace StepByStepCoding.Hubs;

[Authorize]
public sealed class AppHub(
    IUnitOfWork<ApplicationDbContext> unitOfWork,
    CommitActions actions,
    IMediator mediator,
    IOptions<CorsSettings> cors,
    IAcademicAccess access,
    ILectureFileRepository files) : Hub<IAppClient>
{
    public const string Route = "/hubs/app";

    public override async Task OnConnectedAsync()
    {
        if (!Guid.TryParse(Context.User?.FindFirstValue(ClaimTypes.NameIdentifier), out _))
        {
            Context.Abort();
            throw new HubException("A valid authenticated user is required.");
        }

        var origin = Context.GetHttpContext()?.Request.Headers.Origin.ToString();
        var origins = cors.Value.AllowedOrigins;

        if (!string.IsNullOrEmpty(origin)
            && !origins.Contains(origin, StringComparer.OrdinalIgnoreCase))
        {
            Context.Abort();
            throw new HubException("This origin is not allowed.");
        }

        await base.OnConnectedAsync();
    }

    public async Task JoinFile(Guid fileId)
    {
        _ = await files.GetVisibleVersionAsync(fileId, access.CurrentScope(), Context.ConnectionAborted)
            ?? throw new NotFoundException("File was not found.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GetFileGroupName(fileId), Context.ConnectionAborted);
    }

    public Task LeaveFile(Guid fileId)
    {
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, GetFileGroupName(fileId), Context.ConnectionAborted);
    }

    public async Task SaveChanges(Guid fileId, SaveChangesDTO request)
    {
        if (request is null)
            throw new HubException("A change batch is required.");

        var changes = await mediator.Send(new SaveChangesCommand
        {
            FileId = fileId,
            FileName = request.FileName,
            Language = request.Language,
            BatchId = request.BatchId,
            BaseRevision = request.BaseRevision,
            ChangeSets = request.ChangeSets
        }, Context.ConnectionAborted);

        // A hub invocation runs outside MVC. Save the batch before broadcasting its revision.
        await unitOfWork.CommitAsync(Context.ConnectionAborted);
        await actions.RunAsync();

        await Groups.AddToGroupAsync(Context.ConnectionId, GetFileGroupName(fileId), Context.ConnectionAborted);
        // Include the sender so all sessions receive the committed revision.
        await Clients.Group(GetFileGroupName(fileId)).UpdateCode(changes);
    }

    private string GetFileGroupName(Guid id) => $"file:{id:N}";
}
