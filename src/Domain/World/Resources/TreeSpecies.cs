using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Resources;

/// <param name="Id">Also the name of the prefab.</param>
/// <param name="Wood">The item type of its wood.</param>
/// <param name="Sections">The number of pieces it can fall apart into.</param>
/// <param name="Trunk">How many of the first sections cannot be cut, and stay in the ground.</param>
/// <param name="Branches">How the sections hang together.</param>
/// <param name="Shapes">The parts of every section that other things can touch.</param>
public sealed record TreeSpecies(
    string Id,
    string Wood,
    int Sections,
    int Trunk,
    IReadOnlyList<TreeBranch> Branches,
    IReadOnlyList<IReadOnlyList<CollisionPart>> Shapes)
{
    private const float WoodFriction = 0.525f;

    /// <summary>One bit for every section.</summary>
    public int AllSections => (1 << Sections) - 1;

    /// <summary>
    /// Returns the sections that come off when a tree is cut, or 0 when nothing does.
    /// These are the rules of the game's own physics program.
    /// </summary>
    /// <param name="present">The sections that the tree still has.</param>
    /// <param name="section">The section that is hit.</param>
    /// <param name="isUpperHalf">Whether it is hit in its upper half, which cuts the next section off instead.</param>
    public int CutOff(int present, int section, bool isUpperHalf)
    {
        for (int? target = section; target is { } cut && IsPresent(present, cut); target = SectionAbove(present, cut))
        {
            bool wantsNext = isUpperHalf && cut == section && SectionAbove(present, cut) is not null;
            int fallen = cut < Trunk || wantsNext ? 0 : SectionsFrom(cut) & present;
            if (fallen != 0 && fallen != present)
            {
                return fallen;
            }
        }

        return 0;
    }

    /// <summary>Returns the shape of a tree that has only the given sections.</summary>
    public BodyModel BodyOf(int present)
    {
        IReadOnlyList<int> sections = [.. Enumerable.Range(0, Shapes.Count).Where(section => IsPresent(present, section))];
        return new BodyModel(Id, Mass: Math.Max(1, sections.Count), Drag: 0, WoodFriction, [.. sections.SelectMany(section => Shapes[section])]);
    }

    private static bool IsPresent(int sections, int section) => section is >= 0 and < 32 && (sections >> section & 1) != 0;

    private int? SectionAbove(int present, int section)
    {
        foreach (TreeBranch branch in Branches)
        {
            int next = branch.Root == section ? 0 : branch.Sections.ToList().IndexOf(section) + 1;
            bool continues = (branch.Root == section || next > 0) && next < branch.Sections.Count;
            if (continues && IsPresent(present, branch.Sections[next]))
            {
                return branch.Sections[next];
            }
        }

        return null;
    }

    /// <summary>The section itself, and everything that grows from it.</summary>
    private int SectionsFrom(int section)
    {
        int sections = 1 << section;
        foreach (TreeBranch branch in Branches)
        {
            foreach (int next in branch.Sections.SkipWhile(own => own != section))
            {
                sections |= 1 << next;
                foreach (TreeBranch child in Branches.Where(child => child.Root == next))
                {
                    sections |= SectionsFrom(child.Sections[0]);
                }
            }
        }

        return sections;
    }
}
