using System.Linq;
using System.Text.RegularExpressions;

public static class PigLatin
{
    public static string Translate(string word) =>
        string.Join(" ", word.Split(' ').Select(TranslateWord));

    private static string TranslateWord(string w)
    {
        if (Regex.IsMatch(w, "^([aeiou]|xr|yt)")) return w + "ay";
        var m = Regex.Match(w, "^([^aeiouy]*qu|[^aeiou]+?(?=y)|[^aeiou]+)(.*)$");
        return m.Groups[2].Value + m.Groups[1].Value + "ay";
    }
}
