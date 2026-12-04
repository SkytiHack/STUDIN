using System;
using System.Linq;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        return new string(text.Select(c =>
            char.IsUpper(c) ? (char)('A' + (c - 'A' + shiftKey) % 26) :
            char.IsLower(c) ? (char)('a' + (c - 'a' + shiftKey) % 26) : c).ToArray());
    }
}
