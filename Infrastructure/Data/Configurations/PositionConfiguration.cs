using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("Positions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired();
        builder.Property(x => x.MinSalary).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.MaxSalary).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
    }
}
