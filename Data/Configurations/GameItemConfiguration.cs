using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;

namespace crews_backend.Data.Configurations;

public class GameItemConfiguration: IEntityTypeConfiguration<GameItem>
{
    public void Configure(EntityTypeBuilder<GameItem> builder)
    {
        //Primary Key
        builder.HasKey(i => i.Id);

        //JSON Object Array 
        builder.OwnsMany(i => i.Contents, c=> c.ToJson());
    }
}