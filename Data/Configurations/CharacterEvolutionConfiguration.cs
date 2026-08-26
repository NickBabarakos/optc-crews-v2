using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;

namespace crews_backend.Data.Configurations;

public class CharacterEvolutionConfiguration: IEntityTypeConfiguration<CharacterEvolution>
{
    public void Configure(EntityTypeBuilder<CharacterEvolution> builder)
    {
        //Composite Primary Key
        builder.HasKey(e => new { e.PreEvolutionId, e.SuperEvolutionId});

        builder.Property(e => e.Evolvers).HasColumnType("jsonb");
        
        //Pre-Evolutuon Relationship
        builder.HasOne(e => e.PreEvolution)
            .WithOne(c => c.SuperEvolutionLink)
            .HasForeignKey<CharacterEvolution>(e => e.PreEvolutionId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //Super Evolution Relationship
        builder.HasOne(e => e.SuperEvolution)
            .WithOne(c => c.PreEvolutionLink)
            .HasForeignKey<CharacterEvolution>(e => e.SuperEvolutionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
