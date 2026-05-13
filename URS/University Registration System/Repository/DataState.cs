    using System.Collections.Generic;
    using University_Registration_System.Models;

    namespace University_Registration_System.Repository
    {
        public class DataState
        {
            public List<Student> Students { get; set; }
            public List<Course> Courses { get; set; }
            public List<CourseOffering> Offerings { get; set; }
            public List<Registration> Registrations { get; set; }
            public List<CompletedCourse> CompletedCourses { get; set; }
        }
    }