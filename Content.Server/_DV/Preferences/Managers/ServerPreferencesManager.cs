using Content.Shared._DV.Preferences;
using Content.Shared.Preferences;

// ReSharper disable once CheckNamespace (Upstream partial)
namespace Content.Server.Preferences.Managers;

public sealed partial class ServerPreferencesManager
{
    /// <summary>
    ///     Handle a <see cref="MsgUpdatePreferredJobPriorities"/> message from a client.
    /// </summary>
    private async void HandleUpdatePreferredJobPriorities(MsgUpdatePreferredJobPriorities message)
    {
        var userId = message.MsgChannel.UserId;

        if (!_cachedPlayerPrefs.TryGetValue(userId, out var prefsData) || !prefsData.PrefsLoaded)
        {
            _sawmill.Warning($"User {userId} tried to modify preferences before they loaded.");
            return;
        }

        var curPrefs = prefsData.Prefs!;

        prefsData.Prefs = new PlayerPreferences(
            curPrefs.Characters,
            curPrefs.SelectedCharacterIndex,
            curPrefs.AdminOOCColor,
            curPrefs.ConstructionFavorites,
            message.Priorities,
            curPrefs.Antags);

        if (ShouldStorePrefs(message.MsgChannel.AuthType))
        {
            await _db.SavePreferredJobPrioritiesAsync(userId, message.Priorities);
        }
    }

    /// <summary>
    ///     Handle a <see cref="MsgUpdatePreferredEnabledAntags"/> message from a client.
    /// </summary>
    private async void HandleUpdatePreferredEnabledAntags(MsgUpdatePreferredEnabledAntags message)
    {
        var userId = message.MsgChannel.UserId;

        if (!_cachedPlayerPrefs.TryGetValue(userId, out var prefsData) || !prefsData.PrefsLoaded)
        {
            _sawmill.Warning($"User {userId} tried to modify preferences before they loaded.");
            return;
        }

        var curPrefs = prefsData.Prefs!;

        prefsData.Prefs = new PlayerPreferences(
            curPrefs.Characters,
            curPrefs.SelectedCharacterIndex,
            curPrefs.AdminOOCColor,
            curPrefs.ConstructionFavorites,
            curPrefs.JobPriorities,
            message.Antags);

        if (ShouldStorePrefs(message.MsgChannel.AuthType))
        {
            await _db.SavePreferredEnabledAntagsAsync(userId, message.Antags);
        }
    }
}
