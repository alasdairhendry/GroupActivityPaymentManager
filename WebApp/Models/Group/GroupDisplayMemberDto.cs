using Domain.Models.Dtos.Objects;

namespace WebApp.Models.Group;

public class GroupDisplayMemberDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;

    public decimal AmountDue { get; init; } = 0.0m;

    public string AmountDueDisplay => AmountDue <= 0 ? "---" : $"{AmountDue:C}";
}