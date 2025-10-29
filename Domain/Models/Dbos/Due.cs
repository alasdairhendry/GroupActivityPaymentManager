using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.Dbos;

public class Due
{
    public Guid Id { get; set; }

    [MaxLength(512)]
    public string Description { get; set; } = null!;
    
    [Column(TypeName = "money")]
    public decimal Amount { get; set; }
    
    public DateTime DateCreated { get; set; }
    // public bool IsArchived { get; set; }
    
    public Guid MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public Guid? ActivityId { get; set; }
    public Activity? Activity { get; set; } = null!;

    public bool IsArchived { get; set; }
    public bool Exempt { get; set; }
    
    public ICollection<DueTransaction> DueTransactions { get; set; } = [];
}