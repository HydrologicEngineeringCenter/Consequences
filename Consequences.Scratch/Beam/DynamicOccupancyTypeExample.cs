using Consequences.Occupancy;
using Numerics.Data;
using Numerics.Distributions;

namespace Consequences.Scratch.Beam;

public static class DynamicOccupancyTypeExample
{
    // Illustrative curves only; these are not calibrated occupancy defaults.
    public static UncertainOccupancyType Create()
    {
        var depthOnly = new DamageFunction
        {
            Source = "Synthetic depth-only example",
            SelectionConditions = DamageConditions.Depth,
            InputDriver = DamageDriver.DepthAboveFirstFloor,
            InputUnit = DamageInputUnit.Feet,
            Curve = new UncertainOrderedPairedData(
                new UncertainOrdinate[]
                {
                    new(0, new Deterministic(0)),
                    new(1, new Deterministic(0.25)),
                    new(3, new Deterministic(0.60))
                },
                strictOnX: true, xOrder: SortOrder.Ascending,
                strictOnY: false, yOrder: SortOrder.Ascending,
                distributionType: UnivariateDistributionType.Deterministic)
        };

        var saltwater = new DamageFunction
        {
            Source = "Synthetic saltwater example",
            SelectionConditions = DamageConditions.Depth | DamageConditions.Salinity,
            InputDriver = DamageDriver.DepthAboveFirstFloor,
            InputUnit = DamageInputUnit.Feet,
            Curve = new UncertainOrderedPairedData(
                new UncertainOrdinate[]
                {
                    new(0, new Deterministic(0)),
                    new(1, new Deterministic(0.40)),
                    new(3, new Deterministic(0.80))
                },
                strictOnX: true, xOrder: SortOrder.Ascending,
                strictOnY: false, yOrder: SortOrder.Ascending,
                distributionType: UnivariateDistributionType.Deterministic)
        };

        return new UncertainOccupancyType
        {
            Name = "EXAMPLE",
            Description = "Depth-only and salinity-dependent structure damage curves.",
            ComponentDamageFunctions = new()
            {
                [DamageComponent.Structure] = new DamageFunctionFamily([depthOnly, saltwater])
            }
        };
    }

    public static void Run()
    {
        var occupancy = Create();
        var structure = occupancy.ComponentDamageFunctions[DamageComponent.Structure];
        var depthOnly = structure.GetRelationship(DamageConditions.Depth);
        // The | combines depth and salinity flags into a request containing both conditions.
        var saltwater = structure.GetRelationship(DamageConditions.Depth | DamageConditions.Salinity);

        // Both curves use depth in feet; salinity selects the relationship.
        const double depthAboveFirstFloor = 1;
        Console.WriteLine($"Depth-only damage fraction: {depthOnly.Curve.CurveSample().GetYFromX(depthAboveFirstFloor):F2}");
        Console.WriteLine($"Saltwater damage fraction: {saltwater.Curve.CurveSample().GetYFromX(depthAboveFirstFloor):F2}");
    }
}
