using System;
using System.Text.Json.Nodes;
using BloonBook.Core;

namespace BloonBook.Entries;

/// <summary>
/// A value that is on or off, for example an unlock. A click on the edit button changes it.
/// </summary>
public class ToggleEntry : Entry, IBulkToggle
{
    private readonly Func<bool> _get;
    private readonly Action<bool> _set;

    public ToggleEntry(string label, string icon, Func<bool> get, Action<bool> set, string? id = null,
        string help = "") : base(label, icon, id)
    {
        _get = get;
        _set = set;
        Help = help;
    }

    public override string Kind => "toggle";

    public override string Help { get; }

    public virtual bool Value
    {
        get => _get();
        set => _set(value);
    }

    public override string ValueText() => Value ? "Yes" : "No";

    public override void Edit(Action changed)
    {
        Value = !Value;
        changed();
    }

    public override void Reset() => Value = false;

    public void SetAll(bool value) => Value = value;

    protected override JsonNode? ExportValue() => JsonValue.Create(Value);

    protected override void ImportValue(JsonNode? value) => Value = JsonRead.Bool(value);
}
