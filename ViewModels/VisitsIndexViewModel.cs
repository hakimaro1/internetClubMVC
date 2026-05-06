using InternetClub.MVC.Models;

namespace InternetClub.MVC.ViewModels;

public sealed class VisitsIndexViewModel
{
    public IReadOnlyList<Visit> Visits { get; init; } = Array.Empty<Visit>();
    public string? Search { get; init; }
}

