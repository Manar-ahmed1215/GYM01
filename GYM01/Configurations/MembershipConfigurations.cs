using GYM01.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM01.Configurations
{
    public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(X => X.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

            builder.HasOne(X => X.Plan)
                .WithMany(X => X.PlanSubscriptions)
                .HasForeignKey(X => X.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
