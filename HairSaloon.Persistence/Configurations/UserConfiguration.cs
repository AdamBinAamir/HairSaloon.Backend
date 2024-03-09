namespace HairSaloon.Persistence.Configurations;

// Entity Framework Core configuration for the User entity
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Set the table name for the Users entity
        builder.ToTable("Users");

        // Configure properties with specific constraints
        builder.Property(x => x.EmailAddress).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Password).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(50).IsRequired();
        builder.Property(x => x.UserName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
    }
}
