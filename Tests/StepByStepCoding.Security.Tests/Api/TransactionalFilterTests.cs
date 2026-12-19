using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Filters;
using StepByStepCoding.Persistence;

namespace StepByStepCoding.Security.Tests.Api;

public sealed class TransactionalFilterTests(ITestOutputHelper output) : TestBase(output)
{
    [Theory]
    [InlineData(201, "success")]
    [InlineData(204, "success")]
    [InlineData(200, "action-error")]
    [InlineData(200, "cancel")]
    [InlineData(200, "commit-error")]
    [InlineData(409, "rejected")]
    [InlineData(302, "redirect")]
    public async Task Filter_ExecutesSideEffectsOnlyAfterCommit(int status, string scenario)
    {
        // Arrange
        var work = new Mock<IUnitOfWork<ApplicationDbContext>>();
        var provider = new Mock<IServiceProvider>();
        var actions = new CommitActions();
        var events = new List<string>();
        provider.Setup(p => p.GetService(typeof(IUnitOfWork<ApplicationDbContext>))).Returns(work.Object);
        provider.Setup(p => p.GetService(typeof(CommitActions))).Returns(actions);
        var http = new DefaultHttpContext { RequestServices = provider.Object };
        var action = new ActionContext(http, new RouteData(), new ActionDescriptor());
        var context = new ActionExecutingContext(action, [], new Dictionary<string, object?>(), new object());
        var failure = new InvalidOperationException(Fixture.Create<string>());
        var executed = new ActionExecutedContext(action, [], context.Controller)
        {
            Canceled = scenario == "cancel",
            Exception = scenario == "action-error" ? failure : null,
            Result = new StatusCodeResult(status)
        };
        work.Setup(service => service.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task>>(), CancellationToken.None))
            .Returns((Func<CancellationToken, Task> operation, CancellationToken ct) => operation(ct));
        work.Setup(service => service.CommitAsync(CancellationToken.None)).Callback(() => events.Add("commit"))
            .Returns(scenario == "commit-error" ? Task.FromException(failure) : Task.CompletedTask);
        work.Setup(service => service.RollbackAsync(CancellationToken.None)).Callback(() => events.Add("rollback")).Returns(Task.CompletedTask);
        actions.Enqueue(() => events.Add("notify"));
        var filter = new ApplicationTransactionalAttribute();
        WriteOutput("Arranged input", (nameof(scenario), scenario), (nameof(status), status));

        // Act
        var error = await Record.ExceptionAsync(() => filter.OnActionExecutionAsync(context, () => Task.FromResult(executed)));
        await actions.RunAsync();
        WriteOutput("Act result", (nameof(events), events), (nameof(error), error));

        // Assert
        if (scenario == "success")
            events.Should().Equal("commit", "notify");
        else if (scenario == "commit-error")
            events.Should().Equal("commit");
        else
            events.Should().Equal("rollback");

        error.Should().BeSameAs(scenario == "commit-error" ? failure : null);
    }
}
