using System.Linq;
using Content.Shared._DV.Preferences;
using Content.Shared._DV.Species; // DeltaV - Hidden species
using Content.Shared.Roles;
using JetBrains.Annotations;
using Robust.Shared.Prototypes; // DeltaV - Job Priorities are in PlayerPreferences now

// ReSharper disable once CheckNamespace (Upstream partial)
namespace Content.Shared.Preferences;

public sealed partial class PlayerPreferences
{
    public Dictionary<ProtoId<JobPrototype>, JobPriority> JobPriorities { get; }
    public HashSet<ProtoId<AntagPrototype>> Antags { get; }

    /// <summary>
    ///     Retrieve all enabled and valid <see cref="HumanoidCharacterProfile"/> entries from the player's preferences.
    /// </summary>
    [PublicAPI, Pure]
    public IEnumerable<HumanoidCharacterProfile> GetEnabledCharacters()
    {
        foreach (var profile in _characters.Values)
        {
            if (!profile.Enabled)
                continue;

            if (SpeciesHiderSystem.IsHidden(profile.Species))
                continue;

            yield return profile;
        }
    }

    /// <summary>
    ///     Retrieve the set of <see cref="ProtoId{JobPrototype}"/> entries which are preferred by at least one enabled
    ///     <see cref="HumanoidCharacterProfile"/>.
    /// </summary>
    [PublicAPI, Pure]
    public HashSet<ProtoId<JobPrototype>> GetPreferredJobs()
    {
        HashSet<ProtoId<JobPrototype>> jobs = [];

        foreach (var profile in GetEnabledCharacters())
        {
            jobs.UnionWith(profile.JobPriorities.Where(kvp => kvp.Value != JobPriority.Never).Select(kvp => kvp.Key));
        }

        return jobs;
    }

    /// <summary>
    ///     Retrieve the set of <see cref="ProtoId{AntagPrototype}"/> entries which are preferred by at least one
    ///     enabled <see cref="HumanoidCharacterProfile"/>.
    /// </summary>
    [PublicAPI, Pure]
    public HashSet<ProtoId<AntagPrototype>> GetPreferredAntags()
    {
        HashSet<ProtoId<AntagPrototype>> antags = [];

        foreach (var profile in GetEnabledCharacters())
        {
            antags.UnionWith(profile.AntagPreferences);
        }

        return antags;
    }

    /// <summary>
    ///     Retrieve all <see cref="HumanoidCharacterProfile"/> entries with a preference for a given
    ///     <see cref="ProtoId{JobPrototype}"/>
    /// </summary>
    /// <param name="job">The desired <see cref="ProtoId{JobPrototype}"/></param>
    [PublicAPI, Pure]
    public IEnumerable<HumanoidCharacterProfile> GetCharactersForJob(ProtoId<JobPrototype> job)
    {
        foreach (var profile in GetEnabledCharacters())
        {
            if(profile.JobPriorities.TryGetValue(job, out var priority) && priority != JobPriority.Never)
                yield return profile;
        }
    }

    /// <summary>
    ///     Retrieve all <see cref="HumanoidCharacterProfile"/> entries with a preference for a given
    ///     <see cref="ProtoId{AntagPrototype}"/>
    /// </summary>
    /// <param name="antag">The desired <see cref="ProtoId{AntagPrototype}"/>.</param>
    [PublicAPI, Pure]
    public IEnumerable<HumanoidCharacterProfile> GetCharactersForAntag(ProtoId<AntagPrototype> antag)
    {
        foreach (var profile in GetEnabledCharacters())
        {
            if(profile.AntagPreferences.Contains(antag))
                yield return profile;
        }
    }
    /// <summary>
    ///     Retrieve all <see cref="HumanoidCharacterProfile"/> entries with a preference for a given
    ///     <see cref="ProtoId{AntagPrototype}"/>
    /// </summary>
    /// <param name="antags">A set of desired <see cref="ProtoId{AntagPrototype}"/>.</param>
    [PublicAPI]
    public IEnumerable<HumanoidCharacterProfile> GetCharactersForAntags([InstantHandle] IEnumerable<ProtoId<AntagPrototype>> antags)
    {
        var antagsArr = antags.ToArray();
        foreach (var profile in GetEnabledCharacters())
        {
            if(profile.AntagPreferences.Overlaps(antagsArr))
                yield return profile;
        }
    }

    /// <summary>
    ///     Retrieve all <see cref="HumanoidCharacterProfile"/> entries which have a specified
    ///     <see cref="CharacterProfileFaction"/>
    /// </summary>
    [PublicAPI, Pure]
    public IEnumerable<HumanoidCharacterProfile> GetFactionProfiles(CharacterProfileFaction faction)
    {
        foreach (var profile in GetEnabledCharacters())
        {
            if (profile.Faction == faction)
                yield return profile;
        }
    }

    /// <summary>
    ///     Retrieve all <see cref="HumanoidCharacterProfile"/> entries matching the player's current
    ///     <see cref="JobPriorities"/>.
    /// </summary>
    [PublicAPI, Pure]
    public IEnumerable<HumanoidCharacterProfile> GetCharactersForCurrentJobs()
    {
        var enabledJobs =
            JobPriorities
                .Where(kvp => kvp.Value != JobPriority.Never)
                .Select(kvp => kvp.Key)
                .ToArray();

        foreach (var profile in GetEnabledCharacters())
        {
            // If all of the currently enabled jobs are set to Never, skip this character.
            if (enabledJobs.All(job => profile.JobPriorities[job] == JobPriority.Never))
                continue;

            yield return profile;
        }
    }
}
