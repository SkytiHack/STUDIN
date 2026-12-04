public static class Luhn
{
    public static bool IsValid(string number)
    {
        var s = number.Replace(" ", "");
        if (s.Length <= 1) return false;

        int sum = 0;
        bool doubleIt = false;
        for (int i = s.Length - 1; i >= 0; i--)
        {
            char c = s[i];
            if (c < '0' || c > '9') return false;
            int d = c - '0';
            if (doubleIt)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }
            sum += d;
            doubleIt = !doubleIt;
        }
        return sum % 10 == 0;
    }
}
