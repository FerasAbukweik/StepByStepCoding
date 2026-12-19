using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Domain.Exceptions;

namespace StepByStepCoding.Middlewares;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            var status = exception switch
            {
                ValidationException or BusinessRuleException => StatusCodes.Status400BadRequest,
                UnauthenticatedException => StatusCodes.Status401Unauthorized,
                ForbiddenException => StatusCodes.Status403Forbidden,
                NotFoundException => StatusCodes.Status404NotFound,
                ConflictException => StatusCodes.Status409Conflict,
                TooManyRequestsException => StatusCodes.Status429TooManyRequests,
                CodeExecutionUnavailableException => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status500InternalServerError
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Unhandled exception processing {Path}", context.Request.Path);

            ProblemDetails problem = exception switch
            {
                ValidationException validation => new ValidationProblemDetails(
                    validation.Errors.Any()
                        ? validation.Errors.GroupBy(error => error.PropertyName)
                            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray())
                        : new Dictionary<string, string[]> { [""] = [validation.Message] }),
                _ => new ProblemDetails()
            };

            problem.Status = status;
            problem.Title = Microsoft.AspNetCore.WebUtilities.ReasonPhrases.GetReasonPhrase(status);
            problem.Detail = status == StatusCodes.Status500InternalServerError
                ? "An unexpected error occurred. Please try again later."
                : problem is ValidationProblemDetails ? "One or more validation errors occurred." : exception.Message;

            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.Headers.CacheControl = "no-store";

            await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null,
                contentType: "application/problem+json", cancellationToken: context.RequestAborted);
        }
    }
}
