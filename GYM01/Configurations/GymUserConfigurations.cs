using GYM01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM01.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("nvarchar")
                .HasMaxLength(50);

            builder.Property(X => X.phone)
                .HasColumnType("nvarchar")
                .HasMaxLength(11);

            builder.ComplexProperty(X => X.Address);

            builder.HasIndex(X => X.Email)
                .IsUnique();

            builder.HasIndex(X => X.phone)
                .IsUnique();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("GymUser_EmailCheck", "Email LIKE '_%@_%._%'");
                t.HasCheckConstraint(
                    "GymUser_PhoneCheck",
                    "LEN([phone]) = 11 AND ([phone] LIKE '010%' OR [phone] LIKE '011%' OR [phone] LIKE '012%' OR [phone] LIKE '015%')"
                );
            });
        }
    }
}