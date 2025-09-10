using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models
{
    internal class StudentCourse
    {
        public int StdId { get; set; }
        public Student Student { get; set; } = null!;

        public int CrsId { get; set; }
        public Course Course { get; set; } = null!;
    }
}
