namespace WebApp.Models.Dashboard;

public class DashboardDisplayGroupDto
{
    public Guid Id { get; set; }
    public string GroupName { get; set; } = null!;

    public int MemberCount { get; set; }
    public int ActivityCount { get; set; }
    public decimal OutstandingDues { get; set; }
    
    public string OutstandingDuesDisplay => OutstandingDues <= 0 ? "---" : $"{OutstandingDues:C}";
}