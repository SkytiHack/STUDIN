using System;
using System.Linq;

public class Anagram
{
    private readonly string _base;
    private readonly string _sorted;

    public Anagram(string baseWord)
    {
        _base = baseWord.ToLowerInvariant();
        _sorted = Sort(_base);
    }

    private static string Sort(string s) => new string(s.OrderBy(c => c).ToArray());

    public string[] FindAnagrams(string[] potentialMatches) =>
        potentialMatches.Where(w =>
        {
            var lower = w.ToLowerInvariant();
            return lower != _base && Sort(lower) == _sorted;
        }).ToArray();
}
