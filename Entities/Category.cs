using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_Assignment_3.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        
        public string CategoryName { get; set; }

        public string? Description { get; set; }

        public int? ParentCategoryId { get; set; }

        public Category? ParentCategory { get; set; }

        public ICollection<Category> SubCategories { get; set; } = new List<Category>();

        public ICollection<Course> Courses { get; set; } = new List<Course>();


    }
}
