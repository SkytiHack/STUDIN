public static class IsbnVerifier
{
    public static bool IsValid(string number)
    {
        var s = number.Replace("-", "");
        if (s.Length != 10) return false;

        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            int digit;
            if (s[i] >= '0' && s[i] <= '9') digit = s[i] - '0';
            else if (s[i] == 'X' && i == 9) digit = 10;
            else return false;
            sum += digit * (10 - i);
        }
        return sum % 11 == 0;
    }
}
