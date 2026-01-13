<?php
require_once '../config/database.php';
require_once '../vendor/autoload.php';

use PhpOffice\PhpSpreadsheet\Spreadsheet;
use PhpOffice\PhpSpreadsheet\Writer\Xlsx;
use PhpOffice\PhpSpreadsheet\Style\Fill;
use PhpOffice\PhpSpreadsheet\Style\Border;
use PhpOffice\PhpSpreadsheet\Style\Alignment;
use PhpOffice\PhpSpreadsheet\Worksheet\Drawing;

try {
    // Create new Spreadsheet object
    $spreadsheet = new Spreadsheet();
    $sheet = $spreadsheet->getActiveSheet();
    $sheet->setTitle('Ark1');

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

    // Set auto-size for columns to fit content
    foreach (range('A', 'J') as $column) {
        $sheet->getColumnDimension($column)->setAutoSize(true);
    }

    // Header
    $sheet->setCellValue('A1', 'Timeføring internship: Daglig, Ukentlig, Månedlig');
    $sheet->mergeCells('A1:J1');
    $sheet->getStyle('A1:J1')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('1F4E79');
    $sheet->getStyle('A1:J1')->getFont()->setBold(true)->setSize(18)->getColor()->setRGB('FFFFFF');
    $sheet->getStyle('A1:J1')->applyFromArray([
        'borders' => ['bottom' => ['borderStyle' => \PhpOffice\PhpSpreadsheet\Style\Border::BORDER_THIN]]
    ]);

    // Student info
    $sheet->setCellValue('A3', 'Student nr');
    $sheet->setCellValue('B3', $internshipInfo['student_number'] ?? '');
    $sheet->getStyle('A3:B3')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A3:B3')->getFont()->setSize(12);
    $sheet->getStyle('B3')->getAlignment()->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_LEFT);

    $sheet->setCellValue('A4', 'Studentens navn');
    $sheet->setCellValue('B4', $internshipInfo['student_name'] ?? '');
    $sheet->getStyle('A4:B4')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A4:B4')->getFont()->setSize(12);

    $sheet->setCellValue('A5', 'E-post');
    $sheet->setCellValue('B5', $internshipInfo['student_email'] ?? '');
    $sheet->getStyle('A5:B5')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A5:B5')->getFont()->setSize(12);

    // Company info
    $sheet->setCellValue('A6', 'Bedriftens navn');
    $sheet->setCellValue('B6', $internshipInfo['company_name'] ?? '');
    $sheet->getStyle('A6:B6')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A6:B6')->getFont()->setSize(12);

    $sheet->setCellValue('A7', 'Telefon');
    $sheet->setCellValue('B7', $internshipInfo['company_phone'] ?? '');
    $sheet->getStyle('A7:B7')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A7:B7')->getFont()->setSize(12);
    $sheet->getStyle('B7')->getAlignment()->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_LEFT);

    // Company representative
    $sheet->setCellValue('A8', 'Bedriftens representant');
    $sheet->setCellValue('B8', $internshipInfo['company_representative'] ?? '');
    $sheet->getStyle('A8:B8')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A8:B8')->getFont()->setSize(12);

    // Total hours
    $sheet->setCellValue('A9', 'Totalt antall timer');
    $sheet->setCellValue('B9', $totalHours);
    $sheet->getStyle('A9:B9')->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A9:B9')->getFont()->setSize(12);
    $sheet->getStyle('B9')->getAlignment()->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_LEFT);

    // Process monthly data
    $months = ['Januar', 'Februar', 'Mars', 'April', 'Mai', 'Juni', 'Juli', 'August', 'September', 'Oktober', 'November', 'Desember'];
    $days = ['Mandag', 'Tirsdag', 'Onsdag', 'Torsdag', 'Fredag', 'Lørdag', 'Søndag'];

    $currentRow = 11;

    foreach ($months as $monthIndex => $monthName) {
        $monthData = array_filter($weeklyData, function($week) use ($monthName) {
            return $week['month_name'] === $monthName;
        });

        if (empty($monthData)) continue;

        // Month header
        $sheet->setCellValue('A' . $currentRow, $monthName);
        $sheet->getStyle('A' . $currentRow)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
        $sheet->getStyle('A' . $currentRow)->getFont()->setBold(true)->setSize(12);

        // Week headers
        $weekNumbers = array_unique(array_column($monthData, 'week_number'));
        sort($weekNumbers);

        $col = 'B';
        foreach ($weekNumbers as $weekNum) {
            $sheet->setCellValue($col . $currentRow, 'Uke ' . $weekNum);
            $col++;
        }
        $sheet->setCellValue($col . $currentRow, 'Totalt');
        $startCol = 'A';
        $endCol = $col;
        $sheet->getStyle($startCol . $currentRow . ':' . $endCol . $currentRow)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
        $sheet->getStyle($startCol . $currentRow . ':' . $endCol . $currentRow)->getFont()->setBold(true)->setSize(12);
        $currentRow++;

        // Day rows
        foreach ($days as $dayIndex => $day) {
            $sheet->setCellValue('A' . $currentRow, $day);

            $col = 'B';
            $dayTotal = 0;
            foreach ($weekNumbers as $weekNum) {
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
                if ($hours > 0) {
                    $sheet->setCellValue($col . $currentRow, $hours);
                    $dayTotal += $hours;
                }
                $col++;
            }

            // Day total
            if ($dayTotal > 0) {
                $sheet->setCellValue($col . $currentRow, $dayTotal);
            }
            $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
            $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->getFont()->setSize(12);
            $currentRow++;
        }

        // Week totals
        $sheet->setCellValue('A' . $currentRow, 'Totalt');

        $col = 'B';
        $monthTotal = 0;
        foreach ($weekNumbers as $weekNum) {
            $weekData = array_filter($monthData, function($w) use ($weekNum) { return $w['week_number'] == $weekNum; });
            $weekData = reset($weekData);

            $weekTotal = $weekData['week_total'] ?? 0;
            if ($weekTotal > 0) {
                $sheet->setCellValue($col . $currentRow, $weekTotal);
                $monthTotal += $weekTotal;
            }
            $col++;
        }

        // Month total
        $sheet->setCellValue($col . $currentRow, $monthTotal);
        $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->getFont()->setBold(true);
        $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
        $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->applyFromArray([
            'borders' => [
                'top' => ['borderStyle' => \PhpOffice\PhpSpreadsheet\Style\Border::BORDER_THICK],
                'bottom' => ['borderStyle' => \PhpOffice\PhpSpreadsheet\Style\Border::BORDER_THICK]
            ]
        ]);

        $currentRow++;
        $sheet->setCellValue('B' . $currentRow, $monthName);
        $sheet->setCellValue('C' . $currentRow, $monthTotal);
        $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('FFFF00');
        $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->getFont()->setBold(true);
        $sheet->getStyle('A' . $currentRow . ':' . $col . $currentRow)->applyFromArray([
            'borders' => ['bottom' => ['borderStyle' => \PhpOffice\PhpSpreadsheet\Style\Border::BORDER_THICK]]
        ]);
        $sheet->getStyle('B' . $currentRow)->getAlignment()->setHorizontal(\PhpOffice\PhpSpreadsheet\Style\Alignment::HORIZONTAL_CENTER);

        $currentRow += 2; // Add spacing between months
    }

    // Add signature section at the end
    $currentRow += 2;

    // Add signature section
    $sheet->setCellValue('A' . $currentRow, 'Sted/dato og signatur');
    $sheet->mergeCells('A' . $currentRow . ':J' . $currentRow);
    $sheet->getStyle('A' . $currentRow . ':J' . $currentRow)->getFont()->setBold(true)->setSize(16);
    $currentRow++;

    // Add signature image if exists
    if (!empty($internshipInfo['company_signature'])) {
        try {
            // Decode the base64 signature and create image
            $signatureData = $internshipInfo['company_signature'];
            if (preg_match('/^data:image\/(png|jpeg|jpg);base64,/', $signatureData, $matches)) {
                $signatureBase64 = str_replace('data:image/' . $matches[1] . ';base64,', '', $signatureData);
                $signatureImage = base64_decode($signatureBase64);
                
                if ($signatureImage !== false && strlen($signatureImage) > 0) {
                    // Create temporary file
                    $tempImagePath = sys_get_temp_dir() . '/signature_' . uniqid() . '.png';
                    if (file_put_contents($tempImagePath, $signatureImage) !== false) {
                        // Add image to spreadsheet
                        $drawing = new Drawing();
                        $drawing->setName('Signature');
                        $drawing->setDescription('Company Signature');
                        $drawing->setPath($tempImagePath);
                        $drawing->setCoordinates('A' . ($currentRow + 1));
                        $drawing->setWidth(200);
                        $drawing->setHeight(100);
                        $drawing->setWorksheet($sheet);

                        // Clean up temp file after creating Excel
                        register_shutdown_function(function() use ($tempImagePath) {
                            if (file_exists($tempImagePath)) {
                                unlink($tempImagePath);
                            }
                        });

                        $currentRow += 5; // Leave space for the signature image
                    } else {
                        // If writing temp file fails, add text placeholder
                        $sheet->setCellValue('A' . $currentRow, '[Signatur: Kunne ikke laste bilde]');
                        $sheet->mergeCells('A' . $currentRow . ':J' . $currentRow);
                        $currentRow++;
                    }
                } else {
                    // If decoding fails, add text placeholder
                    $sheet->setCellValue('A' . $currentRow, '[Signatur: Ugyldig bilde data]');
                    $sheet->mergeCells('A' . $currentRow . ':J' . $currentRow);
                    $currentRow++;
                }
            }
        } catch (Exception $e) {
            // If image embedding fails, add a text placeholder
            $sheet->setCellValue('A' . $currentRow, '[Signatur: Feil ved lasting av bilde]');
            $sheet->mergeCells('A' . $currentRow . ':J' . $currentRow);
            $currentRow++;
        }
    }

    // Add date and representative info
    $sheet->setCellValue('A' . $currentRow, 'Dato ' . date('d.m.Y'));
    $sheet->setCellValue('B' . $currentRow, 'Bedriftens representant: ' . ($internshipInfo['company_representative'] ?? ''));
    $sheet->getStyle('A' . $currentRow . ':J' . $currentRow)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB('B8CCE4');
    $sheet->getStyle('A' . $currentRow)->getFont()->setBold(true)->setSize(12);
    $currentRow++;

    // Set filename
    $filename = 'internship_hours_' . date('Y-m-d') . '.xlsx';

    // Redirect output to a client's web browser (Xlsx)
    header('Content-Type: application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
    header('Content-Disposition: attachment;filename="' . $filename . '"');
    header('Cache-Control: max-age=0');

    $writer = new Xlsx($spreadsheet);
    $writer->save('php://output');
    exit();

} catch (Exception $e) {
    echo "Error generating Excel file: " . $e->getMessage();
    error_log("Excel export error: " . $e->getMessage());
}
?>