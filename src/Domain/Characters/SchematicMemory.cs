using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.Characters;

/// <summary>The schematics a character learned. There is a limit for each place where they can be crafted.</summary>
public sealed class SchematicMemory(int extraSlots = 0, IEnumerable<Schematic>? schematics = null)
{
    private const int SlotsForShipParts = 20;
    private const int SlotsForOthers = 10;

    private readonly List<Schematic> _schematics = [.. schematics ?? []];

    public IReadOnlyList<Schematic> Schematics => _schematics;

    /// <summary>What was added to every limit by spending knowledge.</summary>
    public int ExtraSlots { get; private set; } = extraSlots;

    public int SlotsFor(CraftingPlace place) =>
        ExtraSlots + (place is CraftingPlace.AssemblyStation ? SlotsForShipParts : SlotsForOthers);

    public Schematic? Find(string id) => _schematics.Find(schematic => schematic.Id == id);

    public bool HasRoomFor(IReadOnlyCollection<Schematic> schematics) =>
        schematics.Where(IsNew).GroupBy(schematic => schematic.Place).All(group =>
            _schematics.Count(schematic => schematic.Place == group.Key) + group.Count() <= SlotsFor(group.Key));

    public void Learn(IReadOnlyCollection<Schematic> schematics) => _schematics.AddRange([.. schematics.Where(IsNew)]);

    public bool Forget(string id) => _schematics.RemoveAll(schematic => schematic.Id == id) > 0;

    public void AddSlots(int count) => ExtraSlots += count;

    private bool IsNew(Schematic schematic) => !schematic.IsCommon && Find(schematic.Id) is null;
}
