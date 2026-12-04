using System;

public class Clock : IEquatable<Clock>
{
    private readonly int _minutes;

    public Clock(int hours, int minutes)
    {
        _minutes = (int)((((long)hours * 60 + minutes) % 1440 + 1440) % 1440);
    }

    public Clock Add(int minutesToAdd) => new Clock(0, _minutes + minutesToAdd);

    public Clock Subtract(int minutesToSubtract) => new Clock(0, _minutes - minutesToSubtract);

    public override string ToString() => $"{_minutes / 60:D2}:{_minutes % 60:D2}";

    public bool Equals(Clock other) => other is not null && other._minutes == _minutes;

    public override bool Equals(object obj) => Equals(obj as Clock);

    public override int GetHashCode() => _minutes;
}
