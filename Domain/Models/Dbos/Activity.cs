using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Models.Dbos;

public class Activity
{
    public Guid Id { get; set; }

    [MinLength(3)] [MaxLength(256)] public string Name { get; set; } = null!;
    public ActivityType ActivityType { get; set; }

    [Column(TypeName = "money")]
    [Range(0.0f, double.MaxValue)]
    public decimal Amount { get; set; }

    public Guid GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime DateCreated { get; set; }
    
    public bool IsArchived { get; set; }
    
    // Navigation
    public List<Member> Members { get; set; } = [];
    public List<ActivityMemberJoin> ActivityMemberJoins { get; set; } = [];
    public List<Due> Dues { get; set; } = [];
    public List<Transaction> Transactions { get; set; } = [];
}