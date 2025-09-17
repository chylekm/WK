using MediatR;
using WK.Application.Dtos;
using WK.Application.Interfaces;

namespace WK.Application.Commands.Employee.UpdateEmployeeCommand;

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Domain.Entities.Employee>
{
    private readonly IEmployeeRepository _repository;

    public UpdateEmployeeCommandHandler(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public Task<Domain.Entities.Employee> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        return _repository.Update(request.employee, cancellationToken);
    }
}