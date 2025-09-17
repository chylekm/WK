using System.Diagnostics;
using WK.Domain.Common;
using WK.Domain.Enums;

namespace WK.Domain.Entities;

public class Employee : BaseEntity, IEquatable<Employee>
{
    public Employee(Guid? id, string name, Gender? gender, ReferenceNumber? referenceNumber)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));  
        Gender = gender ?? throw new ArgumentNullException(nameof(gender)); 
        ReferenceNumber = referenceNumber ?? throw new ArgumentNullException(nameof(referenceNumber));
    }
    
    public string? Name { get; init; }
    public Gender Gender { get; init; }
    public ReferenceNumber ReferenceNumber { get; init; }
    
    public bool Equals(Employee? other) => other is not null && Id == other.Id 
                                           && Name == other.Name && Gender == other.Gender 
                                           && ReferenceNumber.Value == other.ReferenceNumber.Value;
    
    public Employee Update(Employee employee)
    {
        return new Employee(employee.Id, employee.Name, employee.Gender, employee.ReferenceNumber);
    }
}