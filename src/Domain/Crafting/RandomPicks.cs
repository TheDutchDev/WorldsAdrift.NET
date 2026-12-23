namespace WorldsAdrift.Domain.Crafting;

internal static class RandomPicks
{
    public static T Pick<T>(this Random random, IReadOnlyList<T> options) => options[random.Next(options.Count)];
}
