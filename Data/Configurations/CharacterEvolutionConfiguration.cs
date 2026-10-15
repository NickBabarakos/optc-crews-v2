using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace crews_backend.Data.Configurations;

public class CharacterEvolutionConfiguration: IEntityTypeConfiguration<CharacterEvolution>
{
    public void Configure(EntityTypeBuilder<CharacterEvolution> builder)
    {
        //Composite Primary Key
        builder.HasKey(e => new { e.PreEvolutionId, e.SuperEvolutionId});

        //PostgreSQL Native 1D text array 
        builder.Property(e => e.Evolvers)
            .HasColumnType("text[]");
        
        //1:1 relationship to base character (Pre-Evolution)
        builder.HasOne(e => e.PreEvolution)
            .WithOne(c => c.SuperEvolutionLink)
            .HasForeignKey<CharacterEvolution>(e => e.PreEvolutionId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //1:1 relationship to evolved character (Super-Evolution)
        builder.HasOne(e => e.SuperEvolution)
            .WithOne(c => c.PreEvolutionLink)
            .HasForeignKey<CharacterEvolution>(e => e.SuperEvolutionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
