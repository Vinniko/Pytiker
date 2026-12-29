using Microsoft.Extensions.Configuration;
using NSubstitute;
using Pityker.Infrastructure.Database;
using Pityker.Testing.TestCases;

namespace Pityker.UnitTests.Infrastructure.Database;

public class DatabaseConfigurationExtensionsTests : UnitTestCase
{
    private readonly IConfiguration _configuration = Substitute.For<IConfiguration>();

    [Fact]
    public void GetDatabaseName_NameIsSet_ReturnsIt()
    {
        _configuration["Database:Name"].Returns("pityker");

        Assert.Equal("pityker", _configuration.GetDatabaseName());
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void GetDatabaseName_NameIsMissing_Throws(string? name)
    {
        _configuration["Database:Name"].Returns(name);

        Assert.Throws<InvalidOperationException>(() => _configuration.GetDatabaseName());
    }
}
