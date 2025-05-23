using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Npgsql;

namespace ENROLLMENTSYSTEMASP.Controllers
{
    public class AdminController : Controller
    {
        public ActionResult Admin()
        {
            ViewBag.Colleges = GetColleges();
            ViewBag.Professors = GetProfessors();
            ViewBag.Courses = GetCourses();
            ViewBag.Subjects = GetSubjects(); // for prerequisite dropdown

            return View();
        }

        public class College
        {
            public int COLLEGE_ID { get; set; }
            public string COLLEGE_NAME { get; set; }
        }
        [HttpPost]
        public ActionResult AddCollege(string collegeName)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            if (string.IsNullOrWhiteSpace(collegeName))
            {
                TempData["Error"] = "College name is required.";
                return RedirectToAction("Admin");
            }

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("INSERT INTO college (college_name) VALUES (@name)", conn))
                {
                    cmd.Parameters.AddWithValue("name", collegeName);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Success"] = "College added successfully!";
            return RedirectToAction("Admin");
        }

        public class Professor
        {
            public int PROFESSOR_ID { get; set; }
            public string PROFESSOR_FNAME { get; set; }
            public string PROFESSOR_LNAME { get; set; }
        }

        private List<Professor> GetProfessors()
        {
            var list = new List<Professor>();
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT PROFESSOR_ID, PROFESSOR_FNAME, PROFESSOR_LNAME FROM PROFESSOR ORDER BY PROFESSOR_LNAME", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Professor
                        {
                            PROFESSOR_ID = reader.GetInt32(0),
                            PROFESSOR_FNAME = reader.GetString(1),
                            PROFESSOR_LNAME = reader.GetString(2)
                        });
                    }
                }
            }

            return list;
        }

        public class Course
        {
            public int COURSE_ID { get; set; }
            public string COURSE_NAME { get; set; }
        }
        private List<Course> GetCourses()
        {
            var list = new List<Course>();
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT COURSE_ID, COURSE_NAME FROM COURSE ORDER BY COURSE_NAME", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Course
                        {
                            COURSE_ID = reader.GetInt32(0),
                            COURSE_NAME = reader.GetString(1)
                        });
                    }
                }
            }

            return list;
        }


        public class Subject
        {
            public int SUBJECT_ID { get; set; }
            public string SUBJECT_TITLE { get; set; }
        }
        private List<Subject> GetSubjects()
        {
            var list = new List<Subject>();
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT SUBJECT_ID, SUBJECT_TITLE FROM SUBJECT ORDER BY SUBJECT_TITLE", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Subject
                        {
                            SUBJECT_ID = reader.GetInt32(0),
                            SUBJECT_TITLE = reader.GetString(1)
                        });
                    }
                }
            }

            return list;
        }

        [HttpPost]
        public ActionResult AddCourse(string courseName, int collegeId)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "INSERT INTO COURSE (COURSE_NAME, COLLEGE_ID) VALUES (@name, @collegeId)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("name", courseName);
                    cmd.Parameters.AddWithValue("collegeId", collegeId);
                    cmd.ExecuteNonQuery();
                }
            }
            // After insert, reload the Admin view with updated college list
            ViewBag.Colleges = GetColleges();
            return View("Admin");
        }

        private List<College> GetColleges()
        {
            var colleges = new List<College>();
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT COLLEGE_ID, COLLEGE_NAME FROM COLLEGE ORDER BY COLLEGE_NAME";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        colleges.Add(new College
                        {
                            COLLEGE_ID = reader.GetInt32(0),
                            COLLEGE_NAME = reader.GetString(1)
                        });
                    }
                }
            }
            return colleges;
        }


        [HttpPost]
        public ActionResult AddProfessor(string professorFname, string professorMname, string professorLname, string professorRoom)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = @"INSERT INTO PROFESSOR 
                       (PROFESSOR_FNAME, PROFESSOR_MNAME, PROFESSOR_LNAME, PROFESSOR_ROOM) 
                       VALUES (@fname, @mname, @lname, @room)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("fname", professorFname);
                    cmd.Parameters.AddWithValue("mname", string.IsNullOrEmpty(professorMname) ? (object)DBNull.Value : professorMname);
                    cmd.Parameters.AddWithValue("lname", professorLname);
                    cmd.Parameters.AddWithValue("room", professorRoom);
                    cmd.ExecuteNonQuery();
                }
            }

            // Optionally redirect or reload admin view
            return RedirectToAction("Admin");
        }

        [HttpPost]
        public ActionResult AddSubject(
            string subjectCode,
            string subjectTitle,
            int units,
            int lecHours,
            int labHours,          // new parameter
            int yearLevel,
            int semester,
            int professorId,
            int courseId,
            int[] prerequisiteIds)  // Accept multiple prerequisite IDs
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            int subjectId;

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();


                // Updated SQL to include lab hours
                string insertSubjectSql = @"
            INSERT INTO SUBJECT (SUBJECT_CODE, SUBJECT_TITLE, UNITS, LEC_HOURS, LAB_HOURS, YEAR_LEVEL, SEMESTER, PROFESSOR_ID, COURSE_ID)
            VALUES (@code, @title, @units, @lec, @lab, @year, @sem, @prof, @course)
            RETURNING SUBJECT_ID;
        ";

                using (var cmd = new NpgsqlCommand(insertSubjectSql, conn))
                {
                    cmd.Parameters.AddWithValue("code", subjectCode);
                    cmd.Parameters.AddWithValue("title", subjectTitle);
                    cmd.Parameters.AddWithValue("units", units);
                    cmd.Parameters.AddWithValue("lec", lecHours);
                    cmd.Parameters.AddWithValue("lab", labHours);          // new param
                    cmd.Parameters.AddWithValue("year", yearLevel);
                    cmd.Parameters.AddWithValue("sem", semester);
                    cmd.Parameters.AddWithValue("prof", professorId);
                    cmd.Parameters.AddWithValue("course", courseId);

                    subjectId = (int)cmd.ExecuteScalar();
                }

                // Insert prerequisites if any (no changes here)
                if (prerequisiteIds != null && prerequisiteIds.Length > 0)
                {
                    string insertPrereqSql = @"
                INSERT INTO PREREQUISITE (SUBJECT_ID, PREREQUISITE_ID)
                VALUES (@subjectId, @prereqId);
            ";

                    foreach (var prereqId in prerequisiteIds)
                    {
                        using (var cmd = new NpgsqlCommand(insertPrereqSql, conn))
                        {
                            cmd.Parameters.AddWithValue("subjectId", subjectId);
                            cmd.Parameters.AddWithValue("prereqId", prereqId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            return RedirectToAction("Admin");
        }

        [HttpPost]
        public ActionResult AddSchedule(int subjectId, string day, TimeSpan startTime, TimeSpan endTime)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string insertSql = @"
            INSERT INTO schedule (schedule_day, schedule_time_start, schedule_time_end, subject_id)
            VALUES (@day, @start, @end, @subjectId);
        ";

                using (var cmd = new NpgsqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("day", day);
                    cmd.Parameters.AddWithValue("start", startTime);
                    cmd.Parameters.AddWithValue("end", endTime);
                    cmd.Parameters.AddWithValue("subjectId", subjectId);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Admin");
        }

        [HttpGet]
        public JsonResult GetPendingEnrollments()
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            var pendingEnrollments = new List<object>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string query = @"
        SELECT 
            e.enrollment_id,
            st.student_id,
            st.student_fname || ' ' || st.student_lname AS student_name,
            c.course_name,
            e.enrollment_yr_level,
            e.enrollment_semester,
            e.enrollment_status,
            json_agg(
                json_build_object(
                    'subject_code', COALESCE(s.subject_code, ''),
                    'subject_title', COALESCE(s.subject_title, ''),
                    'units', COALESCE(s.units, 0),
                    'schedule_day', COALESCE(sch.schedule_day, ''),
                    'schedule_start', COALESCE(sch.schedule_time_start::text, ''),
                    'schedule_end', COALESCE(sch.schedule_time_end::text, ''),
                    'professor_name', COALESCE(p.professor_fname || ' ' || p.professor_lname, ''),
                    'professor_room', COALESCE(p.professor_room, '')
                )
            ) AS subjects
        FROM enrollment e
        JOIN student st ON e.student_id = st.student_id
        JOIN course c ON e.course_id = c.course_id
        LEFT JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
        LEFT JOIN subject s ON es.subject_id = s.subject_id
        LEFT JOIN schedule sch ON es.schedule_id = sch.schedule_id
        LEFT JOIN professor p ON s.professor_id = p.professor_id
        WHERE e.enrollment_status = 'Not Enrolled'
        GROUP BY 
            e.enrollment_id,
            st.student_id,
            st.student_fname,
            st.student_lname,
            c.course_name,
            e.enrollment_yr_level,
            e.enrollment_semester,
            e.enrollment_status
        ORDER BY e.enrollment_id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var subjectsJson = reader.GetString(reader.GetOrdinal("subjects"));
                            var subjects = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(subjectsJson);

                            pendingEnrollments.Add(new
                            {
                                EnrollmentId = reader.GetInt32(reader.GetOrdinal("enrollment_id")),
                                StudentId = reader.GetInt32(reader.GetOrdinal("student_id")),
                                StudentName = reader.GetString(reader.GetOrdinal("student_name")),
                                CourseName = reader.GetString(reader.GetOrdinal("course_name")),
                                YearLevel = reader.GetInt32(reader.GetOrdinal("enrollment_yr_level")),
                                Semester = reader.GetInt32(reader.GetOrdinal("enrollment_semester")),
                                Status = reader.GetString(reader.GetOrdinal("enrollment_status")),
                                Subjects = subjects
                            });
                        }
                    }
                }
            }

            return Json(pendingEnrollments, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ApproveEnrollment(int enrollmentId)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string updateSql = "UPDATE enrollment SET enrollment_status = 'Enrolled' WHERE enrollment_id = @enrollmentId";
                    using (var cmd = new NpgsqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true, message = "Enrollment approved successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public JsonResult GetEnrolledStudents(string searchTerm = "")
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            var enrolledStudents = new List<object>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string query = @"
            SELECT 
                e.enrollment_id,
                s.student_id,
                s.student_fname || ' ' || s.student_lname AS student_name,
                c.course_name,
                e.enrollment_yr_level,
                e.enrollment_semester
            FROM enrollment e
            JOIN student s ON e.student_id = s.student_id
            JOIN course c ON e.course_id = c.course_id
            WHERE e.enrollment_status = 'Enrolled'
            AND (LOWER(s.student_fname) LIKE LOWER(@searchTerm) OR 
                 LOWER(s.student_lname) LIKE LOWER(@searchTerm) OR
                 @searchTerm = '')
            ORDER BY s.student_lname, s.student_fname";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("searchTerm", $"%{searchTerm}%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrolledStudents.Add(new
                            {
                                EnrollmentId = reader.GetInt32(reader.GetOrdinal("enrollment_id")),
                                StudentId = reader.GetInt32(reader.GetOrdinal("student_id")),
                                StudentName = reader.GetString(reader.GetOrdinal("student_name")),
                                CourseName = reader.GetString(reader.GetOrdinal("course_name")),
                                YearLevel = reader.GetInt32(reader.GetOrdinal("enrollment_yr_level")),
                                Semester = reader.GetInt32(reader.GetOrdinal("enrollment_semester"))
                            });
                        }
                    }
                }
            }

            return Json(enrolledStudents, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetStudentSubjects(int enrollmentId)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";
            var studentSubjects = new List<object>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string query = @"
            SELECT 
                s.subject_id,
                s.subject_code,
                s.subject_title,
                s.units,
                p.professor_fname || ' ' || p.professor_lname AS professor_name,
                sch.schedule_day,
                sch.schedule_time_start::text AS start_time,
                sch.schedule_time_end::text AS end_time,
                COALESCE(g.final_grade, 0) AS grade,
                COALESCE(g.grade_remarks, 'Not Graded') AS remarks
            FROM enrollment_subject es
            JOIN subject s ON es.subject_id = s.subject_id
            JOIN professor p ON s.professor_id = p.professor_id
            LEFT JOIN schedule sch ON es.schedule_id = sch.schedule_id
            LEFT JOIN grade g ON es.enrollment_id = g.enrollment_id AND es.subject_id = g.subject_id
            WHERE es.enrollment_id = @enrollmentId";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            studentSubjects.Add(new
                            {
                                SubjectId = reader.GetInt32(reader.GetOrdinal("subject_id")),
                                SubjectCode = reader.GetString(reader.GetOrdinal("subject_code")),
                                SubjectTitle = reader.GetString(reader.GetOrdinal("subject_title")),
                                Units = reader.GetInt32(reader.GetOrdinal("units")),
                                Professor = reader.GetString(reader.GetOrdinal("professor_name")),
                                Schedule = $"{reader.GetString(reader.GetOrdinal("schedule_day"))} {reader.GetString(reader.GetOrdinal("start_time"))}-{reader.GetString(reader.GetOrdinal("end_time"))}",
                                Grade = reader.GetDecimal(reader.GetOrdinal("grade")),
                                Remarks = reader.GetString(reader.GetOrdinal("remarks"))
                            });
                        }
                    }
                }
            }

            return Json(studentSubjects, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveGrades(int enrollmentId, List<GradeUpdate> grades)
        {
            string connString = "Host=localhost;Port=5432;Database=enrollmentASP;Username=postgres;Password=123";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    foreach (var grade in grades)
                    {
                        // Check if grade already exists
                        string checkSql = "SELECT COUNT(*) FROM grade WHERE enrollment_id = @enrollmentId AND subject_id = @subjectId";
                        int count;

                        using (var checkCmd = new NpgsqlCommand(checkSql, conn))
                        {
                            checkCmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                            checkCmd.Parameters.AddWithValue("subjectId", grade.SubjectId);
                            count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        }

                        if (count > 0)
                        {
                            // Update existing grade
                            string updateSql = @"
                        UPDATE grade 
                        SET final_grade = @grade, 
                            grade_remarks = @remarks
                        WHERE enrollment_id = @enrollmentId 
                        AND subject_id = @subjectId";

                            using (var updateCmd = new NpgsqlCommand(updateSql, conn))
                            {
                                updateCmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                updateCmd.Parameters.AddWithValue("subjectId", grade.SubjectId);
                                updateCmd.Parameters.AddWithValue("grade", grade.Grade);
                                updateCmd.Parameters.AddWithValue("remarks", GetGradeRemarks(grade.Grade));
                                updateCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Insert new grade
                            string insertSql = @"
                        INSERT INTO grade 
                        (enrollment_id, subject_id, final_grade, grade_remarks)
                        VALUES (@enrollmentId, @subjectId, @grade, @remarks)";

                            using (var insertCmd = new NpgsqlCommand(insertSql, conn))
                            {
                                insertCmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                insertCmd.Parameters.AddWithValue("subjectId", grade.SubjectId);
                                insertCmd.Parameters.AddWithValue("grade", grade.Grade);
                                insertCmd.Parameters.AddWithValue("remarks", GetGradeRemarks(grade.Grade));
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                return Json(new { success = true, message = "Grades saved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private string GetGradeRemarks(decimal grade)
        {
            if (grade >= 1.0m && grade <= 3.0m) return "Passed";
            return "Failed";
        }

        public class GradeUpdate
        {
            public int SubjectId { get; set; }
            public decimal Grade { get; set; }
        }



    }
}