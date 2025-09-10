using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models
{
    internal class HomeWorkSubmission
    {
        public int HWSubmId { get; set; }
        public string HWSubmContent { get; set; } = string.Empty;
        public ContentType ContentType { get; set; }
        public DateTime HWSubmSubmissionDateTime { get; set; }
        public int StdId { get; set; }
        public int CrsId { get; set; }

        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;

    }

    public enum ContentType
    {
        Application,
        PDF,
        Zip
    }
}
