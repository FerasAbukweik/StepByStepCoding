using StepByStepCoding.Application.Enums;

namespace StepByStepCoding.Application.Models;

public sealed record AcademicReadScope(Guid UserId, UserRole Role, Guid WorkspaceFileId);
