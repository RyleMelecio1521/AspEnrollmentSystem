document.addEventListener("DOMContentLoaded", function () {
    // Toggle visibility
    document.getElementById("button_add_college").addEventListener("click", function () {
        const add_collegeDiv = document.getElementById("add_college");
        add_collegeDiv.hidden = !add_collegeDiv.hidden;
        console.log("SUCCESS!");
    });

    // Submit the college form
    document.getElementById("submit_college").addEventListener("click", function () {
        const collegeName = document.getElementById("college_name").value;

        fetch("/Admin/AddCollege", {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded"
            },
            body: `collegeName=${encodeURIComponent(collegeName)}`
        })
            .then(response => response.json())
            .then(data => {
                const responseEl = document.getElementById("college_response");
                if (data.success) {
                    responseEl.textContent = data.message;
                    responseEl.style.color = "green";
                    document.getElementById("college_name").value = "";
                } else {
                    responseEl.textContent = "Failed to add college.";
                    responseEl.style.color = "red";
                }
            })
            .catch(error => {
                console.error("Error:", error);
                const responseEl = document.getElementById("college_response");
                responseEl.textContent = "An error occurred.";
                responseEl.style.color = "red";
            });
    });


    document.getElementById("button_add_course").addEventListener("click", function () {
        const add_courseDiv = document.getElementById("add_course");
        add_courseDiv.hidden = !add_courseDiv.hidden;
        console.log("SUCCESS!");
    });

    fetch("/Admin/GetColleges")
        .then(response => response.json())
        .then(data => {
            const select = document.getElementById("college_select");
            data.forEach(college => {
                const option = document.createElement("option");
                option.value = college.CollegeId;
                option.textContent = college.CollegeName;
                select.appendChild(option);
            });
        });

    // Add event listener to submit button
    document.getElementById("submit_course").addEventListener("click", function () {
        const courseName = document.getElementById("course_name").value;
        const collegeId = document.getElementById("college_select").value;

        fetch("/Admin/AddCourse", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify({ courseName, collegeId }),
        })
            .then(response => response.json())
            .then(result => {
                document.getElementById("course_response").textContent = result.message;
            });
    });

    function loadCollegesIntoView() {
        fetch("/Admin/GetColleges")
            .then(response => response.json())
            .then(data => {
                const container = document.getElementById("view_college");
                if (data.length === 0) {
                    container.innerHTML = "<p>No colleges found.</p>";
                    return;
                }
                let html = "<h2>Colleges List</h2><ul>";
                data.forEach(c => {
                    html += `<li>${c.CollegeName}</li>`;
                });
                html += "</ul>";
                container.innerHTML = html;
            });
    }

    // Toggle view_college div and load data on button click
    document.getElementById("button_view_college").addEventListener("click", function () {
        const viewCollegeDiv = document.getElementById("view_college");
        // Optionally hide other divs here
        viewCollegeDiv.hidden = !viewCollegeDiv.hidden;
        if (!viewCollegeDiv.hidden) {
            loadCollegesIntoView();
        }
    });


    document.getElementById("button_view_course").addEventListener("click", function () {
        const viewCoursesDiv = document.getElementById("view_courses");
        viewCoursesDiv.hidden = !viewCoursesDiv.hidden;
        if (!viewCoursesDiv.hidden) {
            loadCourses();
        }
    });

    function loadCourses() {
        fetch("/Admin/GetCourses")
            .then(response => response.json())
            .then(data => {
                const viewCoursesDiv = document.getElementById("view_courses");
                if (data.length === 0) {
                    viewCoursesDiv.innerHTML = "<p>No courses found.</p>";
                    return;
                }

                let html = `<h2>Courses List</h2>`;
                html += `<ul class="course-list">`;

                data.forEach(course => {
                    html += `<li><strong>${course.CourseName}</strong> <span class="college-name">(${course.CollegeName})</span></li>`;
                });

                html += `</ul>`;

                viewCoursesDiv.innerHTML = html;
            })
            .catch(error => {
                console.error("Error loading courses:", error);
                document.getElementById("view_courses").innerHTML = "<p>Error loading courses.</p>";
            });
    }

    document.getElementById("button_add_professor").addEventListener("click", function () {
        // Hide all other sections if you want
        document.querySelectorAll(".add_curriculum_subject, .view_curriculum, .add_college, .view_college, .view_courses, .add_course, .add_professor, .add_form, .add_schedule, .enrollment_management, .grading_management")
            .forEach(div => div.hidden = true);

        document.getElementById("add_professor").hidden = false;
    });

    // Build the form inside add_professor div
    const addProfessorDiv = document.getElementById("add_professor");
    addProfessorDiv.innerHTML = `
        <h2>Add Professor</h2>
        <input type="text" id="professor_fname" placeholder="First Name" required />
        <input type="text" id="professor_lname" placeholder="Last Name" required />
        <input type="text" id="professor_mname" placeholder="Middle Name (optional)" />
        <input type="text" id="professor_room" placeholder="Room" required />
        <button id="submit_professor">Submit</button>
        <p id="professor_response" style="color: green;"></p>
    `;

    // Handle form submit
    addProfessorDiv.querySelector("#submit_professor").addEventListener("click", function () {
        const fname = document.getElementById("professor_fname").value.trim();
        const lname = document.getElementById("professor_lname").value.trim();
        const mname = document.getElementById("professor_mname").value.trim();
        const room = document.getElementById("professor_room").value.trim();

        if (!fname || !lname || !room) {
            alert("Please fill in all required fields (First Name, Last Name, Room).");
            return;
        }

        fetch("/Admin/AddProfessor", {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
            body: `fname=${encodeURIComponent(fname)}&lname=${encodeURIComponent(lname)}&mname=${encodeURIComponent(mname)}&room=${encodeURIComponent(room)}`
        })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    document.getElementById("professor_response").textContent = data.message;
                    // Clear inputs
                    document.getElementById("professor_fname").value = "";
                    document.getElementById("professor_lname").value = "";
                    document.getElementById("professor_mname").value = "";
                    document.getElementById("professor_room").value = "";
                } else {
                    document.getElementById("professor_response").textContent = "Failed to add professor.";
                }
            })
            .catch(() => {
                document.getElementById("professor_response").textContent = "Error occurred while adding professor.";
            });
    });


    document.getElementById("button_view_professor").addEventListener("click", function () {
    const viewProfessorDiv = document.getElementById("view_professor");

    // Toggle visibility
    viewProfessorDiv.hidden = !viewProfessorDiv.hidden;

    if (!viewProfessorDiv.hidden) {
        // Fetch and display professors
        fetch("/Admin/GetProfessors")
            .then(response => response.json())
            .then(data => {
                // Clear existing content
                viewProfessorDiv.innerHTML = '<h2>Professors List</h2>';

                if (data.length === 0) {
                    viewProfessorDiv.innerHTML += '<p>No professors found.</p>';
                    return;
                }

                // Create a table to show professors
                let table = document.createElement("table");
                table.classList.add("professor-table");

                // Table header
                table.innerHTML = `
                    <thead>
                        <tr>
                            <th>First Name</th>
                            <th>Middle Name</th>
                            <th>Last Name</th>
                            <th>Room</th>
                        </tr>
                    </thead>
                `;

                // Table body
                let tbody = document.createElement("tbody");
                data.forEach(prof => {
                    const tr = document.createElement("tr");
                    tr.innerHTML = `
                        <td>${prof.ProfessorFname}</td>
                        <td>${prof.ProfessorMname || ''}</td>
                        <td>${prof.ProfessorLname}</td>
                        <td>${prof.ProfessorRoom}</td>
                    `;
                    tbody.appendChild(tr);
                });
                table.appendChild(tbody);

                viewProfessorDiv.appendChild(table);
            })
            .catch(err => {
                viewProfessorDiv.innerHTML = '<p style="color:red;">Error loading professors.</p>';
                console.error(err);
            });
    }
    });


    document.getElementById("button_add_subject").addEventListener("click", function () {
        const div = document.getElementById("add_subject");
        div.hidden = !div.hidden;

        // Load subjects into the prerequisites dropdown
        fetch("/Admin/GetSubjects")
            .then(res => res.json())
            .then(subjects => {
                const select = document.getElementById("prerequisites");
                select.innerHTML = "";
                subjects.forEach(subject => {
                    const option = document.createElement("option");
                    option.value = subject.SubjectId;
                    option.textContent = `${subject.SubjectCode} - ${subject.SubjectTitle}`;
                    select.appendChild(option);
                });
            });
    });

    document.getElementById("submit_subject").addEventListener("click", function () {
        const subjectData = {
            subjectCode: document.getElementById("subject_code").value,
            subjectTitle: document.getElementById("subject_title").value,
            units: parseInt(document.getElementById("units").value),
            lecHours: parseInt(document.getElementById("lec_hours").value),
            labHours: parseInt(document.getElementById("lab_hours").value),
            prerequisites: Array.from(document.getElementById("prerequisites").selectedOptions).map(opt => parseInt(opt.value))
        };

        fetch("/Admin/AddSubject", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(subjectData)
        })
            .then(res => res.json())
            .then(data => {
                document.getElementById("subject_response").textContent = data.message;
                if (data.success) {
                    document.getElementById("subject_code").value = "";
                    document.getElementById("subject_title").value = "";
                    document.getElementById("units").value = "";
                    document.getElementById("lec_hours").value = "";
                    document.getElementById("lab_hours").value = "";
                    document.getElementById("prerequisites").value = null;
                }
            });
    });


    document.getElementById("button_add_curriculum").addEventListener("click", function () {
        const div = document.getElementById("add_curriculum_subject");
        div.classList.add("show");  // Show div via CSS class
        add_populateCourses();
        populateSubjects();
    });

    function add_populateCourses() {
        fetch("/Admin/GetCourses")
            .then(response => response.json())
            .then(data => {
                const courseDropdown = document.getElementById("course_dropdown");
                courseDropdown.innerHTML = "<option disabled selected>Select course</option>";
                data.forEach(course => {
                    courseDropdown.innerHTML += `<option value="${course.CourseId}">${course.CourseName} (${course.CollegeName})</option>`;
                });
            })
            .catch(() => alert("Failed to load courses."));
    }

    function populateSubjects() {
        fetch("/Admin/GetSubjects")
            .then(response => response.json())
            .then(data => {
                const subjectDropdown = document.getElementById("subject_dropdown");
                subjectDropdown.innerHTML = "<option disabled selected>Select subject</option>";
                data.forEach(subject => {
                    subjectDropdown.innerHTML += `<option value="${subject.SubjectId}">${subject.SubjectCode} - ${subject.SubjectTitle}</option>`;
                });
            })
            .catch(() => alert("Failed to load subjects."));
    }

    // Submit curriculum data to server
    function submitCurriculum() {
        const year = parseInt(document.getElementById("year_level").value);
        const semester = parseInt(document.getElementById("semester").value);
        const courseId = parseInt(document.getElementById("course_dropdown").value);
        const subjectId = parseInt(document.getElementById("subject_dropdown").value);

        if (!year || !semester || !courseId || !subjectId) {
            alert("Please fill all fields correctly.");
            return;
        }

        fetch("/Admin/AddCurriculum", {
            method: "POST",
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ YearLevel: year, Semester: semester, CourseId: courseId, SubjectId: subjectId })
        })
            .then(response => response.json())
            .then(data => {
                alert(data.message);
                if (data.success) {
                // Optional: Reset form or hide modal after success
                document.getElementById("add_curriculum_subject").classList.remove("show");
                document.getElementById("year_level").value = '';
                document.getElementById("course_dropdown").selectedIndex = 0;
                document.getElementById("subject_dropdown").selectedIndex = 0;
                }
            })
            .catch(() => alert("An error occurred while saving."));
    }

    // Attach submit button event listener
    document.getElementById("submit_curriculum_btn").addEventListener("click", submitCurriculum);


    document.getElementById("button_view_curriculum").addEventListener("click", function () {
        event.preventDefault();
        const div = document.getElementById("view_curriculum");
        div.classList.add("show");
        div.hidden = false;

        populateCourses();

        // Clear curriculum container
        document.getElementById("curriculum_container").innerHTML = "";

        // Reset course select
        const courseSelect = document.getElementById("select_course");
        courseSelect.value = "";
    });

    function populateCourses() {
        fetch('/Admin/GetCourses')
            .then(res => res.json())
            .then(data => {
                const courseSelect = document.getElementById("select_course");
                courseSelect.innerHTML = '<option value="">-- Select Course --</option>';
                data.forEach(course => {
                    const option = document.createElement("option");
                    option.value = course.CourseId;
                    option.textContent = `${course.CourseName} (${course.CollegeName})`;
                    courseSelect.appendChild(option);
                });
            });
    }

    document.getElementById("select_course").addEventListener("change", function () {
        const courseId = this.value;
        if (!courseId) {
            document.getElementById("curriculum_container").innerHTML = "";
            return;
        }

        fetchCurriculumGroupedByYearSemester(courseId);
    });

    function fetchCurriculumGroupedByYearSemester(courseId) {
        fetch(`/Admin/GetCurriculumGroupedByCourse?courseId=${courseId}`)
            .then(res => res.json())
            .then(data => {
                const container = document.getElementById("curriculum_container");
                container.innerHTML = "";

                if (data.length === 0) {
                    container.innerHTML = "<p>No curriculum found for this course.</p>";
                    return;
                }

                data.forEach(group => {
                    // Create group container
                    const groupDiv = document.createElement("div");
                    groupDiv.className = "curriculum-group";

                    const header = document.createElement("h3");
                    header.textContent = `Year Level ${group.year_level} - Semester ${group.semester}`;
                    groupDiv.appendChild(header);

                    const table = document.createElement("table");
                    table.className = "curriculum-table"; // ✅ Apply the CSS class here

                    table.innerHTML = `
                        <thead>
                            <tr>
                                <th>Subject Code</th>
                                <th>Subject Title</th>
                                <th>Prerequisite(s)</th>
                                <th>Units</th>
                                <th>Lec Hours</th>
                                <th>Lab Hours</th>
                                <th>Total Hours</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    `;

                    const tbody = table.querySelector("tbody");

                    group.subjects.forEach(item => {
                        const totalHours = item.lec_hours + item.lab_hours;
                        const prereqText = item.prerequisites.length > 0 ? item.prerequisites.join(", ") : "None";

                        const tr = document.createElement("tr");
                        tr.innerHTML = `
                            <td>${item.subject_code}</td>
                            <td>${item.subject_title}</td>
                            <td>${prereqText}</td>
                            <td>${item.units}</td>
                            <td>${item.lec_hours}</td>
                            <td>${item.lab_hours}</td>
                            <td>${totalHours}</td>
                        `;
                        tbody.appendChild(tr);
                    });

                    groupDiv.appendChild(table);
                    container.appendChild(groupDiv); // Append the full group with header and table
                });
            });
    }

    document.getElementById("button_add_schedule").addEventListener("click", function () {
        const addScheduleDiv = document.getElementById("add_schedule");
        addScheduleDiv.hidden = !addScheduleDiv.hidden;

        if (!addScheduleDiv.hidden) {
            // Clear previous content and add form
            addScheduleDiv.innerHTML = `
            <h2>Add Schedule</h2>
            <div>
                <label>Day:</label>
                <select id="schedule_day">
                    <option value="Monday">Monday</option>
                    <option value="Tuesday">Tuesday</option>
                    <option value="Wednesday">Wednesday</option>
                    <option value="Thursday">Thursday</option>
                    <option value="Friday">Friday</option>
                    <option value="Saturday">Saturday</option>
                </select>
            </div>
            <div>
                <label>Start Time:</label>
                <input type="time" id="schedule_time_start" required>
            </div>
            <div>
                <label>End Time:</label>
                <input type="time" id="schedule_time_end" required>
            </div>
            <div>
                <label>Subject:</label>
                <select id="schedule_curriculum"></select>
            </div>
            <div>
                <label>Professor:</label>
                <select id="schedule_professor"></select>
            </div>
            <button id="submit_schedule">Submit Schedule</button>
            <p id="schedule_response"></p>
        `;

            // Load curriculum options
            fetch('/Admin/GetCurriculumsWithSubjects')
                .then(response => response.json())
                .then(data => {
                    const select = document.getElementById('schedule_curriculum');
                    select.innerHTML = '<option value="">Select Subject</option>';
                    data.forEach(item => {
                        const option = document.createElement('option');
                        option.value = item.CurriculumId;
                        option.textContent = `${item.SubjectCode} - ${item.SubjectTitle}`;
                        select.appendChild(option);
                    });
                });

            // Load professor options
            fetch('/Admin/GetProfessors')
                .then(response => response.json())
                .then(data => {
                    const select = document.getElementById('schedule_professor');
                    select.innerHTML = '<option value="">Select Professor</option>';
                    data.forEach(prof => {
                        const option = document.createElement('option');
                        option.value = prof.ProfessorId;
                        option.textContent = `${prof.ProfessorLname}, ${prof.ProfessorFname} ${prof.ProfessorMname || ''}`.trim();
                        select.appendChild(option);
                    });
                });

            // Handle form submission
            document.getElementById('submit_schedule').addEventListener('click', function () {
                const day = document.getElementById('schedule_day').value;
                const timeStart = document.getElementById('schedule_time_start').value;
                const timeEnd = document.getElementById('schedule_time_end').value;
                const curriculumId = document.getElementById('schedule_curriculum').value;
                const professorId = document.getElementById('schedule_professor').value;

                if (!day || !timeStart || !timeEnd || !curriculumId || !professorId) {
                    alert('Please fill all fields');
                    return;
                }

                const scheduleData = {
                    Day: day,
                    TimeStart: timeStart,
                    TimeEnd: timeEnd,
                    CurriculumId: curriculumId,
                    ProfessorId: professorId
                };

                fetch('/Admin/AddSchedule', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    },
                    body: JSON.stringify(scheduleData)
                })
                    .then(response => response.json())
                    .then(data => {
                        const responseEl = document.getElementById('schedule_response');
                        responseEl.textContent = data.message;
                        responseEl.style.color = data.success ? 'green' : 'red';

                        if (data.success) {
                            // Clear form
                            document.getElementById('schedule_time_start').value = '';
                            document.getElementById('schedule_time_end').value = '';
                            document.getElementById('schedule_curriculum').selectedIndex = 0;
                            document.getElementById('schedule_professor').selectedIndex = 0;
                        }
                    })
                    .catch(error => {
                        console.error('Error:', error);
                        document.getElementById('schedule_response').textContent = 'Error submitting schedule';
                        document.getElementById('schedule_response').style.color = 'red';
                    });
            });
        }
    });

});
