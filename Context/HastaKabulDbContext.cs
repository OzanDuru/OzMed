using Microsoft.EntityFrameworkCore;
using OzMed.Web.Models;

namespace OzMed.Web.Context
{
    public class HastaKabulDbContext : DbContext
    {
        public HastaKabulDbContext(DbContextOptions<HastaKabulDbContext> options) : base(options)
        {
        }


        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Admission> Admissions { get; set; }

        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // base.OnModelCreating(modelBuilder); Identity tablolarının şeması eklersek bunu eklememiz lazım.

            modelBuilder.Entity<Department>()
                .HasMany(d => d.Doctors)                   // Bir departmanın birçok doktoru olabilir
                .WithOne(doc => doc.Department)            // Her doktor bir departmana aittir
                .HasForeignKey(doc => doc.DepartmentId)  // FK: Doctor.DepartmentId
                .OnDelete(DeleteBehavior.Restrict); // Departman silindiğinde ilişkili doktorlar da silinsin



           


            /*Buradaki OnDelete(DeleteBehavior.Restrict) her zaman “principal entity” (ana taraf) silindiğinde ne olacağını tanımlar.
            Principal entity = Department
            Dependent entity = Doctor (çünkü içinde DepartmentId FK var)*/


            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Admissions)               // Bir hastanın birçok kabulü olabilir
                .WithOne(a => a.Patient)                  // Her kabul bir hastaya aittir
                .HasForeignKey(a => a.PatientId)          // FK: Admission.PatientId
                .OnDelete(DeleteBehavior.Cascade);        // Hasta silindiğinde ilişkili Admisson lar silinir de  çünkkü  principal entity silindiğinde dependent entity de silinsin, principal entity = Patient dependent entity = Admission

            modelBuilder.Entity<Patient>()
            .HasIndex(p => p.NationalId) // NationalId alanında bir indeks oluştur
            .IsUnique(); // Bu indeksin benzersiz (unique) olmasını sağlar, yani aynı NationalId'ye sahip iki hasta olamaz.

            modelBuilder.Entity<Patient>()
            .Property(p => p.NationalId)
            .HasMaxLength(11)
            .IsRequired();



            modelBuilder.Entity<Admission>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Admissions)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);


         
        
            
            modelBuilder.Entity<Admission>()
            .HasIndex(x => new { x.PatientId, x.IsActive }); // sorgu hızlandırma
        
        }

    }
}


