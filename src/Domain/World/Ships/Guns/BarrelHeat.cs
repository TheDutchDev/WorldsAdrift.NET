namespace WorldsAdrift.Domain.World.Ships.Guns;

/// <summary>A gun gets hotter with every shot. When it is too hot, it has to cool down first. How fast that goes is a guess.</summary>
/// <param name="cooling">The cooling factor of its materials.</param>
public sealed class BarrelHeat(float cooling = BarrelHeat.UsualCooling)
{
    public const float Overheated = 100;
    public const float CoolEnough = 50;

    /// <summary>The cooling factor of iron.</summary>
    public const float UsualCooling = 25;

    private const float CoolingPerSecond = 4;

    /// <summary>The same as for engines.</summary>
    private const float EffectOfCooling = 0.52f;
    private static readonly TimeSpan TimeToRest = TimeSpan.FromSeconds(8);

    private readonly float _coolingPerSecond =
        CoolingPerSecond * MathF.Pow((cooling > 0 ? cooling : UsualCooling) / UsualCooling, EffectOfCooling);

    private TimeSpan _rested;

    public float Temperature { get; private set; }

    public bool IsOverheated { get; private set; }

    public void Rise(float heat)
    {
        Temperature = MathF.Min(Overheated, Temperature + heat);
        IsOverheated |= Temperature >= Overheated;
        _rested = TimeSpan.Zero;
    }

    /// <summary>Returns whether anything changed.</summary>
    public bool Fall(TimeSpan elapsed)
    {
        _rested += elapsed;
        if (Temperature == 0 || (!IsOverheated && _rested < TimeToRest))
        {
            return false;
        }

        Temperature = MathF.Max(0, Temperature - (_coolingPerSecond * (float)elapsed.TotalSeconds));
        IsOverheated &= Temperature > CoolEnough;
        return true;
    }
}
