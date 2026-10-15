using Microsoft.EntityFrameworkCore;
using crews_backend.Models;

namespace crews_backend.Data;

public class AppDbContext: DbContext
{
    //Constructor receiving DI-configured options (PostgreSQL conenction & settings)
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    //Database Tables (DbSets)
    public DbSet<Character> Characters {get; set;}
    public DbSet<ShopEntry> ShopEntries {get; set;}
    public DbSet<GameItem> GameItems {get; set;}
    public DbSet<Banner> Banners {get; set;}
    public DbSet<CharacterEvolution> CharacterEvolutions {get; set;}

    //Model configuration & entity mappings
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {          
        base.OnModelCreating(modelBuilder);

        //Automatically discovers and applies all IEntityTypeConfiguration<T> classes in assembly 
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    
}