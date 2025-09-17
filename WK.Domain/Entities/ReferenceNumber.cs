namespace WK.Domain.Entities;

public class ReferenceNumber : IEquatable<ReferenceNumber>
{
    public string Value { get; }

    public ReferenceNumber(string value)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(value, @"^\d{8}$"))
            throw new ArgumentException("Reference number must be exactly 8 digits.");
        Value = value;
    }
    
    public static ReferenceNumber FromInt(int number)
        => new ReferenceNumber(number.ToString("D8"));
    
    public bool Equals(ReferenceNumber? other) => other is not null && Value == other.Value;
}