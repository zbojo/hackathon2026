namespace Hackathon.Application.KnowledgeBase;

public static class ClinicalTerms
{
    /// <summary>
    /// True when two MedDRA terms name the same condition or one is a more specific form of the other
    /// ("Oedema" and "Oedema peripheral"). We have no MedDRA hierarchy, so word containment stands in for it.
    /// </summary>
    public static bool Match(string first, string second)
    {
        if (string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var firstWords = Words(first);
        var secondWords = Words(second);
        return firstWords.IsSubsetOf(secondWords) || secondWords.IsSubsetOf(firstWords);
    }

    private static HashSet<string> Words(string term) =>
        term.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => w.ToLowerInvariant()).ToHashSet();
}
