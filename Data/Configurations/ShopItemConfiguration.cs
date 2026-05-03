using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using crews_backend.Models;


namespace crews_backend.Data.Configurations;

public class ShopItemConfiguration: IEntityTypeConfiguration<ShopItem>
{
    public void Configure(EntityTypeBuilder<ShopItem> builder)
    {
        builder
            .HasOne(si => si.Character)
            .WithMany(c => c.ShopItems)
            .HasForeignKey(si => si.CharId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(s=> s.Shop)
            .HasConversion<string>();
        
        builder.Property(c=> c.Currency)
            .HasConversion<string>();
        
        builder.Property(it => it.ItemType)
            .HasConversion<string>();
    } 
}