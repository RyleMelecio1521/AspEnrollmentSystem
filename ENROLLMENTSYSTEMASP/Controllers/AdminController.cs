using System.Web.Mvc;
using Npgsql;
using System.Collections.Generic;
using System;
using System.Linq;

namespace ENROLLMENTSYSTEMASP.Controllers
{
    public class AdminController : Controller
    {
        public string connString = "Host=localhost;Port=5432;Database=FinalEnrollmentSystem;Username=postgres;Password=123";

        public ActionResult Admin()
        {
            return View();
        }

        public class College
        {
            public int CollegeId { get; set; }
            public string CollegeName { get; set; }
        }



        [HttpPost]
        public ActionResult AddCollege(string collegeName)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                // Use lowercase table and column names with no quotes
                var sql = "INSERT INTO college (college_name) VALUES (@name)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", collegeName);
                    cmd.ExecuteNonQuery();
                }
            }

            return Json(new { success = true, message = "College added successfully!" });
        }

        public class Course
        {
            public int CourseId { get; set; }
            public string CourseName { get; set; }
            public int CollegeId { get; set; }
            public string CollegeName { get; set; }
        }

        [HttpGet]
        public JsonResult GetColleges()
        {
            var colleges = new List<College>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT college_id, college_name FROM college", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        colleges.Add(new College
                        {
                            CollegeId = reader.GetInt32(0),
                            CollegeName = reader.GetString(1)
                        });
                    }
                }
            }

            return Json(colleges, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddCourse(string courseName, int collegeId)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("INSERT INTO course (course_name, college_id) VALUES (@name, @collegeId)", conn))
                {
                    cmd.Parameters.AddWithValue("@name", courseName);
                    cmd.Parameters.AddWithValue("@collegeId", collegeId);
                    cmd.ExecuteNonQuery();
                }
            }

            return Json(new { success = true, message = "Course added successfully!" });
        }

        [HttpGet]
        public JsonResult GetCourses()
        {
            try
            {
                var courses = new List<Course>();

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = @"SELECT c.course_id, c.course_name, co.college_name 
                           FROM course c 
                           JOIN college co ON c.college_id = co.college_id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            courses.Add(new Course
                            {
                                CourseId = reader.GetInt32(0),
                                CourseName = reader.GetString(1),
                                CollegeName = reader.GetString(2)
                            });
                        }
                    }
                }

                return Json(courses, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the exception here if needed
                Response.StatusCode = 500; // Internal server error
                return Json(new { success = false, message = "Failed to load courses.", error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public class Professor
        {
            public int ProfessorId { get; set; }
            public string ProfessorFname { get; set; }
            public string ProfessorLname { get; set; }
            public string ProfessorMname { get; set; }
            public string ProfessorRoom { get; set; }
        }

        [HttpPost]
        public ActionResult AddProfessor(string fname, string lname, string mname, string room)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                var sql = "INSERT INTO professor (professor_fname, professor_lname, professor_mname, professor_room) VALUES (@fname, @lname, @mname, @room)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@fname", fname);
                    cmd.Parameters.AddWithValue("@lname", lname);
                    cmd.Parameters.AddWithValue("@mname", string.IsNullOrEmpty(mname) ? (object)DBNull.Value : mname);
                    cmd.Parameters.AddWithValue("@room", room);
                    cmd.ExecuteNonQuery();
                }
            }
            return Json(new { success = true, message = "Professor added successfully!" });
        }


        [HttpGet]
        public JsonResult GetProfessors()
        {
            var professors = new List<Professor>();

            using (var conn = new Npgsql.NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new Npgsql.NpgsqlCommand("SELECT professor_id, professor_fname, professor_lname, professor_mname, professor_room FROM professor", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        professors.Add(new Professor
                        {
                            ProfessorId = reader.GetInt32(0),
                            ProfessorFname = reader.GetString(1),
                            ProfessorLname = reader.GetString(2),
                            ProfessorMname = reader.IsDBNull(3) ? null : reader.GetString(3),
                            ProfessorRoom = reader.GetString(4)
                        });
                    }
                }
            }

            return Json(professors, JsonRequestBehavior.AllowGet);
        }

        public class Subject
        {
            public int SubjectId { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
        }

        [HttpGet]
        public JsonResult GetSubjects()
        {
            var subjects = new List<Subject>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                var cmd = new NpgsqlCommand("SELECT subject_id, subject_code, subject_title FROM subject", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        subjects.Add(new Subject
                        {
                            SubjectId = reader.GetInt32(0),
                            SubjectCode = reader.GetString(1),
                            SubjectTitle = reader.GetString(2)
                        });
                    }
                }
            }

            return Json(subjects, JsonRequestBehavior.AllowGet);
        }

        public class SubjectDto
        {
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public int Units { get; set; }
            public int LecHours { get; set; }
            public int LabHours { get; set; }
            public List<int> Prerequisites { get; set; }
        }

        [HttpPost]
        public JsonResult AddSubject(SubjectDto dto)
        {
            int subjectId;

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Check for duplicate subject_code or subject_title
                        var checkSql = "SELECT COUNT(*) FROM subject WHERE subject_code = @code OR subject_title = @title";
                        using (var checkCmd = new NpgsqlCommand(checkSql, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@code", dto.SubjectCode);
                            checkCmd.Parameters.AddWithValue("@title", dto.SubjectTitle);
                            var count = (long)checkCmd.ExecuteScalar(); // COUNT(*) returns long

                            if (count > 0)
                            {
                                return Json(new { success = false, message = "Subject code or title already exists." });
                            }
                        }

                        // Insert subject
                        var insertSql = "INSERT INTO subject (subject_code, subject_title, units, lec_hours, lab_hours) VALUES (@code, @title, @units, @lec, @lab) RETURNING subject_id";
                        using (var cmd = new NpgsqlCommand(insertSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@code", dto.SubjectCode);
                            cmd.Parameters.AddWithValue("@title", dto.SubjectTitle);
                            cmd.Parameters.AddWithValue("@units", dto.Units);
                            cmd.Parameters.AddWithValue("@lec", dto.LecHours);
                            cmd.Parameters.AddWithValue("@lab", dto.LabHours);

                            subjectId = (int)cmd.ExecuteScalar();
                        }

                        // Insert prerequisites if any
                        if (dto.Prerequisites != null && dto.Prerequisites.Count > 0)
                        {
                            foreach (var prereqId in dto.Prerequisites)
                            {
                                var prereqSql = "INSERT INTO prerequisite (subject_id, prerequisite_id) VALUES (@subjectId, @prereqId)";
                                using (var cmd = new NpgsqlCommand(prereqSql, conn))
                                {
                                    cmd.Parameters.AddWithValue("@subjectId", subjectId);
                                    cmd.Parameters.AddWithValue("@prereqId", prereqId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        return Json(new { success = false, message = $"Error: {ex.Message}" });
                    }
                }
            }

            return Json(new { success = true, message = "Subject added successfully!" });
        }

        public class CurriculumDto
        {
            public int YearLevel { get; set; }
            public int Semester { get; set; }
            public int CourseId { get; set; }
            public int SubjectId { get; set; }
        }

        [HttpPost]
        public JsonResult AddCurriculum(CurriculumDto dto)
        {
            if (dto == null)
                return Json(new { success = false, message = "Invalid data." });

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string checkSql = @"SELECT COUNT(*) FROM curriculum 
                                WHERE course_id = @courseId AND subject_id = @subjectId 
                                AND year_level = @yearLevel AND semester = @semester";

                    using (var checkCmd = new NpgsqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@courseId", dto.CourseId);
                        checkCmd.Parameters.AddWithValue("@subjectId", dto.SubjectId);
                        checkCmd.Parameters.AddWithValue("@yearLevel", dto.YearLevel);
                        checkCmd.Parameters.AddWithValue("@semester", dto.Semester);

                        var count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                            return Json(new { success = false, message = "Curriculum subject already exists." });
                    }

                    // Insert new curriculum subject
                    var sql = @"INSERT INTO curriculum (year_level, semester, course_id, subject_id) 
                        VALUES (@year, @sem, @course, @subject)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@year", dto.YearLevel);
                        cmd.Parameters.AddWithValue("@sem", dto.Semester);
                        cmd.Parameters.AddWithValue("@course", dto.CourseId);
                        cmd.Parameters.AddWithValue("@subject", dto.SubjectId);
                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true, message = "Curriculum subject added successfully!" });
            }
            catch (Exception ex)
            {
                // Log ex.Message somewhere if needed
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }


        [HttpGet]
        public JsonResult GetCurriculumGroupedByCourse(int courseId)
        {
            var curriculumData = new List<dynamic>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = @"
            SELECT c.year_level, c.semester,
                   s.subject_code, s.subject_title, s.units, s.lec_hours, s.lab_hours,
                   ARRAY_REMOVE(ARRAY_AGG(prereq_sub.subject_code), NULL) AS prerequisites
            FROM curriculum c
            INNER JOIN subject s ON c.subject_id = s.subject_id
            LEFT JOIN prerequisite p ON s.subject_id = p.subject_id
            LEFT JOIN subject prereq_sub ON p.prerequisite_id = prereq_sub.subject_id
            WHERE c.course_id = @courseId
            GROUP BY c.year_level, c.semester, s.subject_id, s.subject_code, s.subject_title, s.units, s.lec_hours, s.lab_hours
            ORDER BY c.year_level, c.semester, s.subject_code
        ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@courseId", courseId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            curriculumData.Add(new
                            {
                                YearLevel = reader.GetInt32(0),
                                Semester = reader.GetInt32(1),
                                SubjectCode = reader.GetString(2),
                                SubjectTitle = reader.GetString(3),
                                Units = reader.GetInt32(4),
                                LecHours = reader.GetInt32(5),
                                LabHours = reader.GetInt32(6),
                                Prerequisites = reader.IsDBNull(7) ? new List<string>() : ((string[])reader[7]).ToList()
                            });
                        }
                    }
                }
            }

            // Group by year_level and semester for the JS side
            var grouped = curriculumData
                .GroupBy(x => new { x.YearLevel, x.Semester })
                .Select(g => new
                {
                    year_level = g.Key.YearLevel,
                    semester = g.Key.Semester,
                    subjects = g.Select(s => new {
                        subject_code = s.SubjectCode,
                        subject_title = s.SubjectTitle,
                        units = s.Units,
                        lec_hours = s.LecHours,
                        lab_hours = s.LabHours,
                        prerequisites = s.Prerequisites
                    }).ToList()
                })
                .OrderBy(g => g.year_level)
                .ThenBy(g => g.semester)
                .ToList();

            return Json(grouped, JsonRequestBehavior.AllowGet);
        }


        // Add these classes to your AdminController
        public class ScheduleDto
        {
            public string Day { get; set; }
            public string TimeStart { get; set; }
            public string TimeEnd { get; set; }
            public int CurriculumId { get; set; }
            public int ProfessorId { get; set; }
        }

        public class CurriculumWithSubject
        {
            public int CurriculumId { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
        }

        // Add these methods to your AdminController
        [HttpGet]
        public JsonResult GetCurriculumsWithSubjects()
        {
            var curriculums = new List<CurriculumWithSubject>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                var sql = @"SELECT c.curriculum_id, s.subject_code, s.subject_title 
                    FROM curriculum c
                    JOIN subject s ON c.subject_id = s.subject_id
                    ORDER BY s.subject_code";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        curriculums.Add(new CurriculumWithSubject
                        {
                            CurriculumId = reader.GetInt32(0),
                            SubjectCode = reader.GetString(1),
                            SubjectTitle = reader.GetString(2)
                        });
                    }
                }
            }

            return Json(curriculums, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult AddSchedule(ScheduleDto dto)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // First, get the subject's total required hours
                    var getHoursSql = @"
                SELECT s.lec_hours, s.lab_hours 
                FROM curriculum c
                JOIN subject s ON c.subject_id = s.subject_id
                WHERE c.curriculum_id = @curriculumId";

                    int lecHours = 0;
                    int labHours = 0;

                    using (var cmd = new NpgsqlCommand(getHoursSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@curriculumId", dto.CurriculumId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lecHours = reader.GetInt32(0);
                                labHours = reader.GetInt32(1);
                            }
                            else
                            {
                                return Json(new { success = false, message = "Curriculum not found." });
                            }
                        }
                    }

                    int totalRequiredHours = lecHours + labHours;

                    // Calculate the duration being scheduled
                    TimeSpan startTime = TimeSpan.Parse(dto.TimeStart);
                    TimeSpan endTime = TimeSpan.Parse(dto.TimeEnd);
                    TimeSpan duration = endTime - startTime;

                    // Convert to total hours (including fractions)
                    double scheduledHours = duration.TotalHours;

                    // Check if scheduled hours match required hours (with 0.1 hour tolerance)
                    if (Math.Abs(scheduledHours - totalRequiredHours) > 0.1)
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"Scheduled hours ({scheduledHours} hours) do not match subject requirements ({totalRequiredHours} hours). " +
                                      $"Subject requires {lecHours} lecture hours and {labHours} lab hours."
                        });
                    }

                    // Check for overlapping schedules for the professor
                    var overlapCheckSql = @"
                SELECT COUNT(*) 
                FROM schedule s
                WHERE s.professor_id = @professorId
                AND s.schedule_day = @day
                AND (
                    (s.schedule_time_start <= @timeStart AND s.schedule_time_end > @timeStart) OR
                    (s.schedule_time_start < @timeEnd AND s.schedule_time_end >= @timeEnd) OR
                    (s.schedule_time_start >= @timeStart AND s.schedule_time_end <= @timeEnd)
                )";

                    using (var cmd = new NpgsqlCommand(overlapCheckSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@professorId", dto.ProfessorId);
                        cmd.Parameters.AddWithValue("@day", dto.Day);
                        cmd.Parameters.AddWithValue("@timeStart", startTime);
                        cmd.Parameters.AddWithValue("@timeEnd", endTime);

                        long overlapCount = (long)cmd.ExecuteScalar();
                        if (overlapCount > 0)
                        {
                            return Json(new
                            {
                                success = false,
                                message = "Professor already has a schedule that overlaps with this time slot."
                            });
                        }
                    }

                    // If all checks pass, insert the schedule
                    var insertSql = @"INSERT INTO schedule 
                (schedule_day, schedule_time_start, schedule_time_end, curriculum_id, professor_id) 
                VALUES (@day, @timeStart, @timeEnd, @curriculumId, @professorId)";

                    using (var cmd = new NpgsqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@day", dto.Day);
                        cmd.Parameters.AddWithValue("@timeStart", startTime);
                        cmd.Parameters.AddWithValue("@timeEnd", endTime);
                        cmd.Parameters.AddWithValue("@curriculumId", dto.CurriculumId);
                        cmd.Parameters.AddWithValue("@professorId", dto.ProfessorId);
                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true, message = "Schedule added successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error adding schedule: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetSchedules(int courseId, int yearLevel, int semester)
        {
            var schedules = new List<dynamic>();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                var sql = @"
            SELECT 
                s.schedule_id,
                s.schedule_day,
                TO_CHAR(s.schedule_time_start, 'HH24:MI') as time_start,
                TO_CHAR(s.schedule_time_end, 'HH24:MI') as time_end,
                sub.subject_code,
                sub.subject_title,
                p.professor_fname,
                p.professor_lname,
                p.professor_mname,
                p.professor_room
            FROM schedule s
            JOIN curriculum c ON s.curriculum_id = c.curriculum_id
            JOIN subject sub ON c.subject_id = sub.subject_id
            JOIN professor p ON s.professor_id = p.professor_id
            WHERE c.course_id = @courseId 
            AND c.year_level = @yearLevel 
            AND c.semester = @semester
            ORDER BY 
                CASE s.schedule_day 
                    WHEN 'Monday' THEN 1
                    WHEN 'Tuesday' THEN 2
                    WHEN 'Wednesday' THEN 3
                    WHEN 'Thursday' THEN 4
                    WHEN 'Friday' THEN 5
                    WHEN 'Saturday' THEN 6
                    WHEN 'Sunday' THEN 7
                END,
                s.schedule_time_start";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@courseId", courseId);
                    cmd.Parameters.AddWithValue("@yearLevel", yearLevel);
                    cmd.Parameters.AddWithValue("@semester", semester);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            schedules.Add(new
                            {
                                ScheduleId = reader.GetInt32(0),
                                Day = reader.GetString(1),
                                TimeStart = reader.GetString(2),
                                TimeEnd = reader.GetString(3),
                                SubjectCode = reader.GetString(4),
                                SubjectTitle = reader.GetString(5),
                                ProfessorFName = reader.GetString(6),
                                ProfessorLName = reader.GetString(7),
                                ProfessorMName = reader.IsDBNull(8) ? null : reader.GetString(8),
                                Room = reader.GetString(9)
                            });
                        }
                    }
                }
            }

            return Json(schedules, JsonRequestBehavior.AllowGet);
        }


        public class EnrollmentDto
        {
            public int EnrollmentId { get; set; }
            public int StudentId { get; set; }
            public string StudentName { get; set; }
            public string CourseName { get; set; }
            public int YearLevel { get; set; }
            public int Semester { get; set; }
            public string Status { get; set; }
            public DateTime EnrollmentDate { get; set; }
            public List<EnrollmentSubjectDto> Subjects { get; set; }
        }

        public class EnrollmentSubjectDto
        {
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public string Schedule { get; set; }
            public string Professor { get; set; }
        }

        [HttpGet]
        public JsonResult GetPendingEnrollments(int? courseId, int? studentId)
        {
            try
            {
                var enrollments = new List<EnrollmentDto>();

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // Base query to get enrollments
                    var sql = @"
                SELECT 
                    e.enrollment_id, 
                    e.student_id,
                    s.student_fname || ' ' || s.student_lname as student_name,
                    c.course_name,
                    e.enrollment_yr_level as year_level,
                    e.enrollment_semester as semester,
                    e.enrollment_status as status,
                    e.enrollment_date
                FROM enrollment e
                JOIN student s ON e.student_id = s.student_id
                JOIN course c ON (
                    SELECT course_id 
                    FROM enrollment_subject es
                    JOIN curriculum cu ON es.curriculum_id = cu.curriculum_id
                    WHERE es.enrollment_id = e.enrollment_id
                    LIMIT 1
                ) = c.course_id
                WHERE e.enrollment_status = 'Not Enrolled'";

                    // Add filters if provided
                    if (courseId.HasValue)
                    {
                        sql += " AND c.course_id = @courseId";
                    }
                    if (studentId.HasValue)
                    {
                        sql += " AND s.student_id = @studentId";
                    }

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        if (courseId.HasValue) cmd.Parameters.AddWithValue("@courseId", courseId.Value);
                        if (studentId.HasValue) cmd.Parameters.AddWithValue("@studentId", studentId.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                enrollments.Add(new EnrollmentDto
                                {
                                    EnrollmentId = reader.GetInt32(0),
                                    StudentId = reader.GetInt32(1),
                                    StudentName = reader.GetString(2),
                                    CourseName = reader.GetString(3),
                                    YearLevel = reader.GetInt32(4),
                                    Semester = reader.GetInt32(5),
                                    Status = reader.GetString(6),
                                    EnrollmentDate = reader.GetDateTime(7),
                                    Subjects = new List<EnrollmentSubjectDto>()
                                });
                            }
                        }
                    }

                    // Get subjects for each enrollment
                    foreach (var enrollment in enrollments)
                    {
                        var subjectSql = @"
                    SELECT 
                        sub.subject_code,
                        sub.subject_title,
                        sch.schedule_day || ' ' || 
                        TO_CHAR(sch.schedule_time_start, 'HH24:MI') || '-' || 
                        TO_CHAR(sch.schedule_time_end, 'HH24:MI') as schedule,
                        p.professor_fname || ' ' || p.professor_lname as professor
                    FROM enrollment_subject es
                    JOIN curriculum cu ON es.curriculum_id = cu.curriculum_id
                    JOIN subject sub ON cu.subject_id = sub.subject_id
                    JOIN schedule sch ON es.schedule_id = sch.schedule_id
                    JOIN professor p ON sch.professor_id = p.professor_id
                    WHERE es.enrollment_id = @enrollmentId";

                        using (var cmd = new NpgsqlCommand(subjectSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@enrollmentId", enrollment.EnrollmentId);

                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    enrollment.Subjects.Add(new EnrollmentSubjectDto
                                    {
                                        SubjectCode = reader.GetString(0),
                                        SubjectTitle = reader.GetString(1),
                                        Schedule = reader.GetString(2),
                                        Professor = reader.GetString(3)
                                    });
                                }
                            }
                        }
                    }
                }

                return Json(enrollments, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ApproveEnrollment(int enrollmentId)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE enrollment SET enrollment_status = 'Enrolled' WHERE enrollment_id = @enrollmentId",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                        cmd.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Enrollment approved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public class GradeDto
        {
            public int EnrollmentId { get; set; }
            public int StudentId { get; set; }
            public string StudentName { get; set; }
            public string CourseName { get; set; }
            public int YearLevel { get; set; }
            public int Semester { get; set; }
            public List<GradeSubjectDto> Subjects { get; set; }
        }

        public class GradeSubjectDto
        {
            public int CurriculumId { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public decimal? FinalGrade { get; set; }
            public string Remarks { get; set; }
        }

        [HttpGet]
        public JsonResult GetGrades(int? courseId, int? studentId)
        {
            try
            {
                var grades = new List<GradeDto>();

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // Base query to get enrollments with grades
                    var sql = @"
                SELECT 
                    e.enrollment_id, 
                    e.student_id,
                    s.student_fname || ' ' || s.student_lname as student_name,
                    c.course_name,
                    e.enrollment_yr_level as year_level,
                    e.enrollment_semester as semester
                FROM enrollment e
                JOIN student s ON e.student_id = s.student_id
                JOIN course c ON (
                    SELECT course_id 
                    FROM enrollment_subject es
                    JOIN curriculum cu ON es.curriculum_id = cu.curriculum_id
                    WHERE es.enrollment_id = e.enrollment_id
                    LIMIT 1
                ) = c.course_id
                WHERE e.enrollment_status = 'Enrolled'";

                    // Add filters if provided
                    if (courseId.HasValue)
                    {
                        sql += " AND c.course_id = @courseId";
                    }
                    if (studentId.HasValue)
                    {
                        sql += " AND s.student_id = @studentId";
                    }

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        if (courseId.HasValue) cmd.Parameters.AddWithValue("@courseId", courseId.Value);
                        if (studentId.HasValue) cmd.Parameters.AddWithValue("@studentId", studentId.Value);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                grades.Add(new GradeDto
                                {
                                    EnrollmentId = reader.GetInt32(0),
                                    StudentId = reader.GetInt32(1),
                                    StudentName = reader.GetString(2),
                                    CourseName = reader.GetString(3),
                                    YearLevel = reader.GetInt32(4),
                                    Semester = reader.GetInt32(5),
                                    Subjects = new List<GradeSubjectDto>()
                                });
                            }
                        }
                    }

                    // Get subjects and grades for each enrollment
                    foreach (var grade in grades)
                    {
                        var subjectSql = @"
                    SELECT 
                        cu.curriculum_id,
                        sub.subject_code,
                        sub.subject_title,
                        g.final_grade,
                        g.grade_remarks
                    FROM enrollment_subject es
                    JOIN curriculum cu ON es.curriculum_id = cu.curriculum_id
                    JOIN subject sub ON cu.subject_id = sub.subject_id
                    LEFT JOIN grade g ON g.enrollment_id = es.enrollment_id AND g.curriculum_id = cu.curriculum_id
                    WHERE es.enrollment_id = @enrollmentId";

                        using (var cmd = new NpgsqlCommand(subjectSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@enrollmentId", grade.EnrollmentId);

                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    grade.Subjects.Add(new GradeSubjectDto
                                    {
                                        CurriculumId = reader.GetInt32(0),
                                        SubjectCode = reader.GetString(1),
                                        SubjectTitle = reader.GetString(2),
                                        FinalGrade = reader.IsDBNull(3) ? (decimal?)null : reader.GetDecimal(3),
                                        Remarks = reader.IsDBNull(4) ? null : reader.GetString(4)
                                    });
                                }
                            }
                        }
                    }
                }

                return Json(grades, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SubmitGrades(int enrollmentId, List<GradeSubjectDto> grades)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    using (var trans = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (var grade in grades)
                            {
                                // Check if grade already exists
                                var checkSql = "SELECT COUNT(*) FROM grade WHERE enrollment_id = @enrollmentId AND curriculum_id = @curriculumId";
                                using (var checkCmd = new NpgsqlCommand(checkSql, conn, trans))
                                {
                                    checkCmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                                    checkCmd.Parameters.AddWithValue("@curriculumId", grade.CurriculumId);
                                    var count = (long)checkCmd.ExecuteScalar();

                                    if (count > 0)
                                    {
                                        // Update existing grade
                                        var updateSql = @"UPDATE grade SET 
                                    final_grade = @finalGrade,
                                    grade_remarks = @remarks
                                    WHERE enrollment_id = @enrollmentId AND curriculum_id = @curriculumId";

                                        using (var updateCmd = new NpgsqlCommand(updateSql, conn, trans))
                                        {
                                            updateCmd.Parameters.AddWithValue("@finalGrade", grade.FinalGrade);
                                            updateCmd.Parameters.AddWithValue("@remarks", GetGradeRemarks(grade.FinalGrade));
                                            updateCmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                                            updateCmd.Parameters.AddWithValue("@curriculumId", grade.CurriculumId);
                                            updateCmd.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        // Insert new grade
                                        var insertSql = @"INSERT INTO grade 
                                    (final_grade, enrollment_id, curriculum_id, grade_remarks)
                                    VALUES (@finalGrade, @enrollmentId, @curriculumId, @remarks)";

                                        using (var insertCmd = new NpgsqlCommand(insertSql, conn, trans))
                                        {
                                            insertCmd.Parameters.AddWithValue("@finalGrade", grade.FinalGrade);
                                            insertCmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                                            insertCmd.Parameters.AddWithValue("@curriculumId", grade.CurriculumId);
                                            insertCmd.Parameters.AddWithValue("@remarks", GetGradeRemarks(grade.FinalGrade));
                                            insertCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            trans.Commit();
                            return Json(new { success = true, message = "Grades submitted successfully!" });
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            return Json(new { success = false, message = "Error submitting grades: " + ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private string GetGradeRemarks(decimal? grade)
        {
            if (!grade.HasValue) return "Not Graded";
            return grade <= 3.0m ? "Passed" : "Failed";
        }




    }
}
