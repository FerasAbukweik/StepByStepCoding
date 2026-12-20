using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StepByStepCoding.Security.Entities;

public sealed class RefreshToken
{
    public Guid Id { get; private set; }

    [Required, Column(TypeName = "varchar(150)")]
    public string Token { get; private set; } = null!;

    [Required]
    public Guid UserId { get; private set; }

    [Required]
    public DateTimeOffset CreatedAt { get; private set; }

    [Required]
    public DateTimeOffset ExpiresAt { get; private set; }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string token, DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        EnforceTokenBusinessRules(userId, token, createdAt, expiresAt);

        Id = Guid.CreateVersion7();
        UserId = userId;
        Token = token;
        CreatedAt = createdAt.ToUniversalTime();
        ExpiresAt = expiresAt.ToUniversalTime();
    }

    private static void EnforceTokenBusinessRules(
        Guid userId,
        string token,
        DateTimeOffset createdAt,
        DateTimeOffset expiresAt)
    {
        var errors = new List<string>();

        if (userId == Guid.Empty)
            errors.Add("A user is required.");

        if (string.IsNullOrWhiteSpace(token))
            errors.Add("A valid refresh token is required.");

        if (expiresAt <= createdAt)
            errors.Add("Expiration must follow creation.");

        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));
    }
}
