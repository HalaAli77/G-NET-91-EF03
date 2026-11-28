using ConsoleApp21;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp21
{

    using Microsoft.EntityFrameworkCore;

    public static class DataSeeder
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, FullName = "Mohamed Ali", Email = "mohamed@mail.com", Bio = "Senior backend developer", JoinedAt = new DateTime(2023, 1, 10) },
                new Instructor { Id = 2, FullName = "Nour Hassan", Email = "nour@mail.com", Bio = null, JoinedAt = new DateTime(2023, 6, 15) }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Programming", Description = "All programming courses", ParentCategoryId = null },
                new Category { Id = 2, Name = "Backend", Description = "Server side development", ParentCategoryId = 1 },
                new Category { Id = 3, Name = "ASP.NET", Description = null, ParentCategoryId = 2 },
                new Category { Id = 4, Name = "Design", Description = "Design courses", ParentCategoryId = null },
                new Category { Id = 5, Name = "Photography", Description = null, ParentCategoryId = null }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "C# Basics", Description = "Learn C# from zero", Price = 300m, Level = CourseLevel.Beginner, IsPublished = true, PublishedAt = new DateTime(2023, 2, 1), InstructorId = 1, CategoryId = 1 },
                new Course { Id = 2, Title = "ASP.NET Core", Description = "Build web apps", Price = 800m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedAt = new DateTime(2023, 3, 1), InstructorId = 1, CategoryId = 3 },
                new Course { Id = 3, Title = "Advanced EF Core", Description = null, Price = 1200m, Level = CourseLevel.Advanced, IsPublished = true, PublishedAt = new DateTime(2023, 7, 1), InstructorId = 2, CategoryId = 2 },
                new Course { Id = 4, Title = "UX Basics", Description = "Intro to UX", Price = 500m, Level = CourseLevel.Beginner, IsPublished = false, PublishedAt = null, InstructorId = 2, CategoryId = 4 }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FullName = "Ahmed Samir", Email = "ahmed@mail.com", DateOfBirth = new DateTime(2000, 5, 20) },
                new Student { Id = 2, FullName = "Sara Adel", Email = "sara@mail.com", DateOfBirth = new DateTime(2001, 8, 12) },
                new Student { Id = 3, FullName = "Mona Khaled", Email = "mona@mail.com", DateOfBirth = new DateTime(1999, 11, 3) }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { StudentId = 1, CourseId = 1, EnrolledAt = new DateTime(2023, 4, 1), Progress = 50, Status = EnrollmentStatus.Active, FinalGrade = null },
                new Enrollment { StudentId = 2, CourseId = 1, EnrolledAt = new DateTime(2023, 4, 5), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 90m },
                new Enrollment { StudentId = 1, CourseId = 2, EnrolledAt = new DateTime(2023, 5, 1), Progress = 20, Status = EnrollmentStatus.Active, FinalGrade = null },
                new Enrollment { StudentId = 3, CourseId = 2, EnrolledAt = new DateTime(2023, 5, 3), Progress = 10, Status = EnrollmentStatus.Active, FinalGrade = null }
            );
        }
    }
}

    
