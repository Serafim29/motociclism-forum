using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext
{
    public DbSet<Category> Categories { get; set; }

    public DbSet<User> Users { get; set; }
    
    public DbSet<Post> Posts { get; set; }

    public DbSet<Comment> Comments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
}