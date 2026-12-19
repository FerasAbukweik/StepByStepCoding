using Scalar.AspNetCore;
using Serilog;
using StepByStepCoding.Application.ExtensionMethods;
using StepByStepCoding.ExtensionMethods;
using StepByStepCoding.Infrastructure.ExtensionMethods;
using StepByStepCoding.Middlewares;
using StepByStepCoding.Persistence.ExtensionMethods;
using StepByStepCoding.Security.ExtensionMethods;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiServices(builder.Configuration)
    .AddApplicationServices()
    .AddPersistenceServices(builder.Configuration)
    .AddInfrastructureServices(builder.Configuration)
    .AddSecurityServices(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseStaticFiles();
app.UseRouting();
app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();
app.MapRealtime();

await app.SeedAdmin(app.Lifetime.ApplicationStopping);

app.Run();
