using System;
using System.Linq;

public static class CryptoSquare
{
    public static string Ciphertext(string plaintext)
    {
        var s = new string(plaintext.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
        if (s.Length == 0) return "";

        int cols = (int)Math.Ceiling(Math.Sqrt(s.Length));
        int rows = cols * (cols - 1) >= s.Length ? cols - 1 : cols;
        s = s.PadRight(rows * cols);

        return string.Join(" ", Enumerable.Range(0, cols).Select(col =>
            new string(Enumerable.Range(0, rows).Select(row => s[row * cols + col]).ToArray())));
    }
}
