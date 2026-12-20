namespace WorldsAdrift.Domain.World.Resources;

/// <param name="Tree">The tree a player aims at.</param>
/// <param name="Section">The section of that tree.</param>
/// <param name="IsUpperHalf">Whether the player aims at the upper half of the section, to cut above it.</param>
public sealed record TreeAim(EntityId Tree, int Section, bool IsUpperHalf)
{
    public static TreeAim None { get; } = new(new EntityId(-1), Section: -1, IsUpperHalf: false);
}
