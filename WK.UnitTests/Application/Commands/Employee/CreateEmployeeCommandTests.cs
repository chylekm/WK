using Moq;
using WK.Application.Commands.Employee.CreateEmployeeCommand;
using WK.Application.Dtos;
using WK.Application.Interfaces;
using WK.Domain.Entities;
using WK.Domain.Enums;

namespace WK.UnitTests.Application.Commands.Employee;

public class CreateEmployeeCommandTests
{
    [Fact]
    public async Task Should_ReturnCreatedEmployee_When_DtoIsValid()
    {
        //Arrange
        var referenceNumber = new ReferenceNumber("00000001");
        var employee = new WK.Domain.Entities.Employee(Guid.NewGuid(), "Fake Name", Gender.Female, referenceNumber);
        var repositoryMock = new Mock<IEmployeeRepository>();
        repositoryMock
            .Setup(r => r.Create(employee, CancellationToken.None))
            .ReturnsAsync(employee);

        var handler = new CreateEmployeeCommandHandler(repositoryMock.Object);
        var command = new CreateEmployeeCommand(employee);
        
        //Act 
        var result = await handler.Handle(command, CancellationToken.None);

        //Assert
        Assert.Equal(employee.Name, result.Name);
        Assert.Equal(employee.Gender, result.Gender); 
        Assert.Equal(referenceNumber, result.ReferenceNumber);
        
    }
}