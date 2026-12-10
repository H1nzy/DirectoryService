namespace DirectoryService.Infrastructure;

using DirectoryService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Data;
using System.Security.Authentication;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Name).IsRequired().HasMaxLength(500).HasConversion(name => name.Value, value => LocationNameFromDb(value)).HasColumnName("name");
        builder.ComplexProperty(l => l.Address, ab =>
{
    ab.Property(a => a.City)
        .IsRequired()
        .HasMaxLength(Address.MaxLength)
        .HasColumnName("city");

    ab.Property(a => a.Street)
        .IsRequired()
        .HasMaxLength(Address.MaxLength)
        .HasColumnName("street");

    ab.Property(a => a.House)
        .IsRequired()
        .HasMaxLength(Address.MaxLength)
        .HasColumnName("house");

    ab.Property(a => a.Apartment)
        .IsRequired(false)
        .HasMaxLength(4)
        .HasColumnName("apartment");
});

        builder.Property(l => l.CreatedAt).IsRequired().HasColumnType("timestamp with time zone").HasColumnName("created_at");
        builder.Property(l => l.UpdatedAt).IsRequired().HasColumnType("timestamp with time zone").HasColumnName("updated_at");
    }

    private static LocationName LocationNameFromDb(string value)
    {
        var result = LocationName.Create(value);
        if (result.IsFailure)
            throw new DataException($"В БД невалидный name '{value}': {result.Error}");
        return result.Value;
    }
}