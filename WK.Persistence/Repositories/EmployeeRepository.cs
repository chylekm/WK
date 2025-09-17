using WK.Application.Dtos;
using WK.Application.Interfaces;
using WK.Domain.Entities;

namespace WK.Persistence.Repositories;

public class EmployeeRepository(AppDbContext context) : IEmployeeRepository
{
    public Task<Employee> Create(Employee employee, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Employee> Update(Employee employee, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<int> GetMaxReferenceNumberAsync()
    {
        throw new NotImplementedException();
    }
}