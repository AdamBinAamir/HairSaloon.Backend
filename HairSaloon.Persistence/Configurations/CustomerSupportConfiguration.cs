namespace HairSaloon.Persistence.Configurations;
public class CustomerSupportsConfiguration : IEntityTypeConfiguration<CustomerSupport>
{
    public void Configure(EntityTypeBuilder<CustomerSupport> builder)
    {
        builder.ToTable("CustomerSupports");
        builder.Property(x => x.Purpose).IsRequired();
        builder.Property(x => x.Message).IsRequired();
        builder.Property(x => x.Email).IsRequired();
        builder.Property(x => x.FullName).IsRequired();
        builder.Property(x => x.Phone).IsRequired();
    }
}
