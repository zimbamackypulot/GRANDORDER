using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class IndexModel : PageModel
{
    public List<Dictionary<string, string>> Routes { get; private set; }
    public List<Dictionary<string, string>> Promos { get; private set; }
    public Dictionary<string, string> Found { get; private set; }
    public string From { get; private set; }
    public string To { get; private set; }

    public void OnGet(string from, string to)
    {
        (From, To) = (from, to);
        Routes = Db.Rows("SELECT * FROM sector ORDER BY Source, Destination");
        Promos = Db.Rows("SELECT promo_name, discount FROM promos ORDER BY discount DESC LIMIT 4");
        Found = Routes.FirstOrDefault(r => r["Source"] == from && r["Destination"] == to);
    }
}
