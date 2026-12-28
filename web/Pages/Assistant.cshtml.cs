using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class AssistantModel(ILogger<AssistantModel> log) : PageModel
{
    public string Question { get; private set; }
    public string Answer { get; private set; }
    public bool FromAi { get; private set; }

    public void OnGet() { }

    public async Task OnPostAsync(string question)
    {
        Question = question?.Trim() ?? "";
        if (Question.Length == 0) return;
        if (Question.Length > 300) Question = Question[..300];
        (Answer, FromAi) = await Assistant.Ask(Question, User.Identity?.IsAuthenticated == true, log);
    }
}
