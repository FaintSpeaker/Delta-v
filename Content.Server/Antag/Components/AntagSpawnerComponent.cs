using Content.Server.Antag;
using Robust.Shared.Prototypes;

namespace Content.Server.Antag.Components;

/// <summary>
/// Spawns a prototype for antags created with a spawner.
/// </summary>
[RegisterComponent, Access(typeof(AntagSpawnerSystem))]
public sealed partial class AntagSpawnerComponent : Component
{
    /// <summary>
    /// The entity to spawn.
    /// </summary>
    /// <remarks>
    ///     DeltaV - This is only used if <see cref="AllowAntagProfiles"/> is false, or the player doesn't have an
    ///     appropriate profile.
    /// </remarks>
    [DataField(required: true)]
    public EntProtoId Prototype = string.Empty;

    /// <summary>
    ///     DeltaV - Whether to allow the antag to be loaded from a profile.
    /// </summary>
    [DataField]
    public bool AllowAntagProfiles;
}
