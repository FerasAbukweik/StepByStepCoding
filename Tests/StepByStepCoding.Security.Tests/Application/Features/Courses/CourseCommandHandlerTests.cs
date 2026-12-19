using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Courses.Commands.CreateCourse;
using StepByStepCoding.Application.Features.Courses.Commands.DeleteCourse;
using StepByStepCoding.Application.Features.Courses.Commands.UpdateCourse;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Security.Tests.Application.Features.Courses
{
    public sealed class CourseCommandHandlerTests : TestBase
    {
        public CourseCommandHandlerTests(ITestOutputHelper output) : base(output) { }

        #region Create

        [Fact]
        public async Task Create_WithValidRequest_StagesCourse()
        {
            // Arrange
            var request = Fixture.Create<CreateCourseCommand>();
            var repository = new Mock<ICourseRepository>();
            Course? added = null;
            repository.Setup(service => service.Add(It.IsAny<Course>()))
                .Callback<Course>(entity => added = entity);
            var handler = new CreateCourseCommandHandler(repository.Object);

            WriteOutput("Arranged input", (nameof(request), request));

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            WriteOutput("Act result", (nameof(result), result), (nameof(added), added));

            // Assert
            added.Should().NotBeNull();
            added!.Name.Should().Be(request.Name.Trim());
            result.Should().Be(added.Id);
            repository.Verify(service => service.Add(added), Times.Once);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_WithCurrentVersion_UpdatesTrackedCourse()
        {
            // Arrange
            var course = new Course(Fixture.Create<string>());
            var request = Fixture.Build<UpdateCourseCommand>()
                .With(command => command.Id, course.Id).With(command => command.Version, course.Version).Create();
            var repository = new Mock<ICourseRepository>();
            repository.Setup(service => service.GetTracking(course.Id, CancellationToken.None)).ReturnsAsync(course);
            var handler = new UpdateCourseCommandHandler(repository.Object);

            WriteOutput("Arranged input", (nameof(request), request));

            // Act
            var result = await Record.ExceptionAsync(() => handler.Handle(request, CancellationToken.None));

            WriteOutput("Act result", (nameof(result), result), (nameof(course), course));

            // Assert
            result.Should().BeNull();
            course.Name.Should().Be(request.Name!.Trim());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Update_WithMissingCourseOrStaleVersion_DoesNotWrite(bool exists)
        {
            // Arrange
            var course = new Course(Fixture.Create<string>());
            var request = Fixture.Build<UpdateCourseCommand>().With(command => command.Id, course.Id).Create();
            var repository = new Mock<ICourseRepository>();
            repository.Setup(service => service.GetTracking(request.Id, CancellationToken.None)).ReturnsAsync(exists ? course : null);
            var handler = new UpdateCourseCommandHandler(repository.Object);

            WriteOutput("Arranged input", (nameof(request), request), (nameof(exists), exists));

            // Act
            var result = await Record.ExceptionAsync(() => handler.Handle(request, CancellationToken.None));

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            if (exists)
                result.Should().BeOfType<ConflictException>();
            else
                result.Should().BeOfType<NotFoundException>();

        }

        #endregion

        #region Delete

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Delete_OnlyRemovesCourseWhenVersionMatches(bool versionMatches)
        {
            // Arrange
            var course = new Course(Fixture.Create<string>());
            var request = Fixture.Build<DeleteCourseCommand>()
                .With(command => command.Id, course.Id)
                .With(command => command.Version, versionMatches ? course.Version : Fixture.Create<Guid>())
                .Create();
            var repository = new Mock<ICourseRepository>();
            repository.Setup(service => service.GetAsync(course.Id, CancellationToken.None)).ReturnsAsync(course);
            var handler = new DeleteCourseCommandHandler(repository.Object);

            WriteOutput("Arranged input", (nameof(request), request), (nameof(versionMatches), versionMatches));

            // Act
            var result = await Record.ExceptionAsync(() => handler.Handle(request, CancellationToken.None));

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            if (!versionMatches)
                result.Should().BeOfType<ConflictException>();
            else
                result.Should().BeNull();

            repository.Verify(service => service.Remove(course), versionMatches ? Times.Once() : Times.Never());
            repository.Verify(service => service.GetAsync(course.Id, CancellationToken.None), Times.Once);
            repository.VerifyNoOtherCalls();
        }

        #endregion
    }
}
