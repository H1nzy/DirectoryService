namespace DirectoryService.Infrastructure;

using DirectoryService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Data;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("positions");
        
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Name).IsRequired().HasMaxLength(PositionName.MaxLength).HasConversion(name => name.Value, value => PositionNameFromDb(value)).HasColumnName("name");

        builder.Property(p => p.CreatedAt).IsRequired().HasColumnType("timestamp with time zone").HasColumnName("created_at");

        builder.Property(p => p.UpdatedAt).IsRequired().HasColumnType("timestamp with time zone").HasColumnName("updated_at");
    }


    private static PositionName PositionNameFromDb(string value)
    {
        var result = PositionName.Create(value);
        if (result.IsFailure)
            throw new DataException($"В БД невалидный name '{value}': {result.Error}");
        return result.Value;
    }
}