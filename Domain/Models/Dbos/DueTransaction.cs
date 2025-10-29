using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.Dbos;

/// <summary>
/// Describes a single transaction for a single due
/// </summary>
public class DueTransaction
{
    public Guid Id { get; set; }
    
    public Guid TransactionId { get; set; }
    public Transaction Transaction { get; set; }
    
    public Guid DueId { get; set; }
    public Due Due { get; set; }
    
    public DateTime DatePaid { get; set; }
    
    [Column(TypeName = "money")]
    public decimal AmountPaidFromTransaction { get; set; }
}