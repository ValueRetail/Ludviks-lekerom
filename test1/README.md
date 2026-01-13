# Internship Hours Tracker

A PHP/MySQL web application for tracking internship hours in a weekly timesheet format, matching Norwegian school templates.

## Features

- **Weekly Timesheet Format**: Monthly sections with weekly columns (Uke 1, Uke 2, etc.) and daily rows (Mandag-Søndag)
- **Real-time Calculations**: Automatic weekly and monthly total calculations
- **Student & Company Info**: Editable student details and company information
- **Digital Signatures**: HTML5 canvas for company representative signatures
- **Excel Export**: Generates Excel file matching school template format with signatures
- **Decimal Hour Format**: Hours entered as decimal numbers (7.5 for 7.5 hours)
- **AJAX Updates**: Real-time hour updates without page refresh
- **Responsive Design**: Works on desktop and mobile devices

## Requirements

- PHP 8.0 or higher
- MySQL 8.0 or higher
- Composer (for dependency management)
- Apache/Nginx web server with PHP support

## Quick Start

1. **Install dependencies**:
   ```bash
   composer install
   ```

2. **Set up database**:
   ```bash
   # Create MySQL database
   mysql -u root -p -e "CREATE DATABASE internship_hours"

   # Run setup script
   php public/setup.php
   ```

3. **Start development server**:
   ```bash
   cd public && php -S localhost:8000
   ```

4. **Access application** at `http://localhost:8000`

## Usage

### Basic Setup

1. **Enter Student Information**:
   - Click "Rediger info" button
   - Fill in student number, name, email, company details, and company representative name

2. **Add Time Weeks**:
   - Click "Legg til ny uke" button
   - Enter month name (e.g., Januar, Februar, etc.)
   - Enter week number and year
   - Click the × button next to any week header to delete a week
   - Weeks with entered hours will show a confirmation dialog before deletion

3. **Enter Hours**:
   - Click in any day cell for the desired week
   - Enter hours as decimal numbers (e.g., 7.5 for 7.5 hours)
   - Hours are automatically saved and totals updated

### Signature Feature

1. **Draw Signature**:
   - Use mouse or touch to draw on the canvas
   - "Tøm signatur" clears the signature
   - "Lagre signatur" saves it to the database

2. **Company Representative**:
   - Enter representative name in the "Rediger info" section
   - Name appears on signature line in exports

3. **Signature Export**:
   - Digital signatures are embedded as images in Excel files
   - Representative name and date are included
   - Matches school template requirements

### Export to Excel

- Click "Export to Excel" button
- Downloads file matching Norwegian school template
- Includes all student info, hours data, signatures, and representative details
- Digital signatures are embedded as actual images in the Excel file

## Database Schema

### internship_info table
```sql
CREATE TABLE internship_info (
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
);
```

### weekly_hours table
```sql
CREATE TABLE weekly_hours (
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
);
```

## File Structure

```
internship-hours-tracker/
├── public/                 # Web-accessible files
│   ├── index.php          # Main timesheet application
│   ├── update_hours.php   # AJAX endpoint for all operations
│   ├── export.php         # Excel export functionality
│   ├── setup.php          # Database setup script
│   ├── assets/
│   │   ├── css/style.css  # Professional styling
│   │   └── js/script.js   # AJAX and signature functionality
│   └── .htaccess          # URL rewriting
├── config/
│   └── database.php       # Database configuration
├── vendor/                # Composer dependencies
├── composer.json          # PHP dependencies
└── README.md             # This file
```

## Development

### Testing
Run the test script to verify all functionality:
```bash
php public/test_all.php
```

### Database Reset
To reset the database:
```bash
# Drop and recreate database
mysql -u root -p -e "DROP DATABASE internship_hours; CREATE DATABASE internship_hours"

# Run setup again
php public/setup.php
```

## Security Notes

- This application is designed for single-user use
- No authentication is implemented
- Database credentials should be secured
- For production use, consider adding HTTPS and user authentication

## Deployment

### Production Setup

1. **Web Server Configuration**:
   - **Apache**: Ensure `mod_rewrite` is enabled. Point `DocumentRoot` to the `public/` directory
   - **Nginx**: Configure server block with `root /path/to/project/public;`
   - Add `.htaccess` file in `public/` directory for URL rewriting

2. **Database**:
   - Create production MySQL database
   - Update `config/database.php` with production credentials
   - Run `php public/setup.php` to initialize tables

3. **File Permissions**:
   ```bash
   # Set proper permissions
   chown -R www-data:www-data /path/to/project
   find /path/to/project -type f -exec chmod 644 {} \;
   find /path/to/project -type d -exec chmod 755 {} \;
   ```

4. **Environment Variables** (recommended):
   ```bash
   # Add to .htaccess or server config
   SetEnv DB_HOST "localhost"
   SetEnv DB_NAME "internship_hours"
   SetEnv DB_USER "your_user"
   SetEnv DB_PASS "your_password"
   ```

5. **SSL/HTTPS**:
   - Obtain SSL certificate (Let's Encrypt recommended)
   - Redirect all HTTP traffic to HTTPS
   - Update any hardcoded URLs to use HTTPS

6. **Backup Strategy**:
   - Regular MySQL database backups
   - File backups for the entire application
   - Test restore procedures

### Performance Considerations

- Enable PHP OPcache for better performance
- Configure MySQL connection pooling if needed
- Monitor server resources during peak usage
- Consider CDN for static assets if scaling up

## License

This project is open source and available under the MIT License.