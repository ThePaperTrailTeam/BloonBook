using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BloonBook.Core;

/// <summary>
/// The result of an import. A person sees it in a popup. An agent reads it from a result file.
/// </summary>
public sealed class ImportReport
{
    public sealed record Problem(string Category, string Id, string Message);

    public int Applied { get; private set; }
    public List<Problem> Skipped { get; } = new();
    public List<Problem> Failed { get; } = new();

    public bool Succeeded => Failed.Count == 0;

    public void AddApplied() => Applied++;

    /// <summary>The mod does not know the entry. For example, it is from another game version.</summary>
    public void AddSkipped(string category, string id, string message) => Skipped.Add(new Problem(category, id, message));

    /// <summary>The mod knows the entry, but cannot set the value.</summary>
    public void AddFailed(string category, string id, string message) => Failed.Add(new Problem(category, id, message));

    public string Summary() =>
        $"{Applied} applied, {Skipped.Count} skipped, {Failed.Count} failed.";

    public string ToJson()
    {
        static JsonArray ToArray(IEnumerable<Problem> problems)
        {
            var array = new JsonArray();
            foreach (var problem in problems)
            {
                array.Add(new JsonObject
                {
                    ["category"] = problem.Category,
                    ["id"] = problem.Id,
                    ["message"] = problem.Message
                });
            }
            return array;
        }

        var root = new JsonObject
        {
            ["succeeded"] = Succeeded,
            ["applied"] = Applied,
            ["skipped"] = ToArray(Skipped),
            ["failed"] = ToArray(Failed)
        };
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }
}
