using WK.Application.Commands.Employee.CreateEmployeeCommand;
using WK.Application.Dtos;
using WK.Domain.Entities;
using WK.Domain.Enums;

namespace WK.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee> Create(Employee employee, CancellationToken cancellationToken);
    Task<Employee> Update(Employee employee, CancellationToken cancellationToken);
    Task<int> GetMaxReferenceNumberAsync();
}