using System;
using System.Collections.Generic;
using System.Linq;

public static class AllYourBase
{
    public static int[] Rebase(int inputBase, int[] inputDigits, int outputBase)
    {
        if (inputBase < 2)
            throw new ArgumentException("input base must be >= 2");
        if (outputBase < 2)
            throw new ArgumentException("output base must be >= 2");
        if (inputDigits.Any(d => d < 0 || d >= inputBase))
            throw new ArgumentException("all digits must satisfy 0 <= d < inputBase");

        // Treat empty input as zero
        if (inputDigits.Length == 0)
            return new int[] { 0 };

        // Convert input digits to integer value
        int value = 0;
        foreach (var digit in inputDigits)
        {
            value = value * inputBase + digit;
        }

        // Handle zero specially
        if (value == 0)
            return new int[] { 0 };

        // Convert integer value to output base
        List<int> outputDigits = new List<int>();
        while (value > 0)
        {
            outputDigits.Add(value % outputBase);
            value /= outputBase;
        }

        outputDigits.Reverse();
        return outputDigits.ToArray();
    }
}