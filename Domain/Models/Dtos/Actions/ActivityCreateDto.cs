using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Models.Dtos.Actions;

public class ActivityCreateDto
{
    public Guid GroupId { get; set; }

    [MinLength(3)] [MaxLength(256)] public string Name { get; set; } = null!;

    [Range(0.0f, double.MaxValue)] public decimal Amount { get; set; }

    public List<Guid> SelectedMemberIds { get; set; } = [];
    public ActivityType ActivityType { get; set; }
    public DateTime StartDate { get; set; }
}