using System.Numerics;

namespace WorldsAdrift.Domain.World.Weather;

/// <summary>
/// A wind that slowly turns and changes in strength. The original calculated it from differences in air pressure between
/// regions; this only looks like that. It starts as the wind that the client assumes when nobody tells it about the weather.
/// </summary>
public sealed class Breeze
{
    private const double AverageSpeed = 2.236;
    private const double SpeedSwing = 1.2;
    private const double AverageHeading = 2.678;
    private const double HeadingSwing = 0.8;
    private const double PressureSwing = 0.3;

    private static readonly TimeSpan SpeedCycle = TimeSpan.FromMinutes(16);
    private static readonly TimeSpan HeadingCycle = TimeSpan.FromMinutes(25);
    private static readonly TimeSpan PressureCycle = TimeSpan.FromMinutes(40);

    private TimeSpan _age;

    /// <summary>Where the air goes, in metres per second.</summary>
    public Vector3 Wind
    {
        get
        {
            double speed = AverageSpeed + (SpeedSwing * Phase(SpeedCycle));
            (double x, double z) = Math.SinCos(AverageHeading + (HeadingSwing * Phase(HeadingCycle)));
            return new Vector3((float)(x * speed), 0, (float)(z * speed));
        }
    }

    /// <summary>From 0, with a sky full of clouds, to 1.</summary>
    public float Pressure => (float)(0.5 + (PressureSwing * Phase(PressureCycle)));

    public void Advance(TimeSpan elapsed) => _age += elapsed;

    private double Phase(TimeSpan cycle) => Math.Sin(Math.Tau * (_age / cycle));
}
