using EfCore_Assignment_3.Data;
using EfCore_Assignment_3.Enums;
using System;

namespace EfCore_Assignment_3.Operations
{
    public static class UpdateOperations
    {
        public static void ChangePrice(AppDbContext db, int courseId, decimal newPrice)
        {
            if (newPrice < 0)
            {
                Console.WriteLine("Price not changed: price cannot be negative.");
                return;
            }

            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Price not changed: course {courseId} does not exist.");
                return;
            }

            decimal oldPrice = course.Price;
            course.Price = newPrice;
            db.SaveChanges();

            Console.WriteLine($"\"{course.Title}\" price changed from {oldPrice:F2} to {newPrice:F2}.");
        }

        public static void UpdateProgress(AppDbContext db, int studentId, int courseId, int progress)
        {
            if (progress < 0 || progress > 100)
            {
                Console.WriteLine($"Progress rejected: {progress} is outside 0-100.");
                return;
            }

            var enrollment = db.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine($"Enrollment not found for student {studentId} in course {courseId}.");
                return;
            }

            enrollment.Progress = progress;
            if (progress == 100)
                enrollment.Status = EnrollmentStatus.Completed;

            db.SaveChanges();
            Console.WriteLine($"Progress updated to {progress}. Status = {enrollment.Status}.");
        }

        public static void PublishCourse(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} does not exist.");
                return;
            }

            if (course.IsPublished)
            {
                Console.WriteLine($"\"{course.Title}\" is already published.");
                return;
            }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;
            db.SaveChanges();

            Console.WriteLine($"\"{course.Title}\" published on {course.PublishedDate:yyyy-MM-dd}.");
        }
    }
}
