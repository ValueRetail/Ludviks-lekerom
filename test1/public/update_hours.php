<?php
require_once '../config/database.php';

header('Content-Type: application/json');

$response = ['success' => false, 'message' => ''];

try {
    $action = $_POST['action'] ?? '';

    switch ($action) {
        case 'update_hours':
            $weekId = (int)($_POST['week_id'] ?? 0);
            $dayColumn = $_POST['day_column'] ?? '';
            $hours = (float)($_POST['hours'] ?? 0);

            if (!$weekId || !in_array($dayColumn, ['monday_hours', 'tuesday_hours', 'wednesday_hours', 'thursday_hours', 'friday_hours', 'saturday_hours', 'sunday_hours'])) {
                throw new Exception('Invalid parameters');
            }

            $result = executeNonQuery(
                "UPDATE weekly_hours SET $dayColumn = ?, updated_at = CURRENT_TIMESTAMP WHERE id = ?",
                [$hours, $weekId],
                "di"
            );

            if ($result !== false) {
                $response['success'] = true;
                $response['message'] = 'Hours updated successfully';
            } else {
                throw new Exception('Failed to update hours');
            }
            break;

        case 'add_week':
            $monthName = $_POST['month_name'] ?? '';
            $weekNumber = (int)($_POST['week_number'] ?? 0);
            $year = (int)($_POST['year'] ?? date('Y'));

            if (!$monthName || !$weekNumber) {
                throw new Exception('Month name and week number are required');
            }

            $result = executeNonQuery(
                "INSERT INTO weekly_hours (week_number, month_name, year) VALUES (?, ?, ?) ON DUPLICATE KEY UPDATE id=id",
                [$weekNumber, $monthName, $year],
                "isi"
            );

            if ($result !== false) {
                $response['success'] = true;
                $response['message'] = 'Week added successfully';
            } else {
                throw new Exception('Failed to add week');
            }
            break;

        case 'delete_week':
            $weekId = (int)($_POST['week_id'] ?? 0);

            if (!$weekId) {
                throw new Exception('Week ID is required');
            }

            // Check if week has any hours entered
            $checkResult = executeQuery("SELECT * FROM weekly_hours WHERE id = ?", [$weekId], "i");
            if (!$checkResult || $checkResult->num_rows == 0) {
                throw new Exception('Week not found');
            }

            $weekData = $checkResult->fetch_assoc();
            $hasHours = false;
            for ($i = 1; $i <= 7; $i++) {
                $dayName = ['monday', 'tuesday', 'wednesday', 'thursday', 'friday', 'saturday', 'sunday'][$i-1];
                if ($weekData[$dayName . '_hours'] > 0) {
                    $hasHours = true;
                    break;
                }
            }

            if ($hasHours) {
                // Ask for confirmation by returning a special response
                $response['success'] = false;
                $response['message'] = 'This week contains hours data. Are you sure you want to delete it?';
                $response['confirm_delete'] = true;
                $response['week_id'] = $weekId;
                break;
            }

            // Delete the week
            $result = executeNonQuery("DELETE FROM weekly_hours WHERE id = ?", [$weekId], "i");

            if ($result !== false) {
                $response['success'] = true;
                $response['message'] = 'Week deleted successfully';
            } else {
                throw new Exception('Failed to delete week');
            }
            break;

        case 'force_delete_week':
            $weekId = (int)($_POST['week_id'] ?? 0);

            if (!$weekId) {
                throw new Exception('Week ID is required');
            }

            // Force delete the week (skip data check)
            $result = executeNonQuery("DELETE FROM weekly_hours WHERE id = ?", [$weekId], "i");

            if ($result !== false) {
                $response['success'] = true;
                $response['message'] = 'Week deleted successfully';
            } else {
                throw new Exception('Failed to delete week');
            }
            break;

        case 'update_info':
            $studentNumber = $_POST['student_number'] ?? '';
            $studentName = $_POST['student_name'] ?? '';
            $studentEmail = $_POST['student_email'] ?? '';
            $companyName = $_POST['company_name'] ?? '';
            $companyPhone = $_POST['company_phone'] ?? '';
            $companyRepresentative = $_POST['company_representative'] ?? '';

            $result = executeNonQuery(
                "UPDATE internship_info SET student_number = ?, student_name = ?, student_email = ?, company_name = ?, company_phone = ?, company_representative = ?, updated_at = CURRENT_TIMESTAMP WHERE id = 1",
                [$studentNumber, $studentName, $studentEmail, $companyName, $companyPhone, $companyRepresentative],
                "ssssss"
            );

            if ($result !== false) {
                $response['success'] = true;
                $response['message'] = 'Information updated successfully';
            } else {
                throw new Exception('Failed to update information');
            }
            break;

        case 'update_signature':
            $signatureData = $_POST['signature_data'] ?? '';

            $result = executeNonQuery(
                "UPDATE internship_info SET company_signature = ?, updated_at = CURRENT_TIMESTAMP WHERE id = 1",
                [$signatureData],
                "s"
            );

            if ($result !== false) {
                $response['success'] = true;
                $response['message'] = 'Signature saved successfully';
            } else {
                throw new Exception('Failed to save signature');
            }
            break;

        default:
            throw new Exception('Invalid action');
    }

} catch (Exception $e) {
    $response['message'] = $e->getMessage();
    error_log('Update hours error: ' . $e->getMessage());
}

echo json_encode($response);
?>