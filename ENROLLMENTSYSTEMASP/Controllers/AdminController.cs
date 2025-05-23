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
                    var sql = @"INSERT INTO schedule 
                        (schedule_day, schedule_time_start, schedule_time_end, curriculum_id, professor_id) 
                        VALUES (@day, @timeStart, @timeEnd, @curriculumId, @professorId)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@day", dto.Day);
                        cmd.Parameters.AddWithValue("@timeStart", TimeSpan.Parse(dto.TimeStart));
                        cmd.Parameters.AddWithValue("@timeEnd", TimeSpan.Parse(dto.TimeEnd));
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



    }
}
