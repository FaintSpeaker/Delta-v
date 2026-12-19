using Content.Shared.Humanoid.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Server.GameTicking.Rules.Components;

/// <summary>
/// Makes this rules antags spawn a humanoid, either from the player's profile or a random one.
/// </summary>
[RegisterComponent]
public sealed partial class AntagLoadProfileRuleComponent : Component
{
    /// <summary>
    /// If specified, the profile loaded will be made into this species if the chosen species matches the blacklist.
    /// </summary>
    [DataField]
    public ProtoId<SpeciesPrototype>? SpeciesOverride;

    /// <summary>
    /// List of species that trigger the override
    /// </summary>
    [DataField]
    public HashSet<ProtoId<SpeciesPrototype>>? SpeciesOverrideBlacklist;

    /// <summary>
    ///     DeltaV - Whether to allow the antag to be loaded from a profile.
    /// </summary>
    [DataField]
    public bool AllowAntagProfiles;

    /// <summary>
    ///     DeltaV - Components to add when a profile could not be loaded, or <see cref="AllowAntagProfiles"/> is false.
    /// </summary>
    [DataField]
    public ComponentRegistry? FallbackComponents;
}
