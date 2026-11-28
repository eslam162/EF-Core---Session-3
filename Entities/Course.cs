using EfCore_Assignment_3.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_Assignment_3.Entities
{
    public class Course
    {
        public int CourseId { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public CourseLevel Level { get; set; }

        public bool IsPublished { get; set; }

        public DateTime? PublishedDate { get; set; }

        public int InstructorId { get; set; }


        public Instructor Instructor { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    }
}
