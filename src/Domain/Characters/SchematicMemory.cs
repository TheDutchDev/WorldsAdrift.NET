using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.Characters;

/// <summary>The schematics a character learned. There is a limit for each place where they can be crafted.</summary>
public sealed class SchematicMemory
{
    private const int SlotsForShipParts = 20;
    private const int SlotsForOthers = 10;

    private readonly Dictionary<string, int> _cipherSlots;
    private readonly List<Schematic> _schematics;

    public SchematicMemory(
        int extraSlots = 0, IEnumerable<Schematic>? schematics = null, IReadOnlyDictionary<string, int>? cipherSlots = null)
    {
        ExtraSlots = extraSlots;
        _cipherSlots = new Dictionary<string, int>(cipherSlots ?? new Dictionary<string, int>());
        _schematics = [.. (schematics ?? []).Select(Fit)];
    }

    public IReadOnlyList<Schematic> Schematics => _schematics;

    /// <summary>What was added to every limit by spending knowledge.</summary>
    public int ExtraSlots { get; private set; }

    /// <summary>How many ciphers fit in each schematic, by the group of the schematic.</summary>
    public IReadOnlyDictionary<string, int> CipherSlots => _cipherSlots;

    public int SlotsFor(CraftingPlace place) =>
        ExtraSlots + (place is CraftingPlace.AssemblyStation ? SlotsForShipParts : SlotsForOthers);

    public Schematic? Find(string id) => _schematics.Find(schematic => schematic.Id == id);

    public bool HasRoomFor(IReadOnlyCollection<Schematic> schematics) =>
        schematics.Where(IsNew).GroupBy(schematic => schematic.Place).All(group =>
            _schematics.Count(schematic => schematic.Place == group.Key) + group.Count() <= SlotsFor(group.Key));

    public void Learn(IReadOnlyCollection<Schematic> schematics) => _schematics.AddRange([.. schematics.Where(IsNew).Select(Fit)]);

    public bool Forget(string id) => _schematics.RemoveAll(schematic => schematic.Id == id) > 0;

    public void AddSlots(int count) => ExtraSlots += count;

    /// <summary>Makes room for another cipher in every schematic of a group, also in those that are still to be learned.</summary>
    public void AddCipherSlot(string group)
    {
        _cipherSlots[group] = _cipherSlots.GetValueOrDefault(group) + 1;
        for (int index = 0; index < _schematics.Count; index++)
        {
            _schematics[index] = Fit(_schematics[index]);
        }
    }

    /// <summary>Fills or, with null, clears a slot of a schematic. Returns the changed schematic, or null when that is not possible.</summary>
    public Schematic? PutCipher(string id, int slot, Cipher? cipher)
    {
        int index = _schematics.FindIndex(schematic => schematic.Id == id);
        return index >= 0 && _schematics[index].WithCipher(slot, cipher) is { } changed ? _schematics[index] = changed : null;
    }

    private Schematic Fit(Schematic schematic) => schematic.WithCipherSlots(_cipherSlots.GetValueOrDefault(schematic.Group));

    private bool IsNew(Schematic schematic) => !schematic.IsCommon && Find(schematic.Id) is null;
}
