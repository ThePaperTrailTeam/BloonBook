using System;
using System.Collections.Generic;
using System.Linq;
using BloonBook.Entries;
using BloonBook.Game;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Unity.UI_New.Settings;
using Il2CppTMPro;
using UnityEngine;
using Object = Il2CppSystem.Object;

namespace BloonBook.Ui;

/// <summary>
/// The menu that shows the entries of the book. It has a category list, a search field,
/// pages, and bulk buttons. The menu remembers the category, the search, and the page.
/// </summary>
public class BookMenu : ModGameMenu<HotkeysScreen>
{
    private const string AllCategories = "All";
    private const int RowsPerPage = 25;
    private const float RowHeight = 200;

    private static string _category = "General";
    private static string _search = "";
    private static int _page;

    private ModHelperScrollPanel _list = null!;
    private ModHelperText _pageText = null!;
    private ModHelperButton _unlockAll = null!;
    private ModHelperButton _setAll = null!;

    public override bool OnMenuOpened(Object data)
    {
        Book.Rebuild();
        if (Book.FindCategory(_category) == null && _category != AllCategories) _category = Book.Categories.FirstOrDefault()?.Name ?? AllCategories;

        var root = GameMenu.gameObject;
        root.DestroyAllChildren();

        var main = root.AddModHelperPanel(new Info("BloonBook", InfoPreset.FillParent), null,
            RectTransform.Axis.Vertical, 40, 60);
        main.LayoutGroup.childAlignment = TextAnchor.UpperCenter;
        main.AddPanel(new Info("HeaderSpace") { Height = 180, FlexWidth = 1 });

        BuildTopBar(main);
        BuildPageBar(main);

        _list = main.AddScrollPanel(new Info("Entries") { Flex = 1 }, RectTransform.Axis.Vertical,
            VanillaSprites.BlueInsertPanelRound, 25, 40);
        _list.ScrollRect.scrollSensitivity = 60;

        // The stencil mask of the list uses the rounded background sprite. Rows that scroll above the list
        // can still draw over the top bar, so a rect mask also clips the list to its own box.
        _list.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();

        Refresh();
        return false;
    }

    public override void OnMenuClosed()
    {
        if (!Profile.IsLoaded) return;
        Profile.Save();
        BookActions.WriteState();
    }

    private void BuildTopBar(ModHelperPanel main)
    {
        var bar = main.AddPanel(new Info("TopBar") { Height = 160, FlexWidth = 1 }, null,
            RectTransform.Axis.Horizontal, 30);
        bar.LayoutGroup.childAlignment = TextAnchor.MiddleCenter;

        var options = new List<string> { AllCategories }.Concat(Book.Categories.Select(c => c.Name)).ToList();
        var categories = bar.AddDropdown(new Info("Category", 800, 140), options.ToIl2CppList(), 1600,
            new Action<int>(index =>
            {
                _category = options[index];
                _page = 0;
                Refresh();
            }), VanillaSprites.BlueInsertPanelRound, 65);
        categories.Dropdown.SetValueWithoutNotify(Math.Max(options.IndexOf(_category), 0));

        var search = bar.AddInputField(new Info("Search", 1000, 140), _search, VanillaSprites.BlueInsertPanelRound,
            new Action<string>(text =>
            {
                _search = text;
                _page = 0;
                Refresh();
            }), 65, TMP_InputField.CharacterValidation.None, TextAlignmentOptions.MidlineLeft, "Search names and ids", 40);
        // The search text is one line. A scroll wheel over the field must not move its text area.
        search.InputField.scrollSensitivity = 0;

        _unlockAll = AddTextButton(bar, "UnlockAll", "Unlock all", VanillaSprites.GreenBtnLong, UnlockAll);
        _setAll = AddTextButton(bar, "SetAll", "Set all", VanillaSprites.GreenBtnLong, SetAll);
        AddTextButton(bar, "Import", "Import", VanillaSprites.BlueBtnLong, () => ImportPopup.Show(Refresh));
        AddTextButton(bar, "Export", "Export", VanillaSprites.BlueBtnLong, BookActions.AskExport);
    }

    private void BuildPageBar(ModHelperPanel main)
    {
        var bar = main.AddPanel(new Info("PageBar") { Height = 110, FlexWidth = 1 }, null,
            RectTransform.Axis.Horizontal, 30);
        bar.LayoutGroup.childAlignment = TextAnchor.MiddleCenter;

        bar.AddButton(new Info("Previous", 100), VanillaSprites.PrevArrow, new Action(() => GoToPage(_page - 1)));
        _pageText = bar.AddText(new Info("Page", 900, 100), "", 55);
        bar.AddButton(new Info("Next", 100), VanillaSprites.NextArrow, new Action(() => GoToPage(_page + 1)));
    }

    private static ModHelperButton AddTextButton(ModHelperPanel parent, string name, string label, string sprite,
        Action onClick)
    {
        var button = parent.AddButton(new Info(name, 420, 140), sprite, onClick);
        button.AddText(new Info("Label", 400, 120), label, 55);
        return button;
    }

    /// <summary>The entries of the current category that match the search.</summary>
    private static List<Entry> VisibleEntries()
    {
        var entries = _category == AllCategories
            ? Book.Categories.SelectMany(c => c.Entries)
            : Book.FindCategory(_category)?.Entries ?? Enumerable.Empty<Entry>();

        var search = _search.Trim();
        if (search.Length > 0)
        {
            entries = entries.Where(e => e.Label.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                         e.Id.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
        return entries.ToList();
    }

    private void GoToPage(int page)
    {
        _page = page;
        Refresh();
    }

    /// <summary>Draws the current page again. Each change calls it, so the values on the screen are current.</summary>
    private void Refresh()
    {
        var entries = VisibleEntries();
        var pages = Math.Max(1, (entries.Count + RowsPerPage - 1) / RowsPerPage);
        _page = ((_page % pages) + pages) % pages;
        _pageText.SetText($"Page {_page + 1} of {pages}  ({entries.Count} entries)");

        var anyLocked = entries.Any(SafeIsLocked);
        _unlockAll.SetActive(anyLocked);
        _setAll.SetActive(entries.Count > 0 &&
                          (entries.All(e => e is IBulkNumber) || entries.All(e => e is IBulkToggle)));

        _list.ScrollContent.gameObject.DestroyAllChildren();
        foreach (var entry in entries.Skip(_page * RowsPerPage).Take(RowsPerPage))
        {
            try
            {
                _list.AddScrollContent(EntryRow.Create(entry, RowHeight, OnChanged));
            }
            catch (Exception e)
            {
                ModHelper.Warning<BloonBookMod>($"Cannot show {entry.Id}: {e.Message}");
            }
        }
        _list.ScrollRect.verticalNormalizedPosition = 1;
    }

    private void OnChanged()
    {
        Profile.Save();
        Refresh();
    }

    private void UnlockAll()
    {
        var locked = VisibleEntries().Where(SafeIsLocked).ToList();
        Prompts.Confirm("Unlock all", $"Unlock {locked.Count} entries?", "Unlock", () =>
        {
            foreach (var entry in locked)
            {
                try
                {
                    entry.Unlock();
                }
                catch (Exception e)
                {
                    ModHelper.Warning<BloonBookMod>($"Cannot unlock {entry.Id}: {e.Message}");
                }
            }
            OnChanged();
        });
    }

    private void SetAll()
    {
        var entries = VisibleEntries();
        if (entries.All(e => e is IBulkToggle))
        {
            Prompts.Confirm("Set all", $"Turn {entries.Count} entries on or off?", "On",
                () => ApplyAll(entries, e => ((IBulkToggle) e).SetAll(true)), "Off",
                () => ApplyAll(entries, e => ((IBulkToggle) e).SetAll(false)));
        }
        else if (entries.All(e => e is IBulkNumber))
        {
            Prompts.AskNumber($"Set all {entries.Count} entries", 0,
                value => ApplyAll(entries, e => ((IBulkNumber) e).SetAll(value)));
        }
    }

    private void ApplyAll(IEnumerable<Entry> entries, Action<Entry> apply)
    {
        foreach (var entry in entries)
        {
            try
            {
                entry.Unlock();
                apply(entry);
            }
            catch (Exception e)
            {
                ModHelper.Warning<BloonBookMod>($"Cannot set {entry.Id}: {e.Message}");
            }
        }
        OnChanged();
    }

    private static bool SafeIsLocked(Entry entry)
    {
        try
        {
            return entry.IsLocked;
        }
        catch
        {
            return false;
        }
    }
}
