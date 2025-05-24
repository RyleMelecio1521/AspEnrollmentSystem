using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using Npgsql;

namespace ENROLLMENTSYSTEMASP.Controllers
{
    public class HomeController : Controller
    {
        public string connString = "Host=localhost;Port=5432;Database=FinalEnrollmentSystem;Username=postgres;Password=123";
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public class StudentModel
        {
            public int StudentId { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string MiddleName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string Address { get; set; }
            public string Email { get; set; }
            public string Gender { get; set; }
            public int AcademicHistoryId { get; set; }

            public EnrollmentModel Enrollment { get; set; } = new EnrollmentModel();

            public static StudentModel GetStudentByIdAndDob(string connString, int studentId, DateTime dob)
            {
                StudentModel student = null;

                using (var conn = new Npgsql.NpgsqlConnection(connString))
                {
                    conn.Open();

                    string query = @"
                SELECT student_id, student_fname, student_lname, student_mname, student_dob, student_address, student_email, student_gender, ah_id
                FROM student
                WHERE student_id = @studentId AND student_dob = @dob;";

                    using (var cmd = new Npgsql.NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@dob", dob);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                student = new StudentModel
                                {
                                    StudentId = reader.GetInt32(0),
                                    FirstName = reader.GetString(1),
                                    LastName = reader.GetString(2),
                                    MiddleName = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    DateOfBirth = reader.GetDateTime(4),
                                    Address = reader.GetString(5),
                                    Email = reader.GetString(6),
                                    Gender = reader.GetString(7),
                                    AcademicHistoryId = reader.GetInt32(8)
                                };
                            }
                        }
                    }
                }

                if (student != null)
                {
                    // Fetch enrollment data
                    student.Enrollment = EnrollmentModel.GetEnrollmentByStudentId(connString, student.StudentId);
                }

                return student;
            }
        }

        public class EnrollmentModel
        {
            public int EnrollmentId { get; set; }
            public int YearLevel { get; set; }
            public int Semester { get; set; }
            public string Status { get; set; } = "Not Enrolled";
            public DateTime EnrollmentDate { get; set; }
            public int StudentId { get; set; }

            public static EnrollmentModel GetEnrollmentByStudentId(string connString, int studentId)
            {
                using (var conn = new Npgsql.NpgsqlConnection(connString))
                {
                    conn.Open();

                    string query = @"
                SELECT enrollment_id, enrollment_yr_level, enrollment_semester, enrollment_status, enrollment_date, student_id
                FROM enrollment
                WHERE student_id = @studentId
                ORDER BY enrollment_date DESC
                LIMIT 1;";

                    using (var cmd = new Npgsql.NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new EnrollmentModel
                                {
                                    EnrollmentId = reader.GetInt32(0),
                                    YearLevel = reader.GetInt32(1),
                                    Semester = reader.GetInt32(2),
                                    Status = reader.GetString(3),
                                    EnrollmentDate = reader.GetDateTime(4),
                                    StudentId = reader.GetInt32(5)
                                };
                            }
                        }
                    }
                }

                // If no enrollment found, return default with "Not Enrolled"
                return new EnrollmentModel
                {
                    Status = "Not Enrolled"
                };
            }
        }


        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string studentID, DateTime dob)
        {
            bool isValid = false;

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT student_id, student_fname, student_lname FROM student WHERE student_id = @studentID AND student_dob = @dob";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentID", Convert.ToInt32(studentID));
                    cmd.Parameters.AddWithValue("@dob", dob);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isValid = true;
                            Session["StudentID"] = reader["student_id"].ToString();
                            Session["StudentDOB"] = dob; // Save DOB for fetching model
                        }
                    }
                }
            }

            if (isValid)
            {
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Error = "Incorrect Student ID or Date of Birth.";
                return View();
            }
        }


        [HttpGet]
        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Signup(FormCollection form)
        {
            Session["fname"] = form["fname"];
            Session["lname"] = form["lname"];
            Session["mname"] = form["mname"];
            Session["dob"] = form["dob"];
            Session["contact"] = form["contact"];
            Session["address"] = form["address"];
            Session["email"] = form["email"];
            Session["gender"] = form["gender"];
            Session["category"] = form["category"];

            return RedirectToAction("Freshman");
        }


        [HttpGet]
        public ActionResult Freshman()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Freshman(HttpPostedFileBase report_card, HttpPostedFileBase good_moral_certificate, FormCollection form)
        {
            byte[] reportCardBytes = null;
            byte[] goodMoralBytes = null;

            if (report_card != null && report_card.ContentLength > 0)
            {
                using (var reader = new BinaryReader(report_card.InputStream))
                {
                    reportCardBytes = reader.ReadBytes(report_card.ContentLength);
                }
            }

            if (good_moral_certificate != null && good_moral_certificate.ContentLength > 0)
            {
                using (var reader = new BinaryReader(good_moral_certificate.InputStream))
                {
                    goodMoralBytes = reader.ReadBytes(good_moral_certificate.ContentLength);
                }
            }

            int academicHistoryId;

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // 1. Insert into academic_history
                string insertAHQuery = @"
            INSERT INTO academic_history (school_name, strand, gwa, report_card, good_moral)
            VALUES (@school_name, @strand, @gwa, @report_card, @good_moral)
            RETURNING ah_id;
        ";

                using (var cmd = new NpgsqlCommand(insertAHQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@school_name", form["senior_high_school"]);
                    cmd.Parameters.AddWithValue("@strand", form["strand"]);
                    cmd.Parameters.AddWithValue("@gwa", Convert.ToDecimal(form["gwa"]));
                    cmd.Parameters.AddWithValue("@report_card", reportCardBytes ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@good_moral", goodMoralBytes ?? (object)DBNull.Value);

                    academicHistoryId = (int)cmd.ExecuteScalar();
                }

                // 2. Insert into student using data from session
                string insertStudentQuery = @"
            INSERT INTO student (
                student_fname, student_lname, student_mname, student_dob,
                student_address, student_email, student_gender, ah_id
            )
            VALUES (
                @fname, @lname, @mname, @dob,
                @address, @email, @gender, @ah_id
            )
            RETURNING student_id;
        ";

                int studentId;
                using (var cmd = new NpgsqlCommand(insertStudentQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@fname", Session["fname"].ToString());
                    cmd.Parameters.AddWithValue("@lname", Session["lname"].ToString());
                    cmd.Parameters.AddWithValue("@mname", Session["mname"]?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@dob", DateTime.Parse(Session["dob"].ToString()));
                    cmd.Parameters.AddWithValue("@address", Session["address"].ToString());
                    cmd.Parameters.AddWithValue("@email", Session["email"].ToString());
                    cmd.Parameters.AddWithValue("@gender", Session["gender"].ToString());
                    cmd.Parameters.AddWithValue("@ah_id", academicHistoryId);

                    studentId = (int)cmd.ExecuteScalar();

                    // Save studentId and name in TempData for success view
                    TempData["student_id"] = studentId;
                    TempData["full_name"] = $"{Session["fname"]} {Session["mname"]} {Session["lname"]}";
                    TempData["dob"] = Session["dob"].ToString();
                    TempData["email"] = Session["email"].ToString();
                }
            }

            return RedirectToAction("Success");
        }



        public ActionResult Success()
        {

            return View();
        }


        public ActionResult Dashboard()
        {
            if (Session["StudentID"] == null)
            {
                return RedirectToAction("Login");
            }

            int studentId = Convert.ToInt32(Session["StudentID"]);
            DateTime dob = Convert.ToDateTime(Session["StudentDOB"]);

            // Get student details using your existing StudentModel method
            StudentModel student = StudentModel.GetStudentByIdAndDob(connString, studentId, dob);

            if (student == null)
            {
                return RedirectToAction("Login");
            }

            return View(student);
        }

        public class CollegeModel
        {
            public int CollegeId { get; set; }
            public string CollegeName { get; set; }
        }

        public class CourseModel
        {
            public int CourseId { get; set; }
            public string CourseName { get; set; }
            public int CollegeId { get; set; }
        }

        [HttpGet]
        public JsonResult GetColleges()
        {
            var colleges = new List<CollegeModel>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT college_id, college_name FROM college";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        colleges.Add(new CollegeModel
                        {
                            CollegeId = reader.GetInt32(0),
                            CollegeName = reader.GetString(1)
                        });
                    }
                }
            }

            return Json(colleges, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCourses(int collegeId)
        {
            var courses = new List<CourseModel>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT course_id, course_name FROM course WHERE college_id = @collegeId";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@collegeId", collegeId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            courses.Add(new CourseModel
                            {
                                CourseId = reader.GetInt32(0),
                                CourseName = reader.GetString(1),
                                CollegeId = collegeId
                            });
                        }
                    }
                }
            }

            return Json(courses, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetCurriculumWithSchedules(int courseId, int yearLevel, string semester)
        {
            var semesterValue = semester == "1st" ? 1 : 2;

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                var curriculumData = new List<object>();

                string query = @"
            SELECT c.curriculum_id, s.subject_id, s.subject_code, s.subject_title, s.units,
                   sch.schedule_id, sch.schedule_day, sch.schedule_time_start, sch.schedule_time_end
            FROM curriculum c
            JOIN subject s ON c.subject_id = s.subject_id
            LEFT JOIN schedule sch ON c.curriculum_id = sch.curriculum_id
            WHERE c.course_id = @courseId AND c.year_level = @yearLevel AND c.semester = @semester";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@courseId", courseId);
                    cmd.Parameters.AddWithValue("@yearLevel", yearLevel);
                    cmd.Parameters.AddWithValue("@semester", semesterValue);

                    using (var reader = cmd.ExecuteReader())
                    {
                        var subjects = new Dictionary<int, dynamic>();

                        while (reader.Read())
                        {
                            int curriculumId = reader.GetInt32(0);
                            int subjectId = reader.GetInt32(1);

                            if (!subjects.ContainsKey(curriculumId))
                            {
                                subjects[curriculumId] = new
                                {
                                    curriculum_id = curriculumId,
                                    subject_id = subjectId,
                                    subject_code = reader.GetString(2),
                                    subject_title = reader.GetString(3),
                                    units = reader.GetInt32(4),
                                    schedules = new List<object>()
                                };
                            }

                            if (!reader.IsDBNull(5))
                            {
                                subjects[curriculumId].schedules.Add(new
                                {
                                    schedule_id = reader.GetInt32(5),
                                    day = reader.GetString(6),
                                    start = reader.GetTimeSpan(7).ToString(@"hh\:mm"),
                                    end = reader.GetTimeSpan(8).ToString(@"hh\:mm")
                                });
                            }
                        }

                        curriculumData = subjects.Values.ToList<object>();
                    }
                }

                return Json(curriculumData, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SubmitEnrollment(FormCollection form)
        {
            if (Session["StudentID"] == null)
            {
                return RedirectToAction("Login");
            }

            // Input validation
            if (!int.TryParse(form["yearLevel"], out int yearLevel) ||
                !int.TryParse(form["semester"], out int semester))
            {
                return Json(new { success = false, message = "Invalid year level or semester." });
            }

            int studentId = Convert.ToInt32(Session["StudentID"]);
            var student = StudentModel.GetStudentByIdAndDob(connString, studentId, Convert.ToDateTime(Session["StudentDOB"]));

            if (student == null)
            {
                return Json(new { success = false, message = "Student not found." });
            }

            // Get selected subjects and schedules from form
            var selectedSubjects = new Dictionary<int, int>(); // curriculum_id -> schedule_id
            foreach (var key in form.AllKeys)
            {
                if (key.StartsWith("schedule_"))
                {
                    var curriculumId = int.Parse(key.Split('_')[1]);
                    var scheduleId = int.Parse(form[key]);
                    selectedSubjects.Add(curriculumId, scheduleId);
                }
            }

            if (selectedSubjects.Count == 0)
            {
                return Json(new { success = false, message = "No subjects selected." });
            }

            // Begin transaction for all database operations
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Check if student has an existing enrollment for this semester/year
                        EnrollmentModel currentEnrollment = null;
                        string checkEnrollmentQuery = @"
                    SELECT enrollment_id, enrollment_yr_level, enrollment_semester, enrollment_status 
                    FROM enrollment 
                    WHERE student_id = @studentId 
                    AND enrollment_yr_level = @yearLevel 
                    AND enrollment_semester = @semester
                    ORDER BY enrollment_date DESC 
                    LIMIT 1";

                        using (var cmd = new NpgsqlCommand(checkEnrollmentQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@studentId", studentId);
                            cmd.Parameters.AddWithValue("@yearLevel", Convert.ToInt32(form["yearLevel"]));
                            cmd.Parameters.AddWithValue("@semester", Convert.ToInt32(form["semester"]));

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    currentEnrollment = new EnrollmentModel
                                    {
                                        EnrollmentId = reader.GetInt32(0),
                                        YearLevel = reader.GetInt32(1),
                                        Semester = reader.GetInt32(2),
                                        Status = reader.GetString(3)
                                    };
                                }
                            }
                        }

                        int enrollmentId;
                        if (currentEnrollment == null || currentEnrollment.Status == "Not Enrolled")
                        {
                            // Create new enrollment record
                            string insertEnrollmentQuery = @"
                        INSERT INTO enrollment (
                            enrollment_yr_level, enrollment_semester, enrollment_status, 
                            enrollment_date, student_id
                        ) 
                        VALUES (
                            @yearLevel, @semester, 'Not Enrolled', 
                            @enrollmentDate, @studentId
                        )
                        RETURNING enrollment_id";

                            using (var cmd = new NpgsqlCommand(insertEnrollmentQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@yearLevel", Convert.ToInt32(form["yearLevel"]));
                                cmd.Parameters.AddWithValue("@semester", Convert.ToInt32(form["semester"]));
                                cmd.Parameters.AddWithValue("@enrollmentDate", DateTime.Now);
                                cmd.Parameters.AddWithValue("@studentId", studentId);

                                enrollmentId = (int)cmd.ExecuteScalar();
                            }
                        }
                        else
                        {
                            if (currentEnrollment.Status == "Enrolled")
                            {
                                return Json(new { success = false, message = "You are already enrolled for this semester." });
                            }
                            enrollmentId = currentEnrollment.EnrollmentId;
                        }

                        // 2. First, check for conflicts between the newly selected subjects
                        var selectedSchedules = new List<ScheduleInfo>();

                        // Get all schedule details for selected subjects
                        foreach (var subject in selectedSubjects)
                        {
                            int scheduleId = subject.Value;
                            string getScheduleQuery = @"
                        SELECT schedule_day, schedule_time_start, schedule_time_end 
                        FROM schedule 
                        WHERE schedule_id = @scheduleId";

                            using (var cmd = new NpgsqlCommand(getScheduleQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@scheduleId", scheduleId);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        selectedSchedules.Add(new ScheduleInfo
                                        {
                                            ScheduleId = scheduleId,
                                            Day = reader.GetString(0),
                                            StartTime = reader.GetTimeSpan(1),
                                            EndTime = reader.GetTimeSpan(2)
                                        });
                                    }
                                }
                            }
                        }

                        // Check for conflicts between selected schedules
                        for (int i = 0; i < selectedSchedules.Count; i++)
                        {
                            for (int j = i + 1; j < selectedSchedules.Count; j++)
                            {
                                var s1 = selectedSchedules[i];
                                var s2 = selectedSchedules[j];

                                if (s1.Day == s2.Day &&
                                    s1.StartTime < s2.EndTime &&
                                    s1.EndTime > s2.StartTime)
                                {
                                    transaction.Rollback();
                                    return Json(new
                                    {
                                        success = false,
                                        message = $"Schedule conflict between your selected subjects: {s1.Day} {s1.StartTime}-{s1.EndTime} and {s2.Day} {s2.StartTime}-{s2.EndTime}"
                                    });
                                }
                            }
                        }

                        // 3. Validate each selected subject against existing enrollments
                        foreach (var subject in selectedSubjects)
                        {
                            int curriculumId = subject.Key;
                            int scheduleId = subject.Value;

                            // Check if student already has this subject in any previous enrollment
                            string checkExistingSubjectQuery = @"
                        SELECT g.final_grade, g.grade_remarks
                        FROM enrollment_subject es
                        JOIN enrollment e ON es.enrollment_id = e.enrollment_id
                        LEFT JOIN grade g ON g.enrollment_id = e.enrollment_id AND g.curriculum_id = es.curriculum_id
                        WHERE e.student_id = @studentId 
                        AND es.curriculum_id = @curriculumId
                        ORDER BY e.enrollment_date DESC
                        LIMIT 1";

                            using (var cmd = new NpgsqlCommand(checkExistingSubjectQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@studentId", studentId);
                                cmd.Parameters.AddWithValue("@curriculumId", curriculumId);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        if (!reader.IsDBNull(0)) // Has grade
                                        {
                                            decimal grade = reader.GetDecimal(0);
                                            string remarks = reader.GetString(1);

                                            if (remarks == "Passed")
                                            {
                                                transaction.Rollback();
                                                return Json(new
                                                {
                                                    success = false,
                                                    message = $"You have already passed this subject with grade {grade} and cannot enroll again."
                                                });
                                            }
                                        }
                                        else // No grade but enrolled
                                        {
                                            transaction.Rollback();
                                            return Json(new
                                            {
                                                success = false,
                                                message = "You are already enrolled in this subject in a previous enrollment."
                                            });
                                        }
                                    }
                                }
                            }

                            // Check prerequisites
                            string checkPrerequisitesQuery = @"
                        SELECT p.prerequisite_id, s.subject_code, s.subject_title
                        FROM prerequisite p
                        JOIN subject s ON p.prerequisite_id = s.subject_id
                        WHERE p.subject_id = (
                            SELECT subject_id FROM curriculum WHERE curriculum_id = @curriculumId
                        )
                        EXCEPT
                        SELECT c.subject_id, s.subject_code, s.subject_title
                        FROM enrollment_subject es
                        JOIN enrollment e ON es.enrollment_id = e.enrollment_id
                        JOIN curriculum c ON es.curriculum_id = c.curriculum_id
                        JOIN subject s ON c.subject_id = s.subject_id
                        JOIN grade g ON g.enrollment_id = e.enrollment_id AND g.curriculum_id = es.curriculum_id
                        WHERE e.student_id = @studentId
                        AND g.grade_remarks = 'Passed'";

                            using (var cmd = new NpgsqlCommand(checkPrerequisitesQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@studentId", studentId);
                                cmd.Parameters.AddWithValue("@curriculumId", curriculumId);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.HasRows)
                                    {
                                        var missingPrerequisites = new List<string>();
                                        while (reader.Read())
                                        {
                                            missingPrerequisites.Add($"{reader.GetString(1)} - {reader.GetString(2)}");
                                        }
                                        transaction.Rollback();
                                        return Json(new
                                        {
                                            success = false,
                                            message = $"Missing prerequisites: {string.Join(", ", missingPrerequisites)}"
                                        });
                                    }
                                }
                            }

                            // Check schedule conflicts with existing enrollments
                            string checkScheduleConflictQuery = @"
                        SELECT s2.schedule_day, s2.schedule_time_start, s2.schedule_time_end, 
                               sub.subject_code, sub.subject_title
                        FROM schedule s1
                        JOIN schedule s2 ON 
                            s1.schedule_day = s2.schedule_day AND
                            s1.schedule_id != s2.schedule_id AND
                            s1.schedule_time_start < s2.schedule_time_end AND
                            s1.schedule_time_end > s2.schedule_time_start
                        JOIN enrollment_subject es ON s2.schedule_id = es.schedule_id
                        JOIN enrollment e ON es.enrollment_id = e.enrollment_id
                        JOIN curriculum c ON es.curriculum_id = c.curriculum_id
                        JOIN subject sub ON c.subject_id = sub.subject_id
                        WHERE s1.schedule_id = @scheduleId
                        AND e.student_id = @studentId
                        AND e.enrollment_id = @enrollmentId";

                            using (var cmd = new NpgsqlCommand(checkScheduleConflictQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@studentId", studentId);
                                cmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                                cmd.Parameters.AddWithValue("@scheduleId", scheduleId);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.HasRows)
                                    {
                                        reader.Read();
                                        transaction.Rollback();
                                        return Json(new
                                        {
                                            success = false,
                                            message = $"Schedule conflict with {reader.GetString(3)} ({reader.GetString(4)}) " +
                                                      $"{reader.GetString(0)} {reader.GetTimeSpan(1)}-{reader.GetTimeSpan(2)}"
                                        });
                                    }
                                }
                            }
                        }

                        // 4. If all validations pass, insert the enrollment subjects
                        foreach (var subject in selectedSubjects)
                        {
                            int curriculumId = subject.Key;
                            int scheduleId = subject.Value;

                            string insertEnrollmentSubjectQuery = @"
                        INSERT INTO enrollment_subject (
                            enrollment_id, curriculum_id, schedule_id
                        ) 
                        VALUES (
                            @enrollmentId, @curriculumId, @scheduleId
                        )";

                            using (var cmd = new NpgsqlCommand(insertEnrollmentSubjectQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                                cmd.Parameters.AddWithValue("@curriculumId", curriculumId);
                                cmd.Parameters.AddWithValue("@scheduleId", scheduleId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return Json(new { success = true, message = "Enrollment submitted successfully. Waiting for admin approval." });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return Json(new { success = false, message = "An error occurred: " + ex.Message });
                    }
                }
            }
        }

        public class ScheduleInfo
        {
            public int ScheduleId { get; set; }
            public string Day { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
        }


        // Add this class inside your HomeController
        public class CorViewModel
        {
            public int StudentId { get; set; } // ✅ Add this
            public int EnrollmentId { get; set; }
            public int YearLevel { get; set; }
            public int Semester { get; set; }
            public string Status { get; set; }
            public DateTime EnrollmentDate { get; set; }
            public List<CorSubject> Subjects { get; set; } = new List<CorSubject>();
        }

        public class CorSubject
        {
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public int Units { get; set; }
            public List<CorSchedule> Schedules { get; set; } = new List<CorSchedule>();
        }

        public class CorSchedule
        {
            public string Day { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
            public string ProfessorName { get; set; }
        }

        public class SemesterData
        {
            public int YearLevel { get; set; }
            public int Semester { get; set; }
            public int TotalUnits { get; set; }
            public List<CorSubject> Subjects { get; set; } = new List<CorSubject>();
        }

        [HttpGet]
        public JsonResult GetCorData()
        {
            if (Session["StudentID"] == null)
            {
                return Json(new { success = false, message = "Not logged in" }, JsonRequestBehavior.AllowGet);
            }

            int studentId = Convert.ToInt32(Session["StudentID"]);
            var result = new List<SemesterData>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // Get all enrollments grouped by year level and semester
                string enrollmentsQuery = @"
            SELECT DISTINCT enrollment_yr_level, enrollment_semester
            FROM enrollment
            WHERE student_id = @studentId
            ORDER BY enrollment_yr_level, enrollment_semester";

                using (var cmd = new NpgsqlCommand(enrollmentsQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new SemesterData
                            {
                                YearLevel = reader.GetInt32(0),
                                Semester = reader.GetInt32(1),
                                Subjects = new List<CorSubject>()
                            });
                        }
                    }
                }

                // Get all subjects for all enrollments
                foreach (var semesterData in result)
                {
                    string subjectsQuery = @"
                SELECT s.subject_code, s.subject_title, s.units,
                       sch.schedule_day, 
                       TO_CHAR(sch.schedule_time_start, 'HH24:MI') as start_time,
                       TO_CHAR(sch.schedule_time_end, 'HH24:MI') as end_time,
                       p.professor_fname, p.professor_lname
                FROM enrollment e
                JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
                JOIN curriculum c ON es.curriculum_id = c.curriculum_id
                JOIN subject s ON c.subject_id = s.subject_id
                JOIN schedule sch ON es.schedule_id = sch.schedule_id
                JOIN professor p ON sch.professor_id = p.professor_id
                WHERE e.student_id = @studentId
                AND e.enrollment_yr_level = @yearLevel
                AND e.enrollment_semester = @semester
                ORDER BY s.subject_code";

                    using (var cmd = new NpgsqlCommand(subjectsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@yearLevel", semesterData.YearLevel);
                        cmd.Parameters.AddWithValue("@semester", semesterData.Semester);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var subjectCode = reader.GetString(0);
                                var existingSubject = semesterData.Subjects.FirstOrDefault(s => s.SubjectCode == subjectCode);

                                if (existingSubject == null)
                                {
                                    existingSubject = new CorSubject
                                    {
                                        SubjectCode = subjectCode,
                                        SubjectTitle = reader.GetString(1),
                                        Units = reader.GetInt32(2)
                                    };
                                    semesterData.Subjects.Add(existingSubject);
                                }

                                existingSubject.Schedules.Add(new CorSchedule
                                {
                                    Day = reader.GetString(3),
                                    StartTime = reader.GetString(4),
                                    EndTime = reader.GetString(5),
                                    ProfessorName = $"{reader.GetString(6)} {reader.GetString(7)}"
                                });
                            }
                        }
                    }

                    // Calculate total units for this semester
                    semesterData.TotalUnits = semesterData.Subjects.Sum(s => s.Units);
                }
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    StudentId = studentId,
                    Semesters = result
                }
            }, JsonRequestBehavior.AllowGet);
        }


        public class GradeViewModel
        {
            public int YearLevel { get; set; }
            public int Semester { get; set; }
            public List<GradeSubject> Subjects { get; set; } = new List<GradeSubject>();
            public decimal? GPA { get; set; }
        }

        public class GradeSubject
        {
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public int Units { get; set; }
            public decimal? FinalGrade { get; set; }
            public string Remarks { get; set; }
        }


        [HttpGet]
        public JsonResult GetGrades()
        {
            if (Session["StudentID"] == null)
            {
                return Json(new { success = false, message = "Not logged in" }, JsonRequestBehavior.AllowGet);
            }

            int studentId = Convert.ToInt32(Session["StudentID"]);
            var result = new List<GradeViewModel>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // Get all enrollments with grades, grouped by year level and semester
                string query = @"
            SELECT 
                e.enrollment_yr_level, 
                e.enrollment_semester,
                s.subject_code, 
                s.subject_title, 
                s.units,
                g.final_grade,
                g.grade_remarks
            FROM enrollment e
            JOIN grade g ON e.enrollment_id = g.enrollment_id
            JOIN curriculum c ON g.curriculum_id = c.curriculum_id
            JOIN subject s ON c.subject_id = s.subject_id
            WHERE e.student_id = @studentId
            ORDER BY e.enrollment_yr_level, e.enrollment_semester, s.subject_code";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int yearLevel = reader.GetInt32(0);
                            int semester = reader.GetInt32(1);

                            // Find or create the semester group
                            var semesterData = result.FirstOrDefault(s =>
                                s.YearLevel == yearLevel && s.Semester == semester);

                            if (semesterData == null)
                            {
                                semesterData = new GradeViewModel
                                {
                                    YearLevel = yearLevel,
                                    Semester = semester
                                };
                                result.Add(semesterData);
                            }

                            // Add the subject
                            semesterData.Subjects.Add(new GradeSubject
                            {
                                SubjectCode = reader.GetString(2),
                                SubjectTitle = reader.GetString(3),
                                Units = reader.GetInt32(4),
                                FinalGrade = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5),
                                Remarks = reader.IsDBNull(6) ? null : reader.GetString(6)
                            });
                        }
                    }
                }

                // Calculate GPA for each semester
                foreach (var semester in result)
                {
                    if (semester.Subjects.All(s => s.FinalGrade.HasValue))
                    {
                        decimal totalGradePoints = 0;
                        int totalUnits = 0;

                        foreach (var subject in semester.Subjects)
                        {
                            totalGradePoints += subject.FinalGrade.Value * subject.Units;
                            totalUnits += subject.Units;
                        }

                        semester.GPA = totalUnits > 0 ? totalGradePoints / totalUnits : (decimal?)null;
                    }
                }
            }

            return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
        }




    }
}