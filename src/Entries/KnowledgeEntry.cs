using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using BTD_Mod_Helper.Api.Enums;

namespace BloonBook.Entries;

/// <summary>
/// The monkey knowledge points and the knowledge that the player owns.
/// In a file the value is { "points": 10, "owned": ["knowledge id", ...] }. Without "owned", the owned knowledge does not change.
/// A plain number sets only the points.
/// </summary>
public sealed class KnowledgeEntry : NumberEntry
{
    public KnowledgeEntry() : base("Monkey Knowledge", VanillaSprites.KnowledgeIcon,
        () => Profile.Read(Profile.Data.knowledgePoints), v => Profile.Data.knowledgePoints.Value = v,
        help: "Object: points, and the list of owned knowledge ids. A number sets only the points.")
    {
    }

    public override string Kind => "knowledge";

    private static IEnumerable<string> AllKnowledge =>
        Il2CppAssets.Scripts.Unity.Game.instance.model.allKnowledge.Select(k => k.name);

    private static int OwnedCount => AllKnowledge.Count(k => Profile.Data.acquiredKnowledge.Contains(k));

    public override string ValueText() => $"{base.ValueText()} points, {OwnedCount} of {AllKnowledge.Count()} owned";

    public override IEnumerable<EntryAction> Actions()
    {
        if (OwnedCount < AllKnowledge.Count())
        {
            yield return new EntryAction("Own all", () =>
            {
                foreach (var knowledge in AllKnowledge) Profile.Data.acquiredKnowledge.Add(knowledge);
            });
        }
    }

    public override void Reset()
    {
        base.Reset();
        Profile.Data.acquiredKnowledge.Clear();
    }

    protected override JsonNode? ExportValue()
    {
        var owned = new JsonArray();
        foreach (var knowledge in AllKnowledge.Where(k => Profile.Data.acquiredKnowledge.Contains(k)))
        {
            owned.Add(knowledge);
        }
        return new JsonObject { ["points"] = Value, ["owned"] = owned };
    }

    protected override void ImportValue(JsonNode? value)
    {
        if (value is not JsonObject data)
        {
            Value = JsonRead.Number(value);
            return;
        }

        if (data.TryGetPropertyValue("points", out var points)) Value = JsonRead.Number(points);
        if (data["owned"] is not JsonArray owned) return;

        var known = AllKnowledge.ToHashSet();
        var wanted = owned.Select(n => n?.GetValue<string>()).Where(n => n != null && known.Contains(n)).ToHashSet();
        foreach (var knowledge in known)
        {
            if (wanted.Contains(knowledge)) Profile.Data.acquiredKnowledge.Add(knowledge);
            else Profile.Data.acquiredKnowledge.Remove(knowledge);
        }
    }
}
