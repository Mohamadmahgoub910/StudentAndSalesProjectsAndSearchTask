using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Data
{
    internal class StudentSysDBContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<HomeWorkSubmission> HomeWorkSubmissions { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=EAGLE\\SQLEXPRESS01; Initial Catalog=StudentSytem;" +
                "Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust " +
                "Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //////////////////////////////////////////////////////////////////////////////
            ///Student///
            base.OnModelCreating(modelBuilder);
            // Student Id PK
            modelBuilder.Entity<Student>()
                .HasKey(e => e.StdId);
            // Name is up to 100 chars, unicode
            modelBuilder.Entity<Student>()
                .Property(e => e.StdName)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(true);
            // PhoneNum is = 10 chars not unicode, notreq
            modelBuilder.Entity<Student>()
                .Property(e => e.StdPhoneNumber)
                .IsRequired(false)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength(true); // store in sql like char 
            // Reg is date time
            modelBuilder.Entity<Student>()
                .Property(e => e.StdRegisteredOn)
                .IsRequired(true);
            //birthdate is notrequired
            modelBuilder.Entity<Student>()
                .Property(e => e.StdBirthDay)
                .IsRequired(false);


            //////////////////////////////////////////////////////////////////////////////
            ///Course///

            // Course Id 
            modelBuilder.Entity<Course>()
                .HasKey(e => e.CrsId);

            //Name is up to 80 unicode
            modelBuilder.Entity<Course>()
                .Property(e => e.CrsName)
                .IsRequired(true)
                .HasMaxLength(80)
                .IsUnicode(true);
            // Description unicode and is not req
            modelBuilder.Entity<Course>()
                .Property(e => e.CrsDescription)
                .IsRequired(false)
                .IsUnicode(true);

            // Start & End Date, Price is required 
            modelBuilder.Entity<Course>()
                .Property(e => e.CrsStartDate)
                .IsRequired(true);
            modelBuilder.Entity<Course>()
                .Property(e => e.CrsEndDate)
                .IsRequired(true);
            modelBuilder.Entity<Course>()
                .Property(e => e.CrsPrice)
                .IsRequired(true);

            //////////////////////////////////////////////////////////////////////////////
            ///Resource///

            // Resource id 
            modelBuilder.Entity<Resource>()
                .HasKey(e => e.ResId);
            //Name is up to 50 unicode
            modelBuilder.Entity<Resource>()
                .Property(e => e.ResName)
                .IsRequired(true)
                .HasMaxLength(50)
                .IsUnicode(true);
            // URL is not unicode 
            modelBuilder.Entity<Resource>()
                .Property(e => e.ResUrl)
                .IsRequired(true)
                .IsUnicode(false);
            // Resource has mant resource types, has one course and course id is fk 
            modelBuilder.Entity<Resource>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Resources)
                .HasForeignKey(r => r.CrsId);

            //////////////////////////////////////////////////////////////////////////////
            ///Student Course ///
            // mapping class btwen students and course many to many 
            // crs id and std is are composite key 
            modelBuilder.Entity<StudentCourse>()
               .HasKey(e => new { e.StdId, e.CrsId });
            modelBuilder.Entity<StudentCourse>()
                .HasOne(e => e.Course)
                .WithMany(e => e.StudentCourses)
                .HasForeignKey(e => e.CrsId);
            modelBuilder.Entity<StudentCourse>()
                 .HasOne(e => e.Student)
                 .WithMany(e => e.StudentCourses)
                 .HasForeignKey(e => e.StdId);

            //////////////////////////////////////////////////////////////////////////////
            /// HomeWork Submission   ///
            // HW ID 
            modelBuilder.Entity<HomeWorkSubmission>()
                .HasKey(e => e.HWSubmId);
            // Content is req and hasn't unicode
            modelBuilder.Entity<HomeWorkSubmission>()
                .Property(e => e.HWSubmContent)
                .IsRequired(true)
                .IsUnicode(false);
            // submission time is req 
            modelBuilder.Entity<HomeWorkSubmission>()
                .Property(e => e.HWSubmSubmissionDateTime)
                .IsRequired(true);
            // student and course ids 
            modelBuilder.Entity<HomeWorkSubmission>()
                .HasOne(e => e.Course)
                .WithMany(e => e.HomeWorkSubmissions)
                .HasForeignKey(e => e.CrsId);
            modelBuilder.Entity<HomeWorkSubmission>()
                .HasOne(e => e.Student)
                .WithMany(e => e.HomeWorkSubmissions)
                .HasForeignKey(e => e.StdId);

        }

    }
}
