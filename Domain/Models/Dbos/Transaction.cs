using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.Dbos;

public class Transaction
{
    public Guid Id { get; set; }
    
    [MaxLength(512)]
    public string? Notes { get; set; } = null!;
    
    [Column(TypeName = "money")]
    public decimal Amount { get; set; }
    
    public Guid MemberId { get; set; }
    public Member Member { get; set; }
    
    public Guid? ActivityId { get; set; }
    public Activity? Activity { get; set; }
    
    public DateTime DateCreated { get; set; }

    public ICollection<DueTransaction> DueTransactions { get; set; } = [];
}