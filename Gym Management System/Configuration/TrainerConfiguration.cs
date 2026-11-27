using Gym_Management_System.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configuration
{
    public class TrainerConfiguration : UserCongiguration<Trainer> , IEntityTypeConfiguration<Trainer>
    {
        
        public new void Configure(EntityTypeBuilder<Trainer> builder)         //new make override
        {
            builder.Property(a => a.CreatedAt).HasDefaultValueSql("GETDATE()");

            base.Configure(builder);                                     // get conf. of userconfig


        }
    }
}
