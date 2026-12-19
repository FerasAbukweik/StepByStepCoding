using StepByStepCoding.Application.DTOs.Realtime;

namespace StepByStepCoding.Application.Contracts.Services.Api;

public interface ISignalRService
{
    Task ReceiveNotification(Guid userId, NotificationDTO notification);
    Task UpdateCode(CodeChangesDTO changes);
    Task FileDeleted(Guid lectureId, Guid fileId);
    Task LectureEnded(Guid lectureId, Guid fileId);
}
