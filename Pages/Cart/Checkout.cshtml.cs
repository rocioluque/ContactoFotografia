using System.Linq;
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
public class CheckoutModel : PageModel
{
	private readonly ApplicationDbContext _db;
	private readonly UserManager<ApplicationUser> _userManager;

	public CheckoutModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
	{
		_db = db;
		_userManager = userManager;
	}

	public async Task<IActionResult> OnPostAsync()
	{
		var user = await _userManager.GetUserAsync(User);
		var cart = await _db.Carts.Include(c => c.Items).ThenInclude(i => i.Photo).FirstOrDefaultAsync(c => c.UserId == user!.Id);
		if (cart == null || !cart.Items.Any()) return RedirectToPage("/Cart/Index");

		var order = new Order { UserId = user!.Id };
		foreach (var item in cart.Items)
		{
			order.Items.Add(new OrderItem
			{
				PhotoId = item.PhotoId,
				Quantity = item.Quantity,
				UnitPrice = item.Photo?.Price ?? 0
			});
		}
		_db.Orders.Add(order);
		_db.CartItems.RemoveRange(cart.Items);
		await _db.SaveChangesAsync();
		return RedirectToPage("/Orders/ThankYou", new { id = order.Id });
	}
}

