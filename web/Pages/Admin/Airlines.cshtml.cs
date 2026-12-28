namespace Web.Pages.Admin;

public class AirlinesModel : RecordsModel
{
    public override string Heading => "Airlines and aircraft";
    public override string Table => "aircraft";
    public override Field[] Fields =>
    [
        new("AircraftTypeID", "Aircraft type", Max: 10),
        new("AirlineName", "Airline name"),
        new("FirstClassSeats", "First seats", "number"),
        new("BusinessClassSeats", "Business seats", "number"),
        new("EconomyClassSeats", "Economy seats", "number"),
        new("PremiumClassSeats", "Premium seats", "number"),
    ];

    public override string Check(Dictionary<string, string> v) =>
        v.Where(p => p.Key.EndsWith("Seats")).Any(p => !int.TryParse(p.Value, out _)) ? "Seats must be whole numbers." : null;
}
