using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class ScheduleModel : PageModel
{
    public List<Dictionary<string, string>> Rows { get; private set; }

    public void OnGet() => Rows = Db.Rows("SELECT * FROM sector ORDER BY Source, Destination");
}
