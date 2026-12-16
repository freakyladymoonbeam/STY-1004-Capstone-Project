using System.Text.RegularExpressions;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.Domain.ValueObjects;

public sealed record SerialNumber
{
    public string Value { get; }

    public SerialNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !Regex.IsMatch(value, @"^DEV-[0-9]{5}$"))
        {
            throw new DomainException(
                "Serial number must match format DEV-12345.");
        }

        Value = value;
    }

    public override string ToString()
    {
        return Value;
    }
}