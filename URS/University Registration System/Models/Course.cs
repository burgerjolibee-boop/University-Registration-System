
    namespace University_Registration_System.Models
    {
        public class Course
        {
            public int CourseId { get; set; }
            public string CourseCode { get; set; }
            public string CourseTitle { get; set; }
            public int Units { get; set; }
            public string Department { get; set; }
            public int? PrerequisiteId { get; set; }
        }
    }