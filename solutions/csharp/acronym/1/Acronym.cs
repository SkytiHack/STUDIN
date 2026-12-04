using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        return string.Concat(Regex.Split(phrase, "[^A-Za-z']+")
            .Where(w => w.Length > 0)
            .Select(w => char.ToUpperInvariant(w[0])));
    }
}
