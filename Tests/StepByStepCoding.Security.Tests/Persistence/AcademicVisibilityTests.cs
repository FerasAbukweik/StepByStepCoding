using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Domain.Entities;
using StepByStepCoding.Domain.Enums;
using StepByStepCoding.Persistence.ExtensionMethods;

namespace StepByStepCoding.Security.Tests.Persistence;

public sealed class AcademicVisibilityTests(ITestOutputHelper output) : TestBase(output)
{
    #region Courses and sections

    [Theory]
    [InlineData(UserRole.Admin)]
    [InlineData(UserRole.Instructor)]
    [InlineData(UserRole.Student)]
    public void VisibleTo_RestrictsCoursesAndSectionsToTheCurrentUser(UserRole role)
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), role, Fixture.Create<Guid>());
        var first = new Course("Programming");
        var second = new Course("Databases");
        var empty = new Course("Algorithms");
        var courses = new[] { first, second, empty }.AsQueryable();

        var time = new TimeOnly(10, 0);
        DaysEnum[] days = [DaysEnum.Sunday, DaysEnum.Tuesday];
        var assigned = new Section(first.Id, scope.UserId, "Assigned", time, days);
        var enrolled = new Section(second.Id, Fixture.Create<Guid>(), "Enrolled", time, days);
        var unrelated = new Section(first.Id, Fixture.Create<Guid>(), "Unrelated", time, days);
        var inactive = new Enrollment(unrelated.Id, scope.UserId);
        inactive.Update(false);
        unrelated.Enrollments.Add(inactive);
        unrelated.Enrollments.Add(new Enrollment(unrelated.Id, Fixture.Create<Guid>()));
        enrolled.Enrollments.Add(new Enrollment(enrolled.Id, scope.UserId));
        var sections = new[] { assigned, enrolled, unrelated }.AsQueryable();

        WriteOutput("Arranged input", (nameof(scope), scope), (nameof(sections), sections));

        // Act
        var visibleCourses = courses.VisibleTo(scope, sections).Select(course => course.Id).ToArray();
        var visibleSections = sections.VisibleTo(scope).Select(section => section.Id).ToArray();
        var managed = sections.VisibleTo(scope, forManagement: true).Select(section => section.Id).ToArray();

        WriteOutput("Act result", (nameof(visibleCourses), visibleCourses),
            (nameof(visibleSections), visibleSections), (nameof(managed), managed));

        // Assert
        switch (role)
        {
            case UserRole.Admin:
                visibleCourses.Should().BeEquivalentTo(new[] { first.Id, second.Id, empty.Id });
                visibleSections.Should().BeEquivalentTo(new[] { assigned.Id, enrolled.Id, unrelated.Id });
                managed.Should().BeEquivalentTo(visibleSections);
                break;

            case UserRole.Instructor:
                visibleCourses.Should().Equal(first.Id);
                visibleSections.Should().Equal(assigned.Id);
                managed.Should().Equal(assigned.Id);
                break;

            case UserRole.Student:
                visibleCourses.Should().Equal(second.Id);
                visibleSections.Should().Equal(enrolled.Id);
                managed.Should().BeEmpty();
                break;
        }
    }

    #endregion
}
