using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace WebApp.Models.Activities;

public class ActivityCreateViewDto
{
    public Guid GroupId { get; set; }
    
    [MinLength(3)]
    [MaxLength(256)]
    public string? Name { get; set; }

    [Range(0.0f, double.MaxValue)]
    public decimal Amount { get; set; }

    public List<Guid> SelectedMemberIds { get; set; } = [];
    public ActivityType ActivityType { get; set; }
    public DateTime StartDate { get; set; }

    public ActivityCreateViewDto()
    {
        StartDate = DateTime.Today;
        StartDate += TimeSpan.FromHours(DateTime.Now.Hour + 1);
    }
}