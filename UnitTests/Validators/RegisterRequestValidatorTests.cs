using WebApi.DTOs.Requests;
using WebApi.Validators;

namespace UnitTests.Validators;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator validator = new();

    [Theory]
    [InlineData("abc", "secret", nameof(RegisterRequest.Username), "Username must be at least 4 characters.")]
    [InlineData("user", "12345", nameof(RegisterRequest.Password), "Password must be at least 6 characters.")]
    [InlineData("   ", "secret", nameof(RegisterRequest.Username), "Username is required.")]
    [InlineData("user", "      ", nameof(RegisterRequest.Password), "Password is required.")]
    public void Validate_ShouldRejectInvalidField(string username, string password, string field, string message)
    {
        var result = validator.Validate(new RegisterRequest(username, password));

        var error = Assert.Single(result.Errors);
        Assert.Equal(field, error.PropertyName);
        Assert.Equal(message, error.ErrorMessage);
    }

    [Fact]
    public void Validate_ShouldAcceptMinimumLengths()
    {
        var result = validator.Validate(new RegisterRequest("user", "123456"));

        Assert.True(result.IsValid);
    }
}
