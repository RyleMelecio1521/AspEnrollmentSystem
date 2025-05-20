using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class SubjectPrerequisite
    {
        public int Id { get; set; }

        public int FromSubjectId { get; set; }
        public Subject FromSubject { get; set; }

        public int ToSubjectId { get; set; }
        public Subject ToSubject { get; set; }
    }

}