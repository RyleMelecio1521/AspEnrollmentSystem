using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Npgsql;
using System.IO;
using EnrollmentASP.Models;

namespace EnrollmentASP.Controllers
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

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }


        //LOGIN LOGIC
        [HttpPost]
        public ActionResult Login(int studentID, DateTime dob)
        {
            string connString = "Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = "SELECT * FROM student WHERE stud_id = @id AND dob = @dob";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", studentID);
                    cmd.Parameters.AddWithValue("dob", dob);



                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {


                            var student = new Student
                            {
                                StudId = (int)reader["stud_id"],
                                FirstName = reader["first_name"].ToString(),
                                LastName = reader["last_name"].ToString(),
                                MiddleName = reader["middle_name"]?.ToString(),
                                Dob = (DateTime)reader["dob"],
                                Contact = reader["contact"].ToString(),
                                Address = reader["address"].ToString(),
                                Email = reader["email"].ToString(),
                                Gender = reader["gender"].ToString(),
                                CategoryId = (int)reader["category_id"]
                            };

                            Session["Student"] = student;

                            if (student.StudId == 789 && student.Dob == new DateTime(2005, 3, 21))
                            {
                                return RedirectToAction("Admin", "Home"); // Redirects to Admin.cshtml
                            }


                            return RedirectToAction("Dashboard", "Home");
                        }
                        else
                        {
                            ViewBag.Error = "Invalid Student ID or Date of Birth.";
                            return View();
                        }
                    }
                }
            }
        }


        //DASHBOARD PASSED VALUES
        public ActionResult Dashboard()
        {
            var student = Session["Student"] as Student;
            if (student == null)
            {
                return RedirectToAction("Login");
            }

            string academicYear = "";
            string academicSemester = "";
            string enrollmentStatus = "Not enrolled";

            string connString = "Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123";
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand("SELECT academic_year, academic_semester FROM academic_year ORDER BY academic_year_id DESC LIMIT 1", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        academicYear = reader["academic_year"].ToString();
                        academicSemester = reader["academic_semester"].ToString();
                    }
                }

                using (var cmd = new NpgsqlCommand("SELECT enrollment_status FROM enrollment WHERE stud_id = @id ORDER BY enrollment_id DESC LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("id", student.StudId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() && reader["enrollment_status"] != DBNull.Value)
                        {
                            enrollmentStatus = reader["enrollment_status"].ToString();
                        }
                        else
                        {
                            enrollmentStatus = "Not enrolled"; // fallback default
                        }
                    }
                }
            }

            var model = new DashboardViewModel
            {
                Student = student,
                AcademicYear = academicYear,
                AcademicSemester = academicSemester,
                EnrollmentStatus = enrollmentStatus
            };

            return View(model);
        }





        public ActionResult Signup()
        {
            return View();
        }



        //SIGN UP DATA HANDLERS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Signup(
        string fname,
        string lname,
        string mname,
        string dob,
        string contact,
        string address,
        string email,
        string gender,
        string category)
        {
            TempData["SignupData"] = new Dictionary<string, string>
            {
                { "fname", fname },
                { "lname", lname },
                { "mname", mname },
                { "dob", dob },
                { "contact", contact },
                { "address", address },
                { "email", email },
                { "gender", gender },
                { "category", category }
            };

            if (!string.IsNullOrEmpty(category) && category.ToLower() == "regular")
            {
                return RedirectToAction("Freshman", "Home");
            }

            ViewBag.Message = "Failed to redirect. Category: " + category;
            return View();
        }


        public ActionResult Freshman()
        {
            return View();
        }

        //FRESHMAN DATA HANDLERS

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Freshman(
        string senior_high_school,
        string strand,
        string year_graduated,
        string gwa,
        HttpPostedFileBase report_card,
        HttpPostedFileBase good_moral_certificate)
        {
            var signupData = TempData["SignupData"] as Dictionary<string, string>;

            if (signupData == null)
            {
                ViewBag.Message = "Signup data missing. Please complete signup first.";
                return View();
            }

            string connString = "Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string insertStudentSql = @"
                    INSERT INTO student
                    (first_name, last_name, middle_name, dob, contact, address, email, gender, category_id)
                    VALUES
                    (@fname, @lname, @mname, @dob, @contact, @address, @email, @gender,
                        (SELECT category_id FROM category WHERE LOWER(category_name) = LOWER(@category) LIMIT 1))
                    RETURNING stud_id;";

                    int studentId;
                    using (var cmd = new NpgsqlCommand(insertStudentSql, conn))
                    {
                        cmd.Parameters.AddWithValue("fname", signupData["fname"]);
                        cmd.Parameters.AddWithValue("lname", signupData["lname"]);
                        cmd.Parameters.AddWithValue("mname", string.IsNullOrEmpty(signupData["mname"]) ? (object)DBNull.Value : signupData["mname"]);
                        cmd.Parameters.AddWithValue("dob", DateTime.Parse(signupData["dob"]));
                        cmd.Parameters.AddWithValue("contact", signupData["contact"]);
                        cmd.Parameters.AddWithValue("address", signupData["address"]);
                        cmd.Parameters.AddWithValue("email", signupData["email"]);
                        cmd.Parameters.AddWithValue("gender", signupData["gender"]);
                        cmd.Parameters.AddWithValue("category", signupData["category"]);

                        studentId = (int)cmd.ExecuteScalar();
                    }

                    string reportCardPath = null;
                    string goodMoralPath = null;

                    if (report_card != null)
                    {
                        string uploadDir = Server.MapPath("~/Uploads/");
                        string fileName = Path.GetFileName(report_card.FileName);
                        string fullPath = Path.Combine(uploadDir, fileName);
                        report_card.SaveAs(fullPath);
                        reportCardPath = "/Uploads/" + fileName;
                    }

                    if (good_moral_certificate != null)
                    {
                        string uploadDir = Server.MapPath("~/Uploads/");
                        string fileName = Path.GetFileName(good_moral_certificate.FileName);
                        string fullPath = Path.Combine(uploadDir, fileName);
                        good_moral_certificate.SaveAs(fullPath);
                        goodMoralPath = "/Uploads/" + fileName;
                    }

                    string insertAcadSql = @"
                    INSERT INTO academic_history
                    (school_name, year_graduated, strand, gwa, report_card, good_moral_certificate, stud_id)
                    VALUES (@school_name, @year_graduated, @strand, @gwa, @report_card, @good_moral_certificate, @stud_id);";

                    using (var cmd = new NpgsqlCommand(insertAcadSql, conn))
                    {
                        cmd.Parameters.AddWithValue("school_name", senior_high_school);
                        cmd.Parameters.AddWithValue("year_graduated", year_graduated);
                        cmd.Parameters.AddWithValue("strand", strand);
                        cmd.Parameters.AddWithValue("gwa", decimal.Parse(gwa));
                        cmd.Parameters.AddWithValue("report_card", reportCardPath ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("good_moral_certificate", goodMoralPath ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("stud_id", studentId);

                        cmd.ExecuteNonQuery();
                    }

                    TempData["student_id"] = studentId;
                    TempData["student"] = signupData;
                    return RedirectToAction("Success");

                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error saving data: " + ex.Message;
            }

            return View();
        }


        //SUCCESS DATAS
        public ActionResult Success()
        {
            var studentId = TempData["student_id"];
            var student = TempData["student"] as Dictionary<string, string>;

            if (studentId == null || student == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.StudentId = studentId;
            ViewBag.Student = student;

            return View();
        }

        public ActionResult TestDbConnection()
        {
            string message = "";
            // Put your PostgreSQL connection string here directly
            string connString = "Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SELECT version()", conn))
                    {
                        var version = cmd.ExecuteScalar().ToString();
                        message = "Connection successful! PostgreSQL version: " + version;
                    }
                }
            }
            catch (Exception ex)
            {
                message = "Connection failed: " + ex.Message;
            }

            ViewBag.Message = message;
            return View();
        }


        //GETTING THE AVAILABLE COURSES BY COLLEGE LOGIC
        public JsonResult GetCoursesByCollege(int collegeId)
        {
            try
            {
                var courses = new List<object>();

                if (collegeId <= 0)
                    return Json(courses, JsonRequestBehavior.AllowGet);

                string connString = "Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123";

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string query = @"
                SELECT course_id, course_name, college_id
                FROM course
                WHERE college_id = @collegeId
            ";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("collegeId", collegeId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                courses.Add(new
                                {
                                    course_id = reader.GetInt32(0),
                                    course_name = reader.GetString(1),
                                    College_id = reader.GetInt32(2)
                                });
                            }
                        }
                    }
                }

                return Json(courses, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }



        //GETTING THE STUDY LOAD
        public JsonResult GetStudyLoad(int yearLevel, string semester, int courseId)
        {
            var studyLoad = new List<object>();

            string connString = "Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = @"
            SELECT 
                s.subject_id, 
                s.subject_code, 
                s.subject_title, 
                s.units, 
                s.lec_hours, 
                s.lab_hours, 
                p.professor_room
            FROM subject s
            JOIN professor p ON s.professor_id = p.professor_id
            WHERE s.year_level = @yearLevel
              AND s.semester = @semester
              AND s.course_id = @courseId
        ";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("yearLevel", yearLevel);
                    cmd.Parameters.AddWithValue("semester", semester);
                    cmd.Parameters.AddWithValue("courseId", courseId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            studyLoad.Add(new
                            {
                                subject_id = reader.GetInt32(0),
                                subject_code = reader.GetString(1),
                                subject_title = reader.GetString(2),
                                units = reader.GetInt32(3),
                                lec_hours = reader.GetInt32(4),
                                lab_hours = reader.GetInt32(5),
                                professor_room = reader.GetString(6)
                            });
                        }
                    }
                }
            }

            return Json(studyLoad, JsonRequestBehavior.AllowGet);
        }



        //GETTING THE CUSTOMIZED STUDY LOAD
        public JsonResult GetCustomStudyLoad(int yearLevel, string semester, int courseId)
        {
            var customStudyLoad = new List<object>();

            string connString = "Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string querySubjects = @"
            SELECT 
                s.subject_id, 
                s.subject_code, 
                s.subject_title, 
                s.units, 
                s.lec_hours, 
                s.lab_hours
            FROM subject s
            WHERE s.year_level = @yearLevel
              AND s.semester = @semester
              AND s.course_id = @courseId";

                using (var cmdSubj = new NpgsqlCommand(querySubjects, conn))
                {
                    cmdSubj.Parameters.AddWithValue("yearLevel", yearLevel);
                    cmdSubj.Parameters.AddWithValue("semester", semester);
                    cmdSubj.Parameters.AddWithValue("courseId", courseId);

                    using (var readerSubj = cmdSubj.ExecuteReader())
                    {
                        var subjectList = new List<dynamic>();

                        while (readerSubj.Read())
                        {
                            subjectList.Add(new
                            {
                                subject_id = readerSubj.GetInt32(0),
                                subject_code = readerSubj.GetString(1),
                                subject_title = readerSubj.GetString(2),
                                units = readerSubj.GetInt32(3),
                                lec_hours = readerSubj.GetInt32(4),
                                lab_hours = readerSubj.GetInt32(5),
                            });
                        }

                        readerSubj.Close();

                        foreach (var subj in subjectList)
                        {
                            string querySchedules = @"
                        SELECT 
                            sch.schedule_id,
                            sch.schedule_day,
                            sch.start_time,
                            sch.end_time,
                            sec.section_name
                        FROM schedule sch
                        JOIN section sec ON sch.section_id = sec.section_id
                        WHERE sch.subject_id = @subjectId";

                            using (var cmdSched = new NpgsqlCommand(querySchedules, conn))
                            {
                                cmdSched.Parameters.AddWithValue("subjectId", (int)subj.subject_id);

                                using (var readerSched = cmdSched.ExecuteReader())
                                {
                                    var schedules = new List<object>();

                                    while (readerSched.Read())
                                    {
                                        schedules.Add(new
                                        {
                                            schedule_id = readerSched.GetInt32(0),
                                            schedule_day = readerSched.GetString(1),
                                            start_time = readerSched.GetTimeSpan(2).ToString(@"hh\:mm"),
                                            end_time = readerSched.GetTimeSpan(3).ToString(@"hh\:mm"),
                                            section_name = readerSched.GetString(4)
                                        });
                                    }

                                    customStudyLoad.Add(new
                                    {
                                        subject_id = subj.subject_id,
                                        subject_code = subj.subject_code,
                                        subject_title = subj.subject_title,
                                        units = subj.units,
                                        lec_hours = subj.lec_hours,
                                        lab_hours = subj.lab_hours,
                                        schedules = schedules
                                    });
                                }
                            }
                        }
                    }
                }
            }

            return Json(customStudyLoad, JsonRequestBehavior.AllowGet);
        }



        //ENROLLING THE STUDENT
        [HttpPost]
        public JsonResult EnrollStudent(EnrollmentRequest request)
        {
            if (request == null || request.StudyLoad == null || !request.StudyLoad.Any())
            {
                return Json(new { success = false, message = "Invalid enrollment data or no subjects selected." });
            }

            var yearLevelMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "1", "1st Year" },
                { "2", "2nd Year" },
                { "3", "3rd Year" },
                { "4", "4th Year" }
            };

            string yearLevelKey = request.YearLevel?.ToString();

            if (!yearLevelMap.TryGetValue(yearLevelKey, out string mappedYearLevel))
            {
                return Json(new { success = false, message = $"Invalid YearLevel value: {yearLevelKey}" });
            }

            request.YearLevel = mappedYearLevel;

            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    using (var trans = conn.BeginTransaction())
                    {
                        string checkExistingSql = @"
                    SELECT s.subject_code, s.subject_title
                    FROM enrollment e
                    JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
                    JOIN subject s ON es.subject_id = s.subject_id
                    WHERE e.stud_id = @studId
                    AND e.enrollment_yr_level = @yrLevel
                    AND e.enrollment_semester = @semester
                    AND es.subject_id IN (" + string.Join(",", request.StudyLoad.Select(s => s.subject_id)) + ")";

                        using (var cmd = new NpgsqlCommand(checkExistingSql, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("studId", request.StudentId);
                            cmd.Parameters.AddWithValue("yrLevel", request.YearLevel);
                            cmd.Parameters.AddWithValue("semester", request.Semester);

                            var duplicates = new List<string>();
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    duplicates.Add($"{reader["subject_code"]} - {reader["subject_title"]}");
                                }
                            }

                            if (duplicates.Any())
                            {
                                trans.Rollback();
                                return Json(new
                                {
                                    success = false,
                                    message = $"You are already enrolled in these subjects for {request.YearLevel}, {request.Semester}: " +
                                              string.Join(", ", duplicates)
                                });
                            }
                        }




                        // Helper local function to check prerequisites
                        bool HasPassedPrerequisites(int studId, int subjectId)
                        {
                            string prereqCheckSql = @"
                        SELECT prereq.prerequisite_id
                        FROM subject_prerequisite prereq
                        LEFT JOIN student_grade sg
                          ON sg.subject_id = prereq.prerequisite_id
                          AND sg.stud_id = @studId
                        WHERE prereq.subject_id = @subjectId
                          AND (sg.grade IS NULL OR sg.grade > 3.0); -- not passed
                    ";

                            using (var cmd = new NpgsqlCommand(prereqCheckSql, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("studId", studId);
                                cmd.Parameters.AddWithValue("subjectId", subjectId);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    bool notPassedPrereqExists = reader.HasRows;
                                    return !notPassedPrereqExists;
                                }
                            }
                        }

                        // Check college exists
                        string getCollegeIdQuery = "SELECT college_id FROM college WHERE college_id = @collegeId LIMIT 1;";
                        int collegeId;
                        using (var cmd = new NpgsqlCommand(getCollegeIdQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("collegeId", request.CollegeId);
                            var result = cmd.ExecuteScalar();
                            if (result == null)
                                throw new Exception("College ID not found: " + request.CollegeId);
                            collegeId = Convert.ToInt32(result);
                        }

                        // Insert enrollment record
                        string insertEnrollment = @"
                    INSERT INTO enrollment (
                        stud_id, 
                        college_id, 
                        enrollment_yr_level, 
                        enrollment_semester, 
                        enrollment_status, 
                        enrollment_date,
                        study_load_type
                    )
                    VALUES (
                        @studId, 
                        @collegeId, 
                        @yrLevel, 
                        @semester, 
                        'Not Enrolled', 
                        @date,
                        @studyLoadType
                    )
                    RETURNING enrollment_id;
                ";

                        int enrollmentId;
                        using (var cmd = new NpgsqlCommand(insertEnrollment, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("studId", request.StudentId);
                            cmd.Parameters.AddWithValue("collegeId", collegeId);
                            cmd.Parameters.AddWithValue("yrLevel", request.YearLevel);
                            cmd.Parameters.AddWithValue("semester", request.Semester);
                            cmd.Parameters.AddWithValue("status", request.StudyLoadType == "Custom" ? "Enrolled" : "Not Enrolled");
                            cmd.Parameters.AddWithValue("date", DateTime.Now);
                            cmd.Parameters.AddWithValue("studyLoadType", request.StudyLoadType);
                            enrollmentId = (int)cmd.ExecuteScalar();
                        }

                        // For regular study load: map each subject to an available section
                        Dictionary<int, int> subjectSectionMap = new Dictionary<int, int>();

                        if (request.StudyLoadType == "Regular")
                        {
                            foreach (var subject in request.StudyLoad)
                            {
                                if (!HasPassedPrerequisites(request.StudentId, subject.subject_id))
                                {
                                    trans.Rollback();
                                    return Json(new
                                    {
                                        success = false,
                                        message = $"Cannot enroll in subject ID {subject.subject_id} because prerequisite(s) not passed."
                                    });
                                }

                                string findSectionQuery = @"
                                SELECT s.section_id
                                FROM section s
                                JOIN schedule sch ON sch.section_id = s.section_id
                                WHERE sch.subject_id = @subjectId
                                AND s.section_capacity > (
                                    SELECT COUNT(DISTINCT e.stud_id)
                                    FROM enrollment_subject es
                                    JOIN enrollment e ON e.enrollment_id = es.enrollment_id
                                    WHERE es.section_id = s.section_id
                                    AND e.enrollment_status = 'Enrolled'
                                )
                                LIMIT 1;";

                                using (var cmd = new NpgsqlCommand(findSectionQuery, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("subjectId", subject.subject_id);
                                    var sectionObj = cmd.ExecuteScalar();

                                    if (sectionObj == null)
                                    {
                                        trans.Rollback();
                                        return Json(new
                                        {
                                            success = false,
                                            message = $"No available section for subject ID {subject.subject_id}."
                                        });
                                    }

                                    subjectSectionMap[subject.subject_id] = Convert.ToInt32(sectionObj);
                                }
                            }
                        }

                        // Insert subjects to enrollment_subject with appropriate section_id
                        string insertSubject = @"
                    INSERT INTO enrollment_subject (
                        enrollment_id, 
                        subject_id,
                        section_id
                    )
                    VALUES (
                        @enrollmentId, 
                        @subjectId,
                        @sectionId
                    );
                ";

                        using (var cmd = new NpgsqlCommand(insertSubject, conn, trans))
                        {
                            cmd.Parameters.Add("enrollmentId", NpgsqlTypes.NpgsqlDbType.Integer);
                            cmd.Parameters.Add("subjectId", NpgsqlTypes.NpgsqlDbType.Integer);
                            cmd.Parameters.Add("sectionId", NpgsqlTypes.NpgsqlDbType.Integer);

                            foreach (var subj in request.StudyLoad)
                            {
                                if (!HasPassedPrerequisites(request.StudentId, subj.subject_id))
                                {
                                    trans.Rollback();
                                    return Json(new
                                    {
                                        success = false,
                                        message = $"Cannot enroll in subject ID {subj.subject_id} because prerequisite(s) not passed."
                                    });
                                }

                                cmd.Parameters["enrollmentId"].Value = enrollmentId;
                                cmd.Parameters["subjectId"].Value = subj.subject_id;

                                if (request.StudyLoadType == "Custom" && subj.section_id.HasValue)
                                {
                                    cmd.Parameters["sectionId"].Value = subj.section_id.Value;
                                }
                                else if (request.StudyLoadType == "Regular" && subjectSectionMap.ContainsKey(subj.subject_id))
                                {
                                    cmd.Parameters["sectionId"].Value = subjectSectionMap[subj.subject_id];
                                }
                                else
                                {
                                    cmd.Parameters["sectionId"].Value = DBNull.Value;
                                }

                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return Json(new
                        {
                            success = true,
                            enrollmentId = enrollmentId,
                            studyLoadType = request.StudyLoadType
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        //ADMIN INTERFACE AND LOGICS
        public ActionResult Admin()
        {


            List<College> colleges = new List<College>();
            using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
            {
                conn.Open();

                // Get Colleges
                string collegeQuery = "SELECT college_id, college_name FROM college ORDER BY college_name;";
                using (var cmd = new NpgsqlCommand(collegeQuery, conn))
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


                List<EnrollmentType> enrollmentTypes = new List<EnrollmentType>();
                string typeQuery = "SELECT study_load_type FROM enrollment GROUP BY study_load_type;";
                using (var cmd = new NpgsqlCommand(typeQuery, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        enrollmentTypes.Add(new EnrollmentType
                        {
                            TypeName = reader.GetString(0)
                        });
                    }
                }
                ViewBag.EnrollmentTypes = enrollmentTypes;



                List<Section> sections = new List<Section>();
                string sectionQuery = "SELECT section_id, section_name FROM section ORDER BY section_name;";
                using (var cmd = new NpgsqlCommand(sectionQuery, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sections.Add(new Section
                        {
                            SectionId = reader.GetInt32(0),
                            SectionName = reader.GetString(1)
                        });
                    }
                }
                ViewBag.Sections = sections;


                List<Student> students = new List<Student>();
                string studentQuery = "SELECT stud_id, first_name, last_name FROM student ORDER BY last_name;";
                using (var cmd = new NpgsqlCommand(studentQuery, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            StudId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                        });
                    }
                }
                ViewBag.Students = students;



                // Get Professors
                List<Professor> professors = new List<Professor>();
                string professorQuery = "SELECT professor_id, first_name, last_name FROM professor ORDER BY last_name;";
                using (var cmd = new NpgsqlCommand(professorQuery, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        professors.Add(new Professor
                        {
                            ProfessorId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2)
                        });
                    }
                }
                ViewBag.Professors = professors;

                // Get Courses
                List<Course> courses = new List<Course>();
                string courseQuery = "SELECT course_id, course_name, college_id FROM course ORDER BY course_name;";
                using (var cmd = new NpgsqlCommand(courseQuery, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        courses.Add(new Course
                        {
                            CourseId = reader.GetInt32(0),
                            CourseName = reader.GetString(1),
                            CollegeId = reader.GetInt32(2)
                        });
                    }
                }
                ViewBag.Courses = courses;

                // Get All Subjects (for prerequisites)
                List<Subject> allSubjects = new List<Subject>();
                string subjectQuery = "SELECT subject_id, subject_title FROM subject ORDER BY subject_title;";
                using (var cmd = new NpgsqlCommand(subjectQuery, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allSubjects.Add(new Subject
                        {
                            SubjectId = reader.GetInt32(0),
                            SubjectTitle = reader.GetString(1)
                        });
                    }
                }
                ViewBag.AllSubjects = allSubjects;
            }

            // Assign Colleges to ViewBag (already done)
            ViewBag.Colleges = colleges;





            return View();
        }



        //ADD COLLEGE LOGIC
        [HttpPost]
        public JsonResult AddCollege(CollegeRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.CollegeName))
            {
                return Json(new { success = false, message = "College name cannot be empty." });
            }

            try
            {
                using (var conn = new Npgsql.NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    // Check if college already exists
                    string checkQuery = "SELECT COUNT(*) FROM college WHERE LOWER(college_name) = LOWER(@collegeName);";
                    using (var checkCmd = new Npgsql.NpgsqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("collegeName", request.CollegeName.Trim());
                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            return Json(new { success = false, message = "College already exists." });
                        }
                    }

                    // Insert college
                    string insertCollege = "INSERT INTO college (college_name) VALUES (@collegeName);";
                    using (var cmd = new Npgsql.NpgsqlCommand(insertCollege, conn))
                    {
                        cmd.Parameters.AddWithValue("collegeName", request.CollegeName.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        //ADD COURSE LOGIC
        [HttpPost]
        public JsonResult AddCourse(CourseRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.CourseName) || request.CollegeId == 0)
            {
                return Json(new { success = false, message = "Course name and College must be provided." });
            }

            try
            {
                using (var conn = new Npgsql.NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    // Check if course with the same name and college already exists (case-insensitive)
                    string checkQuery = "SELECT COUNT(*) FROM course WHERE LOWER(course_name) = LOWER(@courseName) AND college_id = @collegeId;";
                    using (var checkCmd = new Npgsql.NpgsqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("courseName", request.CourseName.Trim());
                        checkCmd.Parameters.AddWithValue("collegeId", request.CollegeId);
                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            return Json(new { success = false, message = "Course already exists for the selected college." });
                        }
                    }

                    string insertCourse = "INSERT INTO course (course_name, college_id) VALUES (@courseName, @collegeId);";
                    using (var cmd = new Npgsql.NpgsqlCommand(insertCourse, conn))
                    {
                        cmd.Parameters.AddWithValue("courseName", request.CourseName.Trim());
                        cmd.Parameters.AddWithValue("collegeId", request.CollegeId);
                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }





        //ADD PROFESSOR LOGIC
        [HttpPost]
        public JsonResult AddProfessor(ProfessorRequest request)
        {
            if (request == null
                || string.IsNullOrWhiteSpace(request.FirstName)
                || string.IsNullOrWhiteSpace(request.LastName)
                || string.IsNullOrWhiteSpace(request.ProfessorRoom))
            {
                return Json(new { success = false, message = "First name, last name, and room must be provided." });
            }

            try
            {
                using (var conn = new Npgsql.NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    // Check if professor already exists based on name and room
                    string checkQuery = @"
                SELECT COUNT(*) 
                FROM professor 
                WHERE LOWER(first_name) = LOWER(@firstName) 
                  AND LOWER(last_name) = LOWER(@lastName)
                  AND LOWER(COALESCE(middle_name, '')) = LOWER(COALESCE(@middleName, ''))
                  AND LOWER(professor_room) = LOWER(@professorRoom);";

                    using (var checkCmd = new Npgsql.NpgsqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("firstName", request.FirstName.Trim());
                        checkCmd.Parameters.AddWithValue("lastName", request.LastName.Trim());
                        checkCmd.Parameters.AddWithValue("middleName", string.IsNullOrWhiteSpace(request.MiddleName) ? (object)DBNull.Value : request.MiddleName.Trim());
                        checkCmd.Parameters.AddWithValue("professorRoom", request.ProfessorRoom.Trim());

                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            return Json(new { success = false, message = "Professor already exists with the same name and room." });
                        }
                    }

                    // Insert professor
                    string insertQuery = @"
                INSERT INTO professor (first_name, last_name, middle_name, professor_room)
                VALUES (@firstName, @lastName, @middleName, @professorRoom);";

                    using (var insertCmd = new Npgsql.NpgsqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("firstName", request.FirstName.Trim());
                        insertCmd.Parameters.AddWithValue("lastName", request.LastName.Trim());
                        insertCmd.Parameters.AddWithValue("middleName", string.IsNullOrWhiteSpace(request.MiddleName) ? (object)DBNull.Value : request.MiddleName.Trim());
                        insertCmd.Parameters.AddWithValue("professorRoom", request.ProfessorRoom.Trim());
                        insertCmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }





        //ADD SUBJECT LOGIC
        [HttpPost]
        public JsonResult AddSubject(AddSubjectRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SubjectCode) || string.IsNullOrWhiteSpace(request.SubjectTitle))
            {
                return Json(new { success = false, message = "All fields are required." });
            }

            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    // Check if subject already exists
                    string checkQuery = "SELECT COUNT(*) FROM subject WHERE LOWER(subject_code) = LOWER(@code) AND course_id = @courseId";
                    using (var checkCmd = new NpgsqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("code", request.SubjectCode.Trim());
                        checkCmd.Parameters.AddWithValue("courseId", request.CourseId);
                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                            return Json(new { success = false, message = "Subject already exists for this course." });
                    }


                    string insertQuery = @"
                INSERT INTO subject (subject_code, subject_title, units, lec_hours, lab_hours, year_level, semester, professor_id, course_id)
                VALUES (@code, @title, @units, @lec, @lab, @year, @sem, @prof, @course)
                RETURNING subject_id;";
                    int subjectId;
                    using (var cmd = new NpgsqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("code", request.SubjectCode.Trim());
                        cmd.Parameters.AddWithValue("title", request.SubjectTitle.Trim());
                        cmd.Parameters.AddWithValue("units", request.Units);
                        cmd.Parameters.AddWithValue("lec", request.LecHours);
                        cmd.Parameters.AddWithValue("lab", request.LabHours);
                        cmd.Parameters.AddWithValue("year", request.YearLevel);
                        cmd.Parameters.AddWithValue("sem", request.Semester);
                        cmd.Parameters.AddWithValue("prof", request.ProfessorId);
                        cmd.Parameters.AddWithValue("course", request.CourseId);
                        subjectId = (int)cmd.ExecuteScalar();
                    }

                    // Insert prerequisites
                    if (request.PrerequisiteIds != null && request.PrerequisiteIds.Any())
                    {
                        foreach (var prereqId in request.PrerequisiteIds)
                        {
                            string prereqInsert = "INSERT INTO subject_prerequisite (subject_id, prerequisite_id) VALUES (@sid, @pid)";
                            using (var prereqCmd = new NpgsqlCommand(prereqInsert, conn))
                            {
                                prereqCmd.Parameters.AddWithValue("sid", subjectId);
                                prereqCmd.Parameters.AddWithValue("pid", prereqId);
                                prereqCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        //ADD SCHEDULE LOGIC
        [HttpPost]
        public JsonResult AddSchedule(AddScheduleRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.ScheduleDay) ||
                request.StartTime == default ||
                request.EndTime == default ||
                request.SubjectId == 0 ||
                request.SectionId == 0)
            {
                return Json(new { success = false, message = "All fields are required." });
            }

            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    // Check for schedule conflicts
                    string conflictCheck = @"
                SELECT COUNT(*) FROM schedule 
                WHERE schedule_day = @day 
                AND section_id = @section
                AND (
                    (start_time <= @end AND end_time >= @start)
                )";

                    using (var cmd = new NpgsqlCommand(conflictCheck, conn))
                    {
                        cmd.Parameters.AddWithValue("day", request.ScheduleDay);
                        cmd.Parameters.AddWithValue("section", request.SectionId);
                        cmd.Parameters.AddWithValue("start", request.StartTime);
                        cmd.Parameters.AddWithValue("end", request.EndTime);

                        long conflicts = (long)cmd.ExecuteScalar();
                        if (conflicts > 0)
                        {
                            return Json(new { success = false, message = "Schedule conflicts with existing class time." });
                        }
                    }

                    // Insert new schedule
                    string insertQuery = @"
                INSERT INTO schedule (schedule_day, start_time, end_time, subject_id, section_id)
                VALUES (@day, @start, @end, @subject, @section)
                RETURNING schedule_id;";

                    using (var cmd = new NpgsqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("day", request.ScheduleDay);
                        cmd.Parameters.AddWithValue("start", request.StartTime);
                        cmd.Parameters.AddWithValue("end", request.EndTime);
                        cmd.Parameters.AddWithValue("subject", request.SubjectId);
                        cmd.Parameters.AddWithValue("section", request.SectionId);

                        int scheduleId = (int)cmd.ExecuteScalar();
                        return Json(new { success = true, id = scheduleId });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        //GETTING ALL STUDENT ENROLLMENTS
        [HttpGet]
        public JsonResult GetAllStudentEnrollments()
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        s.stud_id,
                        s.first_name,
                        s.last_name,
                        e.enrollment_id,
                        e.enrollment_yr_level,
                        e.enrollment_semester,
                        e.enrollment_status,
                        sub.subject_code,
                        sub.subject_title,
                        sub.units,
                        p.first_name AS professor_first_name,
                        p.last_name AS professor_last_name
                    FROM
                        student s
                    JOIN
                        enrollment e ON s.stud_id = e.stud_id
                    JOIN
                        enrollment_subject es ON e.enrollment_id = es.enrollment_id
                    JOIN
                        subject sub ON es.subject_id = sub.subject_id
                    LEFT JOIN
                        professor p ON sub.professor_id = p.professor_id
                    WHERE
                        e.enrollment_status = 'Not Enrolled'
                    ORDER BY
                        s.stud_id, e.enrollment_yr_level, e.enrollment_semester";

                    var students = new Dictionary<int, dynamic>();

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int studId = reader.GetInt32(0);

                            if (!students.ContainsKey(studId))
                            {
                                students[studId] = new
                                {
                                    stud_id = studId,
                                    first_name = reader.GetString(1),
                                    last_name = reader.GetString(2),
                                    subjects = new List<dynamic>()
                                };
                            }

                            students[studId].subjects.Add(new
                            {
                                enrollment_id = reader.GetInt32(3),
                                enrollment_yr_level = reader.GetString(4),
                                enrollment_semester = reader.GetString(5),
                                enrollment_status = reader.GetString(6),
                                subject_code = reader.GetString(7),
                                subject_title = reader.GetString(8),
                                units = reader.GetInt32(9),
                                professor_first_name = reader.IsDBNull(10) ? null : reader.GetString(10),
                                professor_last_name = reader.IsDBNull(11) ? null : reader.GetString(11)
                            });
                        }
                    }

                    return Json(students.Values.ToList(), JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        //UPDATE ENROLLMENT STATUS
        [HttpPost]
        public JsonResult UpdateEnrollmentStatus(int studentId, int enrollmentId, string newStatus)
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();
                    using (var trans = conn.BeginTransaction())
                    {
                        // First, get the study load type and year level/semester
                        string getEnrollmentInfo = @"
                SELECT e.study_load_type, e.enrollment_yr_level, e.enrollment_semester, e.college_id
                FROM enrollment e
                WHERE e.enrollment_id = @enrollmentId";

                        string studyLoadType = null;
                        string yearLevel = null;
                        string semester = null;
                        int collegeId = 0;

                        using (var cmd = new NpgsqlCommand(getEnrollmentInfo, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    studyLoadType = reader.GetString(0);
                                    yearLevel = reader.GetString(1);
                                    semester = reader.GetString(2);
                                    collegeId = reader.GetInt32(3);
                                }
                            }
                        }

                        // Update enrollment status
                        string updateQuery = @"
                UPDATE enrollment
                SET enrollment_status = @newStatus
                WHERE enrollment_id = @enrollmentId";

                        using (var cmd = new NpgsqlCommand(updateQuery, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("newStatus", newStatus);
                            cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                            cmd.ExecuteNonQuery();
                        }

                        // If enrolling (not unenrolling), handle section assignment
                        if (newStatus == "Enrolled")
                        {
                            // Get all subjects in this enrollment
                            string getSubjectsQuery = @"
                    SELECT es.enrollment_subject_id, es.subject_id, s.subject_code
                    FROM enrollment_subject es
                    JOIN subject s ON es.subject_id = s.subject_id
                    WHERE es.enrollment_id = @enrollmentId";

                            var subjects = new List<(int EnrollmentSubjectId, int SubjectId, string SubjectCode)>();
                            using (var cmd = new NpgsqlCommand(getSubjectsQuery, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        subjects.Add((
                                            reader.GetInt32(0),
                                            reader.GetInt32(1),
                                            reader.GetString(2)
                                        ));
                                    }
                                }
                            }

                            if (studyLoadType == "Custom")
                            {
                                // For custom study load, create a new section for the student
                                string sectionName = $"Custom-{studentId}-{DateTime.Now:yyyyMMddHHmmss}";
                                string createSectionQuery = "INSERT INTO section (section_name, section_capacity, enrollment_id) VALUES (@name, @capacity, @enrollmentId) RETURNING section_id";
                                int sectionId;

                                using (var cmd = new NpgsqlCommand(createSectionQuery, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("name", sectionName);
                                    cmd.Parameters.AddWithValue("capacity", 1); // Custom sections have capacity of 1
                                    cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                    sectionId = (int)cmd.ExecuteScalar();
                                }

                                // Assign all subjects in this enrollment to the new section
                                string updateSubjectsQuery = @"
                        UPDATE enrollment_subject
                        SET section_id = @sectionId
                        WHERE enrollment_id = @enrollmentId";

                                using (var cmd = new NpgsqlCommand(updateSubjectsQuery, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("sectionId", sectionId);
                                    cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // For regular study load, find an available section with matching year level and semester
                                string findSectionQuery = @"
                        SELECT s.section_id
                        FROM section s
                        JOIN schedule sch ON sch.section_id = s.section_id
                        JOIN subject sub ON sch.subject_id = sub.subject_id
                        WHERE sub.year_level = @yearLevel
                        AND sub.semester = @semester
                        AND s.section_capacity > (
                            SELECT COUNT(*) FROM enrollment_subject es WHERE es.section_id = s.section_id
                        )
                        GROUP BY s.section_id
                        HAVING COUNT(DISTINCT sch.subject_id) = @subjectCount
                        LIMIT 1";

                                int? sectionId = null;
                                using (var cmd = new NpgsqlCommand(findSectionQuery, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("yearLevel", yearLevel);
                                    cmd.Parameters.AddWithValue("semester", semester);
                                    cmd.Parameters.AddWithValue("subjectCount", subjects.Count);

                                    using (var reader = cmd.ExecuteReader())
                                    {
                                        if (reader.Read())
                                        {
                                            sectionId = reader.GetInt32(0);
                                        }
                                    }
                                }

                                // If no available section found, create a new one
                                if (!sectionId.HasValue)
                                {
                                    string sectionName = $"Regular-{collegeId}-{yearLevel}-{semester}-{DateTime.Now:yyyyMMdd}";
                                    string createSectionQuery = "INSERT INTO section (section_name, section_capacity, enrollment_id) VALUES (@name, @capacity, @enrollmentId) RETURNING section_id";

                                    using (var cmd = new NpgsqlCommand(createSectionQuery, conn, trans))
                                    {
                                        cmd.Parameters.AddWithValue("name", sectionName);
                                        cmd.Parameters.AddWithValue("capacity", 50); // Regular sections have capacity of 50
                                        cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                        sectionId = (int)cmd.ExecuteScalar();
                                    }
                                }

                                // Assign all subjects to this section
                                string updateSubjectsQuery = @"
                        UPDATE enrollment_subject
                        SET section_id = @sectionId
                        WHERE enrollment_id = @enrollmentId";

                                using (var cmd = new NpgsqlCommand(updateSubjectsQuery, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("sectionId", sectionId.Value);
                                    cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        trans.Commit();
                        return Json(new { success = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        //GETTING THE ENROLLMENT TYPE
        [HttpGet]
        public JsonResult GetEnrollmentType(int enrollmentId)
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    string query = "SELECT study_load_type FROM enrollment WHERE enrollment_id = @enrollmentId";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                        var result = cmd.ExecuteScalar()?.ToString();

                        return Json(new
                        {
                            isCustomizable = result == "Custom",
                            studyLoadType = result
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        //GETTING THE AVAILABLE SECTIONS
        [HttpGet]
        public JsonResult GetAvailableSections()
        {
            try
            {
                var sections = new List<object>();
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    string query = "SELECT section_id, section_name FROM section ORDER BY section_name";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sections.Add(new
                            {
                                sectionId = reader.GetInt32(0),
                                sectionName = reader.GetString(1)
                            });
                        }
                    }
                }
                return Json(sections, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        //CREATING CUSTOM SECTIONS
        [HttpPost]
        public JsonResult CreateCustomSection(string sectionName, int studentId)
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    // Create custom section
                    string insertQuery = "INSERT INTO section (section_name) VALUES (@name) RETURNING section_id";
                    int sectionId;
                    using (var cmd = new NpgsqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("name", sectionName);
                        sectionId = (int)cmd.ExecuteScalar();
                    }

                    return Json(new
                    {
                        success = true,
                        sectionId = sectionId
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        //UPDATES THE ENROLLMENT WITH SECTION LOGIC
        [HttpPost]
        public JsonResult UpdateEnrollmentWithSection(int enrollmentId, int studentId, string newStatus, int? sectionId)
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();
                    using (var trans = conn.BeginTransaction())
                    {
                        // Update enrollment status
                        string updateEnrollment = @"
                    UPDATE enrollment 
                    SET enrollment_status = @status 
                    WHERE enrollment_id = @enrollmentId";

                        using (var cmd = new NpgsqlCommand(updateEnrollment, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("status", newStatus);
                            cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                            cmd.ExecuteNonQuery();
                        }

                        // Update section for each subject if provided
                        if (sectionId.HasValue)
                        {
                            string updateSubjects = @"
                        UPDATE enrollment_subject
                        SET section_id = @sectionId
                        WHERE enrollment_id = @enrollmentId";

                            using (var cmd = new NpgsqlCommand(updateSubjects, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("sectionId", sectionId.Value);
                                cmd.Parameters.AddWithValue("enrollmentId", enrollmentId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return Json(new { success = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        //GETTING THE STUDENT SUBJECTS
        [HttpGet]
        public JsonResult GetStudentSubjects(int studentId)
        {
            var subjects = new List<dynamic>();

            using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
            {
                conn.Open();

                string sql = @"
            SELECT
                s.stud_id,
                s.first_name AS student_first_name,
                s.last_name AS student_last_name,
                e.enrollment_id,
                e.enrollment_yr_level,
                e.enrollment_semester,
                e.enrollment_status,
                sub.subject_id,
                sub.subject_code,
                sub.subject_title,
                sub.units,
                sub.lec_hours,
                sub.lab_hours,
                sec.section_name,
                p.first_name AS professor_first_name,
                p.last_name AS professor_last_name,
                sched.schedule_id,
                g.grade,
                g.remarks
            FROM
                student s
            JOIN
                enrollment e ON s.stud_id = e.stud_id
            JOIN
                enrollment_subject es ON e.enrollment_id = es.enrollment_id
            JOIN
                subject sub ON es.subject_id = sub.subject_id
            LEFT JOIN
                schedule sched ON sched.subject_id = sub.subject_id AND sched.section_id = es.section_id
            LEFT JOIN
                section sec ON sched.section_id = sec.section_id
            LEFT JOIN
                professor p ON sub.professor_id = p.professor_id
            LEFT JOIN
                student_grade g ON g.stud_id = s.stud_id AND g.subject_id = sub.subject_id
            WHERE
                s.stud_id = @studentId
            ORDER BY
                e.enrollment_yr_level, e.enrollment_semester, sub.subject_code";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            subjects.Add(new
                            {
                                subject_id = reader.GetInt32(reader.GetOrdinal("subject_id")),
                                subject_code = reader.GetString(reader.GetOrdinal("subject_code")),
                                subject_title = reader.GetString(reader.GetOrdinal("subject_title")),
                                units = reader.GetDecimal(reader.GetOrdinal("units")),
                                lec_hours = reader.GetInt32(reader.GetOrdinal("lec_hours")),
                                lab_hours = reader.GetInt32(reader.GetOrdinal("lab_hours")),
                                professor_first_name = reader.GetString(reader.GetOrdinal("professor_first_name")),
                                professor_last_name = reader.GetString(reader.GetOrdinal("professor_last_name")),
                                grade = reader.IsDBNull(reader.GetOrdinal("grade")) ?
                                    (double?)null : reader.GetDouble(reader.GetOrdinal("grade")),
                                remarks = reader.IsDBNull(reader.GetOrdinal("remarks")) ?
                                    null : reader.GetString(reader.GetOrdinal("remarks")),
                                enrollment_semester = reader.GetString(reader.GetOrdinal("enrollment_semester"))
                            });
                        }
                    }
                }
            }

            return Json(subjects, JsonRequestBehavior.AllowGet);
        }



        //SAVING THE GRADES LOGIC
        [HttpPost]
        public JsonResult SaveGrade(int stud_id, int subject_id, double grade)
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    string semester;
                    string semesterSql = @"
                SELECT e.enrollment_semester
                FROM enrollment e
                JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
                WHERE e.stud_id = @stud_id AND es.subject_id = @subject_id";

                    using (var cmd = new NpgsqlCommand(semesterSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@stud_id", stud_id);
                        cmd.Parameters.AddWithValue("@subject_id", subject_id);
                        semester = cmd.ExecuteScalar()?.ToString();
                    }

                    if (string.IsNullOrEmpty(semester))
                    {
                        return Json(new { success = false, message = "Student is not enrolled in this subject" });
                    }

                    // Check if grade exists
                    string checkSql = "SELECT COUNT(*) FROM student_grade WHERE stud_id = @stud_id AND subject_id = @subject_id";
                    bool gradeExists;

                    using (var cmd = new NpgsqlCommand(checkSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@stud_id", stud_id);
                        cmd.Parameters.AddWithValue("@subject_id", subject_id);
                        gradeExists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }

                    // Insert or update
                    string sql;
                    if (gradeExists)
                    {
                        sql = @"
                    UPDATE student_grade 
                    SET grade = @grade, 
                        remarks = @remarks,
                        semester = @semester
                    WHERE stud_id = @stud_id AND subject_id = @subject_id";
                    }
                    else
                    {
                        sql = @"
                    INSERT INTO student_grade (stud_id, subject_id, semester, grade, remarks)
                    VALUES (@stud_id, @subject_id, @semester, @grade, @remarks)";
                    }

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@stud_id", stud_id);
                        cmd.Parameters.AddWithValue("@subject_id", subject_id);
                        cmd.Parameters.AddWithValue("@semester", semester);
                        cmd.Parameters.AddWithValue("@grade", grade);
                        cmd.Parameters.AddWithValue("@remarks", GetRemarks(grade));

                        cmd.ExecuteNonQuery();
                    }

                    return Json(new
                    {
                        success = true,
                        remarks = GetRemarks(grade)
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private string GetRemarks(double grade)
        {
            if (grade <= 3.0) return "Passed";
            if (grade <= 5.0) return "Failed";
            return "Invalid Grade";
        }




        //GETTING THE STUDENT GRADES IN DASHBOARD
        [HttpGet]
        public JsonResult GetStudentGrades(int studentId)
        {
            try
            {
                var grades = new List<dynamic>();

                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    string sql = @"
                SELECT 
                    s.subject_id,
                    s.subject_code,
                    s.subject_title,
                    s.units,
                    sg.grade,
                    sg.remarks,
                    e.enrollment_semester
                FROM 
                    enrollment e
                JOIN 
                    enrollment_subject es ON e.enrollment_id = es.enrollment_id
                JOIN 
                    subject s ON es.subject_id = s.subject_id
                LEFT JOIN 
                    student_grade sg ON sg.stud_id = e.stud_id AND sg.subject_id = s.subject_id
                WHERE 
                    e.stud_id = @studentId
                ORDER BY 
                    e.enrollment_semester, s.subject_code";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                grades.Add(new
                                {
                                    subject_id = reader.GetInt32(0),
                                    subject_code = reader.GetString(1),
                                    subject_title = reader.GetString(2),
                                    units = reader.GetDecimal(3),
                                    grade = reader.IsDBNull(4) ? (double?)null : reader.GetDouble(4),
                                    remarks = reader.IsDBNull(5) ? null : reader.GetString(5),
                                    enrollment_semester = reader.GetString(6)
                                });
                            }
                        }
                    }
                }

                return Json(grades, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }




        //GETTING ALL THE SECTION
        [HttpGet]
        public JsonResult GetAllSections()
        {
            try
            {
                var sections = new List<Section>();
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();
                    string query = "SELECT section_id, section_name FROM section ORDER BY section_name";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sections.Add(new Section
                            {
                                SectionId = reader.GetInt32(0),
                                SectionName = reader.GetString(1)
                            });
                        }
                    }
                }
                return Json(sections, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        //GETTING THE STUDENT IN EACH SECTION
        [HttpGet]
        public JsonResult GetStudentsInSection(int sectionId)
        {
            try
            {
                var students = new List<object>();
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();
                    string query = @"
                SELECT DISTINCT s.stud_id, s.first_name, s.last_name
                FROM student s
                JOIN enrollment e ON s.stud_id = e.stud_id
                JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
                WHERE es.section_id = @sectionId
                ORDER BY s.last_name, s.first_name";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("sectionId", sectionId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                students.Add(new
                                {
                                    StudentId = reader.GetInt32(0),
                                    FirstName = reader.GetString(1),
                                    LastName = reader.GetString(2)
                                });
                            }
                        }
                    }
                }
                return Json(students, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        //REMOVING THE STUDENT FROM A SECTION
        [HttpPost]
        public JsonResult RemoveStudentFromSection(int studentId, int sectionId)
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();
                    string query = @"
                DELETE FROM enrollment_subject
                WHERE enrollment_id IN (
                    SELECT e.enrollment_id
                    FROM enrollment e
                    JOIN enrollment_subject es ON e.enrollment_id = es.enrollment_id
                    WHERE e.stud_id = @studentId AND es.section_id = @sectionId
                )";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("studentId", studentId);
                        cmd.Parameters.AddWithValue("sectionId", sectionId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return Json(new
                        {
                            success = rowsAffected > 0,
                            count = rowsAffected
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        //GETTING THE STUDENT COR
        [HttpGet]
        public JsonResult GetStudentCOR(int studentId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[DEBUG] GetStudentCOR called for studentId: {studentId}");

                var corData = new List<object>();

                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    s.subject_code,
                    s.subject_title,
                    s.units,
                    p.first_name || ' ' || p.last_name AS professor,
                    p.professor_room,
                    sch.schedule_day,
                    TO_CHAR(sch.start_time, 'HH24:MI') AS start_time,
                    TO_CHAR(sch.end_time, 'HH24:MI') AS end_time
                FROM enrollment_subject es
                JOIN enrollment e ON es.enrollment_id = e.enrollment_id
                JOIN subject s ON es.subject_id = s.subject_id
                JOIN professor p ON s.professor_id = p.professor_id
                JOIN schedule sch ON s.subject_id = sch.subject_id
                WHERE e.stud_id = @studentId
            ";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                corData.Add(new
                                {
                                    SubjectCode = reader["subject_code"].ToString(),
                                    SubjectTitle = reader["subject_title"].ToString(),
                                    Units = Convert.ToInt32(reader["units"]),
                                    Professor = reader["professor"].ToString(),
                                    ProfessorRoom = reader["professor_room"].ToString(),
                                    Day = reader["schedule_day"].ToString(),
                                    StartTime = reader["start_time"].ToString(),
                                    EndTime = reader["end_time"].ToString()
                                });
                            }
                        }
                    }

                }
                System.Diagnostics.Debug.WriteLine($"[DEBUG] COR Entries Found: {corData.Count}");
                return Json(corData, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] Failed to get COR data: {ex.Message}");
                return Json(new { error = "An error occurred while retrieving COR data." }, JsonRequestBehavior.AllowGet);
            }
        }


        //GETTING ENROLLMENT STATISTICS
        [HttpGet]
        public JsonResult GetEnrollmentStatistics()
        {
            try
            {
                using (var conn = new NpgsqlConnection("Host=localhost;Port=5432;Database=ASPEnrollmentSystem;Username=postgres;Password=123"))
                {
                    conn.Open();

                    // 1. Total Enrolled Students
                    string totalQuery = "SELECT COUNT(*) FROM enrollment WHERE enrollment_status = 'Enrolled'";
                    var totalCmd = new NpgsqlCommand(totalQuery, conn);
                    int totalEnrolled = Convert.ToInt32(totalCmd.ExecuteScalar());

                    // 2. Enrolled by College
                    string collegeQuery = @"
                SELECT c.college_name, COUNT(e.enrollment_id) AS enrolled_count
                FROM enrollment e
                JOIN college c ON e.college_id = c.college_id
                WHERE e.enrollment_status = 'Enrolled'
                GROUP BY c.college_name";

                    var enrolledByCollege = new List<object>();
                    using (var collegeCmd = new NpgsqlCommand(collegeQuery, conn))
                    using (var reader = collegeCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrolledByCollege.Add(new
                            {
                                CollegeName = reader["college_name"].ToString(),
                                Count = Convert.ToInt32(reader["enrolled_count"])
                            });
                        }
                    }

                    // 3. Enrolled by Course (using subject -> course relationship)
                    var enrolledByCourse = new List<object>();

                    string courseQuery = @"
                        SELECT
                            co.course_name,
                            COUNT(DISTINCT e.enrollment_id) AS enrolled_count
                        FROM enrollment_subject es
                        JOIN enrollment e ON es.enrollment_id = e.enrollment_id
                        JOIN subject s ON es.subject_id = s.subject_id
                        JOIN course co ON s.course_id = co.course_id
                        WHERE e.enrollment_status = 'Enrolled'
                        GROUP BY co.course_name
                        ORDER BY enrolled_count DESC
                    ";

                    using (var courseCmd = new NpgsqlCommand(courseQuery, conn))
                    using (var reader = courseCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrolledByCourse.Add(new
                            {
                                CourseName = reader["course_name"].ToString(),
                                Count = Convert.ToInt32(reader["enrolled_count"])
                            });
                        }
                    }

                    return Json(new
                    {
                        TotalEnrolled = totalEnrolled,
                        EnrolledByCollege = enrolledByCollege,
                        EnrolledByCourse = enrolledByCourse
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] Failed to get statistics: {ex.Message}");
                return Json(new { error = "An error occurred while retrieving statistics: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}