using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Courses.DTOs;
using StepByStepCoding.Application.Features.Courses.Queries.GetCourseDetail;
using StepByStepCoding.Application.Features.Courses.Queries.GetCoursesList;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Security.Tests.Application.Features.Courses;

public sealed class CourseQueryHandlerTests : TestBase
{
    public CourseQueryHandlerTests(ITestOutputHelper output) : base(output) { }

    #region Details

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetDetail_HandlesExistingAndMissingCourses(bool exists)
    {
        // Arrange
        var course = new Course(Fixture.Create<string>());
        var request = Fixture.Build<GetCourseDetailQuery>().With(query => query.Id, course.Id).Create();
        var scope = Fixture.Create<AcademicReadScope>();
        var access = new Mock<IAcademicAccess>();
        access.Setup(service => service.CurrentScope()).Returns(scope);

        var repository = new Mock<ICourseRepository>();
        repository.Setup(service => service.GetVisibleAsync(course.Id, scope, CancellationToken.None)).ReturnsAsync(exists ? course : null);
        var handler = new GetCourseDetailQueryHandler(repository.Object, access.Object);
        CourseDTO? result = null;

        WriteOutput("Arranged input", (nameof(request), request), (nameof(exists), exists));

        // Act
        var exception = await Record.ExceptionAsync(async () => result = await handler.Handle(request, CancellationToken.None));

        WriteOutput("Act result", (nameof(result), result), (nameof(exception), exception));

        // Assert
        if (exists)
        {
            exception.Should().BeNull();
            result.Should().BeEquivalentTo(new { course.Id, course.Name, course.Version });
        }
        else
            exception.Should().BeOfType<NotFoundException>();

        repository.Verify(service => service.GetVisibleAsync(course.Id, scope, CancellationToken.None), Times.Once);
    }

    #endregion

    #region Pagination

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task GetList_ReturnsRequestedPageAndAllItemsCount(int count)
    {
        // Arrange
        var request = Fixture.Build<GetCoursesListQuery>().With(query => query.Page, 2)
            .With(query => query.PageSize, 10).Create();
        var courses = Fixture.CreateMany<string>(count).Select(name => new Course(name)).ToArray();
        var page = new Pagination<Course> { Items = courses, AllItemsCount = count == 0 ? 0 : 25 };
        var scope = Fixture.Create<AcademicReadScope>();
        var access = new Mock<IAcademicAccess>();
        access.Setup(service => service.CurrentScope()).Returns(scope);

        var repository = new Mock<ICourseRepository>();
        repository.Setup(service => service.GetPage(scope, request, CancellationToken.None)).ReturnsAsync(page);
        var handler = new GetCoursesListQueryHandler(repository.Object, access.Object);

        WriteOutput("Arranged input", (nameof(request), request), (nameof(page), page));

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.AllItemsCount.Should().Be(page.AllItemsCount);
        result.Items.Select(item => item.Id).Should().Equal(courses.Select(course => course.Id));
        repository.Verify(service => service.GetPage(scope, request, CancellationToken.None), Times.Once);
        repository.VerifyNoOtherCalls();
    }

    #endregion
}
