using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF02.Database.Models
{
    internal class School:DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Student> Students { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=School;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Topic>()
                .HasIndex(t => t.Name)
                .IsUnique();
            
            ///////////////////////////
            
            modelBuilder.Entity<Course>()
                .HasIndex(c => c.Name)
                .IsUnique();
            
            ///////////////////////////////
           
            modelBuilder.Entity<Department>()
          .HasIndex(d => d.Name)
          .IsUnique();
            modelBuilder.Entity<Department>()
          .HasCheckConstraint("CK_Employee_HiringDate", "HiringDate <= GETDATE()");
        }
    }
}
