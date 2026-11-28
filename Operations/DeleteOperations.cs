using EfCore_Assignment_3.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace EfCore_Assignment_3.Operations
{
    public static class DeleteOperations
    {
        public static void Unenroll(AppDbContext db, int studentId, int courseId)
        {
            var enrollment = db.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine($"Enrollment not found for student {studentId} in course {courseId}.");
                return;
            }

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();
            Console.WriteLine($"Student {studentId} unenrolled from course {courseId}.");
        }

       
        public static void DeleteCategoryUnsafe(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);
            if (category == null)
            {
                Console.WriteLine($"Category {categoryId} does not exist.");
                return;
            }

            try
            {
                db.Categories.Remove(category);
                db.SaveChanges();
                Console.WriteLine($"Category \"{category.CategoryName}\" deleted.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("DbUpdateException: " + ex.Message);
                Console.WriteLine("Inner: " + ex.InnerException?.Message);

               
                db.ChangeTracker.Clear();
            }
        }

      
        public static void DeleteCategorySafe(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);
            if (category == null)
            {
                Console.WriteLine($"Category {categoryId} does not exist.");
                return;
            }

            if (db.Categories.Any(c => c.ParentCategoryId == categoryId))
            {
                Console.WriteLine($"Category \"{category.CategoryName}\" was not deleted: it still has sub-categories.");
                return;
            }

            
            if (db.Courses.Any(c => c.CategoryId == categoryId))
            {
                Console.WriteLine($"Category \"{category.CategoryName}\" was not deleted: it still has courses.");
                return;
            }

            db.Categories.Remove(category);
            db.SaveChanges();
            Console.WriteLine($"Category \"{category.CategoryName}\" deleted safely.");
        }

        public static void DeleteCourse(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} does not exist.");
                return;
            }

            int before = db.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments of course {courseId} before delete: {before}");

            db.Courses.Remove(course);
            db.SaveChanges();

      
            int after = db.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments of course {courseId} after delete: {after}");
        }
    }
}
