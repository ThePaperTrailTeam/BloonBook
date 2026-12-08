using System;
using System.Globalization;
using System.Text.Json.Nodes;
using BloonBook.Core;
using BloonBook.Game;
using BloonBook.Ui;
using Il2CppAssets.Scripts.Utils;

namespace BloonBook.Entries;

/// <summary>
/// A whole number, for example the monkey money.
/// </summary>
public class NumberEntry : Entry, IBulkNumber
{
    private readonly Func<long> _get;
    private readonly Action<long> _set;
    private readonly long _min;
    private readonly long _max;

    public NumberEntry(string label, string icon, Func<long> get, Action<long> set,
        long min = 0, long max = int.MaxValue, string? id = null, string help = "") : base(label, icon, id)
    {
        _get = get;
        _set = set;
        _min = min;
        _max = max;
        Help = help;
    }

    /// <summary>A number that the game keeps in a KonFuze value.</summary>
    public static NumberEntry Konfuze(string label, string icon, Func<KonFuze> source, string? id = null,
        long max = int.MaxValue)
    {
        return new NumberEntry(label, icon, () => Profile.Read(source()), v => source().Value = v, max: max, id: id);
    }

    public override string Kind => "number";

    public override string Help { get; }

    public long Value
    {
        get => _get();
        set => _set(Math.Clamp(value, _min, _max));
    }

    public override string ValueText() => Value.ToString("N0", CultureInfo.InvariantCulture);

    public override void Edit(Action changed)
    {
        Prompts.AskNumber(Label, Value, value =>
        {
            Value = value;
            changed();
        });
    }

    public override void Reset() => Value = Math.Max(_min, 0);

    public void SetAll(long value) => Value = value;

    protected override JsonNode? ExportValue() => JsonValue.Create(Value);

    protected override void ImportValue(JsonNode? value) => Value = JsonRead.Number(value);
}
