using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;


namespace crews_backend.Data.Configurations;

public class BannerConfiguration : IEntityTypeConfiguration<Banners>
{
    public void Configure(EntityTypeBuilder<Banners> builder)
    {
        builder.HasKey(b => b.Id);    //PK

        builder.OwnsOne(b=>b.NewCharactersIds, n=> {n.ToJson();});
        builder.OwnsOne(b => b.NewCharacterCount, n => { n.ToJson();});
        builder.OwnsMany(b => b.RecruitableChars, r=>{r.ToJson();});
        builder.OwnsMany(b => b.Steps, s=> {s.ToJson();});
        builder.OwnsMany(b=> b.Gifts, g=> {g.ToJson();});


    }
    
}