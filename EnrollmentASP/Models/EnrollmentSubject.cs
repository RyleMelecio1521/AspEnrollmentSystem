using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class EnrollmentSubject
    {
        public int EnrollmentSubjectId { get; set; }

        public int EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}