using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

namespace SchoolApp
{

    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Course> Courses { get; set; } = new();
    }

    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public List<Student> Students { get; set; } = new();
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public StudentCard StudentCard { get; set; }

        public List<Course> Courses { get; set; } = new();
    }

    public class StudentCard
    {
        public int Id { get; set; }
        public string CardNumber { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }
    }


    public class AppDbContext : DbContext
    {
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentCard> StudentCards { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=HOME-PC\\MSSQLSERVER1;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasOne(s => s.StudentCard)
                .WithOne(c => c.Student)
                .HasForeignKey<StudentCard>(c => c.StudentId);

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Teacher)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.TeacherId);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students);
        }
    }


    public static class DbService
    {
        public static List<T> GetAll<T>(AppDbContext db) where T : class => db.Set<T>().ToList();
        public static T GetById<T>(AppDbContext db, int id) where T : class => db.Set<T>().Find(id);

        public static void Add<T>(AppDbContext db, T entity) where T : class
        {
            db.Set<T>().Add(entity);
            db.SaveChanges();
        }

        public static void Update<T>(AppDbContext db, T entity) where T : class
        {
            db.Set<T>().Update(entity);
            db.SaveChanges();
        }

        public static void Delete<T>(AppDbContext db, int id) where T : class
        {
            var entity = db.Set<T>().Find(id);
            if (entity != null)
            {
                db.Set<T>().Remove(entity);
                db.SaveChanges();
            }
        }
    }


    public static class Seeder
    {
        public static void Seed(AppDbContext db)
        {
            if (!db.Teachers.Any() && !db.Students.Any())
            {
                var teacher1 = new Teacher { Name = "John Smith" };
                var teacher2 = new Teacher { Name = "Anna Brown" };

                var course1 = new Course { Title = "Mathematics", Teacher = teacher1 };
                var course2 = new Course { Title = "Physics", Teacher = teacher1 };
                var course3 = new Course { Title = "Literature", Teacher = teacher2 };
                var course4 = new Course { Title = "History", Teacher = teacher2 };

                var students = new List<Student>
                {
                    new Student { Name = "Alex Johnson", StudentCard = new StudentCard { CardNumber = "SC001" } },
                    new Student { Name = "Maria Garcia", StudentCard = new StudentCard { CardNumber = "SC002" } },
                    new Student { Name = "David Lee", StudentCard = new StudentCard { CardNumber = "SC003" } },
                    new Student { Name = "Sophia White", StudentCard = new StudentCard { CardNumber = "SC004" } },
                    new Student { Name = "James Miller", StudentCard = new StudentCard { CardNumber = "SC005" } }
                };

                students[0].Courses.AddRange(new[] { course1, course2 });
                students[1].Courses.AddRange(new[] { course2, course3, course4 });
                students[2].Courses.AddRange(new[] { course1 });
                students[3].Courses.AddRange(new[] { course3, course4 });
                students[4].Courses.AddRange(new[] { course4 });

                db.AddRange(teacher1, teacher2);
                db.AddRange(course1, course2, course3, course4);
                db.AddRange(students);

                db.SaveChanges();
            }
        }
    }


    class Program
    {
        static void Main()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            Seeder.Seed(db);

            Console.WriteLine("Викладачі:");
            foreach (var teacher in DbService.GetAll<Teacher>(db))
                Console.WriteLine($"{teacher.Id}: {teacher.Name}");

            Console.WriteLine("\nСтуденти:");
            foreach (var student in DbService.GetAll<Student>(db))
                Console.WriteLine($"{student.Id}: {student.Name} (Картка: {student.StudentCard?.CardNumber})");

            var newCourse = new Course { Title = "Programming", TeacherId = 1 };
            DbService.Add(db, newCourse);
            Console.WriteLine("\nДодано курс: Programming");

            var courseToUpdate = DbService.GetById<Course>(db, newCourse.Id);
            courseToUpdate.Title = "Advanced Programming";
            DbService.Update(db, courseToUpdate);
            Console.WriteLine("Оновлено курс: Advanced Programming");

            DbService.Delete<Course>(db, newCourse.Id);
            Console.WriteLine("Видалено курс: Advanced Programming");
        }
    }
}
