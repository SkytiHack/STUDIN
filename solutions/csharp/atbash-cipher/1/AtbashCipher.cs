using System.Linq;
using System.Text;

public static class AtbashCipher
{
    private static string Transform(string s) =>
        new string(s.ToLowerInvariant()
            .Where(c => (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
            .Select(c => c >= 'a' && c <= 'z' ? (char)('z' - (c - 'a')) : c)
            .ToArray());

    public static string Encode(string plainValue)
    {
        var t = Transform(plainValue);
        var sb = new StringBuilder();
        for (int i = 0; i < t.Length; i++)
        {
            if (i > 0 && i % 5 == 0) sb.Append(' ');
            sb.Append(t[i]);
        }
        return sb.ToString();
    }

    public static string Decode(string encodedValue) => Transform(encodedValue);
}
