using System.Collections.Generic;

public static class PrimeFactors
{
    public static long[] Factors(long number)
    {
        var result = new List<long>();
        for (long d = 2; d * d <= number; d++)
        {
            while (number % d == 0)
            {
                result.Add(d);
                number /= d;
            }
        }
        if (number > 1) result.Add(number);
        return result.ToArray();
    }
}
