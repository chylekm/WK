using MediatR; 

namespace WK.Application.Commands.Employee.UpdateEmployeeCommand;

public record UpdateEmployeeCommand(Domain.Entities.Employee employee) : IRequest<Domain.Entities.Employee>; 