using FluentAssertions;
using PersonRegistration.API.Services;
using Xunit;

namespace PersonRegistration.Tests.Services
{
    public class CpfValidationServiceTests
    {
        private readonly ICpfValidationService _cpfValidationService;

        public CpfValidationServiceTests()
        {
            _cpfValidationService = new CpfValidationService();
        }

        [Theory]
        [InlineData("11144477735", true)]
        [InlineData("12345678909", true)]
        [InlineData("00000000000", false)]
        [InlineData("11111111111", false)]
        [InlineData("12345678901", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        [InlineData("123", false)]
        [InlineData("123456789012", false)]
        public void IsValidCpf_ShouldReturnExpectedResult(string cpf, bool expected)
        {
            // Act
            var result = _cpfValidationService.IsValidCpf(cpf);

            // Assert
            result.Should().Be(expected);
        }

        [Theory]
        [InlineData("111.444.777-35", "11144477735")]
        [InlineData("123 456 789 09", "12345678909")]
        [InlineData("11144477735", "11144477735")]
        [InlineData("", "")]
        [InlineData("abc123def456", "123456")]
        public void CleanCpf_ShouldRemoveNonNumericCharacters(string input, string expected)
        {
            // Act
            var result = _cpfValidationService.CleanCpf(input);

            // Assert
            result.Should().Be(expected);
        }
    }
}



