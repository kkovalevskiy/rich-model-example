using System.Numerics;
using Vogen;

namespace RichDomainModel.ValueObjects;

[ValueObject<int>]
[Instance("Zero", 0)]
public readonly partial struct Count : IComparisonOperators<Count, Count, bool>
{
    public Count Increase() => From(Value + 1);
    public Count Decrease() => From(Value - 1);

    private static Validation Validate(int input)
    {
        bool isValid = input >= 0; // todo: your validation
        return isValid ? Validation.Ok : Validation.Invalid("Value can not be negative");
    }

    public static bool operator >(Count left, Count right) => left.CompareTo(right) > 0;

    public static bool operator >=(Count left, Count right) => left.CompareTo(right) >= 0;

    public static bool operator <(Count left, Count right) => left.CompareTo(right) < 0;

    public static bool operator <=(Count left, Count right) => left.CompareTo(right) <= 0;
}