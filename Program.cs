using EfCore_Assignment_3.Data;
using EfCore_Assignment_3.Enums;
using EfCore_Assignment_3.Operations;
using System;

namespace EfCore_Assignment_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using var db = new AppDbContext();

            // ---------- CREATE ----------
            Section("CREATE: Add instructor");
            int? instructorId = CreateOperations.AddInstructor(db, "Mahmoud Reda", "mahmoud.reda@example.com", "Cloud and DevOps trainer");
            CreateOperations.AddInstructor(db, "", "bad@example.com", null); // invalid input

            Section("CREATE: Add course");
            int? newCourseId = CreateOperations.AddCourse(db, "Docker Essentials", "Containers from zero", 300m, CourseLevel.Beginner, instructorId ?? 1, 2);
            CreateOperations.AddCourse(db, "Ghost Course", null, 100m, CourseLevel.Beginner, 999, 2);  // instructor missing
            CreateOperations.AddCourse(db, "Ghost Course", null, 100m, CourseLevel.Beginner, 1, 999);  // category missing

            Section("CREATE: Add several students");
            var newStudentIds = CreateOperations.AddStudents(db);

            Section("CREATE: Enroll a student");
            CreateOperations.EnrollStudent(db, newStudentIds[0], 1);   // OK
            CreateOperations.EnrollStudent(db, newStudentIds[0], 1);   // already enrolled
            CreateOperations.EnrollStudent(db, newStudentIds[1], 4);   // course 4 is not published
            CreateOperations.EnrollStudent(db, 999, 1);                // student missing
            CreateOperations.EnrollStudent(db, newStudentIds[1], 999); // course missing

            // ---------- READ ----------
            Section("READ: Find a course");
            ReadOperations.FindCourse(db, 1, "Advanced EF Core");
            ReadOperations.FindCourse(db, 999, "Unknown Title");

            Section("READ: Filter courses");
            ReadOperations.FilterCourses(db, 300m, 800m);

            Section("READ: Sub-categories");
            ReadOperations.PrintSubCategories(db, 1);

            Section("READ: Course roster");
            ReadOperations.CourseRoster(db, 1);

            // ---------- UPDATE ----------
            Section("UPDATE: Change a price");
            UpdateOperations.ChangePrice(db, 1, 549.99m);
            UpdateOperations.ChangePrice(db, 999, 100m);

            Section("UPDATE: Update progress");
            UpdateOperations.UpdateProgress(db, 1, 1, 150);  // rejected
            UpdateOperations.UpdateProgress(db, 1, 1, 60);   // OK
            UpdateOperations.UpdateProgress(db, 1, 1, 100);  // becomes Completed
            UpdateOperations.UpdateProgress(db, 999, 1, 50); // not found

            Section("UPDATE: Publish a course");
            UpdateOperations.PublishCourse(db, 4);
            UpdateOperations.PublishCourse(db, 4); // already published

            // ---------- DELETE ----------
            Section("DELETE: Unenroll");
            DeleteOperations.Unenroll(db, 2, 1);
            DeleteOperations.Unenroll(db, 2, 1); // already gone

            Section("DELETE: Category (unsafe, expect DbUpdateException)");
            DeleteOperations.DeleteCategoryUnsafe(db, 1);

            Section("DELETE: Category (safe)");
            DeleteOperations.DeleteCategorySafe(db, 1); // has sub-categories
            DeleteOperations.DeleteCategorySafe(db, 6); // leaf with no courses

            Section("DELETE: Course with enrollments");
            DeleteOperations.DeleteCourse(db, 1);

            Console.WriteLine();
            Console.WriteLine("Done.");
        }

        static void Section(string title)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {title} ===");
        }
    }
}