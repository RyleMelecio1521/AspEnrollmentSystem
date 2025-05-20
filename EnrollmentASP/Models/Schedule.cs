using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public string ScheduleDay { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public int? SectionId { get; set; }
        public Section Section { get; set; }
    }
}