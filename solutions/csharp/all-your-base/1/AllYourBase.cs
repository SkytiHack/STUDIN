using System;
using System.Collections.Generic;
using System.Linq;

public static class AllYourBase
{
    public static int[] Rebase(int inputBase, int[] inputDigits, int outputBase)
    {
        if (inputBase < 2 || outputBase < 2)
            throw new ArgumentException("Base must be at least 2");
        if (inputDigits.Any(d => d < 0 || d >= inputBase))
            throw new ArgumentException("Invalid digit");

        long value = 0;
        foreach (var d in inputDigits) value = value * inputBase + d;
        if (value == 0) return new[] { 0 };

        var result = new List<int>();
        while (value > 0)
        {
            result.Insert(0, (int)(value % outputBase));
            value /= outputBase;
        }
        return result.ToArray();
    }
}
