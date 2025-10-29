using Domain.Enums;
using Domain.Interfaces;
using Domain.Models.Dtos.Actions;
using Domain.Models.Dtos.Objects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Exceptions;
using WebApp.Models.Group;

namespace WebApp.Pages.Group;

public class Index : PageModel
{
    private readonly IGroupRepository _groupRepository;
    private readonly IActivityRepository _activityRepository;
    private readonly IMemberRepository _memberRepository;

    public Index(IGroupRepository groupRepository, IActivityRepository activityRepository, IMemberRepository memberRepository)
    {
        _groupRepository = groupRepository;
        _activityRepository = activityRepository;
        _memberRepository = memberRepository;
    }

    public GroupDto? Dto { get; set; } = null!;
    public List<GroupDisplayActivityDto> Activities { get; set; } = [];
    public List<GroupDisplayMemberDto> Members { get; set; } = [];

    public bool HasMoreActivities { get; set; }
    public GroupMemberCreateDto GroupMemberCreateDto { get; set; } = new();
    public Guid? MemberIdToDelete { get; set; }

    [BindProperty(SupportsGet = true)] public Guid? GroupId { get; set; }

    public async Task<IActionResult> OnGetAsync()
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

    /// <param name="groupMemberCreateDto>MUST match name of "unbound" property</param>
    public async Task<IActionResult> OnPostAddMember(GroupMemberCreateDto groupMemberCreateDto)
    {
        try
        {
            await GetProperties();

            if (ModelState.IsValid == false)
            {
                return Page();
            }

            var result = await _groupRepository.CreateMemberAsync(GroupId, groupMemberCreateDto);

            if (result.Succeeded == false)
                return BadRequest(result.PublicMessage);

            return RedirectToPage();
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }

    /// <param name="groupMemberCreate2Dto">MUST match name of "unbound" property</param>
    public async Task<IActionResult> OnPostDeleteMember(Guid? memberIdToDelete)
    {
        try
        {
            await GetProperties();

            if (ModelState.IsValid == false)
            {
                return Page();
            }

            var result = await _groupRepository.ArchiveMemberAsync(memberIdToDelete);

            if (result.Succeeded == false)
                return BadRequest(result.PublicMessage);

            return RedirectToPage();
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }

    private async Task GetProperties()
    {
        var groupResult = await _groupRepository.GetGroupAsync(GroupId);
        var activityResult = await _groupRepository.GetUpcomingActivitiesAsync(GroupId);
        var membersResult = await _groupRepository.GetMembers(GroupId, MemberStatus.Active);

        Dto = groupResult.Data ?? throw new RazorPagesNotFoundException(groupResult.PublicMessage);
        var getMembers = membersResult.Data ?? throw new RazorPagesNotFoundException(membersResult.PublicMessage);
        var getActivities = activityResult.Data ?? throw new RazorPagesNotFoundException(activityResult.PublicMessage);

        // HasMoreActivities = activityResult.Data.HasMore;
        
        foreach (var member in getMembers)
        {
            var amountDue = await _memberRepository.GetTotalAmountDueForGroupAsync(member.Id, GroupId);

            Members.Add(new GroupDisplayMemberDto()
            {
                Id = member.Id,
                Name = member.Name,
                AmountDue = amountDue.Succeeded ? amountDue.Data : 0.0m,
            });
        }

        foreach (var activity in getActivities)
        {
            if(activity.IsArchived)
                continue;
            
            var amountDue = await _activityRepository.GetTotalAmountDueAsync(activity.Id);

            Activities.Add(new GroupDisplayActivityDto()
            {
                Id = activity.Id,
                Name = activity.Name,
                StartDate = activity.StartDate,
                AmountDue = amountDue.Succeeded ? amountDue.Data : 0.0m
            });
        }
    }
}