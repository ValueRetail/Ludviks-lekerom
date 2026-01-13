# AGENTS.md - Internship Hours Tracker

This document provides guidance for coding agents working on the Internship Hours Tracker project.

## Project Overview

A PHP/MySQL web application for tracking internship hours in a weekly timesheet format, matching Norwegian school templates. Features monthly sections with weekly columns and automatic total calculations.

## Technology Stack

- **Backend**: PHP 8.0+ (no framework)
- **Database**: MySQL 8.0+
- **Excel Export**: PhpSpreadsheet library matching school template
- **Frontend**: HTML5, CSS3, JavaScript (vanilla, AJAX)
- **Server**: Apache/Nginx with PHP support

## Development Environment Setup

1. Install PHP 8.0+ and MySQL 8.0+
2. Install Composer: `curl -sS https://getcomposer.org/installer | php && mv composer.phar /usr/local/bin/composer`
3. Run `composer install` to install dependencies
4. Create MySQL database `internship_hours` (auto-created by setup.php)
5. Run `php public/setup.php` to create database tables and default data
6. Point web server document root to `public/` directory

## Database Schema

### internship_info table
- Student number, name, email
- Company name, phone
- Single record (id = 1)

### weekly_hours table
- week_number, month_name, year
- monday_hours to sunday_hours (decimal)
- week_total (calculated field)
- Supports multiple months and weeks

## Application Features

### Weekly Timesheet Interface
- Monthly sections (Januar, Februar, etc.)
- Weekly columns (Uke 1, Uke 2, etc.)
- Daily rows (Mandag-Søndag)
- Real-time total calculations
- AJAX-powered hour updates

### Student/Company Information
- Editable student details
- Company information fields
- Displayed at top of timesheet

### Export Functionality
- Generates Excel file matching school template
- Includes all student/company info
- Maintains weekly/monthly structure
- Automatic total calculations

## Build Commands

### Install Dependencies
```bash
composer install
```

### Database Setup
```bash
# Create database and tables
php public/setup.php
```

### Development Server
```bash
# Using PHP built-in server (recommended for development)
cd public && php -S localhost:8000

# Or using Apache/Nginx with document root set to public/
```

### Testing
```bash
# Manual testing checklist:
# - Add new time entry (verify form validation)
# - Edit existing entry (verify data persistence)
# - Delete entry (verify confirmation dialog)
# - Export to Excel (verify file format and data)
# - Test time validation (end time > start time)
# - Test mobile responsiveness
# - Verify total hours calculation
```

### Linting & Code Quality
```bash
# PHP syntax check
php -l config/database.php
php -l public/*.php

# Install PHPStan for static analysis (optional)
composer require --dev phpstan/phpstan
vendor/bin/phpstan analyse

# Install PHP CS Fixer for code formatting (optional)
composer require --dev friendsofphp/php-cs-fixer
vendor/bin/php-cs-fixer fix --dry-run
vendor/bin/php-cs-fixer fix
```

## Code Style Guidelines

### PHP Code Style
- Use PSR-12 coding standards
- 4 spaces for indentation (no tabs)
- Opening braces on same line: `if ($condition) {`
- Descriptive variable names in snake_case: `$entry_date`
- Functions and methods in camelCase: `getDBConnection()`
- Use type hints where possible: `function getEntry(int $id): array`
- Add PHPDoc comments for functions with @param and @return
- Maximum line length: 120 characters

### HTML/CSS/JavaScript
- Semantic HTML5: `<main>`, `<section>`, `<article>`
- BEM-style CSS class naming: `.form-section`, `.form-group`
- Mobile-first responsive design with media queries
- Vanilla JavaScript only (no frameworks)
- Event delegation for dynamic elements
- **Text inputs with pattern validation for 24-hour time format (HH:MM)**
- JavaScript input masking and validation for time fields
- Modern ES6+ features supported

### Database
- Table names in snake_case: `time_entries`
- Column names in snake_case: `entry_date`, `start_time`
- Primary keys: `id` (auto-increment)
- Foreign keys: `table_name_id`
- Use appropriate data types: `DECIMAL(5,2)` for hours
- Store dates in `YYYY-MM-DD` format
- Use `TIMESTAMP` for created/updated fields

## Imports and Dependencies

### PHP
```php
// Always include config first
require_once '../config/database.php';

// Include vendor autoloader for third-party libraries
require_once '../vendor/autoload.php';

// Use statements at top of file (after requires)
use PhpOffice\PhpSpreadsheet\Spreadsheet;
```

### JavaScript
```javascript
// No imports needed - vanilla JS only
// Use modern ES6+ features like arrow functions, template literals
```

### CSS
```css
/* Import external fonts if needed */
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600&display=swap');

/* Use CSS custom properties for theming */
:root {
  --primary-color: #2c5aa0;
  --success-color: #28a745;
  --error-color: #dc3545;
}

/* Mobile-first responsive design */
@media (min-width: 768px) {
  /* Tablet and desktop styles */
}
```

## Naming Conventions

### Files
- PHP files: `snake_case.php`
- CSS: `style.css` in `assets/css/`
- JS: `script.js` in `assets/js/`
- Config: `database.php` in `config/`

### Variables/Functions
- PHP: `$snake_case` for variables, `camelCase()` for functions
- JS: `camelCase` for variables and functions
- CSS: `kebab-case` for classes, `camelCase` for IDs

### Database
- Tables: `snake_case`
- Columns: `snake_case`
- Primary keys: `id`
- Foreign keys: `table_name_id`

## Error Handling

### PHP
```php
try {
    // Database operations or file operations
    $result = executeQuery("SELECT * FROM time_entries WHERE id = ?", [$id], "i");
    if (!$result) {
        throw new Exception("Failed to fetch entry");
    }
} catch (Exception $e) {
    error_log("Error in " . __FILE__ . ": " . $e->getMessage());
    // User-friendly error message
    echo "An error occurred. Please try again.";
}
```

### JavaScript
```javascript
try {
    // Operations that might fail
    const response = await fetch('/api/data');
    if (!response.ok) {
        throw new Error('Network response was not ok');
    }
} catch (error) {
    console.error('Error:', error);
    // User feedback
    showMessage('An error occurred. Please try again.', 'error');
}
```

### Database Errors
- Always check mysqli error after operations
- Log errors but don't expose to users
- Use prepared statements to prevent SQL injection
- Graceful degradation for database failures

## Security Best Practices

### Input Validation
```php
// Sanitize all user inputs
$clean_input = trim($_POST['input'] ?? '');
$clean_input = htmlspecialchars($clean_input, ENT_QUOTES, 'UTF-8');

// Validate data types and ranges
$entry_date = filter_var($_POST['entry_date'], FILTER_VALIDATE_REGEXP,
    ['options' => ['regexp' => '/^\d{4}-\d{2}-\d{2}$/']]);

// Use prepared statements for all database queries
$stmt = $conn->prepare("SELECT * FROM time_entries WHERE id = ?");
$stmt->bind_param("i", $id);
$stmt->execute();
```

### File Permissions
- `public/`: Readable by web server (755 directories, 644 files)
- `config/`: Not web-accessible (blocked by .htaccess)
- Sensitive files: 644 permissions
- Database credentials: Never commit to repository

### SQL Injection Prevention
- Always use prepared statements: `executeQuery()` and `executeNonQuery()`
- Never concatenate user input into SQL strings
- Validate and sanitize all inputs before database operations

## Common Patterns

### Database Connection
```php
require_once '../config/database.php';
$conn = getDBConnection();
// Use connection
$conn->close();
```

### CRUD Operations
```php
// Create
$result = executeNonQuery(
    "INSERT INTO time_entries (entry_date, start_time, end_time) VALUES (?, ?, ?)",
    [$entry_date, $start_time, $end_time],
    "sss"
);

// Read
$entries = executeQuery("SELECT * FROM time_entries ORDER BY entry_date DESC");

// Update
executeNonQuery(
    "UPDATE time_entries SET category = ? WHERE id = ?",
    [$category, $id],
    "si"
);

// Delete
executeNonQuery("DELETE FROM time_entries WHERE id = ?", [$id], "i");
```

### Form Handling
```php
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    // Validate and sanitize inputs
    $errors = [];
    if (empty($_POST['entry_date'])) {
        $errors[] = "Date is required.";
    }

    if (empty($errors)) {
        // Process the form
        header("Location: index.php?message=" . urlencode("Success!"));
        exit();
    }
}
```

## Testing Approach

### Manual Testing Checklist
- [ ] Add new time entry with valid data
- [ ] Edit existing entry and verify changes persist
- [ ] Delete entry with confirmation
- [ ] Export to Excel and verify file format
- [ ] Test form validation (required fields, time logic)
- [ ] Test mobile responsiveness
- [ ] Verify total hours calculation updates correctly

### Edge Cases to Test
- End time before start time (should show error)
- Empty required fields (should show validation errors)
- Special characters in text fields
- Large number of entries (performance)
- Export with no data (should handle gracefully)

## Deployment

### Production Checklist
- [ ] Update database credentials in config/database.php
- [ ] Set proper file permissions (755 dirs, 644 files)
- [ ] Enable HTTPS with SSL certificate
- [ ] Configure error logging (don't display errors to users)
- [ ] Test all functionality in production environment
- [ ] Set up regular database backups

### Server Requirements
- PHP 8.0+ with mysqli extension
- MySQL 8.0+ with InnoDB support
- Apache/Nginx with mod_rewrite (Apache) or proper PHP routing
- SSL certificate for HTTPS

## Future Enhancements

- User authentication system
- Project categorization with hierarchy
- Time tracking with start/stop buttons
- Weekly/monthly reports and analytics
- Data import from Excel files
- API endpoints for mobile app integration

## Commit Guidelines

### Commit Message Format
```
type(scope): description

[optional body]

[optional footer]
```

### Types
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation
- `style`: Code style/formatting changes
- `refactor`: Code refactoring
- `test`: Testing additions
- `chore`: Maintenance tasks

### Examples
```
feat(export): add Excel export with professional formatting

- Add PhpSpreadsheet dependency
- Create export.php with styled Excel output
- Include total hours calculation in export
```

```
fix(validation): prevent end time before start time

Fixes validation logic to properly compare times
and show appropriate error messages to users.
```

This document should be updated as the codebase evolves.