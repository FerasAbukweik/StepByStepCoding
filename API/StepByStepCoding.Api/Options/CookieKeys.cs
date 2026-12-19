using StepByStepCoding.Application.Options;

namespace StepByStepCoding.Options;

public class CookieKeys : IOption
{
    public static string SectionName => "CookieKeys";

    public string AccessToken { get; set; } = "access_token";

    public string RefreshToken { get; set; } = "refresh_token";

    public string RefreshTokenPath { get; set; } = "";
}
