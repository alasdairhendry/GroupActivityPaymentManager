using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Dtos.Actions;

public class GroupMemberCreateDto
{
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters long.")]
    [MaxLength(128, ErrorMessage = "Name cannot be longer than 128 characters.")]
    public string Name { get; set; } = null!;

    public Guid GroupId { get; set; }
}