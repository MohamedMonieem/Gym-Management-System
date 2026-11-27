using Gym_Management_System.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configuration
{
    public class MemberConfigurations : UserCongiguration<Member> , IEntityTypeConfiguration<Member>
    {

        public new void Configure(EntityTypeBuilder<Member> builder)         //new make override
        {
            builder.Property(a => a.CreatedAt).HasColumnName("JoinDate").HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
