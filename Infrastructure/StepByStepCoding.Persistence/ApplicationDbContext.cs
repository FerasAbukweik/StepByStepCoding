using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Domain.Common;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Infrastructure.ExtensionMethods;

namespace StepByStepCoding.Persistence;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    IUserService? userService = null) : DbContext(options)
{

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        builder.UseUtcDateTimes();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (userService is not null)
        {
            var now = DateTime.UtcNow;
            var userId = userService.GetUserId();

            foreach (var entry in ChangeTracker.Entries<Auditable>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreationTime = now;
                        entry.Entity.CreatedBy = userId;
                        break;

                    case EntityState.Modified:
                        entry.Entity.LastModifiedDate = now;
                        entry.Entity.LastModifiedBy = userId;
                        break;
                }
            }
        }

        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqlException { Number: 547 } &&
            exception.Entries.Any(entry => entry.State == EntityState.Deleted))
        {
            throw new ConflictException("Remove related records before deleting this record.", exception);
        }
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Lecture> Lectures => Set<Lecture>();
    public DbSet<CodeFile> Files => Set<CodeFile>();
    public DbSet<WorkspaceFile> WorkspaceFiles => Set<WorkspaceFile>();
    public DbSet<LectureFile> LectureFiles => Set<LectureFile>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
    public DbSet<ExamAttempt> ExamAttempts => Set<ExamAttempt>();
    public DbSet<Submission> Submissions => Set<Submission>();
}
