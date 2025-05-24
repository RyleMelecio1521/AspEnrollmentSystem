document.addEventListener("DOMContentLoaded", () => {
    const enrollButton = document.getElementById("button_enroll");
    const enrollContentDiv = document.getElementById("enroll_content");
    const collegeSelect = document.getElementById("college");
    const courseSelect = document.getElementById("courses");
    const nextButton = document.getElementById("enroll_content_next");
    const studyLoadContainer = document.getElementById("custom_study_load");
    const corButton = document.getElementById("button_cor");
    const viewCorDiv = document.getElementById("view_cor");

    // Toggle enrollment form
    enrollButton.addEventListener("click", () => {
        enrollContentDiv.hidden = !enrollContentDiv.hidden;
        console.log("SUCCESS!");
    });

    // Load colleges into dropdown
    fetch('/Home/GetColleges')
        .then(res => res.json())
        .then(data => {
            data.forEach(college => {
                const option = document.createElement('option');
                option.value = college.CollegeId;
                option.textContent = college.CollegeName;
                collegeSelect.appendChild(option);
            });
        })
        .catch(error => console.error("Error fetching colleges:", error));

    // Load courses when college changes
    collegeSelect.addEventListener("change", () => {
        const collegeId = collegeSelect.value;
        courseSelect.innerHTML = '<option value="">Select a Course</option>';

        if (collegeId) {
            fetch(`/Home/GetCourses?collegeId=${collegeId}`)
                .then(res => res.json())
                .then(data => {
                    data.forEach(course => {
                        const option = document.createElement('option');
                        option.value = course.CourseId;
                        option.textContent = course.CourseName;
                        courseSelect.appendChild(option);
                    });
                })
                .catch(error => console.error("Error fetching courses:", error));
        }
    });

    // Load curriculum with schedules
    nextButton.addEventListener("click", () => {
        const courseId = courseSelect.value;
        const yearLevel = document.getElementById("year_level").value;
        const semester = document.getElementById("semester").value;

        if (!courseId) {
            alert("Please select a course.");
            return;
        }

        enrollContentDiv.hidden = true;

        fetch('/Home/GetCurriculumWithSchedules', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            body: new URLSearchParams({
                courseId,
                yearLevel,
                semester
            })
        })
            .then(res => res.json())
            .then(data => {
                studyLoadContainer.innerHTML = '';
                studyLoadContainer.style.display = 'block';

                if (data.length === 0) {
                    studyLoadContainer.innerHTML = '<p>No subjects found.</p>';
                    return;
                }

                let html = '<h2>Study Load</h2><form id="studyLoadForm">';

                data.forEach(subject => {
                    const hasSchedules = subject.schedules.length > 0;

                    html += `
                        <div class="subject-block">
                            <label>
                                <input type="checkbox" name="subjects" value="${subject.curriculum_id}" ${hasSchedules ? '' : 'disabled'} class="subject-checkbox">
                                <strong>${subject.subject_code}</strong> - ${subject.subject_title} (${subject.units} units)
                            </label><br/>
                    `;

                    if (hasSchedules) {
                        subject.schedules.forEach(schedule => {
                            html += `
                                <label style="margin-left: 30px;">
                                    <input type="radio" name="schedule_${subject.curriculum_id}" value="${schedule.schedule_id}" class="schedule-radio" disabled>
                                    ${schedule.day} (${schedule.start} - ${schedule.end})
                                </label><br/>
                            `;
                        });
                    } else {
                        html += `<p style="margin-left: 30px;">No schedules for this subject</p>`;
                    }

                    html += '</div><hr/>';
                });

                html += '<button type="button" id="submitEnrollment" class="btn-submit">Submit Enrollment</button>';
                html += '</form>';

                studyLoadContainer.innerHTML = html;

                // Enable/disable radios based on checkbox state
                document.querySelectorAll('.subject-checkbox').forEach(checkbox => {
                    checkbox.addEventListener('change', () => {
                        const subjectBlock = checkbox.closest('.subject-block');
                        const radios = subjectBlock.querySelectorAll('.schedule-radio');

                        if (checkbox.checked) {
                            radios.forEach(radio => {
                                radio.disabled = false;
                            });
                        } else {
                            radios.forEach(radio => {
                                radio.disabled = true;
                                radio.checked = false;
                            });
                        }
                    });
                });

                // Submit enrollment
                document.getElementById("submitEnrollment").addEventListener("click", submitEnrollment);
            })
            .catch(error => {
                alert("Error loading study load.");
                console.error("Fetch error:", error);
            });

        function submitEnrollment() {
            const form = document.getElementById("studyLoadForm");
            const formData = new FormData(form);

            const yearLevel = document.getElementById("year_level").value;
            const semesterText = document.getElementById("semester").value;
            const semester = semesterText === "1st" ? 1 : semesterText === "2nd" ? 2 : null;

            formData.append("yearLevel", yearLevel);
            formData.append("semester", semester);

            fetch('/Home/SubmitEnrollment', {
                method: 'POST',
                body: new URLSearchParams(formData)
            })
                .then(res => res.json())
                .then(data => {
                    if (data.success) {
                        alert(data.message);
                        studyLoadContainer.style.display = 'none';
                        location.reload();
                    } else {
                        alert("Error: " + data.message);
                    }
                })
                .catch(error => {
                    console.error("Error:", error);
                    alert("An error occurred while submitting enrollment.");
                });
        }
    });

    // Toggle COR view and fetch data
    corButton.addEventListener("click", () => {
        enrollContentDiv.hidden = true;
        studyLoadContainer.hidden = true;
        document.getElementById("view_grades").hidden = true;

        viewCorDiv.hidden = !viewCorDiv.hidden;

        if (!viewCorDiv.hidden) {
            loadCorData();
        }
    });

    function loadCorData() {
        fetch('/Home/GetCorData')
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    renderCor(data.data);
                } else {
                    viewCorDiv.innerHTML = `<p class="error-message">${data.message}</p>`;
                }
            })
            .catch(error => {
                console.error("Error loading COR:", error);
                viewCorDiv.innerHTML = '<p class="error-message">Error loading COR data</p>';
            });
    }

    function renderCor(corData) {
        let html = `
        <div class="cor-header">
            <h2>CERTIFICATE OF REGISTRATION</h2>
            <p><strong>Student ID:</strong> ${corData.StudentId}</p>
        </div>`;

        // Create a section for each semester
        corData.Semesters.forEach(semester => {
            html += `
        <div class="semester-section">
            <h3>Year ${semester.YearLevel} - Semester ${semester.Semester}</h3>
            <table class="cor-table">
                <thead>
                    <tr>
                        <th>Subject Code</th>
                        <th>Subject Title</th>
                        <th>Units</th>
                        <th>Schedule</th>
                        <th>Professor</th>
                    </tr>
                </thead>
                <tbody>`;

            semester.Subjects.forEach(subject => {
                html += `
                <tr>
                    <td>${subject.SubjectCode}</td>
                    <td>${subject.SubjectTitle}</td>
                    <td>${subject.Units}</td>
                    <td>`;

                subject.Schedules.forEach(schedule => {
                    html += `${schedule.Day} ${schedule.StartTime}-${schedule.EndTime}<br>`;
                });

                html += `</td><td>`;

                subject.Schedules.forEach(schedule => {
                    html += `${schedule.ProfessorName}<br>`;
                });

                html += `</td></tr>`;
            });

            html += `
                </tbody>
                <tfoot>
                    <tr>
                        <td colspan="2"><strong>TOTAL UNITS:</strong></td>
                        <td><strong>${semester.TotalUnits}</strong></td>
                        <td colspan="2"></td>
                    </tr>
                </tfoot>
            </table>
        </div>`;
        });

        html += `<button class="btn-print" onclick="window.print()">Print COR</button>`;
        viewCorDiv.innerHTML = html;
    }



    document.getElementById("button_grades").addEventListener("click", () => {
        document.getElementById("enroll_content").hidden = true;
        document.getElementById("custom_study_load").hidden = true;
        document.getElementById("view_cor").hidden = true;

        const gradesDiv = document.getElementById("view_grades");
        gradesDiv.hidden = !gradesDiv.hidden;

        if (!gradesDiv.hidden) {
            loadGrades();
        }
    });

    function loadGrades() {
        fetch('/Home/GetGrades')
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    renderGrades(data.data);
                } else {
                    document.getElementById("gradesContainer").innerHTML =
                        `<p class="error-message">${data.message}</p>`;
                }
            })
            .catch(error => {
                console.error("Error loading grades:", error);
                document.getElementById("gradesContainer").innerHTML =
                    '<p class="error-message">Error loading grades</p>';
            });
    }

    function renderGrades(gradesData) {
        let html = '';

        if (gradesData.length === 0) {
            html = '<p>No grades available yet.</p>';
        } else {
            gradesData.forEach(semester => {
                const semesterName = getSemesterName(semester.YearLevel, semester.Semester);

                html += `
                <div class="semester-grades">
                    <h3>${semesterName}</h3>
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
                        <tbody>`;

                semester.Subjects.forEach(subject => {
                    html += `
                    <tr>
                        <td>${subject.SubjectCode}</td>
                        <td>${subject.SubjectTitle}</td>
                        <td>${subject.Units}</td>
                        <td>${subject.FinalGrade?.toFixed(2) ?? '-'}</td>
                        <td>${subject.Remarks ?? '-'}</td>
                    </tr>`;
                });

                html += `
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colspan="2"><strong>SEMESTER GPA:</strong></td>
                                <td colspan="3">${semester.GPA?.toFixed(2) ?? 'Not available'}</td>
                            </tr>
                        </tfoot>
                    </table>
                </div>`;
            });
        }

        document.getElementById("gradesContainer").innerHTML = html;
    }

    function getSemesterName(yearLevel, semester) {
        const yearNames = ['First', 'Second', 'Third', 'Fourth'];
        const semesterNames = ['1st Semester', '2nd Semester'];

        return `${yearNames[yearLevel - 1]} Year - ${semesterNames[semester - 1]}`;
    }


});
