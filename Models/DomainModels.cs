using System;
using System.Collections.Generic;

namespace ContactoFotografia.Models;

public class Category
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public ICollection<Photo> Photos { get; set; } = new List<Photo>();
}

public class Team
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public ICollection<PlayerProfile> PlayerProfiles { get; set; } = new List<PlayerProfile>();
	public ICollection<Photo> Photos { get; set; } = new List<Photo>();
}

public class PlayerProfile
{
	public int Id { get; set; }
	public string UserId { get; set; } = string.Empty;
	public ApplicationUser? User { get; set; }

	public string CategoryName { get; set; } = string.Empty;
	public int JerseyNumber { get; set; }
	public int TeamId { get; set; }
	public Team? Team { get; set; }
}

public class Photo
{
	public int Id { get; set; }
	public string FilePath { get; set; } = string.Empty;
	public DateTime TakenAt { get; set; }
	public string? Caption { get; set; }

	public int CategoryId { get; set; }
	public Category? Category { get; set; }
	public int? TeamId { get; set; }
	public Team? Team { get; set; }

	public decimal Price { get; set; }
}

public class Cart
{
	public int Id { get; set; }
	public string UserId { get; set; } = string.Empty;
	public ApplicationUser? User { get; set; }
	public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

public class CartItem
{
	public int Id { get; set; }
	public int CartId { get; set; }
	public Cart? Cart { get; set; }
	public int PhotoId { get; set; }
	public Photo? Photo { get; set; }
	public int Quantity { get; set; } = 1;
}

public class Order
{
	public int Id { get; set; }
	public string UserId { get; set; } = string.Empty;
	public ApplicationUser? User { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public string Status { get; set; } = "Pending";
	public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
	public int Id { get; set; }
	public int OrderId { get; set; }
	public Order? Order { get; set; }
	public int PhotoId { get; set; }
	public Photo? Photo { get; set; }
	public int Quantity { get; set; } = 1;
	public decimal UnitPrice { get; set; }
}

