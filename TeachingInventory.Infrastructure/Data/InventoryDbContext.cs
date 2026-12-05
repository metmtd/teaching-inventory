using Microsoft.EntityFrameworkCore;
using TeachingInventory.Domain.Model;

namespace TeachingInventory.Infrastructure.Data;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Asset> Assets => Set<Asset>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(room =>
        {
            room.ToTable("Rooms", table =>
                table.HasCheckConstraint("CK_Rooms_Capacity", $"\"Capacity\" BETWEEN 0 AND {Room.MaxCapacity}"));
            room.HasKey(entity => entity.Id);
            room.Property(entity => entity.Id).ValueGeneratedNever();
            room.Property(entity => entity.Code).IsRequired().HasMaxLength(Room.CodeMaxLength);
            room.Property(entity => entity.Name).IsRequired().HasMaxLength(Room.NameMaxLength);
            room.HasIndex(entity => entity.Code).IsUnique();
        });

        modelBuilder.Entity<Asset>(asset =>
        {
            asset.ToTable("Assets");
            asset.HasKey(entity => entity.Id);
            asset.Property(entity => entity.Id).ValueGeneratedNever();
            asset.Property(entity => entity.InventoryNumber).IsRequired().HasMaxLength(Asset.InventoryNumberMaxLength);
            asset.Property(entity => entity.Name).IsRequired().HasMaxLength(Asset.NameMaxLength);
            asset.Property(entity => entity.Notes).IsRequired().HasMaxLength(Asset.NotesMaxLength);
            asset.HasIndex(entity => entity.InventoryNumber).IsUnique();
            asset.HasOne(entity => entity.Room)
                .WithMany(room => room.Assets)
                .HasForeignKey(entity => entity.RoomId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Room>()
            .Navigation(entity => entity.Assets)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
