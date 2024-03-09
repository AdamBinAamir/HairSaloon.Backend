namespace HairSaloon.Persistence.Configurations;

// Entity Framework Core configuration for the Appointment entity
public class AppointmentsConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        // Set the table name for the Appointments entity
        builder.ToTable("Appointments");

        // Configure required properties
        builder.Property(x => x.AppointmentFor).IsRequired();
        builder.Property(x => x.Stylist).IsRequired();
        builder.Property(x => x.Service).IsRequired();
        builder.Property(x => x.CustomerEmail).IsRequired();
        builder.Property(x => x.CustomerName).IsRequired();
        builder.Property(x => x.CustomerPhone).IsRequired();
        builder.Property(x => x.ExtraInfo).IsRequired(false);
        builder.Property(x => x.Date).IsRequired();
        builder.Property(x => x.Language).IsRequired();
        builder.Property(x => x.Status).IsRequired();

        // Configure the relationship with the User entity
        builder.HasOne(x => x.User)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.UserId)
            .IsRequired();
    }
}
