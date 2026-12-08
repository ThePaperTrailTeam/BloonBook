using System.Collections.Generic;
using BloonBook.Entries;
using BloonBook.Game;
using Il2CppAssets.Scripts.Data;

namespace BloonBook.Catalog;

/// <summary>The Rogue Legends starter artifacts that the player has unlocked.</summary>
internal static class ArtifactsCategory
{
    public const string Name = "Artifacts";

    private static readonly string[] Rarities = { "Common", "Rare", "Legendary" };

    public static IEnumerable<Entry> Build()
    {
        foreach (var artifacts in GameData.Instance.artifactsData.artifactModelsByType.Values)
        {
            foreach (var artifact in artifacts)
            {
                var rarity = artifact.tier >= 0 && artifact.tier < Rarities.Length ? Rarities[artifact.tier] : "";
                var label = LocalizationText(artifact.nameLocKey, rarity);
                yield return SetEntry.For(label, artifact.icon.AssetGUID,
                    () => Profile.Data.legendsData.unlockedStarterArtifacts, artifact.ArtifactName);
            }
        }
    }

    /// <summary>The artifact names have a place for the rarity, for example "{0} Bomb Blitz".</summary>
    private static string LocalizationText(string key, string rarity) =>
        Il2CppNinjaKiwi.Localization.LocalizationManager.Instance.Format(key, rarity);
}
