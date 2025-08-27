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
public class AddModel : PageModel
{
	private readonly ApplicationDbContext _db;
	private readonly UserManager<ApplicationUser> _userManager;

	public AddModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
	{
		_db = db;
		_userManager = userManager;
	}

	public async Task<IActionResult> OnPostAsync(int photoId)
	{
		var user = await _userManager.GetUserAsync(User);
		if (user == null) return Challenge();
		var cart = await _db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == user.Id);
		if (cart == null)
		{
			cart = new Cart { UserId = user.Id };
			_db.Carts.Add(cart);
			await _db.SaveChangesAsync();
		}
		var existing = cart.Items.FirstOrDefault(i => i.PhotoId == photoId);
		if (existing != null) existing.Quantity += 1; else cart.Items.Add(new CartItem { PhotoId = photoId, Quantity = 1 });
		await _db.SaveChangesAsync();
		return RedirectToPage("/Cart/Index");
	}
}

