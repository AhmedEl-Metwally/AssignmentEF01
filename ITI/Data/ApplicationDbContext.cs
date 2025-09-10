using ITI.Models;
using Microsoft.EntityFrameworkCore;


namespace ITI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=AHMED;Database=ITIDbContext;Trusted_Connection=True;TrustServerCertificate=True");
        }

        public DbSet<Student> Students  { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses{ get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<StudentCourse> StudentCourses  { get; set; }
        public DbSet<CourseInstructor> CourseInstructors   { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                        .HasOne(s => s.Department)
                        .WithMany(d => d.Students)
                        .HasForeignKey(s =>s.DepartmentId);


            modelBuilder.Entity<Instructor>()
                        .HasOne(i => i.Department)
                        .WithMany(d => d.Instructors)
                        .HasForeignKey(i => i.DepartmentId);


            modelBuilder.Entity<StudentCourse>()
                        .HasKey(sc => new {sc.StudentId,sc.CourseId});
            modelBuilder.Entity<StudentCourse>()
                        .HasOne(sc => sc.Student)
                        .WithMany(sc => sc.StudentCourses)
                        .HasForeignKey(sc =>sc.StudentId);
            modelBuilder.Entity<StudentCourse>()
                        .HasOne(sc => sc.Course)
                        .WithMany(sc => sc.StudentCourses)
                        .HasForeignKey(sc =>sc.CourseId);


            modelBuilder.Entity<CourseInstructor>()
                        .HasKey(ci => new {ci.CourseId,ci.InstructorId});
            modelBuilder.Entity<CourseInstructor>()
                        .HasOne(ci => ci.Course)
                        .WithMany(ci => ci.CourseInstructors)
                        .HasForeignKey(ci =>ci.CourseId);
            modelBuilder.Entity<CourseInstructor>()
                        .HasOne(ci => ci.Instructor)
                        .WithMany(ci => ci.CourseInstructors)
                        .HasForeignKey(ci =>ci.InstructorId);


            modelBuilder.Entity<Course>()
                        .HasOne(c => c.Topic)
                        .WithMany(t => t.Courses)
                        .HasForeignKey(c => c.TopicId);
        }

    }
}
