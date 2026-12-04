using System;
using System.Linq;

public static class Bob
{
    public static string Response(string statement)
    {
        var s = statement.Trim();
        if (s.Length == 0) return "Fine. Be that way!";
        bool question = s.EndsWith("?");
        bool yell = s.Any(char.IsLetter) && s.ToUpperInvariant() == s;
        if (question && yell) return "Calm down, I know what I'm doing!";
        if (yell) return "Whoa, chill out!";
        if (question) return "Sure.";
        return "Whatever.";
    }
}
