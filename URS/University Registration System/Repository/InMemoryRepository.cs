using System.Collections.Generic;
using System.Linq;
using University_Registration_System.Models;

namespace University_Registration_System.Repository
{
    public class InMemoryRepository
    {
        // Data Collections
        public List<Student> Students { get; } = new List<Student>();
        public List<Course> Courses { get; } = new List<Course>();
        public List<CourseOffering> Offerings { get; } = new List<CourseOffering>();
        public List<Registration> Registrations { get; } = new List<Registration>();
        public List<CompletedCourse> CompletedCourses { get; } = new List<CompletedCourse>();

        private int _studentSeq = 1;
        private int _courseSeq = 1;
        private int _offeringSeq = 1;
        private int _regSeq = 1;

        // --- NEW METHODS FOR DATA RETRIEVAL ---

        /// <summary>
        /// Returns the full list of students. This fixes the CS1061 error in ReportForm.
        /// </summary>
        public List<Student> GetStudents()
        {
            return Students;
        }

        public List<Course> GetCourses()
        {
            return Courses;
        }

        public List<Registration> GetRegistrations()
        {
            return Registrations;
        }

        // --- EXISTING ADD METHODS ---

        public Student AddStudent(Student s)
        {
            s.StudentId = _studentSeq++;
            Students.Add(s);
            return s;
        }

        public Course AddCourse(Course c)
        {
            c.CourseId = _courseSeq++;
            Courses.Add(c);
            return c;
        }

        public CourseOffering AddOffering(CourseOffering o)
        {
            o.OfferingId = _offeringSeq++;
            Offerings.Add(o);
            return o;
        }

        public Registration AddRegistration(Registration r)
        {
            r.RegistrationId = _regSeq++;
            Registrations.Add(r);
            return r;
        }

        public CompletedCourse AddCompleted(CompletedCourse cc)
        {
            cc.CompletedId = CompletedCourses.Any() ? CompletedCourses.Max(x => x.CompletedId) + 1 : 1;
            CompletedCourses.Add(cc);
            return cc;
        }

        // --- LOGIC METHODS ---

        public bool StudentHasCompletedCourse(int studentId, int courseId)
        {
            return CompletedCourses.Any(cc => cc.StudentId == studentId && cc.CourseId == courseId);
        }

        public bool IsOfferingFull(int offeringId)
        {
            var offering = Offerings.FirstOrDefault(o => o.OfferingId == offeringId);
            if (offering == null) return true;
            var enrolled = Registrations.Count(r => r.OfferingId == offeringId && r.Status == "Enrolled");
            return enrolled >= offering.MaxSlots;
        }

        public bool HasScheduleConflict(int studentId, string schedule)
        {
            var enrolledOfferingIds = Registrations
                .Where(r => r.StudentId == studentId && r.Status == "Enrolled")
                .Select(r => r.OfferingId)
                .ToList();

            var enrolledSchedules = Offerings
                .Where(o => enrolledOfferingIds.Contains(o.OfferingId))
                .Select(o => o.Schedule)
                .ToList();

            foreach (var s in enrolledSchedules)
            {
                if (string.IsNullOrWhiteSpace(s)) continue;
                if (s.Equals(schedule, System.StringComparison.OrdinalIgnoreCase)) return true;

                var dayToken = schedule.Split(' ')[0];
                if (s.Contains(dayToken)) return true;
            }
            return false;
        }
    }
}