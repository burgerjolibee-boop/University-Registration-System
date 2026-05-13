
using System;

namespace University_Registration_System.Models
{
    public class CourseOffering
    {
        public int OfferingId { get; set; }
        public int CourseId { get; set; }
        public string Instructor { get; set; }
        public string Schedule { get; set; }
        public string Room { get; set; }
        public int MaxSlots { get; set; }
    }
}