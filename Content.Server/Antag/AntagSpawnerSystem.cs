using System.Linq; // DeltaV
using Content.Server.Antag.Components;
using Content.Server.Preferences.Managers; // DeltaV - Antag Profiles
using Content.Server.Station.Systems; // DeltaV - StationSpawningSystem
using Content.Shared.Antag; // DeltaV - AntagSpecifierPrototype
using Content.Shared.Preferences; // DeltaV - Antag Profiles
using Robust.Shared.Map; // DeltaV - Antag Profiles
using Robust.Shared.Player; // DeltaV - Antag Profiles
using Robust.Shared.Random; // DeltaV - Antag Profiles

namespace Content.Server.Antag;

/// <summary>
/// Spawns an entity when creating an antag for <see cref="AntagSpawnerComponent"/>.
/// </summary>
public sealed partial class AntagSpawnerSystem : EntitySystem
{
    // DeltaV - Begin Changes - dependencies for spawning profiles
    [Dependency] private IMapManager _mapManager = default!;
    [Dependency] private IServerPreferencesManager _prefs = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private StationSpawningSystem _spawning = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    // DeltaV - End Changes

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AntagSpawnerComponent, AntagSelectEntityEvent>(OnSelectEntity);
    }

    private void OnSelectEntity(Entity<AntagSpawnerComponent> ent, ref AntagSelectEntityEvent args)
    {
        // DeltaV - Begin Changes - Allow using character profiles for antag spawner.
        if (ent.Comp.AllowAntagProfiles && GetAnyAntagProfile(args.Session, args.Antag) is {} profile)
        {
            EntityCoordinates coords;

            if (_mapManager.TryFindGridAt(args.Coords, out var gridUid, out _))
                coords = _transform.ToCoordinates(gridUid, args.Coords); // Relative to grid
            else
                coords = _transform.ToCoordinates(args.Coords); // Relative to map

            args.Entity = _spawning.SpawnPlayerMob(coords, null, profile, null);
            return;
        }
        // DeltaV - End Changes

        args.Entity = Spawn(ent.Comp.Prototype, args.Coords);
    }

    /// <summary>
    /// DeltaV - Allow using character profiles for antag spawners.
    /// </summary>
    public HumanoidCharacterProfile? GetAnyAntagProfile(ICommonSession? session, AntagSpecifierPrototype antagSpec)
    {
        if (session is null || _prefs.GetPreferencesOrNull(session.UserId) is not { } prefs)
            return null;

        var profiles = prefs.GetCharactersForAntags(antagSpec.PrefRoles).ToArray();

        switch (profiles)
        {
            case { Length: 0 }: // No profiles.
                break;

            case { Length: 1 }: // Skip the random call if we only have one option
                return profiles[0];

            default:
                return _random.Pick(profiles);
        }

        return null;
    }
}
