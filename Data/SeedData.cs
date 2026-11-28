using EfCore_Assignment_3.Entities;
using EfCore_Assignment_3.Enums;
using Microsoft.EntityFrameworkCore;
using System;

namespace EfCore_Assignment_3.Data
{
    public static class SeedData
    {
    
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { InstructorId = 1, FullName = "Ahmed Hassan", Email = "ahmed.hassan@example.com", Bio = "Backend developer and trainer", JoinedDate = new DateTime(2023, 1, 15) },
                new Instructor { InstructorId = 2, FullName = "Sara Ali", Email = "sara.ali@example.com", Bio = null, JoinedDate = new DateTime(2023, 6, 1) }
            );

  
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Programming", Description = "All programming topics", ParentCategoryId = null },
                new Category { CategoryId = 2, CategoryName = "Backend", Description = null, ParentCategoryId = 1 },
                new Category { CategoryId = 3, CategoryName = "ASP.NET", Description = null, ParentCategoryId = 2 },
                new Category { CategoryId = 4, CategoryName = "Frontend", Description = null, ParentCategoryId = 1 },
                new Category { CategoryId = 5, CategoryName = "Design", Description = "Design topics", ParentCategoryId = null },
                new Category { CategoryId = 6, CategoryName = "Data Science", Description = null, ParentCategoryId = null }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, Title = "ASP.NET Core Fundamentals", Description = "Intro to ASP.NET Core", Price = 499.99m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2024, 1, 10), InstructorId = 1, CategoryId = 3 },
                new Course { CourseId = 2, Title = "Advanced EF Core", Description = null, Price = 799.00m, Level = CourseLevel.Advanced, IsPublished = true, PublishedDate = new DateTime(2024, 2, 20), InstructorId = 1, CategoryId = 3 },
                new Course { CourseId = 3, Title = "Angular for Beginners", Description = "Build your first Angular app", Price = 350.00m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2024, 3, 5), InstructorId = 2, CategoryId = 4 },
 
                new Course { CourseId = 4, Title = "UI Design Basics", Description = null, Price = 250.00m, Level = CourseLevel.Intermediate, IsPublished = false, PublishedDate = null, InstructorId = 2, CategoryId = 5 }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, Name = "Omar Khaled", Email = "omar.khaled@example.com", DateOfBirth = new DateTime(2004, 5, 12) },
                new Student { StudentId = 2, Name = "Mona Adel", Email = "mona.adel@example.com", DateOfBirth = new DateTime(2003, 9, 30) },
                new Student { StudentId = 3, Name = "Karim Samy", Email = "karim.samy@example.com", DateOfBirth = new DateTime(2005, 1, 20) }
            );


            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2024, 4, 1), Progress = 45, Status = EnrollmentStatus.Active, FinalGrade = null },
                new Enrollment { StudentId = 1, CourseId = 3, EnrollmentDate = new DateTime(2024, 4, 2), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.50m },
                new Enrollment { StudentId = 2, CourseId = 1, EnrollmentDate = new DateTime(2024, 4, 3), Progress = 20, Status = EnrollmentStatus.Active, FinalGrade = null },
                new Enrollment { StudentId = 3, CourseId = 2, EnrollmentDate = new DateTime(2024, 4, 5), Progress = 0, Status = EnrollmentStatus.Active, FinalGrade = null }
            );
        }
    }
}