namespace HairSaloon.Persistence.Configurations;

// Entity Framework Core configuration for the CustomerSupport entity
public class CustomerSupportsConfiguration : IEntityTypeConfiguration<CustomerSupport>
{
    public void Configure(EntityTypeBuilder<CustomerSupport> builder)
    {
        // Set the table name for the CustomerSupport entity
        builder.ToTable("CustomerSupports");

        // Configure required properties
        builder.Property(x => x.Purpose).IsRequired();
        builder.Property(x => x.Message).IsRequired();
        builder.Property(x => x.Email).IsRequired();
        builder.Property(x => x.FullName).IsRequired();
        builder.Property(x => x.Phone).IsRequired();
    }
}
