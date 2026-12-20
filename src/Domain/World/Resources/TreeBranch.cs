namespace WorldsAdrift.Domain.World.Resources;

/// <param name="Root">The section it grows from.</param>
/// <param name="Sections">Its own sections, from the root to the tip.</param>
public sealed record TreeBranch(int Root, IReadOnlyList<int> Sections);
