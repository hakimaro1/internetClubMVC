using InternetClub.MVC.Models;

namespace InternetClub.MVC.ViewModels;

public sealed class VisitFormViewModel
{
    public Visit Visit { get; set; } = new();

    public VisitFormOptions Options { get; set; } = default!;
}

