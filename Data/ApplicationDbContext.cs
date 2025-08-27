using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ContactoFotografia.Models;

namespace ContactoFotografia.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

	public DbSet<Category> Categories => Set<Category>();
	public DbSet<Team> Teams => Set<Team>();
	public DbSet<PlayerProfile> PlayerProfiles => Set<PlayerProfile>();
	public DbSet<Photo> Photos => Set<Photo>();
	public DbSet<Cart> Carts => Set<Cart>();
	public DbSet<CartItem> CartItems => Set<CartItem>();
	public DbSet<Order> Orders => Set<Order>();
	public DbSet<OrderItem> OrderItems => Set<OrderItem>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		builder.Entity<PlayerProfile>()
			.HasOne(p => p.User)
			.WithMany(u => u.PlayerProfiles)
			.HasForeignKey(p => p.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<Cart>()
			.HasOne(c => c.User)
			.WithMany()
			.HasForeignKey(c => c.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<Order>()
			.HasOne(o => o.User)
			.WithMany()
			.HasForeignKey(o => o.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<CartItem>()
			.HasOne(ci => ci.Photo)
			.WithMany()
			.HasForeignKey(ci => ci.PhotoId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Entity<OrderItem>()
			.HasOne(oi => oi.Photo)
			.WithMany()
			.HasForeignKey(oi => oi.PhotoId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
