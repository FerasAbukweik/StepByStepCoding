using StepByStepCoding.Security.Entities;

namespace StepByStepCoding.Security.Tests.Models
{
    public sealed class RefreshTokenTests : TestBase
    {
        public RefreshTokenTests(ITestOutputHelper output) : base(output)
        {
        }

        private static readonly string ValidToken = Convert.ToBase64String(new byte[64]);

        #region Constructor

        [Fact]
        public void Constructor_WithValidValues_CreatesVersion7IdAndUtcDates()
        {
            // Arrange
            var now = Fixture.Create<DateTimeOffset>().ToOffset(TimeSpan.FromHours(3));
            var userId = Fixture.Create<Guid>();

            WriteOutput("Arranged input", (nameof(now), now), (nameof(userId), userId));

            // Act
            var token = new RefreshToken(userId, ValidToken, now, now.AddMinutes(10));

            WriteOutput(
                "Act result",
                (nameof(token), token),
                ("token.Id.Version", token.Id.Version),
                ("token.CreatedAt.Offset", token.CreatedAt.Offset),
                ("token.ExpiresAt.Offset", token.ExpiresAt.Offset));

            // Assert
            token.Id.Version.Should().Be(7);
            token.UserId.Should().Be(userId);
            token.CreatedAt.Offset.Should().Be(TimeSpan.Zero);
            token.ExpiresAt.Offset.Should().Be(TimeSpan.Zero);
            token.CreatedAt.Should().Be(now);
        }

        [Fact]
        public void Constructor_WithEmptyUserId_Throws()
        {
            // Arrange
            var now = Fixture.Create<DateTimeOffset>();

            WriteOutput("Arranged input", (nameof(now), now));

            // Act
            var operationException1 = Record.Exception(() => new RefreshToken(Guid.Empty, ValidToken, now, now.AddMinutes(10)));

            WriteOutput("Act result", (nameof(operationException1), operationException1));

            // Assert
            operationException1.Should().BeOfType<ArgumentException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Constructor_WithInvalidToken_Throws(string? value)
        {
            // Arrange
            var now = Fixture.Create<DateTimeOffset>();

            WriteOutput("Arranged input", (nameof(value), value), (nameof(now), now));

            // Act
            var operationException1 = Record.Exception(() => new RefreshToken(Fixture.Create<Guid>(), value!, now, now.AddMinutes(10)));

            WriteOutput("Act result", (nameof(operationException1), operationException1));

            // Assert
            operationException1.Should().BeOfType<ArgumentException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_WithInvalidExpiration_Throws(int minutes)
        {
            // Arrange
            var now = Fixture.Create<DateTimeOffset>();

            WriteOutput("Arranged input", (nameof(minutes), minutes), (nameof(now), now));

            // Act
            var operationException1 = Record.Exception(() => new RefreshToken(Fixture.Create<Guid>(), ValidToken, now, now.AddMinutes(minutes)));

            WriteOutput("Act result", (nameof(operationException1), operationException1));

            // Assert
            operationException1.Should().BeOfType<ArgumentException>();
        }

        [Fact]
        public void Constructor_WithMultipleInvalidFields_ReportsAllErrors()
        {
            // Arrange
            var now = Fixture.Create<DateTimeOffset>();

            WriteOutput("Arranged input", ("userId", Guid.Empty), ("token", ""), ("createdAt", now), ("expiresAt", now));

            // Act
            var error = Record.Exception(() => new RefreshToken(Guid.Empty, "", now, now));

            WriteOutput("Act result", (nameof(error), error));

            // Assert
            error.Should().BeOfType<ArgumentException>().Which.Message.Should().Be(
                "A user is required. A valid refresh token is required. Expiration must follow creation.");
        }

        #endregion

    }
}
