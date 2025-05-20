using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class AcademicHistory
    {
        public int AcademicHistoryId { get; set; }
        public string SchoolName { get; set; }
        public string YearGraduated { get; set; }
        public string Strand { get; set; }
        public decimal Gwa { get; set; }
        public string ReportCard { get; set; }
        public string GoodMoralCertificate { get; set; }

        public int? StudentId { get; set; }
        public Student Student { get; set; }
    }
}