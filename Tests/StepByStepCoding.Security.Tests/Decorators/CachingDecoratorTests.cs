using StepByStepCoding.Application.Contracts.Repositories;
using StepByStepCoding.Application.Contracts.Services.Application;
using StepByStepCoding.Application.Contracts.Services.Infrastructure;
using StepByStepCoding.Application.DTOs.Realtime;
using StepByStepCoding.Application.Decorators;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Application.Features.Exams.DTOs;
using StepByStepCoding.Application.Features.Exams.Queries.GetExamsList;
using StepByStepCoding.Application.Features.Files.Commands.SaveChanges;
using StepByStepCoding.Application.Features.Files.Commands.UpdateLectureFile;
using StepByStepCoding.Application.Features.Files.DTOs;
using StepByStepCoding.Application.Features.Files.Queries.GetFileDetail;
using StepByStepCoding.Application.Models;
using StepByStepCoding.Application.Results;
using StepByStepCoding.Application.Utilities;

namespace StepByStepCoding.Security.Tests.Decorators;

public sealed class CachingDecoratorTests(ITestOutputHelper output) : TestBase(output)
{
    #region Cached reads

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_ReturnsCachedValueOrStoresHandlerResult(bool hit)
    {
        // Arrange
        var request = Fixture.Create<GetFileDetailQuery>();
        var key = ((ICacheable)request).FullKey;
        var expected = Fixture.Create<FileDetailDTO>();
        var inner = new Mock<IHandler<GetFileDetailQuery, FileDetailDTO>>();
        var redis = new Mock<IRedisService>();
        redis.Setup(service => service.Get<FileDetailDTO>(key, CancellationToken.None)).ReturnsAsync(hit ? expected : null);
        inner.Setup(handler => handler.Handle(request, CancellationToken.None)).ReturnsAsync(expected);
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), UserRole.Admin, Fixture.Create<Guid>());
        var access = Mock.Of<IAcademicAccess>(service => service.CurrentScope() == scope);
        var decorator = new CachingDecorator<GetFileDetailQuery, FileDetailDTO>(
            inner.Object, redis.Object, new CommitActions(), access);
        WriteOutput("Arranged input", (nameof(key), key), (nameof(hit), hit));

        // Act
        var result = await decorator.Handle(request);
        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().Be(expected);
        inner.Verify(handler => handler.Handle(request, CancellationToken.None), hit ? Times.Never() : Times.Once());
        redis.Verify(service => service.Set(key, expected, null, null, CancellationToken.None), hit ? Times.Never() : Times.Once());
    }

    [Theory]
    [InlineData(UserRole.Student, true)]
    [InlineData(UserRole.Instructor, true)]
    [InlineData(UserRole.Student, false)]
    [InlineData(UserRole.Instructor, false)]
    public async Task Handle_SectionPage_RechecksCurrentAccessBeforeReturningCachedExams(UserRole role, bool allowed)
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), role, Fixture.Create<Guid>());
        var sectionId = Fixture.Create<Guid>();
        var request = new GetExamsListQuery { SectionId = sectionId };
        var key = $"{((ICacheable)request).FullKey}:{role}";
        var cached = Fixture.Create<ExamPagination>();
        var empty = new ExamPagination { Items = [], AllItemsCount = 0, OpenExamsCount = 0 };

        var access = Mock.Of<IAcademicAccess>(service => service.CurrentScope() == scope);
        var sections = new Mock<ISectionRepository>();
        sections.Setup(repo => repo.CanReadAsync(sectionId, scope, CancellationToken.None)).ReturnsAsync(allowed);

        var exams = new Mock<IExamRepository>();
        exams.Setup(repo => repo.GetPage(scope, sectionId, request, CancellationToken.None)).ReturnsAsync(empty);

        var redis = new Mock<IRedisService>(MockBehavior.Strict);
        redis.Setup(service => service.Get<ExamPagination>(key, CancellationToken.None)).ReturnsAsync(cached);

        var handler = new GetExamsListQueryHandler(exams.Object, sections.Object, access);
        var decorator = new CachingDecorator<GetExamsListQuery, ExamPagination>(
            handler, redis.Object, new CommitActions(), access);

        WriteOutput("Arranged input", (nameof(key), key), (nameof(allowed), allowed));

        // Act
        var result = await decorator.Handle(request);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeSameAs(allowed ? cached : empty);
        sections.Verify(repo => repo.CanReadAsync(sectionId, scope, CancellationToken.None), Times.Once);
        exams.Verify(repo => repo.GetPage(scope, sectionId, request, CancellationToken.None),
            allowed ? Times.Never() : Times.Once());
    }

    [Fact]
    public async Task Handle_UnfilteredStudentExams_BypassesSharedCache()
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), UserRole.Student, Fixture.Create<Guid>());
        var request = new GetExamsListQuery();
        var expected = Fixture.Create<ExamPagination>();
        var access = Mock.Of<IAcademicAccess>(service => service.CurrentScope() == scope);
        var redis = new Mock<IRedisService>(MockBehavior.Strict);
        var exams = new Mock<IExamRepository>();
        exams.Setup(repo => repo.GetPage(scope, null, request, CancellationToken.None)).ReturnsAsync(expected);

        var handler = new GetExamsListQueryHandler(exams.Object, Mock.Of<ISectionRepository>(), access);
        var decorator = new CachingDecorator<GetExamsListQuery, ExamPagination>(
            handler, redis.Object, new CommitActions(), access);

        WriteOutput("Arranged input", (nameof(request), request), (nameof(scope), scope));

        // Act
        var result = await decorator.Handle(request);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeSameAs(expected);
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_ExamsListCacheMiss_StoresWithShortExpiration()
    {
        // Arrange
        var scope = new AcademicReadScope(Fixture.Create<Guid>(), UserRole.Admin, Fixture.Create<Guid>());
        var request = new GetExamsListQuery();
        var key = ((ICacheable)request).FullKey;
        var expected = Fixture.Create<ExamPagination>();
        var access = Mock.Of<IAcademicAccess>(service => service.CurrentScope() == scope);
        var exams = new Mock<IExamRepository>();
        exams.Setup(repo => repo.GetPage(scope, null, request, CancellationToken.None)).ReturnsAsync(expected);

        var redis = new Mock<IRedisService>();
        redis.Setup(service => service.Get<ExamPagination>(key, CancellationToken.None))
            .ReturnsAsync((ExamPagination?)null);

        var handler = new GetExamsListQueryHandler(exams.Object, Mock.Of<ISectionRepository>(), access);
        var decorator = new CachingDecorator<GetExamsListQuery, ExamPagination>(
            handler, redis.Object, new CommitActions(), access);

        WriteOutput("Arranged input", (nameof(key), key));

        // Act
        var result = await decorator.Handle(request);

        WriteOutput("Act result", (nameof(result), result));

        // Assert
        result.Should().BeSameAs(expected);
        redis.Verify(service => service.Set(key, expected, TimeSpan.FromMinutes(1), null, CancellationToken.None), Times.Once);
    }

    #endregion

    #region Invalidation

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_QueuesInvalidationOnlyForSuccessfulWrites(bool fails)
    {
        // Arrange
        var request = Fixture.Create<SaveChangesCommand>();
        var inner = new Mock<IHandler<SaveChangesCommand, CodeChangesDTO>>();
        var redis = new Mock<IRedisService>();
        var actions = new CommitActions();
        var failure = new InvalidOperationException(Fixture.Create<string>());

        if (fails)
            inner.Setup(handler => handler.Handle(request, CancellationToken.None)).ThrowsAsync(failure);

        var decorator = new CachingDecorator<SaveChangesCommand, CodeChangesDTO>(inner.Object, redis.Object, actions, Mock.Of<IAcademicAccess>());
        WriteOutput("Arranged input", (nameof(request), request), (nameof(fails), fails));

        // Act
        var error = await Record.ExceptionAsync(() => decorator.Handle(request));
        var beforeCommit = redis.Invocations.Count;
        await actions.RunAsync();
        WriteOutput("Act result", (nameof(error), error), (nameof(beforeCommit), beforeCommit));

        // Assert
        beforeCommit.Should().Be(0);
        error.Should().BeSameAs(fails ? failure : null);
        foreach (var group in request.Groups)
            redis.Verify(service => service.RemoveByPrefix(group + ":", CancellationToken.None),
                fails ? Times.Never() : Times.Once());

        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_FileUpdate_DiscardsInvalidationOnRollback()
    {
        // Arrange
        var request = Fixture.Create<UpdateLectureFileCommand>();
        var inner = new Mock<IHandler<UpdateLectureFileCommand>>();
        var redis = new Mock<IRedisService>();
        var actions = new CommitActions();
        var decorator = new CachingDecorator<UpdateLectureFileCommand>(inner.Object, redis.Object, actions);
        WriteOutput("Arranged input", (nameof(request), request));

        // Act
        await decorator.Handle(request);
        actions.Clear();
        await actions.RunAsync();
        WriteOutput("Act result", ("Cache operations", redis.Invocations.Count));

        // Assert
        inner.Verify(handler => handler.Handle(request, CancellationToken.None), Times.Once);
        redis.VerifyNoOtherCalls();
    }

    #endregion
}
