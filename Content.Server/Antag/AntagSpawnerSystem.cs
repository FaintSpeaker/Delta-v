using System.Linq; // DeltaV
using Content.Server.Antag.Components;
using Content.Server.Preferences.Managers; // DeltaV -
using Content.Server.Station.Systems; // DeltaV - StationSpawningSystem
using Content.Shared.Antag; // DeltaV - AntagSpecifierPrototype
using Content.Shared.Preferences; // DeltaV - Antag Profiles
using Content.Shared.Roles.Components; // DeltaV -
using Robust.Shared.Map; // DeltaV -
using Robust.Shared.Player; // DeltaV -
using Robust.Shared.Prototypes; // DeltaV -
using Robust.Shared.Random; // DeltaV - 

namespace Content.Server.Antag;

/// <summary>
/// Spawns an entity when creating an antag for <see cref="AntagSpawnerComponent"/>.
/// </summary>
public sealed class AntagSpawnerSystem : EntitySystem
{
    // DeltaV - Begin Changes - dependencies for spawning profiles
    [Dependency] private IMapManager _mapManager = default!;
    [Dependency] private IServerPreferencesManager _prefs = default!;
    [Dependency] private IPrototypeManager _proto = default!;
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
        if (antagSpec.MindRoles is not { } mindRoles)
            return null; // No mind roles, so we can't get the antag prototype.

        if (session is null || _prefs.GetPreferencesOrNull(session.UserId) is not { } prefs)
            return null;

        foreach (var mindRoleId in mindRoles)
        {
            if (!_proto.Resolve(mindRoleId, out var role))
                continue;

            if (!role.TryGetComponent<MindRoleComponent>(out var mindRole, Factory))
                continue;

            if (mindRole.AntagPrototype is not {} antagProtoId)
                continue; // skip mind roles without an antag prototype

            var profiles = prefs.GetCharactersForAntag(antagProtoId).ToArray();

            switch (profiles)
            {
                case null:
                case { Length: 0 }: // No profiles.
                    continue;

                case { Length: 1 }: // Skip the random call if we only have one option
                    return profiles[0];

                default:
                    return _random.Pick(profiles);
            }
        }

        return null;
    }
}
