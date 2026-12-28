namespace Web.Pages.Admin;

public class SectorsModel : RecordsModel
{
    private static readonly string[] Cities =
    [
        "Manila", "Cebu", "Baguio", "Davao", "Maconacon", "El Nido", "Batanes", "Siargao", "Boracay", "San Vicente",
        "Clark", "Bohol", "Laoag", "Tuguegarao", "Puerto Princesa", "Kalibo", "Roxas", "Legazpi", "Butuan", "Tagaytay"
    ];
    private static readonly string[] Days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    public override string Heading => "Sectors (routes and fares)";
    public override string Table => "sector";
    public override Field[] Fields =>
    [
        new("SectorID", "Sector ID", Max: 10),
        new("Source", "From", Options: Cities),
        new("Destination", "To", Options: Cities),
        new("Weekday", "Flight days", "days", Days),
        new("FirstClassFare", "First fare", "number"),
        new("BusinessClassFare", "Business fare", "number"),
        new("EconomyClassFare", "Economy fare", "number"),
        new("PremiumClassFare", "Premium fare", "number"),
    ];

    public override string Check(Dictionary<string, string> v) =>
        v["Source"] == v["Destination"] ? "From and To must be different." : null;
}
