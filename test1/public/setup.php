<?php
require_once '../config/database.php';

// Create database if it doesn't exist
$conn = new mysqli(DB_HOST, DB_USER, DB_PASS);
if ($conn->connect_error) {
    die("Connection failed: " . $conn->connect_error);
}

// Create database
$sql = "CREATE DATABASE IF NOT EXISTS " . DB_NAME . " CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci";
if ($conn->query($sql) === TRUE) {
    echo "Database created successfully<br>";
} else {
    echo "Error creating database: " . $conn->error . "<br>";
}

$conn->close();

// Connect to the database
$conn = getDBConnection();

// Create student/company info table
    $sql = "CREATE TABLE IF NOT EXISTS internship_info (
    id INT AUTO_INCREMENT PRIMARY KEY,
    student_number VARCHAR(50),
    student_name VARCHAR(100),
    student_email VARCHAR(100),
    company_name VARCHAR(100),
    company_phone VARCHAR(50),
    company_representative VARCHAR(100),
    company_signature TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci";

if ($conn->query($sql) === TRUE) {
    echo "Table 'internship_info' created successfully<br>";
} else {
    echo "Error creating internship_info table: " . $conn->error . "<br>";
}

// Create weekly time entries table
$sql = "CREATE TABLE IF NOT EXISTS weekly_hours (
    id INT AUTO_INCREMENT PRIMARY KEY,
    week_number INT NOT NULL,
    month_name VARCHAR(20) NOT NULL,
    year INT NOT NULL,
    monday_hours DECIMAL(4,2) DEFAULT 0,
    tuesday_hours DECIMAL(4,2) DEFAULT 0,
    wednesday_hours DECIMAL(4,2) DEFAULT 0,
    thursday_hours DECIMAL(4,2) DEFAULT 0,
    friday_hours DECIMAL(4,2) DEFAULT 0,
    saturday_hours DECIMAL(4,2) DEFAULT 0,
    sunday_hours DECIMAL(4,2) DEFAULT 0,
    week_total DECIMAL(5,2) GENERATED ALWAYS AS (
        monday_hours + tuesday_hours + wednesday_hours + thursday_hours +
        friday_hours + saturday_hours + sunday_hours
    ) STORED,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE KEY unique_week (week_number, month_name, year)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci";

if ($conn->query($sql) === TRUE) {
    echo "Table 'weekly_hours' created successfully<br>";
} else {
    echo "Error creating weekly_hours table: " . $conn->error . "<br>";
}

// Insert default internship info if not exists
$sql = "INSERT IGNORE INTO internship_info (id, student_number, student_name, student_email, company_name, company_phone, company_representative)
    VALUES (1, '', '', '', '', '', '')";
if ($conn->query($sql) === TRUE) {
    echo "Default internship info created<br>";
} else {
    echo "Error creating default internship info: " . $conn->error . "<br>";
}

echo "Database setup complete! You can now access the main application.";

$conn->close();
?>