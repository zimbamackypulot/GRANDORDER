using System.Text;
using System.Text.RegularExpressions;
using Anthropic;
using Anthropic.Models.Beta.Messages;

namespace Web.Data;

/// <summary>
/// Answers questions about flights. Logged-in visitors get Claude when ANTHROPIC_API_KEY is set;
/// everyone else, and any failure, gets the built-in answers.
/// </summary>
public static class Assistant
{
    public static bool HasKey => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY"));

    public static async Task<(string Answer, bool FromAi)> Ask(string question, bool loggedIn, ILogger log)
    {
        var routes = Db.Rows("SELECT * FROM sector ORDER BY Source, Destination");
        var promos = Db.Rows("SELECT * FROM promos ORDER BY discount DESC");

        if (loggedIn && HasKey)
        {
            try
            {
                string answer = await AskClaude(question, routes, promos);
                if (answer != null) return (answer, true);
            }
            catch (Exception e)
            {
                log.LogError(e, "The AI assistant failed");
            }
        }
        return (BuiltIn(question, routes, promos), false);
    }

    private static async Task<string> AskClaude(string question, List<Dictionary<string, string>> routes,
                                                List<Dictionary<string, string>> promos)
    {
        var facts = new StringBuilder("Routes (fares are PHP per passenger):\n");
        foreach (var r in routes)
            facts.AppendLine($"- {r["Source"]} to {r["Destination"]}: flies {r["Weekday"]}; Economy {r["EconomyClassFare"]}, " +
                             $"Premium {r["PremiumClassFare"]}, Business {r["BusinessClassFare"]}, First {r["FirstClassFare"]}");
        facts.AppendLine("Promos: " + string.Join(", ", promos.Select(p => $"{p["promo_name"]} {p["discount"]}% off")));

        AnthropicClient client = new() { Timeout = TimeSpan.FromSeconds(30), MaxRetries = 1 };
        var response = await client.Beta.Messages.Create(new MessageCreateParams
        {
            Model = Environment.GetEnvironmentVariable("ANTHROPIC_MODEL") is { Length: > 0 } model ? model : "claude-opus-5-6",
            MaxTokens = 2000,
            OutputConfig = new BetaOutputConfig { Effort = Effort.Low },
            Betas = ["server-side-fallback-2026-07-01"],
            Fallbacks = new Default(),
            System =
                "You are the assistant on the website of Grand Order Airline, a school project airline in the Philippines. " +
                "Answer in the language the visitor writes in (English, Filipino or Taglish), in a few short sentences of plain text " +
                "without Markdown. Use only the facts below for flights, fares and promos, and say so when something is not listed. " +
                "To book, the visitor uses Book a Flight; cancelling is under My Bookings; a forgotten password uses Forgot password. " +
                "You cannot book, cancel or see accounts yourself. Politely decline topics unrelated to travel or this airline.\n\n" + facts,
            Messages = [new BetaUserMessageParam { Content = question }],
        });

        if (response.StopReason == "refusal") return null;
        var text = new StringBuilder();
        foreach (var block in response.Content)
            if (block.TryPickText(out var part)) text.Append(part.Text);
        return text.Length > 0 ? text.ToString() : null;
    }

    private static string BuiltIn(string question, List<Dictionary<string, string>> routes, List<Dictionary<string, string>> promos)
    {
        string q = question.ToLowerInvariant();
        bool Has(string pattern) => Regex.IsMatch(q, pattern);

        if (Has("cancel|kansel")) return "Go to My Bookings and press Cancel beside the booking, on or before the travel date.";
        if (Has("password|forgot|nakalimut")) return "Use Forgot password on the Log In page. A code is sent to your Gmail.";
        if (Has("promo|discount|sale")) return promos.Count == 0 ? "There are no promos right now."
            : "Current promos: " + string.Join(", ", promos.Select(p => $"{p["promo_name"]} ({p["discount"]}% off)")) + ".";

        static string Line(Dictionary<string, string> r) =>
            $"{r["Source"]} to {r["Destination"]}: {r["Weekday"]}, Economy PHP {r["EconomyClassFare"]}";

        // cities in the order they are written: the first is where the flight starts
        var cities = routes.SelectMany(r => new[] { r["Source"], r["Destination"] }).Distinct()
            .Where(c => q.Contains(c.ToLowerInvariant())).OrderBy(c => q.IndexOf(c.ToLowerInvariant())).ToList();
        var found = cities.Count >= 2 ? routes.Where(r => r["Source"] == cities[0] && r["Destination"] == cities[1]).ToList()
            : cities.Count == 1 ? routes.Where(r => r["Source"] == cities[0] || r["Destination"] == cities[0]).ToList()
            : [];

        if (Has("cheap|mura|pinakamura|lowest") && routes.Count > 0)
            return "Cheapest: " + Line((found.Count > 0 ? found : routes).MinBy(r => decimal.Parse(r["EconomyClassFare"]))) + ".";
        if (found.Count > 0) return string.Join("\n", found.Select(Line));
        if (cities.Count >= 2) return "There is no flight for that route. See Flight Schedule for all routes.";
        if (Has("book|mag-?book|reserve|paano")) return "Sign up with your Gmail, log in, open Book a Flight, choose your route and seat, then confirm.";
        return "I can help with flights and fares, promos, booking, cancelling and passwords. Try: \"Manila to Cebu\" or \"pinakamurang flight\".";
    }
}
