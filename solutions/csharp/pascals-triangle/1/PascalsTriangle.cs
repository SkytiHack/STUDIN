using System.Collections.Generic;

public static class PascalsTriangle
{
    public static IEnumerable<IEnumerable<int>> Calculate(int rows)
    {
        var previous = new List<int>();
        for (int i = 0; i < rows; i++)
        {
            var row = new List<int> { 1 };
            for (int j = 1; j < previous.Count; j++)
                row.Add(previous[j - 1] + previous[j]);
            if (i > 0) row.Add(1);
            previous = row;
            yield return row;
        }
    }
}
