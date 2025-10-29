using Domain.Enums;
using Domain.Extensions;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Domain.Models.Dtos.Objects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApp.Exceptions;
using WebApp.Models.Activities;

namespace WebApp.Pages.Activities;

public class Create : PageModel
{
    private readonly IActivityRepository _activityRepository;
    private readonly IGroupRepository _groupRepository;

    public Create(IActivityRepository activityRepository, IGroupRepository groupRepository)
    {
        _activityRepository = activityRepository;
        _groupRepository = groupRepository;
    }

    [BindProperty] public ActivityCreateViewDto ViewDto { get; set; } = new ();

    [BindProperty(SupportsGet = true)] public Guid? GroupId { get; set; }

    public GroupDto Group { get; set; } = null!;
    public List<SelectListItem> Members { get; set; } = null!;

    public async Task<IActionResult> OnGet()
    {
        try
        {
            await GetProperties();
            return Page();
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            await GetProperties();

            if (GroupId is null)
                return NotFound();

            ViewDto.GroupId = GroupId!.Value;

            if (string.IsNullOrEmpty(ViewDto.Name))
                ViewDto.Name = $"{ViewDto.ActivityType}";
            
            if (!ModelState.IsValid) return Page();

            var dto = new ActivityCreateDto()
            {
                Name = ViewDto.Name,
                ActivityType = ViewDto.ActivityType,
                StartDate = ViewDto.StartDate,
                Amount = ViewDto.Amount,
                GroupId = ViewDto.GroupId,
                SelectedMemberIds = ViewDto.SelectedMemberIds
            };
            
            var result = await _activityRepository.CreateActivityAsync(dto);

            if (result.Succeeded == false)
            {
                return Page();
            }

            return Redirect($"/Group/{GroupId}");
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }

    private async Task GetProperties()
    {
        var members = await _groupRepository.GetMembers(GroupId, MemberStatus.Active);

        if (members.Succeeded == false || members.Data == null)
            throw new RazorPagesNotFoundException("Members not found");

        Members = members.Data.Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList() ?? [];
    }
}