using Domain.Extensions;
using Domain.Interfaces;
using Domain.Models.Dtos.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages.Group;

public class Create : PageModel
{
    private readonly IGroupRepository _groupRepository;

    public Create(IGroupRepository groupRepository)
    {
        _groupRepository = groupRepository;
    }

    [BindProperty] public GroupCreateDto Dto { get; set; } = null!;

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = User.GetUserIdAsGuid();

        // Maybe redirect to login here, or generic error page
        if (userId is null)
            return Page();
        
        Dto.ApplicationUserId = userId.Value;
        
        if (!ModelState.IsValid) return Page();

        var result = await _groupRepository.CreateGroupAsync(Dto);

        if (result.Succeeded == false)
        {
            return Page();
        }

        return Redirect("/Dashboard/Index");
    }
}