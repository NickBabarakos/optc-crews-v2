using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;


namespace crews_backend.Data.Configurations;

public class CharacterConfiguration : IEntityTypeConfiguration<Character>
{
    public void Configure(EntityTypeBuilder<Character> builder)
    {
        //Primary Key
        builder.HasKey(b => b.Id);

        //JSONB Object Columns
        builder.OwnsOne(c => c.Family, f => f.ToJson());
        builder.OwnsOne(c => c.Tags, t=> t.ToJson());
    }
}