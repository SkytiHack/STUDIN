using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class WordCount
{
    public static IDictionary<string, int> CountWords(string phrase) =>
        Regex.Matches(phrase.ToLowerInvariant(), @"[a-z0-9]+(?:'[a-z0-9]+)*")
            .Cast<Match>()
            .Select(m => m.Value)
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());
}
