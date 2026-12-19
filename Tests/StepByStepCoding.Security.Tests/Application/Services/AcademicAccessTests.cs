using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Services;
using StepByStepCoding.Domain.Entities;

namespace StepByStepCoding.Security.Tests.Application.Services
{
    public sealed class AcademicAccessTests : TestBase
    {
        public AcademicAccessTests(ITestOutputHelper output) : base(output) { }

        #region Authentication

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CurrentScope_WithMissingOrEmptyUserId_Throws(bool empty)
        {
            // Arrange
            var user = new Mock<IUserService>();
            user.Setup(service => service.GetUserId()).Returns(empty ? Guid.Empty : null);
            var access = new AcademicAccess(user.Object);

            WriteOutput("Arranged input", (nameof(empty), empty));

            // Act
            var result = Record.Exception(() => access.CurrentScope());

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            result.Should().BeOfType<UnauthenticatedException>();
        }

        [Fact]
        public void CurrentScope_WithoutRole_RejectsAccess()
        {
            // Arrange
            var userId = Fixture.Create<Guid>();
            var user = new Mock<IUserService>();
            user.Setup(service => service.GetUserId()).Returns(userId);
            var access = new AcademicAccess(user.Object);

            WriteOutput("Arranged input", (nameof(userId), userId), ("role", null));

            // Act
            var result = Record.Exception(() => access.CurrentScope());

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            result.Should().BeOfType<UnauthenticatedException>();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CurrentScope_WithMissingOrEmptyWorkspaceFileId_RejectsAccess(bool empty)
        {
            // Arrange
            Guid? fileId = empty ? Guid.Empty : null;
            var user = new Mock<IUserService>();
            user.Setup(service => service.GetUserId()).Returns(Fixture.Create<Guid>());
            user.Setup(service => service.GetRole()).Returns(UserRole.Student);
            user.Setup(service => service.GetWorkspaceFileId()).Returns(fileId);
            var access = new AcademicAccess(user.Object);

            WriteOutput("Arranged input", (nameof(fileId), fileId));

            // Act
            var result = Record.Exception(() => access.CurrentScope());

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            result.Should().BeOfType<UnauthenticatedException>();
        }

        #endregion

        #region Exam attempt ownership

        [Theory]
        [InlineData(UserRole.Student, true, true)]
        [InlineData(UserRole.Student, false, false)]
        [InlineData(UserRole.Instructor, true, false)]
        [InlineData(UserRole.Admin, true, false)]
        public void RequireCurrentStudent_AllowsOnlyTheStudentOwner(UserRole role, bool ownsAttempt, bool permitted)
        {
            // Arrange
            var userId = Fixture.Create<Guid>();
            var studentId = ownsAttempt ? userId : Fixture.Create<Guid>();
            var user = new Mock<IUserService>();
            user.Setup(service => service.GetUserId()).Returns(userId);
            user.Setup(service => service.GetRole()).Returns(role);
            user.Setup(service => service.GetWorkspaceFileId()).Returns(Fixture.Create<Guid>());
            var access = new AcademicAccess(user.Object);

            WriteOutput("Arranged input", (nameof(role), role), (nameof(userId), userId), (nameof(studentId), studentId));

            // Act
            var result = Record.Exception(() => access.RequireCurrentStudent(studentId));

            WriteOutput("Act result", (nameof(result), result));

            // Assert
            if (permitted)
                result.Should().BeNull();
            else
                result.Should().BeOfType<ForbiddenException>();
        }

        #endregion
    }
}
