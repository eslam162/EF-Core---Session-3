using EfCore_Assignment_3.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_Assignment_3.Entities
{
    public class Enrollment
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }

        public int Progress { get; set; }

        public EnrollmentStatus Status { get; set; }

        public decimal? FinalGrade { get; set; }

        public Student Student { get; set; }

        public Course Course { get; set; }
    }
}
