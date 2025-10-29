using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.Dbos;

public class Member
{
    public Guid Id { get; set; }
    
    [MinLength(3)]
    [MaxLength(128)]
    public string Name { get; set; } = null!;

    public Guid GroupId { get; set; }
    public Group Group { get; set; } = null!;
    
    public bool DuesExempt { get; set; }
    public bool IsArchived { get; set; }
    
    // Navigation
    public List<Activity> Activities { get; set; } = [];
    public List<ActivityMemberJoin> ActivityMemberJoins { get; set; } = [];
    public ICollection<Due> Dues { get; set; } = [];
    public ICollection<Transaction> Transactions { get; set; } = [];
}