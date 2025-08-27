using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContactoFotografia.Data;
using ContactoFotografia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ContactoFotografia.Pages.Profile;

[Authorize]
public class IndexModel : PageModel
{
	private readonly ApplicationDbContext _db;
	private readonly UserManager<ApplicationUser> _userManager;

	public IndexModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
	{
		_db = db;
		_userManager = userManager;
	}

	public ApplicationUser? UserEntity { get; set; }
	public List<PlayerProfile> Profiles { get; set; } = new();
	public List<Team> Teams { get; set; } = new();

	[BindProperty] public string CategoryName { get; set; } = string.Empty;
	[BindProperty] public int JerseyNumber { get; set; }
	[BindProperty] public int TeamId { get; set; }

	public async Task OnGetAsync()
	{
		var user = await _userManager.GetUserAsync(User);
		UserEntity = user;
		Profiles = await _db.PlayerProfiles.Include(p => p.Team).Where(p => p.UserId == user!.Id).ToListAsync();
		Teams = await _db.Teams.OrderBy(t => t.Name).ToListAsync();
	}

	public async Task<IActionResult> OnPostAddAsync()
	{
		var user = await _userManager.GetUserAsync(User);
		_db.PlayerProfiles.Add(new PlayerProfile { UserId = user!.Id, CategoryName = CategoryName, JerseyNumber = JerseyNumber, TeamId = TeamId });
		await _db.SaveChangesAsync();
		return RedirectToPage();
	}

	public async Task<IActionResult> OnPostRemoveAsync(int id)
	{
		var user = await _userManager.GetUserAsync(User);
		var profile = await _db.PlayerProfiles.FirstOrDefaultAsync(p => p.Id == id && p.UserId == user!.Id);
		if (profile != null)
		{
			_db.PlayerProfiles.Remove(profile);
			await _db.SaveChangesAsync();
		}
		return RedirectToPage();
	}
}

