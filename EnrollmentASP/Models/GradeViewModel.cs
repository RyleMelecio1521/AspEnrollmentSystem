using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class GradeViewModel
    {
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public double? Grade { get; set; }
        public string Remarks { get; set; }
        public string Semester { get; set; }
    }
}