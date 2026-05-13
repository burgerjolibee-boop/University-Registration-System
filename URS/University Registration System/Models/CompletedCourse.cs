    namespace University_Registration_System.Models
    {
        public class CompletedCourse
        {
            public int CompletedId { get; set; }
            public int StudentId { get; set; }
            public int CourseId { get; set; }
            public string FinalGrade { get; set; }
            public string SemesterTaken { get; set; }
            public string SchoolYear { get; set; }
        }
    }