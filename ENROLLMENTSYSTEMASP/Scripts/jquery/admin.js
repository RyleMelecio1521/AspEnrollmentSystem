document.getElementById("button_add_college").addEventListener("click", function () {
    const add_collegeDiv = document.getElementById("add_college");
    add_collegeDiv.hidden = !add_collegeDiv.hidden;

    console.log("SUCCESS!");
});

document.getElementById("button_add_course").addEventListener("click", function () {
    const add_collegeDiv = document.getElementById("add_college");
    add_collegeDiv.hidden = add_collegeDiv.hidden;

    const add_courseDiv = document.getElementById("add_course");
    add_courseDiv.hidden = !add_collegeDiv.hidden;
    console.log("SUCCESS!");
});


document.getElementById("button_add_professor").addEventListener("click", function () {
    const add_collegeDiv = document.getElementById("add_college");
    add_collegeDiv.hidden = add_collegeDiv.hidden;

    const add_courseDiv = document.getElementById("add_course");
    add_courseDiv.hidden = add_collegeDiv.hidden;

    const add_professorDiv = document.getElementById("add_professor");
    add_professorDiv.hidden = !add_professorDiv.hidden;
    console.log("SUCCESS!");
});


document.getElementById("button_add_subject").addEventListener("click", function () {
    const add_collegeDiv = document.getElementById("add_college");
    add_collegeDiv.hidden = add_collegeDiv.hidden;

    const add_courseDiv = document.getElementById("add_course");
    add_courseDiv.hidden = add_collegeDiv.hidden;

    const add_professorDiv = document.getElementById("add_professor");
    add_professorDiv.hidden = add_professorDiv.hidden;

    const add_subjectDiv = document.getElementById("add_subject");
    add_subjectDiv.hidden = !add_subjectDiv.hidden;
    console.log("SUCCESS!");
});

document.getElementById("button_add_schedule").addEventListener("click", function () {
    const add_collegeDiv = document.getElementById("add_college");
    add_collegeDiv.hidden = add_collegeDiv.hidden;

    const add_courseDiv = document.getElementById("add_course");
    add_courseDiv.hidden = add_collegeDiv.hidden;

    const add_professorDiv = document.getElementById("add_professor");
    add_professorDiv.hidden = add_professorDiv.hidden;

    const add_subjectDiv = document.getElementById("add_subject");
    add_subjectDiv.hidden = add_subjectDiv.hidden;

    const add_scheduleDiv = document.getElementById("add_schedule");
    add_scheduleDiv.hidden = !add_scheduleDiv.hidden;
    console.log("SUCCESS!");

});

document.getElementById("button_enroll_student").addEventListener("click", function () {
    const add_collegeDiv = document.getElementById("add_college");
    add_collegeDiv.hidden = add_collegeDiv.hidden;

    const add_courseDiv = document.getElementById("add_course");
    add_courseDiv.hidden = add_collegeDiv.hidden;

    const add_professorDiv = document.getElementById("add_professor");
    add_professorDiv.hidden = add_professorDiv.hidden;

    const add_subjectDiv = document.getElementById("add_subject");
    add_subjectDiv.hidden = add_subjectDiv.hidden;

    const add_scheduleDiv = document.getElementById("add_schedule");
    add_scheduleDiv.hidden = add_scheduleDiv.hidden;

    const enrollment_managementDiv = document.getElementById("enrollment_management");
    enrollment_managementDiv.hidden = !enrollment_managementDiv.hidden;
    loadPendingEnrollments();
    console.log("SUCCESS!");

});

function loadPendingEnrollments() {
    fetch('/Admin/GetPendingEnrollments')
        .then(response => response.json())
        .then(data => {
            const container = document.getElementById("enrollmentContent");
            container.innerHTML = "";

            if (data.length === 0) {
                container.innerHTML = "<p>No pending enrollments found.</p>";
                return;
            }

            const table = document.createElement("table");
            table.className = "table";
            table.innerHTML = `
                <thead>
                    <tr>
                        <th>Select</th>
                        <th>Student</th>
                        <th>Course</th>
                        <th>Year</th>
                        <th>Semester</th>
                        <th>Subjects</th>
                    </tr>
                </thead>
                <tbody id="enrollmentTableBody"></tbody>
            `;

            const tbody = table.querySelector("#enrollmentTableBody");

            data.forEach(enrollment => {
                const row = document.createElement("tr");
                row.dataset.enrollmentId = enrollment.EnrollmentId;

                // Create radio button for selection
                const selectCell = document.createElement("td");
                const radio = document.createElement("input");
                radio.type = "radio";
                radio.name = "enrollmentSelection";
                radio.value = enrollment.EnrollmentId;
                radio.onclick = () => {
                    selectedEnrollmentId = enrollment.EnrollmentId;
                };
                selectCell.appendChild(radio);

                // Create cells for student info
                const studentCell = document.createElement("td");
                studentCell.textContent = enrollment.StudentName;

                const courseCell = document.createElement("td");
                courseCell.textContent = enrollment.CourseName;

                const yearCell = document.createElement("td");
                yearCell.textContent = enrollment.YearLevel;

                const semesterCell = document.createElement("td");
                semesterCell.textContent = enrollment.Semester;

                // Create cell for subjects
                const subjectsCell = document.createElement("td");
                const subjectsTable = document.createElement("table");
                subjectsTable.className = "table table-sm";
                subjectsTable.innerHTML = `
                    <thead>
                        <tr>
                            <th>Code</th>
                            <th>Subject</th>
                            <th>Schedule</th>
                            <th>Professor</th>
                            <th>Room</th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                `;

                const subjectsTbody = subjectsTable.querySelector("tbody");

                enrollment.Subjects.forEach(subject => {
                    const subjectRow = document.createElement("tr");
                    subjectRow.innerHTML = `
                        <td>${subject.subject_code || 'N/A'}</td>
                        <td>${subject.subject_title || 'N/A'}</td>
                        <td>${subject.schedule_day || ''} ${subject.schedule_start || ''}-${subject.schedule_end || ''}</td>
                        <td>${subject.professor_name || 'N/A'}</td>
                        <td>${subject.professor_room || 'N/A'}</td>
                    `;
                    subjectsTbody.appendChild(subjectRow);
                });

                subjectsCell.appendChild(subjectsTable);

                // Append all cells to the row
                row.appendChild(selectCell);
                row.appendChild(studentCell);
                row.appendChild(courseCell);
                row.appendChild(yearCell);
                row.appendChild(semesterCell);
                row.appendChild(subjectsCell);

                tbody.appendChild(row);
            });

            container.appendChild(table);
        })
        .catch(error => {
            console.error("Error loading pending enrollments:", error);
            document.getElementById("enrollmentContent").innerHTML =
                "<p>Error loading pending enrollments. Please try again.</p>";
        });
}

// Handle the approve enrollment button click
document.getElementById("approveEnrollmentButton").addEventListener("click", function () {
    if (!selectedEnrollmentId) {
        alert("Please select a student to enroll");
        return;
    }

    if (!confirm("Are you sure you want to enroll this student?")) {
        return;
    }

    fetch('/Admin/ApproveEnrollment', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ enrollmentId: selectedEnrollmentId })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                alert("Student enrolled successfully!");
                // Refresh the list
                loadPendingEnrollments();
                selectedEnrollmentId = null;
            } else {
                alert("Error: " + data.message);
            }
        })
        .catch(error => {
            console.error("Error approving enrollment:", error);
            alert("Failed to enroll student. Please try again.");
        });
});

document.getElementById("button_grade_students").addEventListener("click", function () {
    // Hide other sections
    document.getElementById("add_college").hidden = true;
    document.getElementById("add_course").hidden = true;
    document.getElementById("add_professor").hidden = true;
    document.getElementById("add_subject").hidden = true;
    document.getElementById("add_schedule").hidden = true;
    document.getElementById("enrollment_management").hidden = true;

    // Show grading management
    const gradingManagementDiv = document.getElementById("grading_management");
    gradingManagementDiv.hidden = !gradingManagementDiv.hidden;

    // Load initial student list
    loadEnrolledStudents();
});

let selectedStudentId = null;
let selectedStudentName = null;

// Search students
document.getElementById("searchStudentBtn").addEventListener("click", function () {
    const searchTerm = document.getElementById("studentSearch").value;
    loadEnrolledStudents(searchTerm);
});

// Load enrolled students
function loadEnrolledStudents(searchTerm = "") {
    fetch(`/Admin/GetEnrolledStudents?searchTerm=${encodeURIComponent(searchTerm)}`)
        .then(response => response.json())
        .then(data => {
            const tbody = document.getElementById("studentsTableBody");
            tbody.innerHTML = "";

            if (data.length === 0) {
                tbody.innerHTML = "<tr><td colspan='5'>No students found</td></tr>";
                return;
            }

            data.forEach(student => {
                const row = document.createElement("tr");
                row.dataset.enrollmentId = student.EnrollmentId;

                // Radio button for selection
                const selectCell = document.createElement("td");
                const radio = document.createElement("input");
                radio.type = "radio";
                radio.name = "studentSelection";
                radio.value = student.EnrollmentId;
                radio.onclick = () => {
                    selectedStudentId = student.EnrollmentId;
                    selectedStudentName = student.StudentName;
                    loadStudentSubjects(student.EnrollmentId);
                };
                selectCell.appendChild(radio);

                // Student info cells
                const nameCell = document.createElement("td");
                nameCell.textContent = student.StudentName;

                const courseCell = document.createElement("td");
                courseCell.textContent = student.CourseName;

                const yearCell = document.createElement("td");
                yearCell.textContent = student.YearLevel;

                const semesterCell = document.createElement("td");
                semesterCell.textContent = student.Semester;

                // Append all cells
                row.appendChild(selectCell);
                row.appendChild(nameCell);
                row.appendChild(courseCell);
                row.appendChild(yearCell);
                row.appendChild(semesterCell);

                tbody.appendChild(row);
            });
        })
        .catch(error => {
            console.error("Error loading students:", error);
            document.getElementById("studentsTableBody").innerHTML =
                "<tr><td colspan='5'>Error loading students. Please try again.</td></tr>";
        });
}

// Load subjects for selected student
function loadStudentSubjects(enrollmentId) {
    fetch(`/Admin/GetStudentSubjects?enrollmentId=${enrollmentId}`)
        .then(response => response.json())
        .then(data => {
            const tbody = document.getElementById("subjectsTableBody");
            tbody.innerHTML = "";

            document.getElementById("selectedStudentName").textContent = selectedStudentName;
            document.getElementById("studentSubjectsSection").style.display = "block";

            if (data.length === 0) {
                tbody.innerHTML = "<tr><td colspan='7'>No subjects found for this student</td></tr>";
                return;
            }

            data.forEach(subject => {
                const row = document.createElement("tr");
                row.dataset.subjectId = subject.SubjectId;

                // Subject info cells
                const codeCell = document.createElement("td");
                codeCell.textContent = subject.SubjectCode;

                const titleCell = document.createElement("td");
                titleCell.textContent = subject.SubjectTitle;

                const unitsCell = document.createElement("td");
                unitsCell.textContent = subject.Units;

                const profCell = document.createElement("td");
                profCell.textContent = subject.Professor;

                const schedCell = document.createElement("td");
                schedCell.textContent = subject.Schedule;

                // Grade input cell
                const gradeCell = document.createElement("td");
                const gradeInput = document.createElement("input");
                gradeInput.type = "number";
                gradeInput.min = "0";
                gradeInput.max = "100";
                gradeInput.step = "0.01";
                gradeInput.value = subject.Grade;
                gradeInput.className = "grade-input";
                gradeCell.appendChild(gradeInput);

                // Remarks cell
                const remarksCell = document.createElement("td");
                remarksCell.textContent = subject.Remarks;

                // Append all cells
                row.appendChild(codeCell);
                row.appendChild(titleCell);
                row.appendChild(unitsCell);
                row.appendChild(profCell);
                row.appendChild(schedCell);
                row.appendChild(gradeCell);
                row.appendChild(remarksCell);

                tbody.appendChild(row);
            });
        })
        .catch(error => {
            console.error("Error loading subjects:", error);
            document.getElementById("subjectsTableBody").innerHTML =
                "<tr><td colspan='7'>Error loading subjects. Please try again.</td></tr>";
        });
}

// Save grades
document.getElementById("saveGradesBtn").addEventListener("click", function () {
    if (!selectedStudentId) {
        alert("Please select a student first");
        return;
    }

    const gradeInputs = document.querySelectorAll(".grade-input");
    const grades = [];

    gradeInputs.forEach(input => {
        const row = input.closest("tr");
        const subjectId = row.dataset.subjectId;
        const gradeValue = parseFloat(input.value) || 0;

        grades.push({
            SubjectId: parseInt(subjectId),
            Grade: gradeValue
        });
    });

    fetch('/Admin/SaveGrades', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({
            enrollmentId: selectedStudentId,
            grades: grades
        })
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                alert("Grades saved successfully!");
                // Reload subjects to update remarks
                loadStudentSubjects(selectedStudentId);
            } else {
                alert("Error: " + data.message);
            }
        })
        .catch(error => {
            console.error("Error saving grades:", error);
            alert("Failed to save grades. Please try again.");
        });
});