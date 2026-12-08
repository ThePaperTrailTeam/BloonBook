using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using BloonBook.Core;

namespace BloonBook.Entries;

/// <summary>A button that a row shows next to the value of an entry.</summary>
public sealed record EntryAction(string Label, Action Run);

/// <summary>
/// One value of the profile that the mod can show, edit, reset, export, and import.
/// An entry can be locked. Then the player must unlock it before the mod can change its value.
/// </summary>
public abstract class Entry
{
    /// <summary>The value that a locked entry has in a book file.</summary>
    public const string LockedValue = "locked";

    private Func<bool>? _isLocked;
    private Action? _unlock;

    protected Entry(string label, string icon, string? id = null)
    {
        Label = label;
        Icon = icon;
        Id = id ?? EntryId.FromLabel(label);
    }

    /// <summary>The key of the entry in its category of a book file. It does not change between versions.</summary>
    public string Id { get; }

    public string Label { get; }

    /// <summary>The sprite of the entry. It can be empty.</summary>
    public string Icon { get; }

    /// <summary>The name of the value type, for the reference file. For example "number" or "toggle".</summary>
    public abstract string Kind { get; }

    /// <summary>Text that tells what the value means. The reference file shows it.</summary>
    public virtual string Help => "";

    public bool IsLocked => _isLocked?.Invoke() ?? false;

    public bool CanLock => _isLocked != null;

    /// <summary>Makes the entry locked while isLocked is true. Unlock calls unlock.</summary>
    public Entry Lockable(Func<bool> isLocked, Action unlock)
    {
        _isLocked = isLocked;
        _unlock = unlock;
        return this;
    }

    public void Unlock()
    {
        if (IsLocked) _unlock!();
    }

    /// <summary>The current value as short text.</summary>
    public abstract string ValueText();

    /// <summary>The buttons that the row shows next to the value. The default is no button.</summary>
    public virtual IEnumerable<EntryAction> Actions() => Array.Empty<EntryAction>();

    /// <summary>
    /// Lets the player change the value. Calls changed after a change.
    /// An entry that has no editor calls changed at once after it changes the value.
    /// </summary>
    public abstract void Edit(Action changed);

    /// <summary>Sets the value that a new profile has.</summary>
    public abstract void Reset();

    public JsonNode? Export() => IsLocked ? JsonValue.Create(LockedValue) : ExportValue();

    /// <summary>
    /// Sets the value from a book file. A locked value in the file does not change the profile.
    /// Any other value unlocks the entry first. Throws FormatException for a value of the wrong type.
    /// </summary>
    public void Import(JsonNode? value)
    {
        if (value is JsonValue text && text.TryGetValue<string>(out var word) && word == LockedValue) return;
        Unlock();
        ImportValue(value);
    }

    protected abstract JsonNode? ExportValue();

    protected abstract void ImportValue(JsonNode? value);
}
