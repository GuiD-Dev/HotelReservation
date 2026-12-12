using Server.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Server.Infrastructure.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
  public void Configure(EntityTypeBuilder<Hotel> builder)
  {
    builder.ToTable("hotel");
    builder.HasKey(h => h.Id);
    builder.OwnsOne(h => h.Address, address =>
    {
      address.Property(ad => ad.Number)
        .HasColumnName("number")
        .IsRequired();
      address.Property(ad => ad.Street)
        .HasColumnName("street")
        .HasMaxLength(100)
        .IsRequired();
      address.Property(ad => ad.City)
        .HasColumnName("city")
        .HasMaxLength(50)
        .IsRequired();
      address.Property(ad => ad.State)
        .HasColumnName("state")
        .HasMaxLength(50)
        .IsRequired();
      address.Property(ad => ad.Country)
        .HasColumnName("country")
        .HasMaxLength(50)
        .IsRequired();
      address.Property(ad => ad.ZipCode)
        .HasColumnName("zip_code")
        .HasMaxLength(20)
        .IsRequired();
    });
    builder.Property(h => h.Active)
      .HasColumnType("boolean")
      .HasDefaultValue(true)
      .IsRequired();
    builder.Property(h => h.CreatedAt)
      .HasColumnType("timestamptz")
      .IsRequired();
    builder.Property(h => h.UpdatedAt)
      .HasColumnType("timestamptz")
      .IsRequired();
  }
}
