using System.ComponentModel.DataAnnotations;
using System.Net;
using Conduit.Infrastructure.Settings;

namespace Gateway.Test.Unit.SettingsTest;

public class ValkeySettingsTest
{
    [Fact]
    public void ToConfigurationOptions_Uses_Host_Port_User_And_Password()
    {
        var options = new ValkeySettings { Host = "valkey", Port = 6379, User = "conduit", Password = "secret" }.ToConfigurationOptions();

        Assert.Equal(new DnsEndPoint("valkey", 6379), Assert.Single(options.EndPoints));
        Assert.Equal("conduit", options.User);
        Assert.Equal("secret", options.Password);
    }

    [Fact]
    public void Validation_Passes_With_All_Settings()
    {
        Assert.Empty(Validate(new ValkeySettings { Host = "valkey", Port = 6379, User = "conduit", Password = "secret" }));
    }

    [Theory]
    [InlineData("", 6379, "conduit", "secret", nameof(ValkeySettings.Host))]
    [InlineData("valkey", 0, "conduit", "secret", nameof(ValkeySettings.Port))]
    [InlineData("valkey", 6379, "", "secret", nameof(ValkeySettings.User))]
    [InlineData("valkey", 6379, "conduit", "", nameof(ValkeySettings.Password))]
    public void Validation_Fails_When_A_Setting_Is_Missing(string host, int port, string user, string password, string member)
    {
        var error = Assert.Single(Validate(new ValkeySettings { Host = host, Port = port, User = user, Password = password }));

        Assert.Contains(member, error.MemberNames);
    }

    private static List<ValidationResult> Validate(ValkeySettings settings)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(settings, new ValidationContext(settings), results, validateAllProperties: true);
        return results;
    }
}
