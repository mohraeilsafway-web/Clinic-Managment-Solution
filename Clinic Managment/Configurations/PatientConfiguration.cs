using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic_Managment.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(P => P.FullName).IsRequired()
                                           .HasMaxLength(100);
            builder.Property(P => P.Phone).IsRequired()
                                          .HasMaxLength(20);
            builder.HasIndex(P=>P.Phone)
                   .IsUnique();

            builder.Property(P => P.Email).HasMaxLength(100);
            builder.Property(P => P.Gender).HasConversion<string>().HasMaxLength(10);



        }
    }
}
