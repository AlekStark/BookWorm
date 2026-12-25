namespace BookWormWeb.Services;

public static class CoverPalette
{
    private static readonly (string From, string To)[] Palette =
    {
        ("#4a7fb5", "#2e5a8f"),
        ("#b5574a", "#8f3930"),
        ("#5f9e6e", "#3f7a50"),
        ("#a67c4a", "#7d5a2e"),
        ("#7a5fa0", "#5a4180"),
        ("#4aa0a6", "#2e7d84"),
        ("#a04a7c", "#7d2e5f"),
        ("#6b8e23", "#4f6b1a")
    };

    public static (string From, string To) GetGradient(string seed)
    {
        if (string.IsNullOrEmpty(seed))
        {
            return Palette[0];
        }

        uint hash = 2166136261;
        foreach (char c in seed)
        {
            hash ^= c;
            hash *= 16777619;
        }

        return Palette[hash % Palette.Length];
    }
}
