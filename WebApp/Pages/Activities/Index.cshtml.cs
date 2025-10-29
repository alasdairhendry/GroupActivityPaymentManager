using Application.Services;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApp.Exceptions;
using WebApp.Models.Activities;

namespace WebApp.Pages.Activities;

public class Index : PageModel
{
    private readonly IActivityRepository _activityRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly ITransactionRepository _transactionRepository;

    public ActivityDto? Dto { get; set; }
    public List<ActivityDisplayMemberDto> ActivityMembers { get; set; } = [];
    public List<MemberDto> NonActivityMembers { get; set; } = [];

    public List<SelectListItem> ActivityMembersSelectList { get; set; } = [];
    public List<SelectListItem> NonActivityMembersSelectList { get; set; } = [];

    [BindProperty(SupportsGet = true)] public Guid ActivityId { get; set; }
    [BindProperty] public List<Guid> MemberIdsToAdd { get; set; } = [];
    [BindProperty] public List<Guid> MemberIdsToRemove { get; set; } = [];
    [BindProperty] public Guid MemberIdToRecordPayment { get; set; }

    public Index(IActivityRepository activityRepository, IMemberRepository memberRepository, ITransactionRepository transactionRepository)
    {
        _activityRepository = activityRepository;
        _memberRepository = memberRepository;
        _transactionRepository = transactionRepository;
    }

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

    public async Task<IActionResult> OnPostArchiveActivity()
    {
        try
        {
            var result = await _activityRepository.ArchiveActivity(ActivityId, false);

            if (result.Succeeded == false)
                throw new RazorPagesValidationException(result.PublicMessage);

            await GetProperties();
            return Redirect($"/Group/{Dto?.GroupId}");
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }
    
    public async Task<IActionResult> OnPostArchiveActivityWithRefunds()
    {
        try
        {
            var result = await _activityRepository.ArchiveActivity(ActivityId, true);

            if (result.Succeeded == false)
                throw new RazorPagesValidationException(result.PublicMessage);

            await GetProperties();
            return Redirect($"/Group/{Dto?.GroupId}");
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }

    public async Task<IActionResult> OnPostAddMember()
    {
        try
        {
            foreach (var memberId in MemberIdsToAdd)
            {
                var result = await _activityRepository.AddMemberAsync(ActivityId, memberId);

                if (result.Succeeded == false)
                    throw new RazorPagesValidationException(result.PublicMessage);
            }

            await GetProperties();
            return Redirect($"/Activities/{ActivityId}");
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }

    public async Task<IActionResult> OnPostRemoveMember()
    {
        try
        {
            foreach (var memberId in MemberIdsToRemove)
            {
                var result = await _activityRepository.RemoveMemberAsync(ActivityId, memberId);

                if (result.Succeeded == false)
                    throw new RazorPagesValidationException(result.PublicMessage);
            }

            await GetProperties();
            return Redirect($"/Activities/{ActivityId}");
        }
        catch (RazorPagesException rpex)
        {
            return rpex.PageResult;
        }
    }

    public async Task<IActionResult> OnPostRecordPayment()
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
    
    private async Task GetProperties()
    {
        var activityResponse = await _activityRepository.GetActivityAsync(ActivityId);
        var activityMembersResponse = await _activityRepository.GetMembersAsync(ActivityId);
        var nonActivityMembersResponse = await _activityRepository.GetNonMembersAsync(ActivityId);

        Dto = activityResponse.Data ?? throw new RazorPagesNotFoundException(activityResponse.PublicMessage);
        
        var _activityMembers = activityMembersResponse.Data ?? throw new RazorPagesNotFoundException(activityMembersResponse.PublicMessage);
        
        foreach (var member in _activityMembers)
        {
            var fetchDueId = await _transactionRepository.GetDueIdForActivityMemberAsync(ActivityId, member.Id);
            var amountRemaining = await _transactionRepository.GetAmountRemainingForDueAsync(fetchDueId.Data);
            
            // Should always have a Due for an activity, even if the user is exempt
            if(fetchDueId.Succeeded == false)
                throw new RazorPagesValidationException(fetchDueId.PublicMessage);

            ActivityMembers.Add(new ActivityDisplayMemberDto()
            {
                Id = member.Id,
                Name = member.Name,
                DueId = fetchDueId.Data,
                AmountDue = amountRemaining,
            });
        }
        
        NonActivityMembers = nonActivityMembersResponse.Data ?? throw new RazorPagesNotFoundException(nonActivityMembersResponse.PublicMessage);

        ActivityMembersSelectList = ActivityMembers.Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
        NonActivityMembersSelectList = NonActivityMembers.Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
    }
}