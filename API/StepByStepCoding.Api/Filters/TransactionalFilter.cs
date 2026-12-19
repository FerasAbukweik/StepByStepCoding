using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Persistence;
using StepByStepCoding.Security;

namespace StepByStepCoding.Filters;

[AttributeUsage(AttributeTargets.Method)]
public abstract class TransactionalAttribute<TContext> : Attribute, IAsyncActionFilter where TContext : class
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var http = context.HttpContext;
        var unitOfWork = http.RequestServices.GetRequiredService<IUnitOfWork<TContext>>();
        var actions = http.RequestServices.GetRequiredService<CommitActions>();

        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var executed = await next();
                var statusCode = (executed.Result as IStatusCodeActionResult)?.StatusCode
                                 ?? http.Response.StatusCode;

                if (executed.Canceled || executed.Exception is not null ||
                    ct.IsCancellationRequested || statusCode is < 200 or >= 300)
                {
                    await unitOfWork.RollbackAsync(CancellationToken.None);
                    actions.Clear();
                    return;
                }

                await unitOfWork.CommitAsync(ct);
            }, http.RequestAborted);

            await actions.RunAsync();
        }
        finally
        {
            actions.Clear();
        }
    }
}

public sealed class ApplicationTransactionalAttribute : TransactionalAttribute<ApplicationDbContext>;

public sealed class SecurityTransactionalAttribute : TransactionalAttribute<ApplicationSecurityDbContext>;
