using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class AddSubjectRequest
    {
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public int Units { get; set; }
        public int LecHours { get; set; }
        public int LabHours { get; set; }
        public int YearLevel { get; set; }
        public string Semester { get; set; }
        public int ProfessorId { get; set; }
        public int CourseId { get; set; }
        public List<int> PrerequisiteIds { get; set; }
    }
}