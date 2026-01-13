<?php
require_once '../config/database.php';

// Fetch internship info
$infoResult = executeQuery("SELECT * FROM internship_info WHERE id = 1");
$internshipInfo = $infoResult ? $infoResult->fetch_assoc() : [];

// Fetch weekly hours data
$weeksResult = executeQuery("SELECT * FROM weekly_hours ORDER BY year, FIELD(month_name, 'Januar', 'Februar', 'Mars', 'April', 'Mai', 'Juni', 'Juli', 'August', 'September', 'Oktober', 'November', 'Desember'), week_number");
$weeklyData = [];
if ($weeksResult) {
    while ($row = $weeksResult->fetch_assoc()) {
        $weeklyData[] = $row;
    }
}

// Calculate total hours
$totalHours = 0;
foreach ($weeklyData as $week) {
    $totalHours += $week['week_total'];
}
?>

<!DOCTYPE html>
<html lang="no">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Timeføring Internship</title>
    <link rel="stylesheet" href="assets/css/style.css">
</head>
<body>
    <div class="container">
        <h1>Timeføring internship: Daglig, Ukentlig, Månedlig</h1>

        <?php
        $message = $_GET['message'] ?? '';
        if ($message): ?>
            <div class="message"><?php echo htmlspecialchars($message); ?></div>
        <?php endif; ?>

        <!-- Internship Information -->
        <div class="info-section">
            <div class="info-row">
                <div class="info-group">
                    <label for="student_number">Student nr:</label>
                    <input type="text" id="student_number" name="student_number" value="<?php echo htmlspecialchars($internshipInfo['student_number'] ?? ''); ?>" readonly>
                </div>
            </div>

            <div class="info-row">
                <div class="info-group">
                    <label for="student_name">Studentens navn:</label>
                    <input type="text" id="student_name" name="student_name" value="<?php echo htmlspecialchars($internshipInfo['student_name'] ?? ''); ?>" readonly>
                </div>
                <div class="info-group">
                    <label for="student_email">E-post:</label>
                    <input type="email" id="student_email" name="student_email" value="<?php echo htmlspecialchars($internshipInfo['student_email'] ?? ''); ?>" readonly>
                </div>
            </div>

             <div class="info-row">
                 <div class="info-group">
                     <label for="company_name">Bedriftens navn:</label>
                     <input type="text" id="company_name" name="company_name" value="<?php echo htmlspecialchars($internshipInfo['company_name'] ?? ''); ?>" readonly>
                 </div>
                 <div class="info-group">
                     <label for="company_phone">Telefon:</label>
                     <input type="tel" id="company_phone" name="company_phone" value="<?php echo htmlspecialchars($internshipInfo['company_phone'] ?? ''); ?>" readonly>
                 </div>
             </div>

             <div class="info-row">
                 <div class="info-group">
                     <label for="company_representative">Bedriftens representant:</label>
                     <input type="text" id="company_representative" name="company_representative" value="<?php echo htmlspecialchars($internshipInfo['company_representative'] ?? ''); ?>" readonly>
                 </div>
             </div>

            <div class="info-row">
                <div class="info-group">
                    <label>Totalt antall timer:</label>
                    <input type="text" value="<?php echo number_format($totalHours, 2); ?>" readonly>
                </div>
            </div>
        </div>

        <!-- Weekly Timesheet -->
        <div class="timesheet-section">
            <?php
            $months = ['Januar', 'Februar', 'Mars', 'April', 'Mai', 'Juni', 'Juli', 'August', 'September', 'Oktober', 'November', 'Desember'];
            $days = ['Mandag', 'Tirsdag', 'Onsdag', 'Torsdag', 'Fredag', 'Lørdag', 'Søndag'];

            foreach ($months as $monthIndex => $monthName):
                $monthData = array_filter($weeklyData, function($week) use ($monthName) {
                    return $week['month_name'] === $monthName;
                });

                if (empty($monthData)) continue;
            ?>
                <div class="month-section">
                    <h2><?php echo $monthName; ?></h2>
                    <table class="timesheet-table">
                        <thead>
                            <tr>
                                <th>Dag</th>
                                <?php
                                $weekNumbers = array_unique(array_column($monthData, 'week_number'));
                                sort($weekNumbers);
                                foreach ($weekNumbers as $weekNum):
                                    $weekData = array_filter($monthData, function($w) use ($weekNum) { return $w['week_number'] == $weekNum; });
                                    $weekData = reset($weekData);
                                ?>
                                    <th>
                                        Uke <?php echo $weekNum; ?>
                                        <button onclick="deleteWeek(<?php echo $weekData['id']; ?>, '<?php echo $monthName; ?>', <?php echo $weekNum; ?>)" class="delete-week-btn" title="Slett uke">×</button>
                                    </th>
                                <?php endforeach; ?>
                                <th>Totalt</th>
                            </tr>
                        </thead>
                        <tbody>
                            <?php foreach ($days as $day): ?>
                                <tr>
                                    <td class="day-name"><?php echo $day; ?></td>
                                    <?php
                                    $dayTotal = 0;
                                    foreach ($weekNumbers as $weekNum):
                                        $weekData = array_filter($monthData, function($w) use ($weekNum) { return $w['week_number'] == $weekNum; });
                                        $weekData = reset($weekData);

                                        $dayColumn = '';
                                        switch ($day) {
                                            case 'Mandag': $dayColumn = 'monday_hours'; break;
                                            case 'Tirsdag': $dayColumn = 'tuesday_hours'; break;
                                            case 'Onsdag': $dayColumn = 'wednesday_hours'; break;
                                            case 'Torsdag': $dayColumn = 'thursday_hours'; break;
                                            case 'Fredag': $dayColumn = 'friday_hours'; break;
                                            case 'Lørdag': $dayColumn = 'saturday_hours'; break;
                                            case 'Søndag': $dayColumn = 'sunday_hours'; break;
                                        }

                                        $hours = $weekData[$dayColumn] ?? 0;
                                        $dayTotal += $hours;
                                    ?>
                                        <td>
                                            <input type="number" step="0.5" min="0" max="24"
                                                   value="<?php echo $hours > 0 ? number_format($hours, 1) : ''; ?>"
                                                   onchange="updateHours(<?php echo $weekData['id'] ?? 0; ?>, '<?php echo $dayColumn; ?>', this.value)">
                                        </td>
                                    <?php endforeach; ?>
                                    <td class="day-total"><?php echo $dayTotal > 0 ? number_format($dayTotal, 1) : ''; ?></td>
                                </tr>
                            <?php endforeach; ?>

                            <!-- Weekly totals -->
                            <tr class="week-total">
                                <td class="day-name">Totalt</td>
                                <?php
                                $monthTotal = 0;
                                foreach ($weekNumbers as $weekNum):
                                    $weekData = array_filter($monthData, function($w) use ($weekNum) { return $w['week_number'] == $weekNum; });
                                    $weekData = reset($weekData);
                                    $weekTotal = $weekData['week_total'] ?? 0;
                                    $monthTotal += $weekTotal;
                                ?>
                                    <td class="week-total-cell"><?php echo $weekTotal > 0 ? number_format($weekTotal, 1) : ''; ?></td>
                                <?php endforeach; ?>
                                <td class="month-total"><?php echo $monthTotal > 0 ? number_format($monthTotal, 1) : ''; ?></td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            <?php endforeach; ?>
        </div>

        <!-- Company Signature Section -->
        <div class="signature-section">
            <h2>Sted/dato og signatur fra bedrift</h2>
            <div class="signature-container">
                <canvas id="signatureCanvas" width="600" height="200" style="border: 1px solid #ddd; background-color: #f9f9f9;"></canvas>
                <div class="signature-controls">
                    <button type="button" onclick="clearSignature()" class="clear-signature-btn">Tøm signatur</button>
                    <button type="button" onclick="saveSignature()" class="save-signature-btn">Lagre signatur</button>
                </div>
                <div class="signature-info">
                    <p>Dato: <?php echo date('d.m.Y'); ?></p>
                    <p>Bedriftens representant: <?php echo htmlspecialchars($internshipInfo['company_representative'] ?? ''); ?></p>
                </div>
            </div>
        </div>

        <!-- Export Button -->
        <div class="export-section">
            <a href="export.php" class="export-btn">Export to Excel</a>
            <div class="actions">
                <button onclick="addNewWeek()" class="add-week-btn">Legg til ny uke</button>
                <button onclick="editInternshipInfo()" class="edit-info-btn">Rediger info</button>
            </div>
        </div>
    </div>

    <script src="assets/js/script.js"></script>
</body>
</html>