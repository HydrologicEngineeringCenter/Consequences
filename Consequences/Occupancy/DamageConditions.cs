namespace Consequences.Occupancy;

/// <summary>
/// Conditions used to select a relationship, independently of its curve input.
/// </summary>
[Flags]
public enum DamageConditions
{
    None = 0,
    Depth = 1,
    Velocity = 2,
    Salinity = 4,
    WaveHeight = 8,
    Erosion = 16
}
