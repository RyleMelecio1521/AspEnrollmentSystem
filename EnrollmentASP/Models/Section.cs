using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class Section
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public short SectionCapacity { get; set; }

        public int EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }
    }
}