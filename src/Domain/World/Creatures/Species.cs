namespace WorldsAdrift.Domain.World.Creatures;

/// <summary>What all creatures of one kind have in common.</summary>
/// <param name="Prefab">What it looks like.</param>
/// <param name="Body">The name of its shape, for when it falls.</param>
/// <param name="Herds">How many groups live on an island.</param>
/// <param name="HerdSize">How many creatures there are in a group.</param>
/// <param name="CruisingSpeed">In metres per second, when nothing is the matter.</param>
/// <param name="TopSpeed">In metres per second, when it attacks.</param>
/// <param name="Agility">How fast it can change its speed or direction, in metres per second, every second.</param>
/// <param name="TerritoryRadius">How close a player can come before it attacks, in metres. 0 when it leaves players alone.</param>
/// <param name="RetreatDistance">How far it flies away between two attacks, in metres.</param>
/// <param name="Meat">The item that is left of it.</param>
public sealed record Species(
    string Id,
    string Name,
    string Description,
    string Prefab,
    string Body,
    Habitat Habitat,
    int Herds,
    int HerdSize,
    float Health,
    float CruisingSpeed,
    float TopSpeed,
    float Agility,
    float TerritoryRadius,
    float RetreatDistance,
    string Meat);
