using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HairSaloon.Persistence.Configurations;

// Entity Framework Core configuration for auditing properties in entities
public class AuditableEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : AuditableEntity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        // Configure CreatedDate property to store UTC time
        builder.Property(x => x.CreatedDate).HasConversion(v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        // Configure LastModifiedDate and DeletedDate properties using NullableDateTimeConverter
        builder.Property(x => x.LastModifiedDate).HasConversion(new NullableDateTimeConverter());
        builder.Property(x => x.DeletedDate).HasConversion(new NullableDateTimeConverter());
    }
}

// ValueConverter for converting DateTime? values to UTC and vice versa
public class NullableDateTimeConverter : ValueConverter<DateTime?, DateTime?>
{
    public NullableDateTimeConverter(ConverterMappingHints? mappingHints = null)
        : base(
              v => v.HasValue ? v.Value.ToUniversalTime() : null,
              v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null,
              mappingHints
            )
    { }
}
