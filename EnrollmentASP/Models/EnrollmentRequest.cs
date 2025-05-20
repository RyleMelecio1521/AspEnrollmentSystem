using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class EnrollmentRequest
    {
        public int StudentId { get; set; }
        public int CollegeId { get; set; }
        public string YearLevel { get; set; }
        public string Semester { get; set; }
        public string StudyLoadType { get; set; } // "Regular" or "Custom"
        public List<SubjectSelection> StudyLoad { get; set; }
    }

    public class SubjectSelection
    {
        public int subject_id { get; set; }
        public int? section_id { get; set; } // Only used for Custom study load
        public int? schedule_id { get; set; } // Only used for Custom study load
    }

}