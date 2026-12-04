using System;
using System.Collections.Generic;

public enum SublistType
{
    Equal,
    Unequal,
    Superlist,
    Sublist
}

public static class Sublist
{
    public static SublistType Classify<T>(List<T> list1, List<T> list2)
        where T : IComparable
    {
        if (list1.Count == list2.Count && Contains(list1, list2)) return SublistType.Equal;
        if (Contains(list2, list1)) return SublistType.Sublist;
        if (Contains(list1, list2)) return SublistType.Superlist;
        return SublistType.Unequal;
    }

    private static bool Contains<T>(List<T> big, List<T> small) where T : IComparable
    {
        for (int i = 0; i + small.Count <= big.Count; i++)
        {
            int j = 0;
            while (j < small.Count && big[i + j].CompareTo(small[j]) == 0) j++;
            if (j == small.Count) return true;
        }
        return false;
    }
}
