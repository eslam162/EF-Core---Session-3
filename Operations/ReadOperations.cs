using EfCore_Assignment_3.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace EfCore_Assignment_3.Operations
{
    public static class ReadOperations
    {
        public static void FindCourse(AppDbContext db, int id, string title)
        {
            var byId = db.Courses.Find(id);
            Console.WriteLine(byId == null
                ? $"Find({id}): course not found."
                : $"Find({id}): {byId.Title} - {byId.Price:F2}");

            var byTitle = db.Courses.FirstOrDefault(c => c.Title == title);
            Console.WriteLine(byTitle == null
                ? $"FirstOrDefault(\"{title}\"): course not found."
                : $"FirstOrDefault(\"{title}\"): found, Id = {byTitle.CourseId}");
        }

        public static void FilterCourses(AppDbContext db, decimal min, decimal max)
        {
            if (min > max)
            {
                Console.WriteLine("Invalid range: min is greater than max.");
                return;
            }

            var courses = db.Courses
                .Where(c => c.Price >= min && c.Price <= max)
                .OrderByDescending(c => c.Price)
                .Select(c => new { c.Title, c.Level, c.Price })
                .ToList();

            Console.WriteLine($"Courses priced between {min:F2} and {max:F2}:");
            if (courses.Count == 0)
            {
                Console.WriteLine("  (none)");
                return;
            }

            foreach (var c in courses)
                Console.WriteLine($"  {c.Title} | {c.Level} | {c.Price:F2}");
        }

        public static void PrintSubCategories(AppDbContext db, int parentId)
        {
           
            var subs = db.Categories
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == parentId)
                .ToList();

            Console.WriteLine($"Direct sub-categories of category {parentId}:");
            if (subs.Count == 0)
                Console.WriteLine("  (none)");
            foreach (var s in subs)
                Console.WriteLine($"  {s.CategoryId}: {s.CategoryName}");

            var topLevel = db.Categories
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == null)
                .ToList();

            Console.WriteLine("Top-level categories:");
            foreach (var t in topLevel)
                Console.WriteLine($"  {t.CategoryId}: {t.CategoryName}");
        }

        public static void CourseRoster(AppDbContext db, int courseId)
        {
            if (!db.Courses.Any(c => c.CourseId == courseId))
            {
                Console.WriteLine($"Course {courseId} does not exist.");
                return;
            }

          
            var studentIds = db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            Console.WriteLine($"Course {courseId} has {studentIds.Count} enrolled student(s):");

        
            var students = db.Students
                .AsNoTracking()
                .Where(s => studentIds.Contains(s.StudentId))
                .ToList();

            foreach (var s in students)
                Console.WriteLine($"  {s.Name}");
        }
    }
}