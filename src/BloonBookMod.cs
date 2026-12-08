using BloonBook;
using BloonBook.Game;
using BTD_Mod_Helper;
using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(BloonBookMod), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace BloonBook;

/// <summary>
/// The entry point of the mod.
/// </summary>
public class BloonBookMod : BloonsTD6Mod
{
    /// <summary>The time in seconds between two checks of the inbox folder.</summary>
    private const float InboxInterval = 2f;

    private float _nextInboxCheck;
    private bool _profileLoaded;

    /// <summary>
    /// The game calls the profile hook before it sets the current player. So the hook only asks for a
    /// rebuild, and the first update with a loaded player does it.
    /// </summary>
    private bool _rebuildPending;

    public override void OnApplicationStart()
    {
        BookFolder.Create();
        Catalog.Categories.AddAll();
        ModHelper.Msg<BloonBookMod>($"{ModHelperData.Name} {ModHelperData.Version} is loaded. Files: {BookFolder.Root}");
    }

    public override void OnProfileLoaded(ProfileModel result)
    {
        _profileLoaded = true;
        _rebuildPending = true;
    }

    public override void OnUpdate()
    {
        if (_rebuildPending && Profile.IsLoaded)
        {
            _rebuildPending = false;
            Book.Rebuild();
            BookActions.WriteState();
        }

        if (!_profileLoaded || Time.unscaledTime < _nextInboxCheck) return;
        _nextInboxCheck = Time.unscaledTime + InboxInterval;

        // A change to the profile during a match can be lost or can break the match.
        if (InGame.instance != null || !Profile.IsLoaded) return;
        BookActions.ProcessInbox();
    }
}
