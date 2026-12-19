namespace StepByStepCoding.Security.DTOs.Account;

public sealed record CreateAccountOptions(string FullName, string Email, string Password, string StudentId);
