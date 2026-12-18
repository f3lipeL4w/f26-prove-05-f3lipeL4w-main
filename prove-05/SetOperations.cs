namespace prove_05;

public static class SetOperations
{
    /// <summary>
    /// Performs a set intersection operation.
    /// </summary>
    public static HashSet<int> Intersection(HashSet<int> set1, HashSet<int> set2)
    {
        var result = new HashSet<int>();
        foreach (var item in set1)
        {
            if (set2.Contains(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    /// <summary>
    /// Performs a set union operation.
    /// </summary>
    public static HashSet<int> Union(HashSet<int> set1, HashSet<int> set2)
    {
        var result = new HashSet<int>();
        foreach (var item in set1)
        {
            result.Add(item);
        }

        foreach (var item in set2)
        {
            result.Add(item);
        }

        return result;
    }

    /// <summary>
    /// Finds all symmetric pairs of two-character words in O(n) expected time.
    /// </summary>
    public static List<(string, string)> FindPairs(string[] words)
    {
        var results = new List<(string, string)>();
        var remaining = new HashSet<string>();

        foreach (var word in words)
        {
            remaining.Add(word);
        }

        foreach (var word in words)
        {
            if (!remaining.Contains(word))
            {
                continue;
            }

            var reverse = new string(word.Reverse().ToArray());

            if (word[0] != word[1] && remaining.Contains(reverse))
            {
                results.Add((word, reverse));
                remaining.Remove(word);
                remaining.Remove(reverse);
            }
            else
            {
                remaining.Remove(word);
            }
        }

        return results;
    }
}
