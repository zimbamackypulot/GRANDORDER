namespace Web.Pages.Admin;

public class PromosModel : RecordsModel
{
    public override string Heading => "Promos";
    public override string Table => "promos";
    public override Field[] Fields =>
    [
        new("promo_name", "Promo name"),
        new("discount", "Discount (%)", "number"),
    ];

    public override string Check(Dictionary<string, string> v) =>
        int.TryParse(v["discount"], out int d) && d is >= 1 and <= 90 ? null : "Discount must be a whole number from 1 to 90.";
}
