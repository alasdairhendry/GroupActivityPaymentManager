namespace WebApp.Models.Group;

public class GroupDisplayActivityDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;

    public DateTime StartDate { get; init; }
    public decimal AmountDue { get; init; } = 0.0m;

    public string AmountDueDisplay => AmountDue <= 0 ? "---" : $"{AmountDue:C}";
}