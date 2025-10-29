using System.Globalization;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Models.Dtos.Objects;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Models.Dashboard;

namespace WebApp.Pages.Account;

public class Index : PageModel
{
    private readonly IGroupRepository _groupRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public List<DashboardDisplayGroupDto> Groups { get; private set; } = [];
    public string CurrencyCode { get; set; } = RegionInfo.CurrentRegion.CurrencySymbol;

    public Index(IGroupRepository groupRepository, UserManager<ApplicationUser> userManager)
    {
        _groupRepository = groupRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        var groupsResult = await _groupRepository.GetGroupsForUserAsync(user?.Id);

        if (groupsResult.Succeeded == false)
            return BadRequest(groupsResult.PublicMessage);

        foreach (var group in groupsResult.Data)
        {
            var duesResult = await _groupRepository.GetTotalAmountDueAsync(group.Id);
            var activityCountResult = await _groupRepository.GetActivityCountAsync(group.Id, false);
            
            DashboardDisplayGroupDto dashboardGroup = new()
            {
                Id = group.Id,
                GroupName = group.GroupName,
                ActivityCount = activityCountResult.Data,
                MemberCount = group.Members.Count,
                OutstandingDues = duesResult.Data,
            };

            Groups.Add(dashboardGroup);
        }

        return Page();
    }
}