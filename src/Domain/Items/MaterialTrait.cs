namespace WorldsAdrift.Domain.Items;

/// <summary>
/// What a wood or metal is good at. The original never named these. They follow from what players measured: every bonus of a
/// material to a ship part is one of these times a number that belongs to the place in the part.
/// </summary>
public enum MaterialTrait
{
    /// <summary>Gives power, range and thrift.</summary>
    Endurance,

    /// <summary>Lets a part get hotter.</summary>
    HeatResistance,

    /// <summary>Gives speed to moving parts.</summary>
    Flexibility,

    /// <summary>Makes a casing last.</summary>
    Hardness,

    /// <summary>Makes the crystals in a sky core lift more.</summary>
    Conductivity,
}
