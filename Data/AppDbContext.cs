using Microsoft.EntityFrameworkCore;
using crews_backend.Models;
using crews_backend.Data;

namespace crews_backend.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Character> Characters {get; set;}

    public DbSet<ShopItem> ShopItems {get; set;}

    public DbSet<Banners> Banners {get; set;}

    public DbSet<CharacterEvolution> CharacterEvolutions {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {          
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    
}