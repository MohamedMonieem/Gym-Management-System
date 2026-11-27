using Gym_Management_System.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configuration
{
    public class UserCongiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(a => a.Name).IsRequired().HasColumnType("varchar").HasMaxLength(50);
            builder.Property(b => b.Email).HasColumnType("varchar").HasMaxLength(50);
            builder.HasIndex(b => b.Email).IsUnique();
            builder.ToTable(b => { b.HasCheckConstraint("Email_Format", "Email LIKE '_%@_%._%' "); });

            builder.Property(c => c.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(c=> c.Phone).IsUnique();
            builder.ToTable(c => 
            {
                c.HasCheckConstraint("Phone_Format",
                    "LEN(Phone=11 And (Phone LIKE'010%' OR Phone LIKE'011%' OR Phone LIKE'015%') ) ");
            });
           
            //builder.ToTable(c =>
            //{
            //    c.HasCheckConstraint(
            //        "Phone_Format",
            //        "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '015%')");
            //});

            builder.ComplexProperty(x => x.Address);      // complex pro
          

        }
    }
}
