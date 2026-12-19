using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;

namespace StepByStepCoding.Persistence.ExtensionMethods;

public static class AcademicQueryExtensions
{
    public static IQueryable<WorkspaceFile> VisibleTo(this IQueryable<WorkspaceFile> query, AcademicReadScope scope)
        => query.Where(file => file.UserId == scope.UserId);

    public static IQueryable<Course> VisibleTo(this IQueryable<Course> query, AcademicReadScope scope, IQueryable<Section> sections)
    {
        if (scope.Role == UserRole.Admin)
            return query;

        var visibleSections = sections.VisibleTo(scope);

        return query.Where(course => visibleSections.Any(section => section.CourseId == course.Id));
    }

    public static IQueryable<Section> VisibleTo(this IQueryable<Section> query, AcademicReadScope scope, bool forManagement = false)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.InstructorId == scope.UserId),
            UserRole.Student when !forManagement => query.Where(entity =>
                entity.Enrollments.Any(enrollment =>
                    enrollment.StudentId == scope.UserId && enrollment.Status == EnrollmentStatus.Active)),
            _ => query.Where(_ => false)
        };
    }

    public static IQueryable<Enrollment> VisibleTo(this IQueryable<Enrollment> query, AcademicReadScope scope, bool forManagement = false)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.Section!.InstructorId == scope.UserId),
            UserRole.Student when !forManagement => query.Where(entity =>
                entity.StudentId == scope.UserId),
            _ => query.Where(_ => false)
        };
    }

    public static IQueryable<Lecture> VisibleTo(this IQueryable<Lecture> query, AcademicReadScope scope, bool forManagement = false)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.Section!.InstructorId == scope.UserId),
            UserRole.Student when !forManagement => query.Where(entity =>
                entity.Section!.Enrollments.Any(enrollment =>
                    enrollment.StudentId == scope.UserId && enrollment.Status == EnrollmentStatus.Active)),
            _ => query.Where(_ => false)
        };
    }

    public static IQueryable<LectureFile> VisibleTo(this IQueryable<LectureFile> query, AcademicReadScope scope, bool forManagement = false)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.Lecture!.Section!.InstructorId == scope.UserId),
            UserRole.Student when !forManagement => query.Where(entity =>
                (entity.Lecture!.Status == LectureStatus.Live || entity.Lecture.Status == LectureStatus.Ended) &&
                entity.Lecture!.Section!.Enrollments.Any(enrollment =>
                    enrollment.StudentId == scope.UserId && enrollment.Status == EnrollmentStatus.Active)),
            _ => query.Where(_ => false)
        };
    }

    public static IQueryable<Exam> VisibleTo(this IQueryable<Exam> query, AcademicReadScope scope, bool forManagement = false)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.Section!.InstructorId == scope.UserId),
            UserRole.Student when !forManagement => query.Where(entity =>
                entity.Status != ExamStatus.Draft &&
                entity.Section!.Enrollments.Any(enrollment =>
                    enrollment.StudentId == scope.UserId && enrollment.Status == EnrollmentStatus.Active)),
            _ => query.Where(_ => false)
        };
    }

    public static IQueryable<ExamQuestion> VisibleTo(this IQueryable<ExamQuestion> query, AcademicReadScope scope, bool forManagement = false)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.Exam!.Section!.InstructorId == scope.UserId),
            UserRole.Student when !forManagement => query.Where(entity =>
                entity.Exam!.Status != ExamStatus.Draft && entity.Exam.StartsAt <= DateTimeOffset.UtcNow &&
                entity.Exam!.Section!.Enrollments.Any(enrollment =>
                    enrollment.StudentId == scope.UserId && enrollment.Status == EnrollmentStatus.Active)),
            _ => query.Where(_ => false)
        };
    }

    public static IQueryable<ExamAttempt> OwnedByStudent(this IQueryable<ExamAttempt> query, AcademicReadScope scope)
        => query.Where(attempt => scope.Role == UserRole.Student && attempt.StudentId == scope.UserId);

    public static IQueryable<ExamAttempt> VisibleTo(this IQueryable<ExamAttempt> query, AcademicReadScope scope)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.Exam!.Section!.InstructorId == scope.UserId),
            UserRole.Student => query.OwnedByStudent(scope),
            _ => query.Where(_ => false)
        };
    }

    public static IQueryable<Submission> VisibleTo(this IQueryable<Submission> query, AcademicReadScope scope, bool forManagement = false)
    {
        return scope.Role switch
        {
            UserRole.Admin => query,
            UserRole.Instructor => query.Where(entity => entity.Attempt!.Exam!.Section!.InstructorId == scope.UserId),
            UserRole.Student when !forManagement => query.Where(entity =>
                entity.Attempt!.StudentId == scope.UserId),
            _ => query.Where(_ => false)
        };
    }
}
