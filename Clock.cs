using System;

public class Clock : IEquatable<Clock>
{
    private readonly int totalMinutes; // зберігаємо час у хвилинах від 00:00

    public Clock(int hours, int minutes)
    {
        totalMinutes = ((hours * 60 + minutes) % (24 * 60) + (24 * 60)) % (24 * 60);
    }

    public Clock Add(int minutesToAdd)
    {
        return new Clock(0, totalMinutes + minutesToAdd);
    }

    public Clock Subtract(int minutesToSubtract)
    {
        return new Clock(0, totalMinutes - minutesToSubtract);
    }

    public override string ToString()
    {
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;
        return $"{hours:D2}:{minutes:D2}";
    }

    // Реалізація рівності
    public override bool Equals(object obj)
    {
        return Equals(obj as Clock);
    }

    public bool Equals(Clock other)
    {
        if (other is null) return false;
        return totalMinutes == other.totalMinutes;
    }

    public override int GetHashCode()
    {
        return totalMinutes.GetHashCode();
    }
}