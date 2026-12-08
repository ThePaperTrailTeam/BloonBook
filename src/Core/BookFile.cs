using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BloonBook.Core;

/// <summary>
/// The error that a book file gives when it cannot be read.
/// </summary>
public sealed class BookFileException : Exception
{
    public BookFileException(string message) : base(message) { }
}

/// <summary>
/// A profile file that the mod exports and imports.
/// The file has categories. Each category has entries. The id of an entry is the key, and the value is JSON.
/// </summary>
public sealed class BookFile
{
    public const string FormatName = "bloonbook";
    public const int CurrentVersion = 1;

    private readonly Dictionary<string, JsonObject> _categories = new();
    private readonly List<string> _order = new();

    /// <summary>The game version that wrote the file. It is for the reader only.</summary>
    public string? GameVersion { get; set; }

    /// <summary>The category names, in the order that they were added.</summary>
    public IReadOnlyList<string> Categories => _order;

    /// <summary>Gets the category with this name. Adds it if it does not exist.</summary>
    public JsonObject Category(string name)
    {
        if (_categories.TryGetValue(name, out var category)) return category;

        category = new JsonObject();
        _categories[name] = category;
        _order.Add(name);
        return category;
    }

    public void Set(string category, string id, JsonNode? value) => Category(category)[id] = value;

    /// <summary>Gets the value of an entry. Returns false if the file does not have the entry.</summary>
    public bool TryGet(string category, string id, out JsonNode? value)
    {
        value = null;
        return _categories.TryGetValue(category, out var entries) && entries.TryGetPropertyValue(id, out value);
    }

    public string Write()
    {
        var categories = new JsonObject();
        foreach (var name in _order)
        {
            // A node can have one parent only, so the file writes a copy.
            categories[name] = JsonNode.Parse(_categories[name].ToJsonString());
        }

        var root = new JsonObject
        {
            ["format"] = FormatName,
            ["version"] = CurrentVersion,
            ["game"] = GameVersion,
            ["categories"] = categories
        };
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    public static BookFile Read(string text)
    {
        // A text editor on Windows can add a byte order mark.
        text = text.TrimStart('﻿');

        JsonNode? root;
        try
        {
            root = JsonNode.Parse(text);
        }
        catch (JsonException e)
        {
            throw new BookFileException($"The file is not valid JSON: {e.Message}");
        }

        if (root is not JsonObject rootObject ||
            rootObject["format"] is not JsonValue format ||
            !format.TryGetValue<string>(out var formatName) || formatName != FormatName)
        {
            throw new BookFileException($"The file is not a {FormatName} file.");
        }

        if (rootObject["version"] is not JsonValue version || !version.TryGetValue<int>(out var versionNumber))
        {
            throw new BookFileException("The file has no version.");
        }

        if (versionNumber > CurrentVersion)
        {
            throw new BookFileException(
                $"The file has version {versionNumber}. This mod reads version {CurrentVersion} or lower. Update the mod.");
        }

        var file = new BookFile();
        if (rootObject["game"] is JsonValue game && game.TryGetValue<string>(out var gameVersion))
        {
            file.GameVersion = gameVersion;
        }

        if (rootObject["categories"] is JsonObject categories)
        {
            foreach (var (name, entries) in categories)
            {
                if (entries is not JsonObject entriesObject) continue;
                var category = file.Category(name);
                foreach (var (id, value) in entriesObject)
                {
                    category[id] = value == null ? null : JsonNode.Parse(value.ToJsonString());
                }
            }
        }

        return file;
    }

    public static BookFile Read(byte[] bytes) => Read(Encoding.UTF8.GetString(bytes));
}
