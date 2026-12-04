# 0008. Use the Numerics NuGet package

Date: 2026-11-30
Status: Accepted
Decision makers: BB, WL, WF

## Context

Consequences contains copies of Numerics types, including `Ordinate`, `OrderedPairedData`, `SortOrder`, and `Transform`. Maintaining these copies duplicates code and creates a separate statistics library within Consequences. Numerics already provides a relatively mature and functional set of numerical and statistical tools.

## Decision

Add a direct dependency on the `RMC.Numerics` NuGet package, available through the public Consequences NuGet feed, and remove the copied types. Use Numerics for shared numerical and statistical functionality.

## Consequences

Easier: Consequences avoids maintaining duplicate classes and can use the broader set of tools and improvements provided by Numerics.

Harder: we accept shared maintenance responsibility for Numerics as a dependency. Keeping it healthy, up to date, and aligned with .NET and C# updates may require maintaining Numerics tools that Consequences does not use. Changes to Numerics must be made outside this repository and released through its package before Consequences can consume them.
