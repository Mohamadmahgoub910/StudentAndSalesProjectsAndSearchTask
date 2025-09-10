using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models
{
    internal class Course
    {
        public int CrsId { get; set; }
        public string CrsName { get; set; } = null!;
        public string? CrsDescription { get; set; }
        public decimal CrsPrice { get; set; }
        public DateTime CrsStartDate { get; set; }
        public DateTime CrsEndDate { get; set; }

        // Navigation Prop
        public ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
        public ICollection<Resource> Resources { get; set; } = new HashSet<Resource>();
        public ICollection<HomeWorkSubmission> HomeWorkSubmissions { get; set;} = new HashSet<HomeWorkSubmission>();


    }
}
