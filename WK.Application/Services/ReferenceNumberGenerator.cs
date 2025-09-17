using WK.Application.Interfaces;
using WK.Domain.Entities;

namespace WK.Domain.Services;

public class ReferenceNumberGenerator: IReferenceNumberGenerator
{
    private readonly IEmployeeRepository _employeeRepository;

    public ReferenceNumberGenerator(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<ReferenceNumber> GenerateAsync(CancellationToken cancellationToken)
    { 
        var max = await _employeeRepository.GetMaxReferenceNumberAsync();
        return ReferenceNumber.FromInt(max + 1);
    }
}