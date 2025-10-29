using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Dtos.Actions;

public class GroupCreateDto
{
    public Guid ApplicationUserId { get; set; }
    
    [MinLength(4)]
    [MaxLength(128)]
    public string GroupName { get; set; } = null!;
}