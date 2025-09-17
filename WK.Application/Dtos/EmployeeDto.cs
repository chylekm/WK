namespace WK.Application.Dtos;

public class EmployeeDto(Guid id, string name, Enum gender)
{
    public Guid Id { get; set; } = id;
    public string Name { get; set; } = name;
    public Enum Gender { get; set; } = gender;
    public Guid ReferenceNumber { get; set; }
}