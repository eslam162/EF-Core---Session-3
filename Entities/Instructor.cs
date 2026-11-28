using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_Assignment_3.Entities
{
    public class Instructor
    {
        public int InstructorId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string? Bio { get; set; }

        public DateTime JoinedDate { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();

    }
}
