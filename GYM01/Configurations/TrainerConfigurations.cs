using GYM01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM01.Configurations
{
    public class TrainerConfigurations : GymUserConfigurations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder) 
        { 
            builder.Property(X=>X.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
