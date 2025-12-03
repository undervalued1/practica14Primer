using BDLyh.Models;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Passport> Passports { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Courcee> Courses { get; set; }
        public DbSet<CourceStudent> CourcesStudents { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=AZART; Database=DLyhow; Trusted_Connection=true; TrustServerCertificate=true;",
                 options => options.EnableRetryOnFailure());

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Passport)
                .WithOne(ps => ps.Student)
                .HasForeignKey<Passport>(ps => ps.StudentId);

            modelBuilder.Entity<Group>()
               .HasMany(g => g.Students)
               .WithOne(s => s.Group)
               .HasForeignKey(s => s.GroupId);

            modelBuilder.Entity<CourceStudent>()
            .HasKey(cs => new { cs.StudentId, cs.CourceId });

            modelBuilder.Entity<CourceStudent>()
            .HasOne(cs => cs.Student)
            .WithMany(s => s.CourceStudents)
            .HasForeignKey(cs => cs.StudentId);

            modelBuilder.Entity<CourceStudent>()
            .HasOne(cs => cs.Cource)
            .WithMany(c => c.CourceStudents)
            .HasForeignKey(cs => cs.CourceId);
        }
    }
}
