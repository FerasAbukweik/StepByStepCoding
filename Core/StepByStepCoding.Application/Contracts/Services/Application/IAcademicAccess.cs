using StepByStepCoding.Application.Models;

namespace StepByStepCoding.Application.Contracts.Services.Application;

public interface IAcademicAccess
{
    AcademicReadScope CurrentScope();

    void RequireCurrentStudent(Guid studentId);
}
