using Moq;
using WK.Application.Interfaces;
using WK.Domain.Entities;
using WK.Domain.Enums;

namespace WK.UnitTests.Domain;

public class EmployeeTests
{
    [Theory]
    [InlineData(null, "Fake name", Gender.Female)]
    [InlineData("00000000-0000-0000-0000-000000000000", null, Gender.Female)]
    [InlineData(null, "Fake name", null)]
    public void Should_ThrowArgumentNullException_When_EmployeeDataIsNotValid(string? id, string name, Gender? gender)
    {
        var guid = String.IsNullOrEmpty(id) ? (Guid?)null : Guid.Parse(id);
        var referenceNumber = new ReferenceNumber("00000001");
        Assert.Throws<ArgumentNullException>(() =>
            new Employee(guid, name, gender, referenceNumber));
    }

    [Fact]
    public void Should_ReturnNewObject_When_EmployeeDataIsValid()
    {
        var referenceNumber = new ReferenceNumber("00000001");
        var employee = new WK.Domain.Entities.Employee(Guid.NewGuid(), "Fake Name", Gender.Female, referenceNumber);

        var updatedEmployee = employee.Update(employee);

        Assert.True(updatedEmployee.Equals(employee));
    }
}