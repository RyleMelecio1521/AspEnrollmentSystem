document.addEventListener('DOMContentLoaded', function () {
    const student = {
        FirstName: document.querySelector('h1').textContent.replace('Welcome, ', '').split(' ')[0],
        LastName: document.querySelector('h1').textContent.replace('Welcome, ', '').split(' ')[1],
        StudId: document.getElementById('studentId').value
    };
    sessionStorage.setItem('student', JSON.stringify(student));
});


let fetchedStudyLoad = [];
let enrollmentData = {};

document.getElementById("button_enroll").addEventListener("click", function () {
    const enrollDiv = document.getElementById("enroll_content");
    enrollDiv.hidden = false;
});


function updateCourses() {
    const collegeSelect = document.getElementById("college");
    const coursesSelect = document.getElementById("courses");
    const selectedCollege = collegeSelect.value;

    console.log(typeof selectedCollege, selectedCollege);

    if (!selectedCollege) {
        coursesSelect.innerHTML = '<option value="">Please select a college first</option>';
        return;
    }

    coursesSelect.innerHTML = '<option value="">Loading courses...</option>';

    fetch(`/Home/GetCoursesByCollege?collegeId=${encodeURIComponent(selectedCollege)}`)
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok, status: ' + response.status);
            }
            return response.json();
        })
        .then(data => {
            if (data.error) {
                console.error("Server error:", data.error);
                throw new Error(data.error);
            }

            coursesSelect.innerHTML = '';
            if (data.length > 0) {
                data.forEach(course => {
                    const option = document.createElement("option");
                    option.value = course.course_id;
                    option.text = course.course_name;
                    coursesSelect.appendChild(option);
                });
            } else {
                coursesSelect.innerHTML = '<option value="">No courses available</option>';
            }
        })
        .catch(error => {
            console.error('Error fetching courses:', error);
            coursesSelect.innerHTML = '<option value="">Failed to load courses</option>';
        });
}

document.getElementById("enroll_content_next").addEventListener("click", function (event) {
    event.preventDefault();

    enrollmentData = {
        college: document.getElementById("college").value,
        course: document.getElementById("courses").value,
        yearLevel: document.getElementById("year_level").value,
        semester: document.getElementById("semester").value
    };

    console.log("Saved enrollment data:", enrollmentData);

});

document.getElementById("enroll_content_next").addEventListener("click", function (event) {
    event.preventDefault();

    enrollmentData = {
        college: document.getElementById("college").value,
        course: document.getElementById("courses").value,
        yearLevel: document.getElementById("year_level").value,
        semester: document.getElementById("semester").value
    };

    console.log("Saved enrollment data:", enrollmentData);

    const enrollDiv = document.getElementById("enroll_content");
    enrollDiv.hidden = true;

    const study_load_btnDiv = document.getElementById("study_load_btn");
    study_load_btnDiv.hidden = false;
});



document.getElementById("button_regular_load").addEventListener("click", function () {
    const enrollDiv = document.getElementById("enroll_content");
    enrollDiv.hidden = true;

    const study_load_btnDiv = document.getElementById("study_load_btn");
    study_load_btnDiv.hidden = true;

    const regular_study_loadDiv = document.getElementById("regular_study_load");
    regular_study_loadDiv.hidden = false;

    fetchStudyLoad();
});


document.getElementById("button_custom_load").addEventListener("click", function () {
    const enrollDiv = document.getElementById("enroll_content");
    enrollDiv.hidden = true;

    const study_load_btnDiv = document.getElementById("study_load_btn");
    study_load_btnDiv.hidden = true;

    const regular_study_loadDiv = document.getElementById("regular_study_load");
    regular_study_loadDiv.hidden = true;

    const custom_study_loadDiv = document.getElementById("custom_study_load");
    custom_study_loadDiv.hidden = false;

    loadCustomStudyLoad(parseInt(enrollmentData.yearLevel), enrollmentData.semester, parseInt(enrollmentData.course));
});


function fetchStudyLoad() {
    const yearLevel = enrollmentData.yearLevel;
    const semester = enrollmentData.semester;
    const courseId = enrollmentData.course;

    $.getJSON('/Home/GetStudyLoad', { yearLevel, semester, courseId }, function (data) {
        const tbody = $('#regular_study_load table tbody');
        tbody.empty();

        data.forEach(item => {
            tbody.append(`
                <tr>
                    <td>${item.subject_id}</td>
                    <td>${item.subject_code}</td>
                    <td>${item.subject_title}</td>
                    <td>${item.units}</td>
                    <td>${item.lec_hours}</td>
                    <td>${item.lab_hours}</td>
                    <td>${item.professor_room}</td>
                </tr>
            `);
        });
    });
}

document.getElementById("btn_study_load").addEventListener("click", function () {
    const college = enrollmentData.college;
    const yearLevel = enrollmentData.yearLevel;
    const semester = enrollmentData.semester;
    const courseId = enrollmentData.course;

    if (!college || !yearLevel || !semester || !courseId) {
        alert("Please fill in all enrollment details.");
        return;
    }

    const studentId = document.getElementById("studentId").value;
    if (!studentId) {
        alert("Student ID not found.");
        return;
    }

    // Get all subjects from the table (for regular study load, we enroll in all)
    const studyLoad = [];
    document.querySelectorAll('#regular_study_load tbody tr').forEach(row => {
        const subjectId = row.cells[0].textContent;
        studyLoad.push({
            subject_id: parseInt(subjectId),
            section_id: null // No section selection for regular study load
        });
    });

    const payload = {
        StudentId: parseInt(studentId),
        CollegeId: parseInt(college),
        YearLevel: yearLevel,
        Semester: semester,
        StudyLoadType: "Regular",
        StudyLoad: studyLoad
    };

    console.log("Sending payload:", payload);

    fetch('/Home/EnrollStudent', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(payload)
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                alert("Enrollment successful! Your subjects will be assigned sections by the admin.");
                window.location.href = '/Home/Dashboard';
            } else {
                alert("Enrollment failed: " + (data.message || "Unknown error"));
            }
        })
        .catch(error => {
            console.error("Error:", error);
            alert("Error submitting enrollment.");
        });
});


async function loadCustomStudyLoad(yearLevel, semester, courseId) {
    const tbody = document.getElementById('custom_study_load_tbody');
    tbody.innerHTML = '';

    const response = await fetch(`/Home/GetCustomStudyLoad?yearLevel=${yearLevel}&semester=${semester}&courseId=${courseId}`);
    const subjects = await response.json();

    subjects.forEach(subj => {
        const tr = document.createElement('tr');

        // Checkbox cell
        const selectTd = document.createElement('td');
        const checkbox = document.createElement('input');
        checkbox.type = 'checkbox';
        checkbox.name = 'subject_ids';
        checkbox.value = subj.subject_id;
        checkbox.classList.add('subject-checkbox');
        checkbox.dataset.subjectId = subj.subject_id;
        selectTd.appendChild(checkbox);
        tr.appendChild(selectTd);

        // Subject info cells
        ['subject_id', 'subject_code', 'subject_title', 'units', 'lec_hours', 'lab_hours'].forEach(key => {
            const td = document.createElement('td');
            td.textContent = subj[key];
            tr.appendChild(td);
        });

        // Schedule select dropdown cell
        const scheduleTd = document.createElement('td');
        const select = document.createElement('select');
        select.name = `schedule_for_${subj.subject_id}`;
        select.classList.add('schedule-select');
        select.dataset.subjectId = subj.subject_id;
        select.disabled = true;

        const defaultOption = document.createElement('option');
        defaultOption.value = '';
        defaultOption.textContent = 'Select Schedule';
        select.appendChild(defaultOption);

        subj.schedules.forEach(sch => {
            const option = document.createElement('option');
            option.value = sch.schedule_id;
            option.dataset.sectionId = sch.section_id;
            option.textContent = `${sch.schedule_day} ${sch.start_time}-${sch.end_time} (${sch.section_name})`;
            select.appendChild(option);
        });

        scheduleTd.appendChild(select);
        tr.appendChild(scheduleTd);

        tbody.appendChild(tr);
    });

    // Add event listeners for checkboxes
    document.querySelectorAll('.subject-checkbox').forEach(checkbox => {
        checkbox.addEventListener('change', function () {
            const subjectId = this.dataset.subjectId;
            const scheduleSelect = document.querySelector(`select[name="schedule_for_${subjectId}"]`);
            scheduleSelect.disabled = !this.checked;

            // Validate at least one subject is selected
            const anyChecked = document.querySelectorAll('.subject-checkbox:checked').length > 0;
            document.getElementById('btn_custom_enroll').disabled = !anyChecked;
        });
    });
}

document.getElementById("btn_custom_enroll").addEventListener("click", function (e) {
    e.preventDefault();

    const college = enrollmentData.college;
    const yearLevel = enrollmentData.yearLevel;
    const semester = enrollmentData.semester;
    const courseId = enrollmentData.course;

    if (!college || !yearLevel || !semester || !courseId) {
        alert("Please fill in all enrollment details.");
        return;
    }

    const studentId = document.getElementById("studentId").value;
    if (!studentId) {
        alert("Student ID not found.");
        return;
    }

    // Get selected subjects and their schedules
    const studyLoad = [];
    document.querySelectorAll('.subject-checkbox:checked').forEach(checkbox => {
        const subjectId = checkbox.dataset.subjectId;
        const scheduleSelect = document.querySelector(`select[name="schedule_for_${subjectId}"]`);

        if (scheduleSelect.value === '') {
            alert(`Please select a schedule for subject ${subjectId}`);
            return;
        }

        const selectedOption = scheduleSelect.options[scheduleSelect.selectedIndex];
        studyLoad.push({
            subject_id: parseInt(subjectId),
            section_id: parseInt(selectedOption.dataset.sectionId),
            schedule_id: parseInt(scheduleSelect.value)
        });
    });

    if (studyLoad.length === 0) {
        alert("Please select at least one subject with a schedule.");
        return;
    }

    const payload = {
        StudentId: parseInt(studentId),
        CollegeId: parseInt(college),
        YearLevel: yearLevel,
        Semester: semester,
        StudyLoadType: "Custom",
        StudyLoad: studyLoad
    };

    console.log("Sending payload:", payload);

    fetch('/Home/EnrollStudent', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(payload)
    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                alert("Enrollment successful!");
                window.location.href = '/Home/Dashboard';
            } else {
                alert("Enrollment failed: " + (data.message || "Unknown error"));
            }
        })
        .catch(error => {
            console.error("Error:", error);
            alert("Error submitting enrollment.");
        });
});

document.getElementById("button_grades").addEventListener("click", function () {
    // Hide other sections
    document.getElementById("enroll_content").hidden = true;
    document.getElementById("study_load_btn").hidden = true;
    document.getElementById("regular_study_load").hidden = true;
    document.getElementById("custom_study_load").hidden = true;

    // Show grades section
    const gradesDiv = document.getElementById("view_grades");
    gradesDiv.hidden = false;

    // Load grades
    loadStudentGrades();
});

function loadStudentGrades() {
    const studentId = document.getElementById("studentId").value;
    const gradesContainer = document.getElementById("grades_container");

    // Show loading message
    gradesContainer.innerHTML = "<p>Loading grades...</p>";

    fetch(`/Home/GetStudentGrades?studentId=${studentId}`)
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.json();
        })
        .then(data => {
            if (data.error) {
                gradesContainer.innerHTML = `<p class="error">Error: ${data.error}</p>`;
                return;
            }

            if (data.length === 0) {
                gradesContainer.innerHTML = "<p>No enrolled subjects found.</p>";
                return;
            }

            // Group by semester
            const groupedBySemester = {};
            data.forEach(subject => {
                if (!groupedBySemester[subject.enrollment_semester]) {
                    groupedBySemester[subject.enrollment_semester] = [];
                }
                groupedBySemester[subject.enrollment_semester].push(subject);
            });

            // Create HTML for each semester
            let html = '';
            for (const semester in groupedBySemester) {
                html += `<h2>${semester} Semester</h2>`;
                html += `<table class="grades-table">
                    <thead>
                        <tr>
                            <th>Subject Code</th>
                            <th>Subject Title</th>
                            <th>Units</th>
                            <th>Grade</th>
                            <th>Remarks</th>
                        </tr>
                    </thead>
                    <tbody>`;

                groupedBySemester[semester].forEach(subject => {
                    html += `<tr>
                        <td>${subject.subject_code}</td>
                        <td>${subject.subject_title}</td>
                        <td>${subject.units}</td>
                        <td>${subject.grade !== null ? subject.grade : 'N/A'}</td>
                        <td>${subject.remarks || 'N/A'}</td>
                    </tr>`;
                });

                html += `</tbody></table>`;
            }

            gradesContainer.innerHTML = html;
        })
        .catch(error => {
            console.error('Error loading grades:', error);
            gradesContainer.innerHTML = `<p class="error">Error loading grades: ${error.message}</p>`;
        });
}

document.getElementById("button_cor").addEventListener("click", function () {
    console.log("HELLO COR");
    // Hide other sections
    document.getElementById("enroll_content").hidden = true;
    document.getElementById("study_load_btn").hidden = true;
    document.getElementById("regular_study_load").hidden = true;
    document.getElementById("custom_study_load").hidden = true;
    document.getElementById("view_grades").hidden = true;

    // Show COR section
    const corDiv = document.getElementById("view_cor");
    corDiv.hidden = false;


    const student = JSON.parse(sessionStorage.getItem("student"));
    const studId = student.StudId;
    console.log(`[DEBUG] Fetching COR for Student ID: ${studId}`);

    fetch(`/Home/GetStudentCOR?studentId=${studId}`)
        .then(response => {
            if (!response.ok) throw new Error("Failed to load COR data.");
            return response.json();
        })
        .then(data => {
            console.log("[DEBUG] COR data received:", data);

            const container = document.getElementById("cor_container");
            if (data.error) {
                container.innerHTML = `<p style="color:red;">${data.error}</p>`;
                return;
            }

            if (data.length === 0) {
                container.innerHTML = "<p>No enrolled subjects found.</p>";
                return;
            }

            container.innerHTML = `
                <table border="1" cellpadding="5" cellspacing="0">
                    <thead>
                        <tr>
                            <th>Subject Code</th>
                            <th>Title</th>
                            <th>Units</th>
                            <th>Day</th>
                            <th>Time</th>
                            <th>Professor</th>
                            <th>Room</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${data.map(subject => `
                            <tr>
                                <td>${subject.SubjectCode}</td>
                                <td>${subject.SubjectTitle}</td>
                                <td>${subject.Units}</td>
                                <td>${subject.Day}</td>
                                <td>${subject.StartTime} - ${subject.EndTime}</td>
                                <td>${subject.Professor}</td>
                                <td>${subject.ProfessorRoom}</td>
                            </tr>
                        `).join('')}
                    </tbody>
                </table>
            `;
        })
        .catch(error => {
            console.error("[ERROR] Failed to load COR:", error);
            document.getElementById("cor_container").innerHTML = `<p style="color:red;">Error loading COR.</p>`;
        });

});



