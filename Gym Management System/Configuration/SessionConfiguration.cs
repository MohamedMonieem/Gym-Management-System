using Gym_Management_System.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configuration
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.HasOne(a => a.Trainer).WithMany(b => b.Sessions).HasForeignKey(a => a.TrainerId).OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(b =>

            {
                b.HasCheckConstraint("SessionCapacityConstraint", "Capacity between 1 and 25 ");
                b.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");
            }
            );



        }
    }
}
