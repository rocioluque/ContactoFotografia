using System.Linq;
using System.Threading.Tasks;
using ContactoFotografia.Data;
using ContactoFotografia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ContactoFotografia.Pages.Cart;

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

	public Cart? Cart { get; set; }
	public decimal Total { get; set; }

	public async Task OnGetAsync()
	{
		var user = await _userManager.GetUserAsync(User);
		Cart = await _db.Carts
			.Include(c => c.Items)
			.ThenInclude(i => i.Photo)
			.FirstOrDefaultAsync(c => c.UserId == user!.Id);
		Total = Cart?.Items.Sum(i => i.Quantity * (i.Photo?.Price ?? 0)) ?? 0;
	}
}

