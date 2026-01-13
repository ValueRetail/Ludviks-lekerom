// Weekly Timesheet JavaScript
document.addEventListener('DOMContentLoaded', function() {
    console.log('Weekly timesheet loaded');

    // Initialize signature canvas
    initSignatureCanvas();

    // Display messages from URL parameters
    const urlParams = new URLSearchParams(window.location.search);
    const message = urlParams.get('message');
    if (message) {
        const messageDiv = document.createElement('div');
        messageDiv.className = 'message';
        messageDiv.textContent = message;
        const container = document.querySelector('.container');
        if (container.firstChild) {
            container.insertBefore(messageDiv, container.firstChild.nextSibling);
        }
        // Remove message from URL
        window.history.replaceState({}, document.title, window.location.pathname);
    }
});

// Update hours for a specific day/week
function updateHours(weekId, dayColumn, hours) {
    if (!weekId) {
        alert('Please add this week first before entering hours.');
        return;
    }

    // Validate hours input
    const hoursValue = parseFloat(hours);
    if (isNaN(hoursValue) || hoursValue < 0 || hoursValue > 24) {
        alert('Please enter a valid number of hours (0-24).');
        return;
    }

    const formData = new FormData();
    formData.append('action', 'update_hours');
    formData.append('week_id', weekId);
    formData.append('day_column', dayColumn);
    formData.append('hours', hoursValue);

    fetch('update_hours.php', {
        method: 'POST',
        body: formData
    })
    .then(response => {
        if (!response.ok) {
            throw new Error('Network response was not ok');
        }
        return response.json();
    })
    .then(data => {
        if (data.success) {
            // Refresh the page to show updated totals
            location.reload();
        } else {
            alert('Error updating hours: ' + data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        alert('Error updating hours. Please check your connection and try again.');
    });
}

// Add a new week
function addNewWeek() {
    const month = prompt('Enter month (e.g., Januar, Februar, etc.):');
    if (!month) return;

    const weekNumber = prompt('Enter week number:');
    if (!weekNumber || isNaN(weekNumber) || weekNumber < 1 || weekNumber > 53) {
        alert('Please enter a valid week number (1-53).');
        return;
    }

    const year = prompt('Enter year:', new Date().getFullYear());
    if (!year || isNaN(year) || year < 2020 || year > 2030) {
        alert('Please enter a valid year.');
        return;
    }

    const formData = new FormData();
    formData.append('action', 'add_week');
    formData.append('month_name', month);
    formData.append('week_number', parseInt(weekNumber));
    formData.append('year', parseInt(year));

    fetch('update_hours.php', {
        method: 'POST',
        body: formData
    })
    .then(response => {
        if (!response.ok) {
            throw new Error('Network response was not ok');
        }
        return response.json();
    })
    .then(data => {
        if (data.success) {
            location.reload();
        } else {
            alert('Error adding week: ' + data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        alert('Error adding week. Please check your connection and try again.');
    });
}

// Delete a week
function deleteWeek(weekId, monthName, weekNumber) {
    const confirmMessage = `Are you sure you want to delete ${monthName} - Uke ${weekNumber}?\n\nThis action cannot be undone.`;

    if (!confirm(confirmMessage)) {
        return;
    }

    const formData = new FormData();
    formData.append('action', 'delete_week');
    formData.append('week_id', weekId);

    fetch('update_hours.php', {
        method: 'POST',
        body: formData
    })
    .then(response => {
        if (!response.ok) {
            throw new Error('Network response was not ok');
        }
        return response.json();
    })
    .then(data => {
        if (data.success) {
            location.reload();
        } else if (data.confirm_delete) {
            // Week has data, ask for final confirmation
            const finalConfirm = confirm('This week contains hours data. Are you sure you want to delete it?');
            if (finalConfirm) {
                // Force delete
                const forceFormData = new FormData();
                forceFormData.append('action', 'force_delete_week');
                forceFormData.append('week_id', weekId);

                fetch('update_hours.php', {
                    method: 'POST',
                    body: forceFormData
                })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        location.reload();
                    } else {
                        alert('Error deleting week: ' + data.message);
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                    alert('Error deleting week. Please check your connection and try again.');
                });
            }
        } else {
            alert('Error deleting week: ' + data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        alert('Error deleting week. Please check your connection and try again.');
    });
}

// Edit internship information
function editInternshipInfo() {
    const studentNumber = prompt('Student number:', document.getElementById('student_number').value);
    if (studentNumber === null) return;

    const studentName = prompt('Student name:', document.getElementById('student_name').value);
    if (studentName === null) return;

    const studentEmail = prompt('Student email:', document.getElementById('student_email').value);
    if (studentEmail === null) return;

    const companyName = prompt('Company name:', document.getElementById('company_name').value);
    if (companyName === null) return;

    const companyPhone = prompt('Company phone:', document.getElementById('company_phone').value);
    if (companyPhone === null) return;

    const companyRepresentative = prompt('Company representative:', document.getElementById('company_representative').value);
    if (companyRepresentative === null) return;

    const formData = new FormData();
    formData.append('action', 'update_info');
    formData.append('student_number', studentNumber);
    formData.append('student_name', studentName);
    formData.append('student_email', studentEmail);
    formData.append('company_name', companyName);
    formData.append('company_phone', companyPhone);
    formData.append('company_representative', companyRepresentative);

    fetch('update_hours.php', {
        method: 'POST',
        body: formData
    })
    .then(response => {
        if (!response.ok) {
            throw new Error('Network response was not ok');
        }
        return response.json();
    })
    .then(data => {
        if (data.success) {
            location.reload();
        } else {
            alert('Error updating information: ' + data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        alert('Error updating information. Please check your connection and try again.');
    });
}

// Signature functionality
let signatureCanvas, signatureContext, isDrawing = false;

function initSignatureCanvas() {
    signatureCanvas = document.getElementById('signatureCanvas');
    if (!signatureCanvas) return;

    signatureContext = signatureCanvas.getContext('2d');
    signatureContext.strokeStyle = '#000';
    signatureContext.lineWidth = 2;
    signatureContext.lineCap = 'round';
    signatureContext.lineJoin = 'round';

    // Mouse events
    signatureCanvas.addEventListener('mousedown', startDrawing);
    signatureCanvas.addEventListener('mousemove', draw);
    signatureCanvas.addEventListener('mouseup', stopDrawing);
    signatureCanvas.addEventListener('mouseout', stopDrawing);

    // Touch events for mobile
    signatureCanvas.addEventListener('touchstart', handleTouchStart);
    signatureCanvas.addEventListener('touchmove', handleTouchMove);
    signatureCanvas.addEventListener('touchend', stopDrawing);
}

function startDrawing(e) {
    isDrawing = true;
    const rect = signatureCanvas.getBoundingClientRect();
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;

    signatureContext.beginPath();
    signatureContext.moveTo(x, y);
}

function draw(e) {
    if (!isDrawing) return;

    const rect = signatureCanvas.getBoundingClientRect();
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;

    signatureContext.lineTo(x, y);
    signatureContext.stroke();
}

function stopDrawing() {
    isDrawing = false;
    signatureContext.beginPath();
}

function handleTouchStart(e) {
    e.preventDefault();
    const touch = e.touches[0];
    const rect = signatureCanvas.getBoundingClientRect();
    const x = touch.clientX - rect.left;
    const y = touch.clientY - rect.top;

    isDrawing = true;
    signatureContext.beginPath();
    signatureContext.moveTo(x, y);
}

function handleTouchMove(e) {
    e.preventDefault();
    if (!isDrawing) return;

    const touch = e.touches[0];
    const rect = signatureCanvas.getBoundingClientRect();
    const x = touch.clientX - rect.left;
    const y = touch.clientY - rect.top;

    signatureContext.lineTo(x, y);
    signatureContext.stroke();
}

function clearSignature() {
    signatureContext.clearRect(0, 0, signatureCanvas.width, signatureCanvas.height);
}

function saveSignature() {
    const signatureData = signatureCanvas.toDataURL('image/png');

    const formData = new FormData();
    formData.append('action', 'update_signature');
    formData.append('signature_data', signatureData);

    fetch('update_hours.php', {
        method: 'POST',
        body: formData
    })
    .then(response => response.json())
    .then(data => {
        if (data.success) {
            alert('Signatur lagret!');
        } else {
            alert('Error saving signature: ' + data.message);
        }
    })
    .catch(error => {
        console.error('Error:', error);
        alert('Error saving signature');
    });
}