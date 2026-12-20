using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StepByStepCoding.Application.Contracts.Security;
using StepByStepCoding.Application.Contracts.UnitOfWorks;
using StepByStepCoding.Application.Enums;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Account;
using StepByStepCoding.Security.Entities;
using StepByStepCoding.Security.Options;

namespace StepByStepCoding.Security.Seeding;

public sealed class AdminSeeder : IAdminSeeder
{
    private readonly UserManager<ApplicationUser> users;
    private readonly IAccountService accounts;
    private readonly IUnitOfWork<ApplicationSecurityDbContext> unitOfWork;
    private readonly AdminSeedOptions options;
    private readonly ILogger<AdminSeeder> logger;

    public AdminSeeder(
        UserManager<ApplicationUser> users,
        IAccountService accounts,
        IUnitOfWork<ApplicationSecurityDbContext> unitOfWork,
        IOptions<AdminSeedOptions> options,
        ILogger<AdminSeeder> logger)
    {
        this.users = users;
        this.unitOfWork = unitOfWork;
        this.accounts = accounts;
        this.options = options.Value;
        this.logger = logger;
    }

    public async Task Seed(CancellationToken cancellationToken = default)
    {
        if (!options.Enabled) return;

        var existing = await users.FindByEmailAsync(options.Email);
        if (existing is not null)
        {
            if (!await users.IsInRoleAsync(existing, nameof(UserRole.Admin)))
                throw new InvalidOperationException("The configured seed email belongs to a non-admin account. Choose a different seed email.");

            return;
        }

        await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var newAccount = new CreateAccountOptions(options.FullName, options.Email, options.Password, options.Email);
            await accounts.Create(newAccount, UserRole.Admin, ct);

            await unitOfWork.CommitAsync(ct);
        }, cancellationToken);

        logger.LogInformation("{Service}.{Method} Seed admin created", nameof(AdminSeeder), nameof(Seed));
    }
}
