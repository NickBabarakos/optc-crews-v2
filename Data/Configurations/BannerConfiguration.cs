using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;

namespace crews_backend.Data.Configurations;

public class BannerConfiguration : IEntityTypeConfiguration<Banner>
{
    public void Configure(EntityTypeBuilder<Banner> builder)
    {
        //Primary Key
        builder.HasKey(b => b.Id);

        //JSONB Object Columns
        builder.OwnsOne(b => b.NewCharactersIds, n => { n.ToJson(); });
        builder.OwnsOne(b => b.NewCharacterCount, n => { n.ToJson(); });
        
        //JSONB Array Columns
        builder.OwnsMany(b => b.RecruitableChars, r => { r.ToJson(); });
        builder.OwnsMany(b => b.Gifts, g => { g.ToJson(); });
        
        //Nested JSONB Document (Steps array containing CharacterRates array)
        builder.OwnsMany(b => b.Steps, s => 
        {
            s.ToJson();
            s.OwnsMany(step => step.CharacterRates);
        });
    }
}