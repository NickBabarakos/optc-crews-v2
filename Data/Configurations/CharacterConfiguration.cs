using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;


namespace crews_backend.Data.Configurations;

public class CharacterConfiguration : IEntityTypeConfiguration<Character>
{
    public void Configure(EntityTypeBuilder<Character> builder)
    {
            builder.Property(b => b.Abilities).HasColumnType("jsonb");
            builder.Property(b=> b.Family).HasColumnType("jsonb");
            builder.Property(b=> b.Tags).HasColumnType("jsonb");
            builder.Property(b=> b.Evolution).HasColumnType("jsonb");
    }
}