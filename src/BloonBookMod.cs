using BloonBook;
using BTD_Mod_Helper;
using MelonLoader;

[assembly: MelonInfo(typeof(BloonBookMod), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace BloonBook;

/// <summary>
/// The entry point of the mod.
/// </summary>
public class BloonBookMod : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<BloonBookMod>($"{ModHelperData.Name} {ModHelperData.Version} is loaded.");
    }
}
