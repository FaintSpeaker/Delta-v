using System.Diagnostics.CodeAnalysis;
using Content.Shared._DV.Preferences;
using Content.Shared.Roles;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

// ReSharper disable once CheckNamespace (Upstream partial)
namespace Content.Shared.Preferences;

public sealed partial class HumanoidCharacterProfile
{
    /// <summary>
    ///     The <see cref="CharacterProfileFaction"/> the profile is currently assigned to.
    /// </summary>
    public CharacterProfileFaction Faction { get; private set; } = CharacterProfileFaction.Crew;

    /// <summary>
    ///     Whether the user has enabled the profile.
    /// </summary>
    public bool Enabled { get; private set; }

    /// <summary>
    ///     Clone this profile and update its <see cref="Faction"/> value.
    /// </summary>
    /// <param name="newFaction">The new faction value.</param>
    /// <returns>A new clone of the profile with the specified <see cref="CharacterProfileFaction"/>.</returns>
    [Pure, MustUseReturnValue]
    public HumanoidCharacterProfile WithFaction(CharacterProfileFaction newFaction)
    {
        // This entire class yearns to be a record struct.
        return new(this)
        {
            Faction = newFaction
        };
    }

    /// <summary>
    ///     Clone this profile and update its <see cref="Enabled"/> state.
    /// </summary>
    /// <param name="enabled">The new enabled state.</param>
    /// <returns>A new clone of the profile with the specified enabled state.</returns>
    [Pure, MustUseReturnValue]
    public HumanoidCharacterProfile WithEnabled(bool enabled)
    {
        return new(this)
        {
            Enabled = enabled
        };
    }

    /// <summary>
    ///     Find the first preferred job in a given collection of job priorities.
    /// </summary>
    /// <remarks>
    ///     <para>If the profile has the job with <see cref="JobPriority.High"/>, that job is selected.</para>
    ///     <para>Otherwise, the first job with <see cref="JobPriority.Medium"/> is selected.</para>
    ///     <para>Otherwise, the first job with <see cref="JobPriority.Low"/> is selected.</para>
    ///     <para>Otherwise, null is selected.</para>
    /// </remarks>
    /// <param name="jobPriorities">The job priorities to use in the search.</param>
    /// <param name="jobPrototypeId">The found <see cref="ProtoId{JobPrototype}"/>, or null if none.</param>
    /// <returns>true if this profile has a preferred job in the given job priorities.</returns>
    [PublicAPI]
    [ContractAnnotation("jobPriorities:null => false")]
    [ContractAnnotation("=> false, jobPrototypeId:null")]
    public bool TryFindPreferredJob(
        IDictionary<ProtoId<JobPrototype>, JobPriority>? jobPriorities,
        [NotNullWhen(true)] out ProtoId<JobPrototype>? jobPrototypeId)
    {
        jobPrototypeId = null;

        if (jobPriorities is null)
            return false;

        var isMedium = false;

        foreach (var (jobId, priority) in jobPriorities)
        {
            // Job is not enabled for the given priorities, skip
            if (priority == JobPriority.Never)
                continue;

            switch (JobPriorities[jobId])
            {
                case JobPriority.High:
                    jobPrototypeId = jobId;
                    return true; // High priority match is returned immediately to short circuit the loop

                case JobPriority.Medium when !isMedium:
                    jobPrototypeId = jobId;
                    isMedium = true;
                    break;

                case JobPriority.Low:
                    jobPrototypeId ??= jobId;
                    break;

                case JobPriority.Never:
                    continue;

                default:
                    throw new ArgumentOutOfRangeException(nameof(jobPriorities), "A JobPrototype ID with an unsupported JobPriority was encountered.");
            }
        }

        return jobPrototypeId is not null;
    }
}
