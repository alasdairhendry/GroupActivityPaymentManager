using Domain.Extensions;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Models.Dtos.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApp.Exceptions;

namespace Members;

public class AddTransaction : PageModel
{
    private readonly IMemberRepository _memberRepository;
    private readonly ITransactionRepository _transactionRepository;

    // public List<ActivityDto> Activities { get; set; } = [];
    public List<SelectListItem> ActivitiesList { get; set; } = [];
    public MemberDto? Member { get; set; }

    [BindProperty] public TransactionCreateDto Dto { get; set; } = new();

    [BindProperty(SupportsGet = true)] public Guid? MemberId { get; set; }
    [BindProperty(SupportsGet = true)] public Guid? DueId { get; set; }
    [BindProperty(SupportsGet = true)] public Guid? ActivityId { get; set; }
    [BindProperty(SupportsGet = true)] public string? RedirectUrl { get; set; }

    public AddTransaction(IMemberRepository memberRepository, ITransactionRepository transactionRepository)
    {
        _memberRepository = memberRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<IActionResult> OnGet()
    {
        try
        {
            await GetProperties(true);
            return Page();
        }
        catch (RazorPagesException e)
        {
            return e.PageResult;
        }
    }

    public async Task<IActionResult> OnPost()
    {
        try
        {
            await GetProperties(false);

            if (ModelState.IsValid == false)
                return Page();

            await _transactionRepository.CreateTransactionAsync(Dto);

            if (RedirectUrl is null)
                return Redirect("/Dashboard/Index");
            else return Redirect(RedirectUrl);
        }
        catch (RazorPagesException e)
        {
            return e.PageResult;
        }
    }

    private async Task GetProperties(bool setDtoAmount)
    {
        if (MemberId is null)
            throw new RazorPagesValidationException("MemberId is required");

        var memberResult = await _memberRepository.GetMemberAsync(MemberId);

        Member = memberResult.Succeeded ? memberResult.Data : throw new RazorPagesNotFoundException(memberResult.PublicMessage);

        var activitiesResult = await _memberRepository.GetActivitiesAsync(MemberId, false);

        if (activitiesResult.Succeeded)
            ActivitiesList = activitiesResult.Data.Select(x => new SelectListItem($"{x.Name} - {x.StartDate.ToActivityNameFormat()}", x.Id.ToString())).ToList();

        ActivitiesList.Insert(0, new SelectListItem("-- Optional --", null));

        Dto.ActivityId = ActivityId;
        Dto.MemberId = MemberId.Value;
        Dto.DueId = DueId;

        var targetActivity = activitiesResult.Data.FirstOrDefault(x => x.Id == ActivityId);

        if (setDtoAmount && targetActivity is not null)
            Dto.Amount = targetActivity.Amount;
    }
}