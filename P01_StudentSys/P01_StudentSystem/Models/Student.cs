using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models
{
    internal class Student
    {
        public int StdId { get; set; }
        public DateTime? StdBirthDay { get; set; }
        public string StdName { get; set; } = null!;
        public string? StdPhoneNumber { get; set; }
        public DateTime StdRegisteredOn { get; set; }


        // Navigation Prop
        // Studnt has many HomeWork Submissions 
        public ICollection<HomeWorkSubmission> HomeWorkSubmissions { get; set;} = new HashSet<HomeWorkSubmission>();
        public ICollection<StudentCourse> StudentCourses { get; set;} = new HashSet<StudentCourse>();


    }
}
