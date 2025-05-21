document.addEventListener("DOMContentLoaded", function () {
    // Toggle add_college form visibility
    document.getElementById("button_add_college").addEventListener("click", function () {
        const add_collegeDiv = document.getElementById("add_college");
        add_collegeDiv.hidden = !add_collegeDiv.hidden;

        console.log("SUCCESS!");
    });

    // Handle addCollegeForm submission
    document.getElementById("addCollegeForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const collegeName = document.getElementById("collegeName").value.trim();
        let messageDiv = document.getElementById("addCollegeMessage");

        if (!messageDiv) {
            messageDiv = document.createElement("div");
            messageDiv.id = "addCollegeMessage";
            messageDiv.style.marginTop = "10px";
            document.getElementById("addCollegeForm").appendChild(messageDiv);
        }

        if (!collegeName) {
            messageDiv.style.color = "red";
            messageDiv.textContent = "College name cannot be empty.";
            return;
        }

        const formData = new URLSearchParams();
        formData.append('CollegeName', collegeName);

        fetch('/Home/AddCollege', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'Accept': 'application/json'
            },
            body: formData.toString()
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    messageDiv.style.color = "green";
                    messageDiv.textContent = "College added successfully!";
                    document.getElementById("collegeName").value = "";
                } else {
                    messageDiv.style.color = "red";
                    messageDiv.textContent = data.message || "Failed to add college.";
                }
            })
            .catch(() => {
                messageDiv.style.color = "red";
                messageDiv.textContent = "An error occurred while adding the college.";
            });
    });


    document.getElementById("button_add_course").addEventListener("click", function () {
        const addCourseDiv = document.getElementById("add_course");
        addCourseDiv.hidden = !addCourseDiv.hidden;
        // Hide add_college if open
        document.getElementById("add_college").hidden = true;
    });

    // Submit addCourseForm
    document.getElementById("addCourseForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const courseName = document.getElementById("courseName").value.trim();
        const collegeId = parseInt(document.getElementById("collegeSelect").value);
        let messageDiv = document.getElementById("addCourseMessage");

        if (!messageDiv) {
            messageDiv = document.createElement("div");
            messageDiv.id = "addCourseMessage";
            messageDiv.style.marginTop = "10px";
            document.getElementById("addCourseForm").appendChild(messageDiv);
        }

        if (!courseName || !collegeId) {
            messageDiv.style.color = "red";
            messageDiv.textContent = "Please enter course name and select a college.";
            return;
        }

        const formData = new URLSearchParams();
        formData.append('CourseName', courseName);
        formData.append('CollegeId', collegeId);

        fetch('/Home/AddCourse', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'Accept': 'application/json'
            },
            body: formData.toString()
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    messageDiv.style.color = "green";
                    messageDiv.textContent = "Course added successfully!";
                    document.getElementById("courseName").value = "";
                    document.getElementById("collegeSelect").value = "";
                } else {
                    messageDiv.style.color = "red";
                    messageDiv.textContent = data.message || "Failed to add course.";
                }
            })
            .catch(() => {
                messageDiv.style.color = "red";
                messageDiv.textContent = "An error occurred while adding the course.";
            });
    });

    document.getElementById("button_add_professor").addEventListener("click", function () {
        const addProfessorDiv = document.getElementById("add_professor");
        addProfessorDiv.hidden = !addProfessorDiv.hidden;
        // Hide others
        document.getElementById("add_college").hidden = true;
        document.getElementById("add_course").hidden = true;
        console.log("Professor form toggled.");
    });

    document.getElementById("addProfessorForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const firstName = document.getElementById("profFirstName").value.trim();
        const lastName = document.getElementById("profLastName").value.trim();
        const middleName = document.getElementById("profMiddleName").value.trim();
        const professorRoom = document.getElementById("profRoom").value.trim();

        let messageDiv = document.getElementById("addProfessorMessage");
        if (!messageDiv) {
            messageDiv = document.createElement("div");
            messageDiv.id = "addProfessorMessage";
            messageDiv.style.marginTop = "10px";
            document.getElementById("addProfessorForm").appendChild(messageDiv);
        }

        if (!firstName || !lastName || !professorRoom) {
            messageDiv.style.color = "red";
            messageDiv.textContent = "First Name, Last Name, and Room are required.";
            return;
        }

        const formData = new URLSearchParams();
        formData.append('FirstName', firstName);
        formData.append('LastName', lastName);
        formData.append('MiddleName', middleName);
        formData.append('ProfessorRoom', professorRoom);

        fetch('/Home/AddProfessor', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'Accept': 'application/json'
            },
            body: formData.toString()
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    messageDiv.style.color = "green";
                    messageDiv.textContent = "Professor added successfully!";
                    document.getElementById("addProfessorForm").reset();
                } else {
                    messageDiv.style.color = "red";
                    messageDiv.textContent = data.message || "Failed to add professor.";
                }
            })
            .catch(() => {
                messageDiv.style.color = "red";
                messageDiv.textContent = "An error occurred while adding the professor.";
            });
    });


    document.getElementById("button_add_subject").addEventListener("click", function () {
        const addSubjectDiv = document.getElementById("add_subject");
        addSubjectDiv.hidden = !addSubjectDiv.hidden;

        // Hide other forms if visible
        document.getElementById("add_college").hidden = true;
        document.getElementById("add_course").hidden = true;
        document.getElementById("add_professor").hidden = true;

        console.log("Subject form toggled.");
    });

    document.getElementById("addSubjectForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const form = document.getElementById("addSubjectForm");
        const messageDivId = "addSubjectMessage";
        let messageDiv = document.getElementById(messageDivId);

        if (!messageDiv) {
            messageDiv = document.createElement("div");
            messageDiv.id = messageDivId;
            messageDiv.style.marginTop = "10px";
            form.appendChild(messageDiv);
        }

        const subjectCode = form.querySelector('[name="SubjectCode"]').value.trim();
        const subjectTitle = form.querySelector('[name="SubjectTitle"]').value.trim();
        const units = form.querySelector('[name="Units"]').value.trim();
        const lecHours = form.querySelector('[name="LecHours"]').value.trim();
        const labHours = form.querySelector('[name="LabHours"]').value.trim();
        const yearLevel = form.querySelector('[name="YearLevel"]').value.trim();
        const semester = form.querySelector('[name="Semester"]').value.trim();
        const professorId = form.querySelector('[name="ProfessorId"]').value.trim();
        const courseId = form.querySelector('[name="CourseId"]').value.trim();
        const prereqSelect = form.querySelector('[name="PrerequisiteIds"]');
        const selectedPrereqs = Array.from(prereqSelect.selectedOptions).map(opt => opt.value);

        if (!subjectCode || !subjectTitle || !units || !lecHours || !labHours || !yearLevel || !semester || !professorId || !courseId) {
            messageDiv.style.color = "red";
            messageDiv.textContent = "All fields except prerequisites are required.";
            return;
        }

        const formData = new URLSearchParams();
        formData.append("SubjectCode", subjectCode);
        formData.append("SubjectTitle", subjectTitle);
        formData.append("Units", units);
        formData.append("LecHours", lecHours);
        formData.append("LabHours", labHours);
        formData.append("YearLevel", yearLevel);
        formData.append("Semester", semester);
        formData.append("ProfessorId", professorId);
        formData.append("CourseId", courseId);
        selectedPrereqs.forEach(id => formData.append("PrerequisiteIds", id));

        fetch("/Home/AddSubject", {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded",
                "Accept": "application/json"
            },
            body: formData.toString()
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    messageDiv.style.color = "green";
                    messageDiv.textContent = "Subject added successfully!";
                    form.reset();
                } else {
                    messageDiv.style.color = "red";
                    messageDiv.textContent = data.message || "Failed to add subject.";
                }
            })
            .catch(() => {
                messageDiv.style.color = "red";
                messageDiv.textContent = "An error occurred while adding the subject.";
            });
    });

    document.getElementById("button_add_schedule").addEventListener("click", function () {
        document.getElementById("add_schedule").hidden = false;
        // Hide other forms
        document.getElementById("add_college").hidden = true;
        document.getElementById("add_course").hidden = true;
        document.getElementById("add_professor").hidden = true;
        document.getElementById("add_subject").hidden = true;
    });

    // Handle schedule form submission
    document.getElementById("addScheduleForm").addEventListener("submit", function (e) {
        e.preventDefault();

        const form = document.getElementById("addScheduleForm");
        const messageDivId = "addScheduleMessage";
        let messageDiv = document.getElementById(messageDivId);

        if (!messageDiv) {
            messageDiv = document.createElement("div");
            messageDiv.id = messageDivId;
            messageDiv.style.marginTop = "10px";
            form.appendChild(messageDiv);
        }

        const formData = new FormData(form);

        fetch("/Home/AddSchedule", {
            method: "POST",
            body: formData
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    messageDiv.style.color = "green";
                    messageDiv.textContent = "Schedule added successfully!";
                    form.reset();
                } else {
                    messageDiv.style.color = "red";
                    messageDiv.textContent = data.message || "Failed to add schedule.";
                }
            })
            .catch(() => {
                messageDiv.style.color = "red";
                messageDiv.textContent = "An error occurred while adding the schedule.";
            });
    });


    document.getElementById("button_enroll_student").addEventListener("click", function () {
        document.getElementById("enrollment_management").hidden = false;
        // Hide other forms
        document.getElementById("add_college").hidden = true;
        document.getElementById("add_course").hidden = true;
        document.getElementById("add_professor").hidden = true;
        document.getElementById("add_subject").hidden = true;
        document.getElementById("add_schedule").hidden = true;

        fetchStudentEnrollments();
    });


    function fetchStudentEnrollments() {
        fetch('/Home/GetAllStudentEnrollments')
            .then(response => response.json())
            .then(data => {
                const tableBody = document.querySelector("#studentEnrollmentTable tbody");
                tableBody.innerHTML = "";

                data.forEach(student => {
                    // Group subjects by enrollment
                    const enrollments = {};
                    student.subjects.forEach(subject => {
                        const key = `${student.stud_id}_${subject.enrollment_id}`;
                        if (!enrollments[key]) {
                            enrollments[key] = {
                                student: student,
                                subjects: [],
                                enrollment: subject
                            };
                        }
                        enrollments[key].subjects.push(subject);
                    });

                    // Create rows for each enrollment
                    Object.values(enrollments).forEach(enrollment => {
                        const firstSubject = enrollment.subjects[0];
                        const rowSpan = enrollment.subjects.length;

                        enrollment.subjects.forEach((subject, index) => {
                            const row = document.createElement("tr");

                            if (index === 0) {
                                // Student info cells (rowspan)
                                const studentIdCell = document.createElement("td");
                                studentIdCell.textContent = student.stud_id;
                                studentIdCell.rowSpan = rowSpan;
                                row.appendChild(studentIdCell);

                                const studentNameCell = document.createElement("td");
                                studentNameCell.textContent = `${student.first_name} ${student.last_name}`;
                                studentNameCell.rowSpan = rowSpan;
                                row.appendChild(studentNameCell);

                                const yearLevelCell = document.createElement("td");
                                yearLevelCell.textContent = firstSubject.enrollment_yr_level;
                                yearLevelCell.rowSpan = rowSpan;
                                row.appendChild(yearLevelCell);

                                const semesterCell = document.createElement("td");
                                semesterCell.textContent = firstSubject.enrollment_semester;
                                semesterCell.rowSpan = rowSpan;
                                row.appendChild(semesterCell);

                                const statusCell = document.createElement("td");
                                statusCell.textContent = firstSubject.enrollment_status;
                                statusCell.rowSpan = rowSpan;
                                row.appendChild(statusCell);
                            }

                            // Subject info
                            row.appendChild(createCell(subject.subject_code));
                            row.appendChild(createCell(subject.subject_title));
                            row.appendChild(createCell(subject.units));

                            // Professor
                            const professorCell = document.createElement("td");
                            professorCell.textContent = subject.professor_first_name
                                ? `${subject.professor_first_name} ${subject.professor_last_name}`
                                : "Not assigned";
                            row.appendChild(professorCell);

                            // Action button (only on first row)
                            if (index === 0) {
                                const actionCell = document.createElement("td");
                                actionCell.rowSpan = rowSpan;

                                const updateButton = document.createElement("button");
                                updateButton.className = "btn btn-primary";
                                updateButton.textContent = firstSubject.enrollment_status === "Not Enrolled"
                                    ? "Enroll Student"
                                    : "Update Status";

                                updateButton.addEventListener("click", function () {
                                    updateEnrollmentStatus(
                                        student.stud_id,
                                        firstSubject.enrollment_id,
                                        firstSubject.enrollment_status
                                    );
                                });

                                actionCell.appendChild(updateButton);
                                row.appendChild(actionCell);
                            }

                            tableBody.appendChild(row);
                        });
                    });
                });
            });
    }

    function updateEnrollmentStatus(studentId, enrollmentId, currentStatus) {
        const newStatus = currentStatus === "Not Enrolled" ? "Enrolled" : "Not Enrolled";

        if (confirm(`Are you sure you want to change this student's enrollment status to "${newStatus}"?`)) {
            // First check if this is a custom enrollment
            fetch(`/Home/GetEnrollmentType?enrollmentId=${enrollmentId}`)
                .then(response => response.json())
                .then(data => {
                    if (newStatus === "Enrolled" && !data.isCustomizable) {
                        // For regular enrollments, proceed directly
                        performStatusUpdate(studentId, enrollmentId, newStatus, null);
                    } else if (newStatus === "Enrolled" && data.isCustomizable) {
                        // For custom enrollments, ask for section preference
                        const useExisting = confirm("This is a custom enrollment. Would you like to assign to an existing section? (Cancel to create a new custom section)");

                        if (useExisting) {
                            // Show section selection dialog
                            showSectionSelectionDialog(studentId, enrollmentId);
                        } else {
                            // Create new custom section
                            const sectionName = prompt("Enter name for new custom section:", `Custom-${studentId}`);
                            if (sectionName) {
                                createCustomSection(sectionName, studentId, enrollmentId);
                            }
                        }
                    } else {
                        // For unenrolling, proceed directly
                        performStatusUpdate(studentId, enrollmentId, newStatus, null);
                    }
                });
        }
    }

    function createCell(text) {
        const cell = document.createElement("td");
        cell.textContent = text;
        return cell;
    }


    function showSectionSelectionDialog(studentId, enrollmentId) {
        fetch('/Home/GetAvailableSections')
            .then(response => response.json())
            .then(sections => {
                const sectionSelect = document.createElement('select');
                sectionSelect.id = 'sectionSelect';

                sections.forEach(section => {
                    const option = document.createElement('option');
                    option.value = section.sectionId;
                    option.textContent = section.sectionName;
                    sectionSelect.appendChild(option);
                });

                const dialog = document.createElement('div');
                dialog.style.position = 'fixed';
                dialog.style.top = '50%';
                dialog.style.left = '50%';
                dialog.style.transform = 'translate(-50%, -50%)';
                dialog.style.backgroundColor = 'white';
                dialog.style.padding = '20px';
                dialog.style.border = '1px solid #ccc';
                dialog.style.zIndex = '1000';

                dialog.innerHTML = `
                <h3>Select Section</h3>
                <div id="sectionSelectContainer"></div>
                <div style="margin-top: 10px;">
                    <button id="confirmSectionBtn" class="btn btn-primary">Confirm</button>
                    <button id="cancelSectionBtn" class="btn btn-secondary">Cancel</button>
                </div>
            `;

                dialog.querySelector('#sectionSelectContainer').appendChild(sectionSelect);
                document.body.appendChild(dialog);

                dialog.querySelector('#confirmSectionBtn').addEventListener('click', () => {
                    const sectionId = sectionSelect.value;
                    performStatusUpdate(studentId, enrollmentId, 'Enrolled', sectionId);
                    document.body.removeChild(dialog);
                });

                dialog.querySelector('#cancelSectionBtn').addEventListener('click', () => {
                    document.body.removeChild(dialog);
                });
            });
    }

    function createCustomSection(sectionName, studentId, enrollmentId) {
        fetch('/Home/CreateCustomSection', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                sectionName: sectionName,
                studentId: studentId
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    performStatusUpdate(studentId, enrollmentId, 'Enrolled', data.sectionId);
                } else {
                    alert('Failed to create custom section: ' + (data.message || 'Unknown error'));
                }
            });
    }

    function performStatusUpdate(studentId, enrollmentId, newStatus, sectionId) {
        fetch('/Home/UpdateEnrollmentWithSection', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                enrollmentId: enrollmentId,
                studentId: studentId,
                newStatus: newStatus,
                sectionId: sectionId
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    alert("Enrollment status updated successfully!");
                    fetchStudentEnrollments(); // Refresh the table
                } else {
                    alert("Failed to update enrollment status: " + (data.message || "Unknown error"));
                }
            })
            .catch(error => {
                alert("Error updating enrollment status: " + error.message);
            });
    }

    document.getElementById("button_grade_students").addEventListener("click", function () {
        document.getElementById("grading_management").hidden = !document.getElementById("grading_management").hidden;
    });

    // When student is selected, load their subjects
    document.getElementById("studentSelect").addEventListener("change", function () {
        const studentId = this.value;
        if (!studentId) {
            document.getElementById("subjectsTable").style.display = "none";
            return;
        }

        fetch(`/Home/GetStudentSubjects?studentId=${studentId}`)
            .then(response => response.json())
            .then(data => {
                const tbody = document.getElementById("subjectsTableBody");
                tbody.innerHTML = "";

                data.forEach(subject => {
                    const row = document.createElement("tr");
                    row.innerHTML = `
                        <td>${subject.subject_code}</td>
                        <td>${subject.subject_title}</td>
                        <td>${subject.units}</td>
                        <td>${subject.professor_first_name} ${subject.professor_last_name}</td>
                        <td>
                            <input type="number" class="grade-input" 
                                   min="1.0" max="5.0" step="0.1" 
                                   value="${subject.grade || ''}"
                                   data-subject-id="${subject.subject_id}">
                        </td>
                        <td class="remarks-cell">${subject.remarks || ''}</td>
                        <td>
                            <button class="btn-save-grade" 
                                    data-student-id="${studentId}"
                                    data-subject-id="${subject.subject_id}">
                                Save
                            </button>
                        </td>
                    `;
                    tbody.appendChild(row);
                });

                // Add event listeners to save buttons
                document.querySelectorAll(".btn-save-grade").forEach(btn => {
                    btn.addEventListener("click", saveGrade);
                });

                document.getElementById("subjectsTable").style.display = "block";
            });
    });

    function saveGrade(e) {
        const btn = e.target;
        const studentId = btn.getAttribute("data-student-id");
        const subjectId = btn.getAttribute("data-subject-id");
        const gradeInput = document.querySelector(`.grade-input[data-subject-id="${subjectId}"]`);
        const grade = gradeInput.value;

        if (!grade || grade < 1.0 || grade > 5.0) {
            alert("Please enter a valid grade between 1.0 and 5.0");
            return;
        }

        fetch("/Home/SaveGrade", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify({
                stud_id: studentId,
                subject_id: subjectId,
                grade: grade
            })
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    alert("Grade saved successfully!");
                    // Update remarks
                    const row = btn.closest("tr");
                    row.querySelector(".remarks-cell").textContent = data.remarks;
                } else {
                    alert("Error saving grade: " + data.message);
                }
            });
    }

    document.getElementById("button_manage_sections").addEventListener("click", function () {
        hideAllAdminSections();
        document.getElementById("section_management").hidden = false;
        loadAllSections();
    });

    function loadAllSections() {
        fetch('/Home/GetAllSections')
            .then(response => response.json())
            .then(sections => {
                const sectionList = document.getElementById('sectionList');
                sectionList.innerHTML = '';

                sections.forEach(section => {
                    const sectionItem = document.createElement('a');
                    sectionItem.href = '#';
                    sectionItem.className = 'list-group-item section-item';
                    sectionItem.dataset.sectionid = section.SectionId;
                    sectionItem.textContent = section.SectionName;
                    sectionItem.addEventListener('click', function () {
                        loadStudentsInSection(section.SectionId);
                    });
                    sectionList.appendChild(sectionItem);
                });
            })
            .catch(error => console.error('Error loading sections:', error));
    }

    function loadStudentsInSection(sectionId) {
        $('#studentList').empty();
        $('#studentTable').hide();

        fetch(`/Home/GetStudentsInSection?sectionId=${sectionId}`)
            .then(response => response.json())
            .then(students => {
                if (students.length > 0) {
                    const studentList = document.getElementById('studentList');
                    students.forEach(student => {
                        const row = document.createElement('tr');
                        row.innerHTML = `
                        <td>${student.StudentId}</td>
                        <td>${student.LastName}, ${student.FirstName}</td>
                        <td>
                            <button class="btn btn-danger btn-sm remove-student" 
                                    data-studentid="${student.StudentId}"
                                    data-sectionid="${sectionId}">
                                Remove All Enrollments
                            </button>
                        </td>
                    `;
                        studentList.appendChild(row);
                    });
                    $('#studentTable').show();
                } else {
                    document.getElementById('studentListContainer').innerHTML =
                        '<p class="text-muted">No students in this section</p>';
                }
            })
            .catch(error => console.error('Error loading students:', error));
    }

    // Handle remove student button clicks
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('remove-student')) {
            const studentId = e.target.dataset.studentid;
            const sectionId = e.target.dataset.sectionid;
            const row = e.target.closest('tr');

            if (confirm(`Are you sure you want to remove ALL enrollments for student ${studentId} from this section?`)) {
                fetch('/Home/RemoveStudentFromSection', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    },
                    body: JSON.stringify({
                        studentId: studentId,
                        sectionId: sectionId
                    })
                })
                    .then(response => response.json())
                    .then(data => {
                        if (data.success) {
                            alert(`Successfully removed ${data.count} enrollments for student ${studentId}`);
                            row.style.transition = 'opacity 0.3s';
                            row.style.opacity = '0';
                            setTimeout(() => {
                                row.remove();
                                // If no more students, show message
                                if ($('#studentList tr').length === 0) {
                                    $('#studentTable').hide();
                                    $('#studentListContainer').html('<p class="text-muted">No students in this section</p>');
                                }
                            }, 300);
                        } else {
                            alert('Error: ' + (data.message || "Failed to remove student"));
                        }
                    })
                    .catch(error => console.error('Error removing student:', error));
            }
        }
    });

    // Add this to your hideAllAdminSections function
    function hideAllAdminSections() {
        document.getElementById("add_college").hidden = true;
        document.getElementById("add_course").hidden = true;
        document.getElementById("add_professor").hidden = true;
        document.getElementById("add_subject").hidden = true;
        document.getElementById("add_schedule").hidden = true;
        document.getElementById("enrollment_management").hidden = true;
        document.getElementById("grading_management").hidden = true;
        document.getElementById("section_management").hidden = true;
    }


});


document.getElementById("button_statistics").addEventListener("click", function () {
    document.getElementById("statistics").hidden = false;

    // Hide other forms
    document.getElementById("add_schedule").hidden = true;
    document.getElementById("add_college").hidden = true;
    document.getElementById("add_course").hidden = true;
    document.getElementById("add_professor").hidden = true;
    document.getElementById("add_subject").hidden = true;

    console.log("STATISTICS WAS PRESSED");

    // Fetch statistics from controller
    fetch("/Home/GetEnrollmentStatistics")
        .then(response => {
            if (!response.ok) {
                throw new Error("Network response was not OK");
            }
            return response.json();
        })
        .then(data => {
            console.log("Enrollment Statistics:", data);

            const statsDiv = document.getElementById("statistics");

            // Create enrolled by college badges
            const collegeHTML = data.EnrolledByCollege.map(college => `
                <div class="stat-item">${college.CollegeName}: ${college.Count}</div>
            `).join('');

            // Create enrolled by course badges or fallback
            let courseHTML = "<p>Not available.</p>";
            if (Array.isArray(data.EnrolledByCourse) && data.EnrolledByCourse.length > 0) {
                courseHTML = data.EnrolledByCourse.map(course => `
                    <div class="stat-item">${course.CourseName}: ${course.Count}</div>
                `).join('');
            }

            // Set the full inner HTML with circle and badges
            statsDiv.innerHTML = `
                <div class="stat-circle">
                    <div class="stat-number">${data.TotalEnrolled}</div>
                    <div class="stat-label">Total Enrolled</div>
                </div>

                <div class="stat-group">
                    <h3>Enrolled Students by College</h3>
                    <div class="stat-list">
                        ${collegeHTML}
                    </div>
                </div>

                <div class="stat-group">
                    <h3>Enrolled Students by Course</h3>
                    <div class="stat-list">
                        ${courseHTML}
                    </div>
                </div>
            `;
        })
        .catch(error => {
            console.error("Error fetching statistics:", error);
            document.getElementById("statistics").innerHTML = "<p style='color:red;'>An error occurred while loading statistics.</p>";
        });
});