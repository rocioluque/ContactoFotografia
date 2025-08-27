using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace ContactoFotografia.Models;

public class ApplicationUser : IdentityUser
{
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;

	public ICollection<PlayerProfile> PlayerProfiles { get; set; } = new List<PlayerProfile>();
}

