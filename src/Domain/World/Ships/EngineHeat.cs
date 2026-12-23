namespace WorldsAdrift.Domain.World.Ships;

/// <summary>
/// An engine that works hard gets hot. When it is too hot, it stops until it has cooled down. The formula and its numbers were
/// measured by players of the original game. At which temperature an engine starts again was not, so that is a guess.
/// </summary>
/// <param name="power">The quality of that name.</param>
/// <param name="limit">The quality that is called the overheat limit.</param>
/// <param name="cooling">The cooling factor of its materials.</param>
public sealed class EngineHeat(float power, float limit, float cooling)
{
    public const float Overheated = 500;
    public const float CoolEnough = 250;

    private const float Least = 1;
    private const float HeatingPerPower = 1.479f;
    private const float HeatingPerLimit = 1.118f;

    private readonly float _heating = 0.6855f * MathF.Pow(MathF.Max(power, Least), HeatingPerPower) / MathF.Pow(MathF.Max(limit, Least), HeatingPerLimit);

    private readonly float _cooling = 0.001596f
        * MathF.Pow(MathF.Max(cooling, Least), 0.52f) * MathF.Pow(MathF.Max(limit, Least), 0.25f) / MathF.Pow(MathF.Max(power, Least), 0.335f);

    public float Temperature { get; private set; }

    public bool IsOverheated { get; private set; }

    /// <param name="effort">How fast the engine turns, from 0 to 1.</param>
    /// <param name="elapsed">For how long.</param>
    /// <returns>Whether anything changed.</returns>
    public bool Advance(float effort, TimeSpan elapsed)
    {
        float before = Temperature;
        float balance = _heating * MathF.Pow(effort, HeatingPerPower) / _cooling;
        Temperature = balance + ((Temperature - balance) * MathF.Exp(-_cooling * (float)elapsed.TotalSeconds));
        Temperature = Temperature < Least && effort == 0 ? 0 : MathF.Min(Temperature, Overheated);
        IsOverheated = Temperature >= Overheated || (IsOverheated && Temperature > CoolEnough);
        return Temperature != before;
    }
}
