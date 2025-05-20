using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public string EnrollmentYrLevel { get; set; }
        public string EnrollmentSemester { get; set; }
        public string EnrollmentStatus { get; set; }
        public DateTime EnrollmentDate { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CollegeId { get; set; }
        public College College { get; set; }
    }
}