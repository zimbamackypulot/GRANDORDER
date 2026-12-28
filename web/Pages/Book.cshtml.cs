using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class BookModel : PageModel
{
    public IEnumerable<string> Sources { get; private set; }
    public IEnumerable<string> Destinations { get; private set; }

    public void OnGet()
    {
        var routes = Db.Rows("SELECT Source, Destination FROM sector");
        Sources = routes.Select(r => r["Source"]).Distinct().Order().ToList();
        Destinations = routes.Select(r => r["Destination"]).Distinct().Order().ToList();
    }
}
