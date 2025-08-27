using System.Threading.Tasks;
using ContactoFotografia.Data;
using ContactoFotografia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ContactoFotografia.Pages.Cart;

[Authorize]
public class RemoveModel : PageModel
{
	private readonly ApplicationDbContext _db;
	private readonly UserManager<ApplicationUser> _userManager;

	public RemoveModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
	{
		_db = db;
		_userManager = userManager;
	}

	public async Task<IActionResult> OnPostAsync(int itemId)
	{
		var user = await _userManager.GetUserAsync(User);
		var item = await _db.CartItems.Include(i => i.Cart).FirstOrDefaultAsync(i => i.Id == itemId && i.Cart!.UserId == user!.Id);
		if (item != null)
		{
			_db.CartItems.Remove(item);
			await _db.SaveChangesAsync();
		}
		return RedirectToPage("/Cart/Index");
	}
}

