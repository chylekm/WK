using MediatR;
using WK.Application.Dtos;
using WK.Application.Interfaces;

namespace WK.Application.Commands.Employee.CreateEmployeeCommand;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Domain.Entities.Employee>
{
    private readonly IEmployeeRepository _repository;

    public CreateEmployeeCommandHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public Task<Domain.Entities.Employee> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        return _repository.Create(request.employee, cancellationToken);
    }
}