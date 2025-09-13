using PatientApi.Infrastructure.External.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace PatientApi.Infrastructure.External
{
    public class LegacyDbContext : DbContext
    {
        public LegacyDbContext(DbContextOptions<LegacyDbContext> options) : base(options) { }


        public DbSet<LegacyPatient> Patients => Set<LegacyPatient>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LegacyPatient>(b =>
            {
                b.ToTable("Patients");
                b.HasKey(x => x.NoInternational);
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
