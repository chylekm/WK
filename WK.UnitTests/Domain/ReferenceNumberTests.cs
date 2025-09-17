using Moq;
using WK.Application.Interfaces;
using WK.Domain.Entities;
using WK.Domain.Enums;

namespace WK.UnitTests.Domain;

public class ReferenceNumberTests
{
    [Fact]
    public async Task Should_ReturnNewObject_When_NumberIsValid()
    {    
        var value = "00000001";
        var referenceNumber = new ReferenceNumber(value);
        Assert.NotNull(referenceNumber);
        Assert.Equal(referenceNumber.Value, value);
    }
    
    [Theory]
    [InlineData("")]
    [InlineData("aaaaa")]
    [InlineData("0")]

    public void Should_ThrowArgumentException_When_NumberIsNotValid(string? value)
    {
        Assert.Throws<ArgumentException>(() =>
            new ReferenceNumber(value)
        ); 
    }
}