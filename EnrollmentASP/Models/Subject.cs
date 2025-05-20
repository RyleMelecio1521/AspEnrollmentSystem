using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public short Units { get; set; }
        public short LecHours { get; set; }
        public short LabHours { get; set; }
        public int YearLevel { get; set; }
        public string Semester { get; set; }

        public int ProfessorId { get; set; }
        public Professor Professor { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}