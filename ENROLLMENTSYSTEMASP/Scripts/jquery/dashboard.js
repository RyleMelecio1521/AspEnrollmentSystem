document.getElementById("button_enroll").addEventListener("click", function () {
    const enrollDiv = document.getElementById("enroll_content");
    enrollDiv.hidden = false;
});

document.getElementById("enroll_content_next").addEventListener("click", function (e) {
    e.preventDefault();
    loadStudyLoad();


    document.getElementById("enroll_content").hidden = true;
});

function updateCourses() {
    const collegeSelect = document.getElementById("college");
    const courseSelect = document.getElementById("courses");
    const collegeId = collegeSelect.value;

    // Clear existing options
    courseSelect.innerHTML = '<option value="">Loading...</option>';

    if (collegeId !== "") {
        fetch(`/Home/GetCoursesByCollege?collegeId=${collegeId}`)
            .then(response => response.json())
            .then(data => {
                courseSelect.innerHTML = '<option value="">Select a Course</option>';
                data.forEach(course => {
                    const option = document.createElement("option");
                    option.value = course.CourseID;
                    option.text = course.CourseName;
                    courseSelect.appendChild(option);
                });
            })
            .catch(error => {
                console.error("Error loading courses:", error);
                courseSelect.innerHTML = '<option value="">Error loading courses</option>';
            });
    } else {
        courseSelect.innerHTML = '<option value="">Select a College First</option>';
    }
}

function loadStudyLoad() {
    const courseId = document.getElementById("courses").value;
    const yearLevel = document.getElementById("year_level").value;
    const semesterText = document.getElementById("semester").value;
    const semester = semesterText === "1st" ? 1 : 2;

    if (!courseId || !yearLevel || !semester) {
        alert("Please select course, year level, and semester.");
        return;
    }

    fetch(`/Home/GetStudyLoad?courseId=${courseId}&yearLevel=${yearLevel}&semester=${semester}`)
        .then(res => res.json())
        .then(data => {
            const container = document.getElementById("custom_study_load");
            container.innerHTML = ""; // Clear previous

            if (data.length === 0) {
                container.innerHTML = "<p>No subjects found for the selected criteria.</p>";
            } else {
                data.forEach(subject => {
                    const subjectDiv = document.createElement("div");
                    subjectDiv.classList.add("subject-item");

                    // Subject checkbox HTML
                    subjectDiv.innerHTML = `
                        <h3>
                          <label>
                            <input type="checkbox" name="selected_subjects" value="${subject.SUBJECT_ID}" id="subject_checkbox_${subject.SUBJECT_ID}" />
                            ${subject.SUBJECT_CODE} - ${subject.SUBJECT_TITLE} (${subject.UNITS} units)
                          </label>
                        </h3>
                    `;

                    const subjectCheckbox = subjectDiv.querySelector(`#subject_checkbox_${subject.SUBJECT_ID}`);

                    // Schedule options or "No schedule"
                    if (subject.schedules.length > 0) {
                        const scheduleList = document.createElement("ul");
                        subject.schedules.forEach(sch => {
                            const li = document.createElement("li");
                            li.innerHTML = `
                              <label>
                                <input type="radio" name="schedule_${subject.SUBJECT_ID}" value="${sch.SCHEDULE_ID}" disabled />
                                ${sch.SCHEDULE_DAY} ${sch.time_start} - ${sch.time_end}
                              </label>
                            `;
                            scheduleList.appendChild(li);
                        });
                        subjectDiv.appendChild(scheduleList);
                    } else {
                        subjectCheckbox.disabled = true;
                        subjectDiv.innerHTML += "<p>No schedule available for this subject.</p>";
                    }

                    container.appendChild(subjectDiv);

                    const radios = subjectDiv.querySelectorAll(`input[type="radio"][name="schedule_${subject.SUBJECT_ID}"]`);
                    subjectCheckbox.addEventListener('change', () => {
                        if (subjectCheckbox.checked) {
                            radios.forEach(radio => radio.disabled = false);
                        } else {
                            radios.forEach(radio => {
                                radio.checked = false;
                                radio.disabled = true;
                            });
                        }
                    });
                });

                // Add a submit/save button at the end
                const submitBtn = document.createElement("button");
                submitBtn.type = "button";
                submitBtn.className = "btn btn-success mt-3";
                submitBtn.innerText = "Submit Enrollment";
                submitBtn.onclick = submitEnrollment;
                container.appendChild(submitBtn);
            }

            container.hidden = false;
        })
        .catch(err => {
            console.error("Error loading study load:", err);
            alert("Failed to load study load.");
        });
}


function hasScheduleConflict(selectedSchedules) {
    // Group schedules by day
    const schedulesByDay = {};
    selectedSchedules.forEach(schedule => {
        if (!schedulesByDay[schedule.day]) {
            schedulesByDay[schedule.day] = [];
        }
        schedulesByDay[schedule.day].push(schedule);
    });

    // Check for conflicts in each day
    for (const day in schedulesByDay) {
        const daySchedules = schedulesByDay[day];

        // Sort by start time
        daySchedules.sort((a, b) => a.startTime.localeCompare(b.startTime));

        // Check for overlaps
        for (let i = 1; i < daySchedules.length; i++) {
            const prev = daySchedules[i - 1];
            const current = daySchedules[i];

            if (current.startTime < prev.endTime) {
                return {
                    conflict: true,
                    message: `Schedule conflict on ${day} between:\n` +
                        `${prev.startTime}-${prev.endTime} and ${current.startTime}-${current.endTime}`
                };
            }
        }
    }
    
    return { conflict: false };
}



function submitEnrollment() {
    const subjects = [];
    const selectedSchedules = [];

    // Find all checked subject checkboxes
    document.querySelectorAll('input[name="selected_subjects"]:checked').forEach(subjectCheckbox => {
        const subjectId = parseInt(subjectCheckbox.value);
        const scheduleRadio = document.querySelector(`input[name="schedule_${subjectId}"]:checked`);

        if (scheduleRadio) {
            const scheduleId = parseInt(scheduleRadio.value);

            // Extract day and time text (example: "Wednesday 09:00 - 12:00")
            const labelText = scheduleRadio.parentElement.textContent.trim();
            const [day, timeRange] = labelText.split(" ");
            const [startTime, endTime] = timeRange.split(" - ");

            selectedSchedules.push({ day, startTime, endTime });

            subjects.push({ subjectId, scheduleId });
        }
    });

    if (subjects.length === 0) {
        alert("Please select at least one subject with a schedule");
        return;
    }

    const conflictCheck = hasScheduleConflict(selectedSchedules);
    if (conflictCheck.conflict) {
        alert(conflictCheck.message);
        return;
    }

    const enrollmentData = {
        courseId: parseInt(document.getElementById('courses').value),
        yearLevel: parseInt(document.getElementById('year_level').value),
        semester: document.getElementById('semester').value === '1st' ? 1 : 2,
        subjects: subjects
    };

    fetch('/Home/SubmitEnrollment', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(enrollmentData)
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                alert('Enrollment saved successfully!');
                window.location.href = '/Home/Dashboard';
            } else {
                alert('Error: ' + data.message);
            }
        })
        .catch(error => {
            console.error('Error:', error);
            alert('Failed to submit enrollment');
        });
}


document.getElementById("button_cor").addEventListener("click", function () {
    loadCOR();
});

function loadCOR() {
    fetch('/Home/GetStudentCOR')
        .then(response => response.json())
        .then(data => {
            const container = document.getElementById("view_cor");
            container.innerHTML = ""; // Clear previous content

            if (data.status === "Not Enrolled" && (!data.subjectsBySemester || Object.keys(data.subjectsBySemester).length === 0)) {
                container.innerHTML = `
                    <div class="cor-header">
                        <h2>Certificate of Registration</h2>
                        <p class="not-enrolled">You are not currently enrolled in any courses.</p>
                    </div>
                `;
            } else {
                // Create COR header with student info
                container.innerHTML = `
                    <div class="cor-header">
                        <h2>Certificate of Registration</h2>
                        <div class="cor-info">
                            <p><strong>Status:</strong> ${data.status}</p>
                            <p><strong>Course:</strong> ${data.course}</p>
                        </div>
                    </div>
                    <div id="cor-tables-container">
                        <!-- Semester tables will be added here -->
                    </div>
                `;

                const tablesContainer = document.getElementById("cor-tables-container");

                if (data.subjectsBySemester && Object.keys(data.subjectsBySemester).length > 0) {
                    for (const [semester, subjects] of Object.entries(data.subjectsBySemester)) {
                        if (subjects.length === 0) continue;

                        const semesterDiv = document.createElement("div");
                        semesterDiv.className = "semester-section";
                        semesterDiv.innerHTML = `
                            <h3 class="semester-title">${semester}</h3>
                            <table class="cor-table">
                                <thead>
                                    <tr>
                                        <th>Subject Code</th>
                                        <th>Subject Title</th>
                                        <th>Year Level</th>
                                        <th>Schedule</th>
                                        <th>Room</th>
                                    </tr>
                                </thead>
                                <tbody class="cor-subjects">
                                    <!-- Subjects will be added here -->
                                </tbody>
                            </table>
                        `;

                        const tbody = semesterDiv.querySelector(".cor-subjects");

                        subjects.forEach(subject => {
                            const row = document.createElement("tr");
                            const scheduleText = subject.ScheduleDay === "No schedule" ?
                                "No schedule" :
                                `${subject.ScheduleDay} ${subject.TimeStart} - ${subject.TimeEnd}`;

                            row.innerHTML = `
                                <td>${subject.SubjectCode}</td>
                                <td>${subject.SubjectTitle}</td>
                                <td>${subject.YearLevel}</td>
                                <td>${scheduleText}</td>
                                <td>${subject.Room || '-'}</td>
                            `;
                            tbody.appendChild(row);
                        });

                        tablesContainer.appendChild(semesterDiv);
                    }
                } else {
                    tablesContainer.innerHTML = `
                        <div class="no-subjects">No subjects enrolled</div>
                    `;
                }
            }

            // Hide other sections and show COR
            document.getElementById("enroll_content").hidden = true;
            document.getElementById("custom_study_load").hidden = true;
            document.getElementById("view_grades").hidden = true;
            container.hidden = false;
        })
        .catch(error => {
            console.error("Error loading COR:", error);
            alert("Failed to load your COR.");
        });
}

document.getElementById("button_grades").addEventListener("click", function () {
    loadGrades();
});

function loadGrades() {
    fetch('/Home/GetStudentGrades')
        .then(response => response.json())
        .then(data => {
            const container = document.getElementById("view_grades");
            container.innerHTML = ""; // Clear previous content

            if (data.status === "Not Enrolled" && (!data.gradesBySemester || Object.keys(data.gradesBySemester).length === 0)) {
                container.innerHTML = `
                    <div class="grades-header">
                        <h2>My Grades</h2>
                        <p class="not-enrolled">You are not currently enrolled in any courses.</p>
                    </div>
                `;
            } else {
                // Create grades header with student info
                container.innerHTML = `
                    <div class="grades-header">
                        <h2>My Grades</h2>
                        <div class="grades-info">
                            <p><strong>Status:</strong> ${data.status}</p>
                            <p><strong>Course:</strong> ${data.course}</p>
                        </div>
                    </div>
                    <div id="grades-tables-container">
                        <!-- Semester tables will be added here -->
                    </div>
                    <div class="grades-summary" id="grades-summary">
                        <!-- Summary will be added here -->
                    </div>
                `;

                const tablesContainer = document.getElementById("grades-tables-container");
                const summaryContainer = document.getElementById("grades-summary");

                let totalUnits = 0;
                let totalGradePoints = 0;
                let hasGrades = false;

                if (data.gradesBySemester && Object.keys(data.gradesBySemester).length > 0) {
                    for (const [semester, grades] of Object.entries(data.gradesBySemester)) {
                        if (grades.length === 0) continue;

                        const semesterDiv = document.createElement("div");
                        semesterDiv.className = "semester-section";
                        semesterDiv.innerHTML = `
                            <h3 class="semester-title">${semester}</h3>
                            <table class="grades-table">
                                <thead>
                                    <tr>
                                        <th>Subject Code</th>
                                        <th>Subject Title</th>
                                        <th>Units</th>
                                        <th>Grade</th>
                                        <th>Remarks</th>
                                    </tr>
                                </thead>
                                <tbody class="grades-subjects">
                                    <!-- Grades will be added here -->
                                </tbody>
                            </table>
                        `;

                        const tbody = semesterDiv.querySelector(".grades-subjects");
                        let semesterUnits = 0;
                        let semesterGradePoints = 0;

                        grades.forEach(grade => {
                            const row = document.createElement("tr");
                            const gradeValue = grade.FinalGrade !== null ? grade.FinalGrade.toFixed(2) : "-";
                            const remarks = grade.GradeRemarks || (grade.FinalGrade !== null ?
                                (grade.FinalGrade >= 75 ? "Passed" : "Failed") : "");

                            row.innerHTML = `
                                <td>${grade.SubjectCode}</td>
                                <td>${grade.SubjectTitle}</td>
                                <td>${grade.Units}</td>
                                <td>${gradeValue}</td>
                                <td>${remarks}</td>
                            `;
                            tbody.appendChild(row);

                            // Calculate for summary
                            if (grade.FinalGrade !== null) {
                                semesterUnits += grade.Units;
                                semesterGradePoints += grade.Units * grade.FinalGrade;
                                hasGrades = true;
                            }
                        });

                        // Add semester summary
                        if (semesterUnits > 0) {
                            const semesterGPA = (semesterGradePoints / semesterUnits).toFixed(2);
                            semesterDiv.innerHTML += `
                                <div class="semester-summary">
                                    <p><strong>Semester GPA:</strong> ${semesterGPA}</p>
                                </div>
                            `;
                        }

                        tablesContainer.appendChild(semesterDiv);
                        totalUnits += semesterUnits;
                        totalGradePoints += semesterGradePoints;
                    }

                    // Add overall summary if there are grades
                    if (hasGrades) {
                        const overallGPA = (totalGradePoints / totalUnits).toFixed(2);
                        summaryContainer.innerHTML = `
                            <h3>Overall Summary</h3>
                            <p><strong>Total Units:</strong> ${totalUnits}</p>
                            <p><strong>Overall GPA:</strong> ${overallGPA}</p>
                        `;
                    } else {
                        summaryContainer.innerHTML = `
                            <p class="no-grades">No grades available yet.</p>
                        `;
                    }
                } else {
                    tablesContainer.innerHTML = `
                        <div class="no-grades">No grades available yet.</div>
                    `;
                }
            }

            // Hide other sections and show grades
            document.getElementById("enroll_content").hidden = true;
            document.getElementById("custom_study_load").hidden = true;
            document.getElementById("view_cor").hidden = true;
            container.hidden = false;
        })
        .catch(error => {
            console.error("Error loading grades:", error);
            alert("Failed to load your grades.");
        });
}