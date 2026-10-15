using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;

namespace crews_backend.Data.Configurations;

public class ShopEntryConfiguration: IEntityTypeConfiguration<ShopEntry>
{
    public void Configure(EntityTypeBuilder<ShopEntry> builder)
    {
        //Primary Key
        builder.HasKey(se => se.Id);

        //Optional 1:N relationship with Character
        builder.HasOne(se => se.Character)
            .WithMany(c => c.ShopEntries)
            .HasForeignKey(se => se.CharacterId)
            .OnDelete(DeleteBehavior.Cascade);

        //Optional 1:N relationship with GameItems
        builder.HasOne(se => se.Item)
            .WithMany(i => i.ShopEntries)
            .HasForeignKey(se => se.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        //Store enums as readable strings in the database instead of default integers
        builder.Property(se => se.Shop).HasConversion<string>();
        builder.Property(se => se.Currency).HasConversion<string>();
        builder.Property(se => se.EntryType).HasConversion<string>();
    }
}