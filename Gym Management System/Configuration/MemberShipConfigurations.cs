using Gym_Management_System.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configuration
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(a => a.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasKey(a=> a.Id);

            builder.HasOne(a => a.Member).WithMany(a => a.MemberSubScription).HasForeignKey(a => a.MemberId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Plan).WithMany(a => a.PlanSubScription).HasForeignKey(a => a.PlanId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
