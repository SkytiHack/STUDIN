using System;
using System.Linq;

public static class LargestSeriesProduct
{
    public static long GetLargestProduct(string digits, int span)
    {
        if (span < 0 || span > digits.Length || digits.Any(c => !char.IsDigit(c)))
            throw new ArgumentException("Invalid input");
        long best = 0;
        for (int i = 0; i + span <= digits.Length; i++)
        {
            long p = 1;
            for (int j = i; j < i + span; j++) p *= digits[j] - '0';
            best = Math.Max(best, p);
        }
        return best;
    }
}
