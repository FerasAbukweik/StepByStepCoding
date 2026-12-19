using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StepByStepCoding.Application.ExtensionMethods;
using StepByStepCoding.Infrastructure.Options;
using StepByStepCoding.Options;

namespace StepByStepCoding.Security.Tests.Application.ExtensionMethods;

public sealed class ServiceCollectionExtensionMethodsTests(ITestOutputHelper output) : TestBase(output)
{
    #region Option registration

    [Fact]
    public void RegisterOption_BindsEachSectionAndPreservesDefaults()
    {
        // Arrange
        var prefix = Fixture.Create<string>();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Redis:KeyPrefix"] = prefix,
                ["Cors:AllowedOrigins:0"] = "https://first.example",
                ["Cors:AllowedOrigins:1"] = "https://second.example"
            })
            .Build();

        WriteOutput("Arranged input", (nameof(prefix), prefix), ("origins", 2));

        // Act
        using var provider = new ServiceCollection()
            .RegisterOption<RedisOptions>(configuration)
            .RegisterOption<CorsSettings>(configuration)
            .BuildServiceProvider();

        var redis = provider.GetRequiredService<IOptions<RedisOptions>>().Value;
        var cors = provider.GetRequiredService<IOptions<CorsSettings>>().Value;

        WriteOutput("Act result", (nameof(redis), redis), (nameof(cors), cors));

        // Assert
        redis.KeyPrefix.Should().Be(prefix);
        redis.DefaultSlidingExpiration.Should().Be(new RedisOptions().DefaultSlidingExpiration);
        cors.AllowedOrigins.Should().Equal("https://first.example", "https://second.example");
    }

    #endregion
}
