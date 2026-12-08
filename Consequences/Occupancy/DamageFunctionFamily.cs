namespace Consequences.Occupancy;

/// <summary>
/// Alternative damage relationships for one component.
/// </summary>
public sealed class DamageFunctionFamily
{
    public DamageFunctionFamily(IEnumerable<DamageFunction> functions)
    {
        Relationships = functions.ToDictionary(function => function.SelectionConditions);
    }

    public IReadOnlyDictionary<DamageConditions, DamageFunction> Relationships { get; }

    /// <summary>
    /// Selects a function whose declared conditions exactly match the request.
    /// </summary>
    /// <exception cref="KeyNotFoundException">No function exactly matches the requested conditions.</exception>
    public DamageFunction GetRelationship(DamageConditions conditions)
    {
        if (Relationships.TryGetValue(conditions, out var relationship))
            return relationship;

        throw new KeyNotFoundException(
            $"No damage function exactly matches the requested conditions '{conditions}'.");
    }
}
