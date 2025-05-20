using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EnrollmentASP.Models
{
    public class Student
    {
        public int StudId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTime Dob { get; set; }
        public string Contact { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public DateTime RegistrationTimestamp { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}