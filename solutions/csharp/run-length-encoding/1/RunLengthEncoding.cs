using System.Text.RegularExpressions;

public static class RunLengthEncoding
{
    public static string Encode(string input) =>
        Regex.Replace(input, @"(.)\1+", m => m.Value.Length + m.Groups[1].Value);

    public static string Decode(string input) =>
        Regex.Replace(input, @"(\d+)(\D)", m => new string(m.Groups[2].Value[0], int.Parse(m.Groups[1].Value)));
}
