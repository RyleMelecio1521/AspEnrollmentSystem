using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class EnrollmentStatistics
    {
        public int TotalEnrollments { get; set; }
        public List<CollegeStat> CollegeStats { get; set; } = new List<CollegeStat>();
        public Dictionary<int, List<CourseStat>> CourseStats { get; set; } = new Dictionary<int, List<CourseStat>>();
    }

    public class CollegeStat
    {
        public int CollegeId { get; set; }
        public string CollegeName { get; set; }
        public int EnrollmentCount { get; set; }
    }

    public class CourseStat
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int EnrollmentCount { get; set; }
    }
}