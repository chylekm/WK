using WK.Domain.Entities;

namespace WK.Application.Interfaces;

public interface IReferenceNumberGenerator
{
    Task<ReferenceNumber> GenerateAsync(CancellationToken cancellationToken);
}