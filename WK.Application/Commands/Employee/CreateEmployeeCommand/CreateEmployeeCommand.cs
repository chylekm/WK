using MediatR;
using WK.Application.Dtos;

namespace WK.Application.Commands.Employee.CreateEmployeeCommand;
public record CreateEmployeeCommand(Domain.Entities.Employee employee) : IRequest<Domain.Entities.Employee>; 