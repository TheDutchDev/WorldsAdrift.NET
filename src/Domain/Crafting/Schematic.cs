namespace WorldsAdrift.Domain.Crafting;

/// <param name="Group">The heading in the client's list of schematics.</param>
public sealed record Schematic(
    string Id, string Title, string Group, TimeSpan TimeToCraft, Product Product, IReadOnlyList<Requirement> Requirements)
{
    public CraftingPlace Place { get; init; }

    /// <summary>Everyone knows a common schematic from the start.</summary>
    public bool IsCommon { get; init; }

    /// <summary>What makes it different from other schematics of the same part, or null when there is only one.</summary>
    public Design? Invention { get; init; }

    /// <summary>What is in each slot for ciphers that can be used.</summary>
    public IReadOnlyList<Cipher?> Ciphers { get; init; } = [];

    /// <summary>The invention, with what the ciphers change. Things are built like this.</summary>
    public Design? Design => Ciphers.OfType<Cipher>().Aggregate(Invention, (design, cipher) => design?.With(cipher));

    /// <summary>The item, or the category of items, that gives what is made from that slot a colour.</summary>
    public string? DyeFor(int slot) => Product.DyeFor(Requirements[slot]);

    /// <summary>Only inventions have room for ciphers.</summary>
    public Schematic WithCipherSlots(int count) => Invention is null
        ? this
        : this with { Ciphers = [.. Enumerable.Range(0, count).Select(Ciphers.ElementAtOrDefault)] };

    /// <summary>Fills or, with null, clears a slot. What was in it is lost. Returns null when that is not possible.</summary>
    public Schematic? WithCipher(int slot, Cipher? cipher) =>
        slot >= 0 && slot < Ciphers.Count && (cipher is null || cipher.Group == Group)
            ? this with { Ciphers = [.. Ciphers.Select((present, index) => index == slot ? cipher : present)] }
            : null;
}
