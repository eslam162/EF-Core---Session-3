using EfCore_Assignment_3.Data;
using EfCore_Assignment_3.Entities;
using EfCore_Assignment_3.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EfCore_Assignment_3.Operations
{
    public static class CreateOperations
    {
        public static int? AddInstructor(AppDbContext db, string fullName, string email, string? bio)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Instructor not added: full name and email are required.");
                return null;
            }

            var instructor = new Instructor
            {
                FullName = fullName,
                Email = email,
                Bio = bio,
                JoinedDate = DateTime.Now
            };

            db.Instructors.Add(instructor);
            db.SaveChanges();

            Console.WriteLine($"Instructor added. Generated Id = {instructor.InstructorId}");
            return instructor.InstructorId;
        }

        public static int? AddCourse(AppDbContext db, string title, string? description, decimal price,
                                     CourseLevel level, int instructorId, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(title) || price < 0)
            {
                Console.WriteLine("Course not added: title is required and price cannot be negative.");
                return null;
            }

            if (!db.Instructors.Any(i => i.InstructorId == instructorId))
            {
                Console.WriteLine($"Course not added: instructor {instructorId} does not exist.");
                return null;
            }

            if (!db.Categories.Any(c => c.CategoryId == categoryId))
            {
                Console.WriteLine($"Course not added: category {categoryId} does not exist.");
                return null;
            }

            var course = new Course
            {
                Title = title,
                Description = description,
                Price = price,
                Level = level,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            db.Courses.Add(course);
            db.SaveChanges();

            Console.WriteLine($"Course added. Generated Id = {course.CourseId}");
            return course.CourseId;
        }

        public static List<int> AddStudents(AppDbContext db)
        {
            var students = new List<Student>
            {
                new Student { Name = "Hana Mostafa", Email = "hana.mostafa@example.com", DateOfBirth = new DateTime(2004, 3, 14) },
                new Student { Name = "Youssef Nabil", Email = "youssef.nabil@example.com", DateOfBirth = new DateTime(2005, 7, 2) },
                new Student { Name = "Laila Fathy", Email = "laila.fathy@example.com", DateOfBirth = new DateTime(2003, 11, 25) }
            };

            // One AddRange + one SaveChanges
            db.Students.AddRange(students);
            db.SaveChanges();

            var ids = students.Select(s => s.StudentId).ToList();
            Console.WriteLine("Students added. Generated Ids = " + string.Join(", ", ids));
            return ids;
        }

        public static bool EnrollStudent(AppDbContext db, int studentId, int courseId)
        {
            var student = db.Students.Find(studentId);
            if (student == null)
            {
                Console.WriteLine($"Enrollment refused: student {studentId} does not exist.");
                return false;
            }

            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Enrollment refused: course {courseId} does not exist.");
                return false;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine($"Enrollment refused: course \"{course.Title}\" is not published.");
                return false;
            }

            // Find with the composite key (StudentId, CourseId) - same order as HasKey
            if (db.Enrollments.Find(studentId, courseId) != null)
            {
                Console.WriteLine($"Enrollment refused: {student.Name} is already enrolled in \"{course.Title}\".");
                return false;
            }

            db.Enrollments.Add(new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                Progress = 0,
                Status = EnrollmentStatus.Active
            });
            db.SaveChanges();

            Console.WriteLine($"{student.Name} enrolled in \"{course.Title}\".");
            return true;
        }
    }
}