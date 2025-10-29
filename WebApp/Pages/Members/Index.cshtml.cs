using Domain.Interfaces;
using Domain.Models.Dbos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Exceptions;

namespace Members;

public class Index : PageModel
{
    private readonly IMemberRepository _memberRepository;

    [BindProperty(SupportsGet = true)]
    public Guid? MemberId { get; set; }
    
    public MemberDto? Dto { get; set; }
    public decimal Balance { get; set; }

    public Index(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }
    
    public async Task<IActionResult> OnGet()
    {
        try
        {
            await GetProperties();
            return Page();
        }
        catch (RazorPagesException e)
        {
            return e.PageResult;
        }
    }

    private async Task GetProperties()
    {
        var fetchMember = await _memberRepository.GetMemberAsync(MemberId);
        Balance = await _memberRepository.GetBalanceAsync(MemberId);

        if (fetchMember.Succeeded == false)
            throw new RazorPagesNotFoundException(fetchMember.PublicMessage);
        
        Dto = fetchMember.Data;
    }
}