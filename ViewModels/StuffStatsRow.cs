namespace InternetClub.MVC.ViewModels;

public sealed class StuffStatsRow
{
    public int StuffId { get; init; }
    public string StuffFullName { get; init; } = "";
    public int VisitsCount { get; init; }
    public decimal TotalRevenue { get; init; }
    public double AverageDurationMinutes { get; init; }
}

