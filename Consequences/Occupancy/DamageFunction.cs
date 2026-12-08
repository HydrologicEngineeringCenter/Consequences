using Numerics.Data;

namespace Consequences.Occupancy;

/// <summary>
/// An uncertain damage-fraction curve with its input definition and source.
/// </summary>
public sealed class DamageFunction
{
    public required string Source { get; init; }
    public string? Description { get; init; }

    // Determines which function is selected; conditions must exactly match the request.
    public required DamageConditions SelectionConditions { get; init; }

    // Identifies the quantity used for the curve's X axis, independently of selection conditions.
    public required DamageDriver InputDriver { get; init; }

    // Metadata only; does not perform unit conversion or validation.
    public required DamageInputUnit InputUnit { get; init; }

    // UncertainOrdinate X values use InputUnit; Y distributions represent damage fractions (0 to 1).
    public required UncertainOrderedPairedData Curve { get; init; }
}

/// <summary>
/// The quantity supplied to the curve's X axis.
/// </summary>
public enum DamageDriver
{
    DepthAboveFirstFloor,
    Erosion
}

public enum DamageInputUnit
{
    Feet,
    Meters,
    Percent
}
