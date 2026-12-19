using Microsoft.AspNetCore.Identity;

namespace StepByStepCoding.Security.ExtensionMethods;

internal static class IdentityResultExtensionMethods
{
    public static string ErrorsMessage(this IdentityResult result)
        => string.Join(" ", result.Errors.Select(error => error.Description));
}
