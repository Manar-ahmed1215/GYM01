using GYM01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM01.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(X => X.CreatedAt)
               .HasDefaultValueSql("GETDATE()");
            builder.HasOne(X => X.Trainer)
                .WithMany(X => X.Session)
                .HasForeignKey(X => X.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_CapacityCheck", "[Capacity] BETWEEN 0 AND 25");
                t.HasCheckConstraint("SessionEndDateAfterStartDate", "[EndTime] >= [StartTime]");
            });
        }
    }
}
