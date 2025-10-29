namespace Domain.Models.Dtos.Actions;

public class TransactionCreateDto
{
    public decimal Amount { get; set; }
    
    public Guid MemberId { get; set; }
    
    public Guid? DueId { get; set; }
    public Guid? ActivityId { get; set; }
    public string? Notes { get; set; }
}