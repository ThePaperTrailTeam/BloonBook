using System;
using Il2CppSystem.Collections.Generic;

namespace BloonBook.Entries;

/// <summary>
/// A toggle that is on when an Il2Cpp set or list has a value, for example an unlocked hero.
/// </summary>
public static class SetEntry
{
    public static ToggleEntry For(string label, string icon, Func<HashSet<string>> set, string value, string? id = null) =>
        new(label, icon, () => set().Contains(value), on =>
        {
            if (on) set().Add(value);
            else set().Remove(value);
        }, id ?? value);

    public static ToggleEntry For(string label, string icon, Func<List<string>> list, string value, string? id = null) =>
        new(label, icon, () => list().Contains(value), on =>
        {
            if (on && !list().Contains(value)) list().Add(value);
            if (!on) list().Remove(value);
        }, id ?? value);
}
