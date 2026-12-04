using System;
using System.Text.RegularExpressions;

public static class Wordy
{
    public static int Answer(string question)
    {
        var m = Regex.Match(question, @"^What is (.+)\?$");
        if (!m.Success) throw new ArgumentException("Unknown question");

        var tokens = m.Groups[1].Value
            .Replace("multiplied by", "multiplied")
            .Replace("divided by", "divided")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int result = Parse(tokens[0]);
        for (int i = 1; i < tokens.Length; i += 2)
        {
            if (i + 1 >= tokens.Length) throw new ArgumentException("Syntax error");
            int value = Parse(tokens[i + 1]);
            result = tokens[i] switch
            {
                "plus" => result + value,
                "minus" => result - value,
                "multiplied" => result * value,
                "divided" => result / value,
                _ => throw new ArgumentException("Unknown operation")
            };
        }
        return result;
    }

    private static int Parse(string s) =>
        int.TryParse(s, out var v) ? v : throw new ArgumentException("Not a number");
}
