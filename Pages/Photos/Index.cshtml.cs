using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContactoFotografia.Data;
using ContactoFotografia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ContactoFotografia.Pages.Photos;

public class IndexModel : PageModel
{
	private readonly ApplicationDbContext _db;

	public IndexModel(ApplicationDbContext db)
	{
		_db = db;
	}

	[BindProperty(SupportsGet = true)] public int? CategoryId { get; set; }
	[BindProperty(SupportsGet = true)] public int? TeamId { get; set; }
	[BindProperty(SupportsGet = true)] public DateTime? FromDate { get; set; }
	[BindProperty(SupportsGet = true)] public DateTime? ToDate { get; set; }

	public List<Photo> Photos { get; set; } = new();
	public List<Category> Categories { get; set; } = new();
	public List<Team> Teams { get; set; } = new();

	public async Task OnGetAsync()
	{
		Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
		Teams = await _db.Teams.OrderBy(t => t.Name).ToListAsync();

		var query = _db.Photos
			.Include(p => p.Category)
			.Include(p => p.Team)
			.AsQueryable();

		if (CategoryId.HasValue)
		{
			query = query.Where(p => p.CategoryId == CategoryId.Value);
		}
		if (TeamId.HasValue)
		{
			query = query.Where(p => p.TeamId == TeamId.Value);
		}
		if (FromDate.HasValue)
		{
			query = query.Where(p => p.TakenAt >= FromDate.Value);
		}
		if (ToDate.HasValue)
		{
			var end = ToDate.Value.Date.AddDays(1);
			query = query.Where(p => p.TakenAt < end);
		}

		Photos = await query.OrderByDescending(p => p.TakenAt).ToListAsync();
	}
}

