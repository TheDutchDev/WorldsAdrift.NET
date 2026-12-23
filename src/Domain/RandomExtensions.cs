namespace WorldsAdrift.Domain;

public static class RandomExtensions
{
    public static float Between(this Random random, float least, float most) => least + (random.NextSingle() * (most - least));
}
