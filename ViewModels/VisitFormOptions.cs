using Microsoft.AspNetCore.Mvc.Rendering;

namespace InternetClub.MVC.ViewModels;

public sealed class VisitFormOptions
{
    public SelectList Clients { get; init; } = default!;
    public SelectList Services { get; init; } = default!;
    public SelectList Stuff { get; init; } = default!;
}

