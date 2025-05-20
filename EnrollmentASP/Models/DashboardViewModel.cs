using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class DashboardViewModel
    {
        public Student Student { get; set; }
        public string AcademicYear { get; set; }
        public string AcademicSemester { get; set; }
        public string EnrollmentStatus { get; set; }
        public List<StudentGradeModel> Grades { get; set; }
    }
}