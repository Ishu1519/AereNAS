using System;
using Xunit;
using AereNASClient;

namespace AereNASClient.Tests
{
    public class UriParserTests
    {
        [Fact]
        public void TryParse_ValidUri_ReturnsTrueAndParsesCorrectly()
        {
            // Arrange
            string uri = "aerenas://testuser:mysecurepass@192.168.1.100:8080";

            // Act
            bool result = UriParser.TryParse(uri, out string user, out string pass, out string ip, out int port);

            // Assert
            Assert.True(result);
            Assert.Equal("testuser", user);
            Assert.Equal("mysecurepass", pass);
            Assert.Equal("192.168.1.100", ip);
            Assert.Equal(8080, port);
        }

        [Fact]
        public void TryParse_ValidUriWithSpecialCharactersInPassword_ParsesCorrectly()
        {
            // Arrange
            string uri = "aerenas://admin:p@ssw0rd!:@10.0.0.1:9000";

            // Act
            bool result = UriParser.TryParse(uri, out string user, out string pass, out string ip, out int port);

            // Assert
            Assert.True(result);
            Assert.Equal("admin", user);
            Assert.Equal("p@ssw0rd!:", pass);
            Assert.Equal("10.0.0.1", ip);
            Assert.Equal(9000, port);
        }

        [Theory]
        [InlineData("http://testuser:pass@192.168.1.100:8080")]
        [InlineData("aerenas://testuser:pass@192.168.1.100")]
        [InlineData("aerenas://testuser:pass@192.168.1.100:invalidport")]
        [InlineData("aerenas://testuser:pass@:8080")]
        [InlineData("aerenas://@192.168.1.100:8080")]
        [InlineData("invalid_uri")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void TryParse_InvalidUri_ReturnsFalse(string? uri)
        {
            // Act
            bool result = UriParser.TryParse(uri, out string user, out string pass, out string ip, out int port);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, user);
            Assert.Equal(string.Empty, pass);
            Assert.Equal(string.Empty, ip);
            Assert.Equal(0, port);
        }
    }
}
