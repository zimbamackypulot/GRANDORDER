using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Web.Data;

namespace Web.Pages.Admin;

/// <summary>One input of an admin form. The name is the column name.</summary>
public record Field(string Name, string Label, string Type = "text", string[] Options = null, int Max = 100);

/// <summary>List, add, edit and delete for one table. The first field is its key.</summary>
public abstract class RecordsModel : PageModel
{
    public abstract string Heading { get; }
    public abstract string Table { get; }
    public abstract Field[] Fields { get; }
    public virtual string Check(Dictionary<string, string> values) => null;

    public string Key => Fields[0].Name;
    public List<Dictionary<string, string>> Rows { get; private set; }
    public Dictionary<string, string> Values { get; private set; } = [];
    public string Editing { get; private set; }
    public string Message { get; private set; }

    public void OnGet(string edit)
    {
        Load();
        var row = Rows.FirstOrDefault(r => r[Key] == edit);
        if (row != null) (Editing, Values) = (edit, row);
    }

    public IActionResult OnPost(string original)
    {
        Editing = string.IsNullOrEmpty(original) ? null : original;
        Values = Fields.ToDictionary(f => f.Name, f => string.Join(", ", Request.Form[f.Name].ToArray()).Trim());
        if (Editing != null) Values[Key] = Editing;

        Message = Problem() ?? Check(Values) ?? Save();
        if (Message == null) return RedirectToPage();
        Load();
        return Page();
    }

    public IActionResult OnPostDelete(string id)
    {
        Db.Run($"DELETE FROM {Table} WHERE {Key} = @id", ("@id", id));
        return RedirectToPage();
    }

    private string Problem()
    {
        foreach (var f in Fields)
        {
            string value = Values[f.Name];
            if (value.Length == 0) return $"{f.Label} is required.";
            if (value.Length > f.Max) return $"{f.Label} is too long.";
            if (f.Type == "number" && !(decimal.TryParse(value, out var n) && n >= 0 && n <= 1_000_000))
                return $"{f.Label} must be a number from 0 to 1,000,000.";
            if (f.Options != null && value.Split(", ").Any(v => !f.Options.Contains(v)))
                return $"Choose a valid {f.Label.ToLower()}.";
        }
        return null;
    }

    private string Save()
    {
        // Table and column names come from the code, never from the request.
        var args = Fields.Select(f => ("@" + f.Name, (object)Values[f.Name])).ToList();
        try
        {
            if (Editing == null)
                Db.Run($"INSERT INTO {Table} ({string.Join(", ", Fields.Select(f => f.Name))}) " +
                       $"VALUES ({string.Join(", ", Fields.Select(f => "@" + f.Name))})", [.. args]);
            else
                Db.Run($"UPDATE {Table} SET {string.Join(", ", Fields.Skip(1).Select(f => $"{f.Name} = @{f.Name}"))} WHERE {Key} = @{Key}", [.. args]);
            return null;
        }
        catch (MySqlException e) when (e.Number == 1062)
        {
            return $"That {Fields[0].Label.ToLower()} already exists.";
        }
    }

    private void Load() => Rows = Db.Rows($"SELECT * FROM {Table} ORDER BY {Key}");
}
