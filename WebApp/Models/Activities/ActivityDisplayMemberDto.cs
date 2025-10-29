namespace WebApp.Models.Activities;

public class ActivityDisplayMemberDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;

    public Guid? DueId { get; set; } 
    
    public decimal AmountDue { get; init; } = 0.0m;

    public string AmountDueDisplay => AmountDue <= 0 ? "---" : $"{AmountDue:C}";
}