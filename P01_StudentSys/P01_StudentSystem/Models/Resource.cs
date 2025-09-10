using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models
{
    internal class Resource
    {
        public int ResId { get; set; }
        public int CrsId { get; set; }
        public string ResName { get; set; } = null!;
        public ResourceType ResourceType { get; set; }
        public string ResUrl { get; set; } = null!;
        public Course Course { get; set; } = null!;

    }
    public enum ResourceType
    {
        Video,
        Presentation,
        Document,
        Other
    }
}
