using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Dbos;

public class Group
{
    public Guid Id { get; set; }
    
    [MinLength(3)]
    [MaxLength(128)]
    public string GroupName { get; set; } = string.Empty;
    
    public Guid ApplicationUserId { get; set; }
    public ApplicationUser ApplicationUser { get; set; }
    
    // Navigation
    public ICollection<Activity> Activities { get; set; } = [];
    public ICollection<Member> Members { get; set; } = [];
}