using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatientApi.Domain.Entities;


namespace PatientApi.Persistence.Configurations;


public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");
        builder.HasKey(p => p.NoInternational);


        builder.Property(p => p.NoInternational)
        .HasMaxLength(50)
        .IsRequired();


        builder.Property(p => p.Name)
        .HasMaxLength(200);


        builder.Property(p => p.Phone)
        .HasMaxLength(50);


        builder.Property(p => p.Place)
        .HasMaxLength(200);


        builder.Property(p => p.Weight)
        .HasPrecision(10, 2);


        builder.Property(p => p.Height)
        .HasPrecision(10, 2);
    }
}
