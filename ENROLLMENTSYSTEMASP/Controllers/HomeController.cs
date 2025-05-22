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

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string studentID, string dob)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string query = "SELECT * FROM student WHERE student_id = @studentID AND student_dob = @dob";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentID", int.Parse(studentID));
                    cmd.Parameters.AddWithValue("@dob", DateTime.Parse(dob));

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session["student_id"] = reader["student_id"];
                            Session["student_name"] = reader["student_fname"] + " " + reader["student_lname"];

                            return RedirectToAction("Dashboard");
                        }
                        else
                        {
                            ViewBag.Error = "Invalid student ID or Date of Birth.";
                            return View();
                        }
                    }
                }
            }
        }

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

        public ActionResult Freshman()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Freshman(FormCollection form, HttpPostedFileBase report_card, HttpPostedFileBase good_moral_certificate)
        {
            Session["senior_high_school"] = form["senior_high_school"];
            Session["strand"] = form["strand"];
            Session["year_graduated"] = form["year_graduated"];
            Session["gwa"] = form["gwa"];

            if (report_card != null && report_card.ContentLength > 0)
            {
                Session["report_card_filename"] = report_card.FileName;
            }
            else
            {
                Session["report_card_filename"] = null;
            }

            if (good_moral_certificate != null && good_moral_certificate.ContentLength > 0)
            {
                Session["good_moral_certificate_filename"] = good_moral_certificate.FileName;
            }
            else
            {
                Session["good_moral_certificate_filename"] = null;
            }

            return RedirectToAction("Success");
        }


        public ActionResult Success()
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            string seniorHigh = Session["senior_high_school"]?.ToString();
            string strand = Session["strand"]?.ToString();
            decimal gwa = Convert.ToDecimal(Session["gwa"] ?? "0");

            byte[] reportCard = null;
            byte[] goodMoral = null;

            if (Session["report_card_filename"] != null)
            {
                string path = Server.MapPath("~/Uploads/" + Session["report_card_filename"]);
                if (System.IO.File.Exists(path))
                    reportCard = System.IO.File.ReadAllBytes(path);
            }

            if (Session["good_moral_certificate_filename"] != null)
            {
                string path = Server.MapPath("~/Uploads/" + Session["good_moral_certificate_filename"]);
                if (System.IO.File.Exists(path))
                    goodMoral = System.IO.File.ReadAllBytes(path);
            }

            int academicHistoryId = 0;

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // Insert into ACADEMIC_HISTORY
                using (var cmd = new NpgsqlCommand(@"
            INSERT INTO ACADEMIC_HISTORY (SCHOOL_NAME, STRAND, GWA, REPORT_CARD, GOOD_MORAL)
            VALUES (@school, @strand, @gwa, @reportCard, @goodMoral)
            RETURNING AH_ID", conn))
                {
                    cmd.Parameters.AddWithValue("@school", seniorHigh);
                    cmd.Parameters.AddWithValue("@strand", strand);
                    cmd.Parameters.AddWithValue("@gwa", gwa);
                    cmd.Parameters.AddWithValue("@reportCard", (object)reportCard ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@goodMoral", (object)goodMoral ?? DBNull.Value);

                    academicHistoryId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Insert into STUDENT
                using (var cmd = new NpgsqlCommand(@"
            INSERT INTO STUDENT 
                (STUDENT_FNAME, STUDENT_LNAME, STUDENT_MNAME, STUDENT_DOB, STUDENT_ADDRESS, STUDENT_EMAIL, STUDENT_GENDER, AH_ID)
            VALUES 
                (@fname, @lname, @mname, @dob, @address, @email, @gender, @ahid)
            RETURNING STUDENT_ID", conn))
                {
                    cmd.Parameters.AddWithValue("@fname", Session["fname"].ToString());
                    cmd.Parameters.AddWithValue("@lname", Session["lname"].ToString());
                    cmd.Parameters.AddWithValue("@mname", Session["mname"]?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@dob", Convert.ToDateTime(Session["dob"]));
                    cmd.Parameters.AddWithValue("@address", Session["address"].ToString());
                    cmd.Parameters.AddWithValue("@email", Session["email"]?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@gender", Session["gender"].ToString());
                    cmd.Parameters.AddWithValue("@ahid", academicHistoryId);

                    int studentId = Convert.ToInt32(cmd.ExecuteScalar());
                    Session["student_id"] = studentId; // store in session for display
                }

                conn.Close();
            }

            // Build full name from session parts
            ViewBag.StudentID = Session["student_id"];
            ViewBag.FullName = $"{Session["fname"]} {Session["mname"]} {Session["lname"]}";
            ViewBag.DateOfBirth = Session["dob"];
            ViewBag.Email = Session["email"];

            return View();
        }


        public ActionResult Dashboard()
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            if (Session["student_id"] == null)
                return RedirectToAction("Login");

            int studentId = Convert.ToInt32(Session["student_id"]);

            string fullName = "";
            string enrollmentStatus = "Not Enrolled"; // default

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string studentQuery = "SELECT student_fname, student_mname, student_lname FROM student WHERE student_id = @studentId";
                using (var cmd = new NpgsqlCommand(studentQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            fullName = $"{reader["student_fname"]} {reader["student_mname"]} {reader["student_lname"]}";
                        }
                    }
                }

                // Get latest enrollment status
                string enrollmentQuery = "SELECT enrollment_status FROM enrollment WHERE student_id = @studentId ORDER BY enrollment_id DESC LIMIT 1";
                using (var cmd = new NpgsqlCommand(enrollmentQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId);
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        enrollmentStatus = result.ToString();
                    }
                }
            }

            ViewBag.FullName = fullName;
            ViewBag.EnrollmentStatus = enrollmentStatus;
            ViewBag.StudentID = studentId;

            return View();
        }

        [HttpGet]
        public JsonResult GetCoursesByCollege(int collegeId)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            var courses = new List<object>();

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
                            courses.Add(new
                            {
                                CourseID = reader["course_id"],
                                CourseName = reader["course_name"].ToString()
                            });
                        }
                    }
                }
            }

            return Json(courses, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetStudyLoad(int courseId, int yearLevel, int semester)
        {
            var subjects = new List<object>();
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // Query for subjects matching course, year, semester
                string subjectQuery = @"
                SELECT SUBJECT_ID, SUBJECT_CODE, SUBJECT_TITLE, UNITS
                FROM SUBJECT
                WHERE COURSE_ID = @courseId AND YEAR_LEVEL = @yearLevel AND SEMESTER = @semester
                ORDER BY SUBJECT_TITLE";

                using (var cmd = new NpgsqlCommand(subjectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("courseId", courseId);
                    cmd.Parameters.AddWithValue("yearLevel", yearLevel);
                    cmd.Parameters.AddWithValue("semester", semester);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int subjectId = reader.GetInt32(reader.GetOrdinal("SUBJECT_ID"));

                            // For each subject, query its schedules
                            var schedules = new List<object>();
                            using (var schedCmd = new NpgsqlCommand(@"
                            SELECT SCHEDULE_ID, SCHEDULE_DAY, SCHEDULE_TIME_START, SCHEDULE_TIME_END
                            FROM SCHEDULE
                            WHERE SUBJECT_ID = @subjectId", conn))
                            {
                                schedCmd.Parameters.AddWithValue("subjectId", subjectId);

                                // Need a new reader for schedules - but Npgsql doesn't support multiple readers on one connection
                                // So we must use a new connection or read all schedules after
                            }

                            // So better approach: gather all schedules after reading subjects
                            subjects.Add(new
                            {
                                SUBJECT_ID = subjectId,
                                SUBJECT_CODE = reader.GetString(reader.GetOrdinal("SUBJECT_CODE")),
                                SUBJECT_TITLE = reader.GetString(reader.GetOrdinal("SUBJECT_TITLE")),
                                UNITS = reader.GetInt32(reader.GetOrdinal("UNITS")),
                                // We'll fill schedules later
                            });
                        }
                    }
                }

                // To get schedules for all subjects, query all schedules in one go:
                var subjectIds = new List<int>();
                foreach (dynamic sub in subjects)
                    subjectIds.Add((int)sub.SUBJECT_ID);

                // Map subjectId to schedules
                var schedulesDict = new Dictionary<int, List<object>>();
                if (subjectIds.Count > 0)
                {
                    string ids = string.Join(",", subjectIds);
                    string scheduleQuery = $@"
                    SELECT SCHEDULE_ID, SUBJECT_ID, SCHEDULE_DAY, SCHEDULE_TIME_START, SCHEDULE_TIME_END
                    FROM SCHEDULE
                    WHERE SUBJECT_ID IN ({ids})";

                    using (var schedCmd = new NpgsqlCommand(scheduleQuery, conn))
                    {
                        using (var schedReader = schedCmd.ExecuteReader())
                        {
                            while (schedReader.Read())
                            {
                                int subId = schedReader.GetInt32(schedReader.GetOrdinal("SUBJECT_ID"));
                                var scheduleObj = new
                                {
                                    SCHEDULE_ID = schedReader.GetInt32(schedReader.GetOrdinal("SCHEDULE_ID")),
                                    SCHEDULE_DAY = schedReader.GetString(schedReader.GetOrdinal("SCHEDULE_DAY")),
                                    time_start = schedReader.GetTimeSpan(schedReader.GetOrdinal("SCHEDULE_TIME_START")).ToString(@"hh\:mm"),
                                    time_end = schedReader.GetTimeSpan(schedReader.GetOrdinal("SCHEDULE_TIME_END")).ToString(@"hh\:mm"),
                                };

                                if (!schedulesDict.ContainsKey(subId))
                                    schedulesDict[subId] = new List<object>();

                                schedulesDict[subId].Add(scheduleObj);
                            }
                        }
                    }
                }

                // Now add schedules to subjects
                var subjectsWithSchedules = new List<object>();
                foreach (var sub in subjects)
                {
                    int subId = (int)sub.GetType().GetProperty("SUBJECT_ID").GetValue(sub);
                    schedulesDict.TryGetValue(subId, out var schs);
                    subjectsWithSchedules.Add(new
                    {
                        SUBJECT_ID = subId,
                        SUBJECT_CODE = sub.GetType().GetProperty("SUBJECT_CODE").GetValue(sub),
                        SUBJECT_TITLE = sub.GetType().GetProperty("SUBJECT_TITLE").GetValue(sub),
                        UNITS = sub.GetType().GetProperty("UNITS").GetValue(sub),
                        schedules = schs ?? new List<object>()
                    });
                }

                return Json(subjectsWithSchedules, JsonRequestBehavior.AllowGet);
            }
        }


        public class EnrollmentSaveDto
        {
            public int courseId { get; set; }
            public int yearLevel { get; set; }
            public int semester { get; set; }
            public List<SubjectScheduleDto> subjects { get; set; }
        }

        public class SubjectScheduleDto
        {
            public int subjectId { get; set; }
            public int scheduleId { get; set; }
        }

        private class ScheduleInfo
        {
            public int ScheduleId { get; set; }
            public string Day { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
        }


        [HttpPost]
        public JsonResult SubmitEnrollment(EnrollmentSaveDto enrollmentDto)
        {
            if (Session["student_id"] == null)
            {
                return Json(new { success = false, message = "User not logged in" });
            }

            int studentId = Convert.ToInt32(Session["student_id"]);
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // Check for duplicate enrolled subjects
                    string checkExistingSql = @"
                SELECT s.subject_code, s.subject_title
                FROM enrollment e
                JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
                JOIN subject s ON es.subject_id = s.subject_id
                WHERE e.student_id = @studentId
                AND e.enrollment_yr_level = @yearLevel
                AND e.enrollment_semester = @semester
                AND es.subject_id = ANY(@subjectIds)";

                    var duplicateSubjects = new List<string>();
                    using (var cmd = new NpgsqlCommand(checkExistingSql, conn))
                    {
                        cmd.Parameters.AddWithValue("studentId", studentId);
                        cmd.Parameters.AddWithValue("yearLevel", enrollmentDto.yearLevel);
                        cmd.Parameters.AddWithValue("semester", enrollmentDto.semester);
                        cmd.Parameters.AddWithValue("subjectIds", enrollmentDto.subjects.Select(s => s.subjectId).ToArray());

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string code = reader.GetString(0);
                                string title = reader.GetString(1);
                                duplicateSubjects.Add($"{code} - {title}");
                            }
                        }
                    }

                    if (duplicateSubjects.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "The following subjects are already enrolled:\n" + string.Join("\n", duplicateSubjects)
                        });
                    }

                    // Check for schedule conflicts
                    var scheduleConflicts = new List<string>();
                    var schedules = new List<ScheduleInfo>();

                    // First get all the schedule details for the selected subjects
                    string scheduleQuery = @"
            SELECT s.schedule_id, s.schedule_day, s.schedule_time_start, s.schedule_time_end, 
                   sub.subject_code, sub.subject_title
            FROM schedule s
            JOIN subject sub ON s.subject_id = sub.subject_id
            WHERE s.schedule_id = ANY(@scheduleIds)";

                    using (var cmd = new NpgsqlCommand(scheduleQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("scheduleIds", enrollmentDto.subjects.Select(s => s.scheduleId).ToArray());
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                schedules.Add(new ScheduleInfo
                                {
                                    ScheduleId = reader.GetInt32(0),
                                    Day = reader.GetString(1),
                                    StartTime = reader.GetTimeSpan(2),
                                    EndTime = reader.GetTimeSpan(3),
                                    SubjectCode = reader.GetString(4),
                                    SubjectTitle = reader.GetString(5)
                                });
                            }
                        }
                    }

                    // Group by day and check for overlaps
                    var schedulesByDay = schedules.GroupBy(s => s.Day);
                    foreach (var dayGroup in schedulesByDay)
                    {
                        var daySchedules = dayGroup.OrderBy(s => s.StartTime).ToList();
                        for (int i = 1; i < daySchedules.Count; i++)
                        {
                            if (daySchedules[i].StartTime < daySchedules[i - 1].EndTime)
                            {
                                scheduleConflicts.Add(
                                    $"{daySchedules[i - 1].SubjectCode} ({daySchedules[i - 1].StartTime}-{daySchedules[i - 1].EndTime}) " +
                                    $"conflicts with {daySchedules[i].SubjectCode} ({daySchedules[i].StartTime}-{daySchedules[i].EndTime}) on {dayGroup.Key}"
                                );
                            }
                        }
                    }

                    if (scheduleConflicts.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Schedule conflicts detected:\n" + string.Join("\n", scheduleConflicts)
                        });
                    }



                    // Begin transaction
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            int enrollmentId;
                            string insertEnrollmentSql = @"
                        INSERT INTO enrollment 
                        (student_id, course_id, enrollment_yr_level, enrollment_semester, enrollment_status, created_at)
                        VALUES (@studentId, @courseId, @yearLevel, @semester, 'Not Enrolled', NOW())
                        RETURNING enrollment_id";

                            using (var cmd = new NpgsqlCommand(insertEnrollmentSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("studentId", studentId);
                                cmd.Parameters.AddWithValue("courseId", enrollmentDto.courseId);
                                cmd.Parameters.AddWithValue("yearLevel", enrollmentDto.yearLevel);
                                cmd.Parameters.AddWithValue("semester", enrollmentDto.semester);

                                enrollmentId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            foreach (var sub in enrollmentDto.subjects)
                            {
                                // Check prerequisites
                                string prereqSql = @"
                            SELECT p.prerequisite_id, s.subject_code, s.subject_title
                            FROM prerequisite p
                            JOIN subject s ON p.prerequisite_id = s.subject_id
                            WHERE p.subject_id = @subjectId";

                                using (var prereqCmd = new NpgsqlCommand(prereqSql, conn, transaction))
                                {
                                    prereqCmd.Parameters.AddWithValue("subjectId", sub.subjectId);
                                    using (var reader = prereqCmd.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            int prereqId = reader.GetInt32(0);
                                            string prereqCode = reader.GetString(1);
                                            string prereqTitle = reader.GetString(2);

                                            // Check if the student passed the prerequisite
                                            string gradeSql = @"
                                        SELECT final_grade, grade_remarks
                                        FROM grade g
                                        JOIN enrollment e ON g.enrollment_id = e.enrollment_id
                                        WHERE e.student_id = @studentId AND g.subject_id = @prereqId
                                        LIMIT 1";

                                            using (var gradeCmd = new NpgsqlCommand(gradeSql, conn, transaction))
                                            {
                                                gradeCmd.Parameters.AddWithValue("studentId", studentId);
                                                gradeCmd.Parameters.AddWithValue("prereqId", prereqId);

                                                using (var gradeReader = gradeCmd.ExecuteReader())
                                                {
                                                    if (!gradeReader.Read() ||
                                                        (gradeReader["grade_remarks"].ToString() != "Passed" &&
                                                         Convert.ToDecimal(gradeReader["final_grade"]) > 3.0m))
                                                    {
                                                        transaction.Rollback();
                                                        return Json(new
                                                        {
                                                            success = false,
                                                            message = $"Cannot enroll in \"{sub.subjectId}\". Prerequisite \"{prereqCode} - {prereqTitle}\" not passed."
                                                        });
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                // Insert into enrollment_subject
                                string insertEnrollmentSubjectSql = @"
                            INSERT INTO enrollment_subject (enrollment_id, subject_id, schedule_id)
                            VALUES (@enrollmentId, @subjectId, @scheduleId)";

                                using (var cmd = new NpgsqlCommand(insertEnrollmentSubjectSql, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                    cmd.Parameters.AddWithValue("subjectId", sub.subjectId);
                                    cmd.Parameters.AddWithValue("scheduleId", sub.scheduleId);

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            return Json(new { success = true, message = "Enrollment saved successfully." });
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return Json(new { success = false, message = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetStudentsForEnrollment()
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            var enrollmentList = new List<object>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string query = @"
            SELECT 
                st.student_id,
                st.student_fname,
                st.student_lname,
                s.subject_code,
                s.subject_title,
                sch.schedule_day,
                sch.schedule_time_start,
                sch.schedule_time_end,
                p.professor_room
            FROM enrollment e
            JOIN student st ON e.student_id = st.student_id
            JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
            JOIN subject s ON es.subject_id = s.subject_id
            LEFT JOIN schedule sch ON es.schedule_id = sch.schedule_id
            JOIN professor p ON s.professor_id = p.professor_id
            WHERE e.enrollment_status = 'Not Enrolled'
            ORDER BY st.student_id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrollmentList.Add(new
                            {
                                StudentID = reader.GetInt32(reader.GetOrdinal("student_id")),
                                FirstName = reader.GetString(reader.GetOrdinal("student_fname")),
                                LastName = reader.GetString(reader.GetOrdinal("student_lname")),
                                SubjectCode = reader.GetString(reader.GetOrdinal("subject_code")),
                                SubjectTitle = reader.GetString(reader.GetOrdinal("subject_title")),
                                ScheduleDay = reader.IsDBNull(reader.GetOrdinal("schedule_day")) ? null : reader.GetString(reader.GetOrdinal("schedule_day")),
                                ScheduleStart = reader.IsDBNull(reader.GetOrdinal("schedule_time_start")) ? null : reader.GetTimeSpan(reader.GetOrdinal("schedule_time_start")).ToString(@"hh\:mm"),
                                ScheduleEnd = reader.IsDBNull(reader.GetOrdinal("schedule_time_end")) ? null : reader.GetTimeSpan(reader.GetOrdinal("schedule_time_end")).ToString(@"hh\:mm"),
                                ProfessorRoom = reader.GetString(reader.GetOrdinal("professor_room"))
                            });
                        }
                    }
                }
            }

            return Json(enrollmentList, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetStudentCOR()
        {
            if (Session["student_id"] == null)
            {
                return Json(new { error = "User not logged in" }, JsonRequestBehavior.AllowGet);
            }

            int studentId = Convert.ToInt32(Session["student_id"]);
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            var corData = new Dictionary<string, List<object>>(); // Key: semester, Value: subjects

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // Get all enrollments grouped by semester
                string enrollmentQuery = @"
            SELECT e.enrollment_id, e.enrollment_status, c.course_name, 
                   e.enrollment_yr_level, e.enrollment_semester
            FROM enrollment e
            JOIN course c ON e.course_id = c.course_id
            WHERE e.student_id = @studentId
            ORDER BY e.enrollment_semester, e.enrollment_id";

                var enrollments = new List<dynamic>();

                using (var cmd = new NpgsqlCommand(enrollmentQuery, conn))
                {
                    cmd.Parameters.AddWithValue("studentId", studentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrollments.Add(new
                            {
                                EnrollmentId = reader.GetInt32(reader.GetOrdinal("enrollment_id")),
                                Status = reader.GetString(reader.GetOrdinal("enrollment_status")),
                                CourseName = reader.GetString(reader.GetOrdinal("course_name")),
                                YearLevel = reader.GetInt32(reader.GetOrdinal("enrollment_yr_level")),
                                Semester = reader.GetInt32(reader.GetOrdinal("enrollment_semester"))
                            });
                        }
                    }
                }

                if (enrollments.Count == 0)
                {
                    return Json(new
                    {
                        status = "Not Enrolled",
                        message = "You are not currently enrolled in any courses."
                    }, JsonRequestBehavior.AllowGet);
                }

                // Get subjects for each enrollment, grouped by semester
                foreach (var enrollment in enrollments)
                {
                    string semesterKey = enrollment.Semester == 1 ? "1st Semester" : "2nd Semester";

                    if (!corData.ContainsKey(semesterKey))
                    {
                        corData[semesterKey] = new List<object>();
                    }

                    string subjectsQuery = @"
                SELECT s.subject_code, s.subject_title, sch.schedule_day, 
                       sch.schedule_time_start, sch.schedule_time_end, p.professor_room,
                       s.year_level
                FROM enrollment_subject es
                JOIN subject s ON es.subject_id = s.subject_id
                LEFT JOIN schedule sch ON es.schedule_id = sch.schedule_id
                LEFT JOIN professor p ON s.professor_id = p.professor_id
                WHERE es.enrollment_id = @enrollmentId
                ORDER BY s.subject_code";

                    using (var cmd = new NpgsqlCommand(subjectsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", enrollment.EnrollmentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                corData[semesterKey].Add(new
                                {
                                    SubjectCode = reader.GetString(reader.GetOrdinal("subject_code")),
                                    SubjectTitle = reader.GetString(reader.GetOrdinal("subject_title")),
                                    ScheduleDay = reader.IsDBNull(reader.GetOrdinal("schedule_day")) ?
                                        "No schedule" : reader.GetString(reader.GetOrdinal("schedule_day")),
                                    TimeStart = reader.IsDBNull(reader.GetOrdinal("schedule_time_start")) ?
                                        "" : reader.GetTimeSpan(reader.GetOrdinal("schedule_time_start")).ToString(@"hh\:mm"),
                                    TimeEnd = reader.IsDBNull(reader.GetOrdinal("schedule_time_end")) ?
                                        "" : reader.GetTimeSpan(reader.GetOrdinal("schedule_time_end")).ToString(@"hh\:mm"),
                                    Room = reader.IsDBNull(reader.GetOrdinal("professor_room")) ?
                                        "" : reader.GetString(reader.GetOrdinal("professor_room")),
                                    YearLevel = reader.GetInt32(reader.GetOrdinal("year_level"))
                                });
                            }
                        }
                    }
                }

                return Json(new
                {
                    status = enrollments[0].Status, // Use status from latest enrollment
                    course = enrollments[0].CourseName,
                    subjectsBySemester = corData
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetStudentGrades()
        {
            if (Session["student_id"] == null)
            {
                return Json(new { error = "User not logged in" }, JsonRequestBehavior.AllowGet);
            }

            int studentId = Convert.ToInt32(Session["student_id"]);
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            var gradesData = new Dictionary<string, List<object>>(); // Key: semester, Value: grades

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // Check if student is enrolled
                string enrollmentQuery = @"
            SELECT e.enrollment_id, e.enrollment_status, c.course_name, 
                   e.enrollment_yr_level, e.enrollment_semester
            FROM enrollment e
            JOIN course c ON e.course_id = c.course_id
            WHERE e.student_id = @studentId
            ORDER BY e.enrollment_semester, e.enrollment_id";

                var enrollments = new List<dynamic>();

                using (var cmd = new NpgsqlCommand(enrollmentQuery, conn))
                {
                    cmd.Parameters.AddWithValue("studentId", studentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrollments.Add(new
                            {
                                EnrollmentId = reader.GetInt32(reader.GetOrdinal("enrollment_id")),
                                Status = reader.GetString(reader.GetOrdinal("enrollment_status")),
                                CourseName = reader.GetString(reader.GetOrdinal("course_name")),
                                YearLevel = reader.GetInt32(reader.GetOrdinal("enrollment_yr_level")),
                                Semester = reader.GetInt32(reader.GetOrdinal("enrollment_semester"))
                            });
                        }
                    }
                }

                if (enrollments.Count == 0)
                {
                    return Json(new
                    {
                        status = "Not Enrolled",
                        message = "You are not currently enrolled in any courses."
                    }, JsonRequestBehavior.AllowGet);
                }

                // Get grades for each enrollment, grouped by semester
                foreach (var enrollment in enrollments)
                {
                    string semesterKey = enrollment.Semester == 1 ? "1st Semester" : "2nd Semester";

                    if (!gradesData.ContainsKey(semesterKey))
                    {
                        gradesData[semesterKey] = new List<object>();
                    }

                    string gradesQuery = @"
                SELECT s.subject_code, s.subject_title, g.final_grade, g.grade_remarks,
                       s.year_level, s.units
                FROM grade g
                JOIN subject s ON g.subject_id = s.subject_id
                WHERE g.enrollment_id = @enrollmentId
                ORDER BY s.subject_code";

                    using (var cmd = new NpgsqlCommand(gradesQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", enrollment.EnrollmentId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                gradesData[semesterKey].Add(new
                                {
                                    SubjectCode = reader.GetString(reader.GetOrdinal("subject_code")),
                                    SubjectTitle = reader.GetString(reader.GetOrdinal("subject_title")),
                                    FinalGrade = reader.IsDBNull(reader.GetOrdinal("final_grade")) ?
                                        null : (double?)reader.GetDouble(reader.GetOrdinal("final_grade")),
                                    GradeRemarks = reader.IsDBNull(reader.GetOrdinal("grade_remarks")) ?
                                        "" : reader.GetString(reader.GetOrdinal("grade_remarks")),
                                    YearLevel = reader.GetInt32(reader.GetOrdinal("year_level")),
                                    Units = reader.GetInt32(reader.GetOrdinal("units"))
                                });
                            }
                        }
                    }
                }

                return Json(new
                {
                    status = enrollments[0].Status, // Use status from latest enrollment
                    course = enrollments[0].CourseName,
                    gradesBySemester = gradesData
                }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}