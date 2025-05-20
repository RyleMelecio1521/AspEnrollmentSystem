using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class EnrollStudentRequest
    {
        public int studentId { get; set; }
        public List<int> subjectIds { get; set; }
    }
}