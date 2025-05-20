using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }

        public int? CollegeId { get; set; }
        public College College { get; set; }
    }
}