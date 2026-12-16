namespace DockFlow.Application.Features.Dashboard.Models;

public sealed record DailyActivityModel(DateOnly Date, int Completed, decimal Spend);
