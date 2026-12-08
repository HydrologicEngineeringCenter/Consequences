using Numerics.Data;
using Numerics.Distributions;

namespace Consequences.Occupancy;

public class UncertainOccupancyType
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? DamageCategory { get; init; }

    public float? PriceIndex { get; init; }
    public int? ReconstructionPeriod { get; init; }

    // UncertainOrdinate X values are depths in feet; Y distributions are damage fractions.
    public UncertainOrderedPairedData? UncertainStructureDamageFunction { get; init; }
    public UncertainOrderedPairedData? UncertainContentDamageFunction { get; init; }
    public UncertainOrderedPairedData? UncertainOtherDamageFunction { get; init; }
    public UncertainOrderedPairedData? UncertainVehicleDamageFunction { get; init; }

    // Foundation height offsets are in feet.
    public UnivariateDistributionBase? FoundationHeightUncertainty { get; init; }

    // Value uncertainty is a fractional adjustment to the mean; zero means no adjustment.
    public UnivariateDistributionBase? StructureValueUncertainty { get; init; }
    public UnivariateDistributionBase? ContentValueUncertainty { get; init; }
    public UnivariateDistributionBase? OtherValueUncertainty { get; init; }
    public UnivariateDistributionBase? VehicleValueUncertainty { get; init; }

    // Vehicle_Occupancy_Rate: people per evacuating vehicle.
    public byte? EvacuatingGroupSize { get; init; }

    // Fraction_In_Vehicles: fraction of the evacuating population using vehicles.
    public float? FractionPopulationEvacuatingInVehicles { get; init; }

    // Fraction_Able_Vertical_Access: fraction able to reach the roof or attic.
    public float? FractionPopulationAbleToReachRoofOrAttic { get; init; }

    // Fraction_Roof_Vs_Attic: fraction of the roof-or-attic population going to the roof.
    public float? FractionRoofOrAtticPopulationChoosingRoof { get; init; }

    public bool? PopulationReceivesWarningAtSameTime { get; init; }
    public bool? PopulationMobilizesAtSameTime { get; init; }
    public SubmergenceThresholds? SubmergenceCriteria { get; init; }

    /// <summary>
    /// Submergence depth distributions in feet.
    /// </summary>
    /// <param name="FromFloor">Floor_Submergence: depth above the floor.</param>
    /// <param name="FromCeiling">Structure_Submergence: distance below the ceiling.</param>
    /// <param name="OnRoof">Roof_Submergence: depth above the roof.</param>
    public sealed record SubmergenceThresholds(
        UnivariateDistributionBase FromFloor,
        UnivariateDistributionBase FromCeiling,
        UnivariateDistributionBase OnRoof);

    // SQLite fields outside this contract: Compute_Structure_Damage,
    // Compute_Content_Damage, Compute_Other_Damage, Compute_Vehicle_Damage.
    // Curve/variation descriptions and curve axis labels are also not represented.
}
