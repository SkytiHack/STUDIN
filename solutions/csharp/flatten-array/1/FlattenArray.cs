using System.Collections;

public static class FlattenArray
{
    public static IEnumerable Flatten(IEnumerable input)
    {
        foreach (var item in input)
        {
            if (item is IEnumerable nested && item is not string)
            {
                foreach (var inner in Flatten(nested))
                    yield return inner;
            }
            else if (item != null)
            {
                yield return item;
            }
        }
    }
}
