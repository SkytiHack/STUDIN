using System.Linq;
using System.Text;

public static class Transpose
{
    public static string String(string input)
    {
        if (input.Length == 0) return "";

        var lines = input.Split('\n');
        int max = lines.Max(l => l.Length);
        var rows = new string[max];

        for (int i = 0; i < max; i++)
        {
            int last = -1;
            for (int k = 0; k < lines.Length; k++)
                if (lines[k].Length > i) last = k;

            var sb = new StringBuilder();
            for (int k = 0; k <= last; k++)
                sb.Append(lines[k].Length > i ? lines[k][i] : ' ');
            rows[i] = sb.ToString();
        }
        return string.Join("\n", rows);
    }
}
