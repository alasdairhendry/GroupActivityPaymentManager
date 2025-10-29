namespace Domain.Models.Dtos.Actions;

public class DuePaymentCreateDto
{
    public Guid? DueId { get; set; }
    public decimal? Amount { get; set; }
}