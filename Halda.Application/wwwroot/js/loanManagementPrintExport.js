
// Print function for Loan Requests
window.printLoanRequests = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing print preview...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = loanRequestTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to print');
            return;
        }

        // Create print content
        const printWindow = window.open('', '_blank');

        if (!printWindow) {
            toastr.clear(loadingToast);
            toastr.error('Please allow pop-ups to print');
            return;
        }

        // Generate HTML for print
        let printHTML = `
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <title>Loan Requests - ${new Date().toLocaleDateString()}</title>
                            <style>
                                body {
                                    font-family: Arial, sans-serif;
                                    margin: 0;
                                    padding: 20px;
                                }
                                .print-header {
                                    text-align: center;
                                    margin-bottom: 20px;
                                    border-bottom: 2px solid #333;
                                    padding-bottom: 10px;
                                }
                                .print-header h1 {
                                    margin: 0;
                                    font-size: 24pt;
                                    color: #333;
                                }
                                .print-header p {
                                    margin: 5px 0;
                                    color: #666;
                                }
                                .print-table {
                                    width: 100%;
                                    border-collapse: collapse;
                                    font-size: 9pt;
                                    margin-top: 20px;
                                }
                                .print-table th,
                                .print-table td {
                                    border: 1px solid #ddd;
                                    padding: 8px;
                                    text-align: left;
                                    word-wrap: break-word;
                                }
                                .print-table th {
                                    background-color: #4CAF50;
                                    color: white;
                                    font-weight: bold;
                                }
                                .print-table tr:nth-child(even) {
                                    background-color: #f9f9f9;
                                }
                                .print-table tr:hover {
                                    background-color: #f5f5f5;
                                }
                                .print-footer {
                                    margin-top: 30px;
                                    text-align: center;
                                    font-size: 9pt;
                                    color: #666;
                                    border-top: 1px solid #ddd;
                                    padding-top: 10px;
                                }
                                .status-badge {
                                    padding: 3px 8px;
                                    border-radius: 3px;
                                    font-weight: bold;
                                    display: inline-block;
                                }
                                .status-pending { background-color: #FFF3CD; color: #856404; }
                                .status-approved { background-color: #D4EDDA; color: #155724; }
                                .status-rejected { background-color: #F8D7DA; color: #721C24; }
                                .status-in-approval { background-color: #D1ECF1; color: #0C5460; }
                                .status-closed { background-color: #E2E3E5; color: #383D41; }
                                @@media print {
                                    @@page { margin: 1cm; }
                                }
                            </style>
                        </head>
                        <body>
                            <div class="print-header">
                                <h1>Loan Requests Report</h1>
                                <p>Generated on: ${new Date().toLocaleString()}</p>
                                <p>Total Records: ${tableData.length}</p>
                            </div>
                
                            <table class="print-table">
                                <thead>
                                    <tr>
                                        <th style="width: 8%;">Emp. Code</th>
                                        <th style="width: 15%;">Employee</th>
                                        <th style="width: 10%;">Loan Type</th>
                                        <th style="width: 10%;">Principle Amount</th>
                                        <th style="width: 10%;">Total Loan</th>
                                        <th style="width: 7%;">Installments</th>
                                        <th style="width: 12%;">Duration</th>
                                        <th style="width: 10%;">Pay Back</th>
                                        <th style="width: 10%;">Payment Method</th>
                                        <th style="width: 8%;">Status</th>
                                    </tr>
                                </thead>
                                <tbody>
                    `;

        // Add table rows
        tableData.forEach(row => {
            const empCode = row.emp?.employeeCode || 'N/A';
            const empName = `${row.emp?.firstName || ''} ${row.emp?.lastName || ''}`.trim() || 'N/A';
            const designation = row.emp?.designation?.desigName || '';
            const loanType = row.loanType || 'N/A';
            const principleAmount = row.principleAmount ? formatCurrency(parseFloat(row.principleAmount).toFixed(2)) : 'N/A';
            const totalLoan = row.totalLoan ? formatCurrency(parseFloat(row.totalLoan).toFixed(2)) : 'N/A';
            const installments = row.installment || 'N/A';

            const startDate = row.startDate ? new Date(row.startDate).toLocaleDateString('en-GB', {
                day: '2-digit',
                month: 'short',
                year: 'numeric'
            }) : 'N/A';
            const endDate = row.endDate ? new Date(row.endDate).toLocaleDateString('en-GB', {
                day: '2-digit',
                month: 'short',
                year: 'numeric'
            }) : 'N/A';
            const duration = `${startDate} - ${endDate}`;

            const payback = row.payback === 0 ? "Every Month" :
                row.payback === 1 ? "Every 3 Months" :
                    row.payback === 2 ? "Every 6 Months" : "N/A";

            const paymentMethod = row.insPaymentMethod === 0 ? "With Salary" :
                row.insPaymentMethod === 1 ? "Without Salary" : "N/A";

            let statusText = 'N/A';
            let statusClass = '';
            switch (row.status) {
                case 5:
                    statusText = 'Pending';
                    statusClass = 'status-pending';
                    break;
                case 4:
                    statusText = 'Approved';
                    statusClass = 'status-approved';
                    break;
                case 3:
                    statusText = 'Rejected';
                    statusClass = 'status-rejected';
                    break;
                case 9:
                    statusText = 'In Approval';
                    statusClass = 'status-in-approval';
                    break;
                case 8:
                    statusText = 'Closed';
                    statusClass = 'status-closed';
                    break;
            }

            printHTML += `
                            <tr>
                                <td>${empCode}</td>
                                <td>
                                    <strong>${empName}</strong><br>
                                    <small>${designation}</small>
                                </td>
                                <td>${loanType}</td>
                                <td>${principleAmount}</td>
                                <td>${totalLoan}</td>
                                <td>${installments}</td>
                                <td style="font-size: 8pt;">${duration}</td>
                                <td>${payback}</td>
                                <td>${paymentMethod}</td>
                                <td><span class="status-badge ${statusClass}">${statusText}</span></td>
                            </tr>
                        `;
        });

        printHTML += `
                                </tbody>
                            </table>
                
                            <div class="print-footer">
                                <p>This is a system-generated report from Loan Management System</p>
                                <p>&copy; ${new Date().getFullYear()} Halda Team. All rights reserved.</p>
                            </div>
                        </body>
                        </html>
                    `;

        // Write to print window
        printWindow.document.write(printHTML);
        printWindow.document.close();

        // Clear loading toast
        toastr.clear(loadingToast);

        // Wait for content to load, then print
        printWindow.onload = function () {
            setTimeout(() => {
                printWindow.print();
                // Optional: close after printing
                // printWindow.onafterprint = function() {
                //     printWindow.close();
                // };
            }, 250);
        };

        toastr.success('Print preview opened');

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Print error:', error);
        toastr.error('Error preparing print preview');
    }
};

// Excel export function for Loan Requests
window.exportLoanRequestsToExcel = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing Excel file...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = loanRequestTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to export');
            return;
        }

        // Create Excel workbook
        const workbook = XLSX.utils.book_new();
        const worksheetName = 'Loan Requests';

        // Prepare data for Excel
        const excelData = tableData.map(row => {
            // Format dates properly
            const startDate = row.startDate ? new Date(row.startDate).toLocaleDateString('en-GB', {
                day: '2-digit',
                month: 'short',
                year: 'numeric'
            }) : 'N/A';

            const endDate = row.endDate ? new Date(row.endDate).toLocaleDateString('en-GB', {
                day: '2-digit',
                month: 'short',
                year: 'numeric'
            }) : 'N/A';

            const duration = `${startDate} - ${endDate}`;

            // Get status text
            let statusText = 'N/A';
            switch (row.status) {
                case 5: statusText = 'Pending'; break;
                case 4: statusText = 'Approved'; break;
                case 3: statusText = 'Rejected'; break;
                case 9: statusText = 'In Approval'; break;
                case 8: statusText = 'Closed'; break;
            }

            // Get payback text
            const payback = row.payback === 0 ? "Every Month" :
                row.payback === 1 ? "Every 3 Months" :
                    row.payback === 2 ? "Every 6 Months" : "N/A";

            // Get payment method text
            const paymentMethod = row.insPaymentMethod === 0 ? "With Salary" :
                row.insPaymentMethod === 1 ? "Without Salary" : "N/A";

            return {
                'Employee Code': row.emp?.employeeCode || 'N/A',
                'First Name': row.emp?.firstName || 'N/A',
                'Last Name': row.emp?.lastName || 'N/A',
                'Designation': row.emp?.designation?.desigName || 'N/A',
                'Department': row.emp?.department?.deptName || 'N/A',
                'Loan Type': row.loanType || 'N/A',
                'Principle Amount': row.principleAmount ? parseFloat(row.principleAmount).toFixed(2) : 'N/A',
                'Total Loan': row.totalLoan ? parseFloat(row.totalLoan).toFixed(2) : 'N/A',
                'Installments': row.installment || 'N/A',
                'Start Date': startDate,
                'End Date': endDate,
                'Duration': duration,
                'Pay Back': payback,
                'Payment Method': paymentMethod,
                'Remarks': row.remarks || '',
                'Status': statusText,
                'Created Date': row.createdDate ? new Date(row.createdDate).toLocaleDateString('en-GB') : 'N/A'
            };
        });

        // Convert to worksheet
        const worksheet = XLSX.utils.json_to_sheet(excelData);

        // Set column widths
        const maxWidths = {};
        excelData.forEach(row => {
            Object.keys(row).forEach(key => {
                const value = String(row[key] || '');
                maxWidths[key] = Math.max(maxWidths[key] || 10, value.length);
            });
        });

        worksheet['!cols'] = Object.keys(maxWidths).map(key => ({
            wch: Math.min(Math.max(maxWidths[key] || 10, key.length), 50)
        }));

        // Add header style (first row bold)
        const range = XLSX.utils.decode_range(worksheet['!ref']);
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: 0 };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true },
                fill: { fgColor: { rgb: "E0E0E0" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Add worksheet to workbook
        XLSX.utils.book_append_sheet(workbook, worksheet, worksheetName);

        // Generate filename with timestamp
        const timestamp = new Date().toISOString().slice(0, 19).replace(/:/g, '-');
        const fileName = `Loan_Requests_${timestamp}.xlsx`;

        // Save the file
        XLSX.writeFile(workbook, fileName);

        // Clear loading toast
        toastr.clear(loadingToast);
        toastr.success(`Excel file "${fileName}" downloaded successfully!`);

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Excel export error:', error);
        toastr.error('Error exporting to Excel: ' + error.message);
    }
};

// Excel export function for Opened Loans
window.exportOpenedLoansToExcel = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing Excel file...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = openedLoanTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to export');
            return;
        }

        // Create Excel workbook
        const workbook = XLSX.utils.book_new();
        const worksheetName = 'Opened Loans';

        // Prepare data for Excel
        const excelData = tableData.map((row, index) => {
            // Format dates properly
            const startDate = row.startDate ? formatLoanDate(row.startDate) : 'N/A';
            const endDate = row.endDate ? formatLoanDate(row.endDate) : 'N/A';

            return {
                'SL No': index + 1,
                'Employee Code': row.empCode || 'N/A',
                'Employee Name': row.employeeName || 'N/A',
                'Designation': row.designationName || 'N/A',
                'Department': row.department || 'N/A',
                'Loan Type': row.loanType || 'N/A',
                'Principle Amount': row.principleAmount ? parseFloat(row.principleAmount).toFixed(2) : '0.00',
                'Loan Amount': row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00',
                'Installments': row.installments || '0',
                'Amount Repaid': row.amountRepaid ? parseFloat(row.amountRepaid).toFixed(2) : '0.00',
                'Remaining Amount': row.remainingAmount ? parseFloat(row.remainingAmount).toFixed(2) : '0.00',
                'Repayment Progress': row.loanAmount && row.amountRepaid ?
                    ((parseFloat(row.amountRepaid) / parseFloat(row.loanAmount) * 100).toFixed(1) + '%') : '0%',
                'Start Date': startDate,
                'End Date': endDate,
                'Loan Duration': row.loanDuration || 'N/A'
            };
        });

        // Add summary row
        const totalPrinciple = tableData.reduce((sum, row) => sum + (parseFloat(row.principleAmount) || 0), 0);
        const totalLoan = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const totalRepaid = tableData.reduce((sum, row) => sum + (parseFloat(row.amountRepaid) || 0), 0);
        const totalRemaining = tableData.reduce((sum, row) => sum + (parseFloat(row.remainingAmount) || 0), 0);

        excelData.push({}); // Empty row

        excelData.push({
            'Employee Code': 'TOTALS',
            'Principle Amount': totalPrinciple.toFixed(2),
            'Loan Amount': totalLoan.toFixed(2),
            'Amount Repaid': totalRepaid.toFixed(2),
            'Remaining Amount': totalRemaining.toFixed(2),
            'Repayment Progress': ((totalRepaid / totalLoan) * 100 || 0).toFixed(1) + '%'
        });

        // Convert to worksheet
        const worksheet = XLSX.utils.json_to_sheet(excelData);

        // Set column widths
        worksheet['!cols'] = [
            { wch: 6 },   // SL No
            { wch: 12 },  // Employee Code
            { wch: 25 },  // Employee Name
            { wch: 20 },  // Designation
            { wch: 20 },  // Department
            { wch: 15 },  // Loan Type
            { wch: 15 },  // Principle Amount
            { wch: 15 },  // Loan Amount
            { wch: 12 },  // Installments
            { wch: 15 },  // Amount Repaid
            { wch: 15 },  // Remaining Amount
            { wch: 15 },  // Repayment Progress
            { wch: 15 },  // Start Date
            { wch: 15 },  // End Date
            { wch: 15 }   // Loan Duration
        ];

        // Add header style (first row bold)
        const range = XLSX.utils.decode_range(worksheet['!ref']);
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: 0 };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true },
                fill: { fgColor: { rgb: "E0E0E0" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Style the totals row
        const totalsRow = excelData.length - 1; // Last row is totals
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: totalsRow };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true, color: { rgb: "FFFFFF" } },
                fill: { fgColor: { rgb: "4CAF50" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Add worksheet to workbook
        XLSX.utils.book_append_sheet(workbook, worksheet, worksheetName);

        // Add summary sheet
        const summaryData = [
            ['Opened Loans Report'],
            ['Generated On', new Date().toLocaleString()],
            ['Total Loans', tableData.length],
            ['Total Principle Amount', totalPrinciple.toFixed(2)],
            ['Total Loan Amount', totalLoan.toFixed(2)],
            ['Total Repaid Amount', totalRepaid.toFixed(2)],
            ['Total Remaining Amount', totalRemaining.toFixed(2)],
            ['Overall Repayment Progress', ((totalRepaid / totalLoan) * 100 || 0).toFixed(1) + '%'],
            [''],
            ['Summary by Loan Type'],
            ...Object.entries(
                tableData.reduce((acc, row) => {
                    const loanType = row.loanType || 'Unknown';
                    acc[loanType] = (acc[loanType] || 0) + 1;
                    return acc;
                }, {})
            ).map(([loanType, count]) => [loanType, count])
        ];

        const summarySheet = XLSX.utils.aoa_to_sheet(summaryData);
        XLSX.utils.book_append_sheet(workbook, summarySheet, 'Summary');

        // Generate filename with timestamp
        const timestamp = new Date().toISOString().slice(0, 19).replace(/:/g, '-');
        const fileName = `Opened_Loans_${timestamp}.xlsx`;

        // Save the file
        XLSX.writeFile(workbook, fileName);

        // Clear loading toast
        toastr.clear(loadingToast);
        toastr.success(`Excel file "${fileName}" downloaded successfully!`);

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Excel export error:', error);
        toastr.error('Error exporting to Excel: ' + error.message);
    }
};

// Print function for Opened Loans
window.printOpenedLoans = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing print preview...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = openedLoanTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to print');
            return;
        }

        // Calculate totals
        const totalPrinciple = tableData.reduce((sum, row) => sum + (parseFloat(row.principleAmount) || 0), 0);
        const totalLoan = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const totalRepaid = tableData.reduce((sum, row) => sum + (parseFloat(row.amountRepaid) || 0), 0);
        const totalRemaining = tableData.reduce((sum, row) => sum + (parseFloat(row.remainingAmount) || 0), 0);
        const totalProgress = ((totalRepaid / totalLoan) * 100 || 0).toFixed(1);

        // Create print content
        const printWindow = window.open('', '_blank');

        if (!printWindow) {
            toastr.clear(loadingToast);
            toastr.error('Please allow pop-ups to print');
            return;
        }

        // Generate HTML for print
        let printHTML = `
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <title>Opened Loans Report - ${new Date().toLocaleDateString()}</title>
                            <style>
                                body {
                                    font-family: Arial, sans-serif;
                                    margin: 0;
                                    padding: 20px;
                                    font-size: 11pt;
                                }
                                .print-header {
                                    text-align: center;
                                    margin-bottom: 20px;
                                    border-bottom: 2px solid #333;
                                    padding-bottom: 10px;
                                }
                                .print-header h1 {
                                    margin: 0;
                                    font-size: 20pt;
                                    color: #333;
                                }
                                .print-header p {
                                    margin: 5px 0;
                                    color: #666;
                                }
                                .summary-stats {
                                    display: grid;
                                    grid-template-columns: repeat(4, 1fr);
                                    gap: 15px;
                                    margin: 20px 0;
                                    padding: 15px;
                                    background: #f8f9fa;
                                    border-radius: 5px;
                                    border: 1px solid #dee2e6;
                                }
                                .stat-box {
                                    text-align: center;
                                    padding: 10px;
                                    background: white;
                                    border-radius: 5px;
                                    box-shadow: 0 1px 3px rgba(0,0,0,0.1);
                                }
                                .stat-label {
                                    font-size: 10pt;
                                    color: #666;
                                    margin-bottom: 5px;
                                }
                                .stat-value {
                                    font-size: 14pt;
                                    font-weight: bold;
                                    color: #333;
                                }
                                .print-table {
                                    width: 100%;
                                    border-collapse: collapse;
                                    font-size: 9pt;
                                    margin-top: 20px;
                                }
                                .print-table th,
                                .print-table td {
                                    border: 1px solid #ddd;
                                    padding: 8px;
                                    text-align: left;
                                    word-wrap: break-word;
                                }
                                .print-table th {
                                    background-color: #4CAF50;
                                    color: white;
                                    font-weight: bold;
                                    text-align: center;
                                }
                                .print-table tr:nth-child(even) {
                                    background-color: #f9f9f9;
                                }
                                .print-table tr:hover {
                                    background-color: #f5f5f5;
                                }
                                .print-footer {
                                    margin-top: 30px;
                                    text-align: center;
                                    font-size: 9pt;
                                    color: #666;
                                    border-top: 1px solid #ddd;
                                    padding-top: 10px;
                                }
                                .progress-bar {
                                    background-color: #e0e0e0;
                                    border-radius: 3px;
                                    overflow: hidden;
                                    height: 20px;
                                    margin: 5px 0;
                                    position: relative;
                                }
                                .progress-fill {
                                    height: 100%;
                                    background-color: #4CAF50;
                                    text-align: center;
                                    line-height: 20px;
                                    color: white;
                                    font-size: 9pt;
                                    font-weight: bold;
                                }
                                .amount-cell {
                                    text-align: right;
                                    font-family: monospace;
                                }
                                .totals-row {
                                    background-color: #f0f8ff !important;
                                    font-weight: bold;
                                }
                                @@media print {
                                    @@page { 
                                        margin: 0.5cm;
                                        size: landscape;
                                    }
                                    body {
                                        padding: 10px;
                                    }
                                    .print-table {
                                        font-size: 8pt;
                                    }
                                }
                            </style>
                        </head>
                        <body>
                            <div class="print-header">
                                <h1>Opened Loans Report</h1>
                                <p>Generated on: ${new Date().toLocaleString()}</p>
                                <p>Total Active Loans: ${tableData.length}</p>
                            </div>
                
                            <!-- Summary Statistics -->
                            <div class="summary-stats">
                                <div class="stat-box">
                                    <div class="stat-label">Total Principle</div>
                                    <div class="stat-value">${formatCurrency(totalPrinciple.toFixed(2))}</div>
                                </div>
                                <div class="stat-box">
                                    <div class="stat-label">Total Loan Amount</div>
                                    <div class="stat-value">${formatCurrency(totalLoan.toFixed(2))}</div>
                                </div>
                                <div class="stat-box">
                                    <div class="stat-label">Total Repaid</div>
                                    <div class="stat-value">${formatCurrency(totalRepaid.toFixed(2))}</div>
                                </div>
                                <div class="stat-box">
                                    <div class="stat-label">Total Remaining</div>
                                    <div class="stat-value">${formatCurrency(totalRemaining.toFixed(2))}</div>
                                </div>
                            </div>
                
                            <div class="progress-bar">
                                <div class="progress-fill" style="width: ${totalProgress}%">
                                    ${totalProgress}% Overall Repayment
                                </div>
                            </div>
                
                            <table class="print-table">
                                <thead>
                                    <tr>
                                        <th style="width: 3%;">SL</th>
                                        <th style="width: 8%;">Emp. Code</th>
                                        <th style="width: 15%;">Employee</th>
                                        <th style="width: 10%;">Loan Type</th>
                                        <th style="width: 9%;">Principle Amount</th>
                                        <th style="width: 9%;">Loan Amount</th>
                                        <th style="width: 6%;">Installments</th>
                                        <th style="width: 9%;">Amount Repaid</th>
                                        <th style="width: 9%;">Remaining Amount</th>
                                        <th style="width: 8%;">Repayment Progress</th>
                                        <th style="width: 12%;">Duration</th>
                                    </tr>
                                </thead>
                                <tbody>
                    `;

        // Add table rows
        tableData.forEach((row, index) => {
            const startDate = row.startDate ? formatLoanDate(row.startDate) : 'N/A';
            const endDate = row.endDate ? formatLoanDate(row.endDate) : 'N/A';
            const duration = `${startDate} - ${endDate}`;

            const principleAmount = row.principleAmount ? parseFloat(row.principleAmount).toFixed(2) : '0.00';
            const loanAmount = row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00';
            const amountRepaid = row.amountRepaid ? parseFloat(row.amountRepaid).toFixed(2) : '0.00';
            const remainingAmount = row.remainingAmount ? parseFloat(row.remainingAmount).toFixed(2) : '0.00';

            const repaymentProgress = loanAmount > 0 ?
                ((parseFloat(amountRepaid) / parseFloat(loanAmount)) * 100).toFixed(1) : 0;

            printHTML += `
                            <tr>
                                <td style="text-align: center;">${index + 1}</td>
                                <td>${row.empCode || 'N/A'}</td>
                                <td>
                                    <strong>${row.employeeName || 'N/A'}</strong><br>
                                    <small>${row.designationName || ''}</small><br>
                                    <small>${row.department || ''}</small>
                                </td>
                                <td>${row.loanType || 'N/A'}</td>
                                <td class="amount-cell">${formatCurrency(principleAmount)}</td>
                                <td class="amount-cell">${formatCurrency(loanAmount)}</td>
                                <td style="text-align: center;">${row.installments || '0'}</td>
                                <td class="amount-cell">${formatCurrency(amountRepaid)}</td>
                                <td class="amount-cell">${formatCurrency(remainingAmount)}</td>
                                <td>
                                    <div class="progress-bar">
                                        <div class="progress-fill" style="width: ${repaymentProgress}%">
                                            ${repaymentProgress}%
                                        </div>
                                    </div>
                                </td>
                                <td style="font-size: 8pt;">${duration}</td>
                            </tr>
                        `;
        });

        // Add totals row
        printHTML += `
                                </tbody>
                                <tfoot>
                                    <tr class="totals-row">
                                        <td colspan="4" style="text-align: right; font-weight: bold;">TOTALS:</td>
                                        <td class="amount-cell">${formatCurrency(totalPrinciple.toFixed(2))}</td>
                                        <td class="amount-cell">${formatCurrency(totalLoan.toFixed(2))}</td>
                                        <td></td>
                                        <td class="amount-cell">${formatCurrency(totalRepaid.toFixed(2))}</td>
                                        <td class="amount-cell">${formatCurrency(totalRemaining.toFixed(2))}</td>
                                        <td colspan="2"></td>
                                    </tr>
                                </tfoot>
                            </table>
                
                            <div class="print-footer">
                                <p>This is a system-generated report from Loan Management System</p>
                                <p>Report includes all currently active (opened) loans</p>
                                <p>&copy; ${new Date().getFullYear()} Halda Team. All rights reserved.</p>
                            </div>
                        </body>
                        </html>
                    `;

        // Write to print window
        printWindow.document.write(printHTML);
        printWindow.document.close();

        // Clear loading toast
        toastr.clear(loadingToast);

        // Wait for content to load, then print
        printWindow.onload = function () {
            setTimeout(() => {
                printWindow.print();
                // Optional: close after printing
                // printWindow.onafterprint = function() {
                //     printWindow.close();
                // };
            }, 250);
        };

        toastr.success('Print preview opened');

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Print error:', error);
        toastr.error('Error preparing print preview');
    }
};


// Excel export function for Loan Halt Requests (without Status Distribution)
window.exportLoanHaltRequestsToExcel = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing Excel file...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = loanHaltRequestTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to export');
            return;
        }

        // Create Excel workbook
        const workbook = XLSX.utils.book_new();
        const worksheetName = 'Loan Halt Requests';

        // Prepare data for Excel
        const excelData = tableData.map((row, index) => {
            // Format dates properly
            const loanProcessDate = row.loanProcessDate ? formatLoanDate(row.loanProcessDate) : 'N/A';
            const statusText = getLoanHaltStatusText(row.status);

            return {
                'SL No': index + 1,
                'Employee Code': row.empCode || 'N/A',
                'Employee Name': row.empName || 'N/A',
                'Designation': row.designation || 'N/A',
                'Department': row.department || 'N/A',
                'Loan Type': row.loanName || 'N/A',
                'Principle Amount': row.principleAmount ? parseFloat(row.principleAmount).toFixed(2) : '0.00',
                'Loan Amount': row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00',
                'Installment Month': loanProcessDate,
                'Remarks': row.remarks || '',
                'Status': statusText,
                'Created Date': row.createdDate ? formatLoanDate(row.createdDate) : 'N/A',
                'Document Count': row.docPath ? row.docPath.split(',').filter(p => p.trim()).length : 0
            };
        });

        // Add totals row
        const totalPrinciple = tableData.reduce((sum, row) => sum + (parseFloat(row.principleAmount) || 0), 0);
        const totalLoan = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);

        excelData.push({}); // Empty row

        // Add totals row
        excelData.push({
            'Employee Code': 'TOTALS',
            'Principle Amount': totalPrinciple.toFixed(2),
            'Loan Amount': totalLoan.toFixed(2),
            'Status': 'SUMMARY'
        });

        // Convert to worksheet
        const worksheet = XLSX.utils.json_to_sheet(excelData);

        // Set column widths
        worksheet['!cols'] = [
            { wch: 6 },   // SL No
            { wch: 12 },  // Employee Code
            { wch: 25 },  // Employee Name
            { wch: 20 },  // Designation
            { wch: 20 },  // Department
            { wch: 15 },  // Loan Type
            { wch: 15 },  // Principle Amount
            { wch: 15 },  // Loan Amount
            { wch: 15 },  // Installment Month
            { wch: 30 },  // Remarks
            { wch: 12 },  // Status
            { wch: 15 },  // Created Date
            { wch: 10 }   // Document Count
        ];

        // Add header style (first row bold)
        const range = XLSX.utils.decode_range(worksheet['!ref']);
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: 0 };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true },
                fill: { fgColor: { rgb: "E0E0E0" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Style the totals row
        const totalsRow = excelData.length - 1;
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: totalsRow };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true, color: { rgb: "FFFFFF" } },
                fill: { fgColor: { rgb: "4CAF50" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Add worksheet to workbook
        XLSX.utils.book_append_sheet(workbook, worksheet, worksheetName);

        // Add summary sheet (without status distribution)
        const summaryData = [
            ['Loan Halt Requests Report'],
            ['Generated On', new Date().toLocaleString()],
            ['Total Requests', tableData.length],
            ['Total Principle Amount', totalPrinciple.toFixed(2)],
            ['Total Loan Amount', totalLoan.toFixed(2)],
            [''],
            ['Monthly Distribution'],
            ...Object.entries(
                tableData.reduce((acc, row) => {
                    if (row.loanProcessDate) {
                        const month = new Date(row.loanProcessDate).toLocaleString('default', { month: 'long', year: 'numeric' });
                        acc[month] = (acc[month] || 0) + 1;
                    }
                    return acc;
                }, {})
            ).map(([month, count]) => [month, count])
        ];

        const summarySheet = XLSX.utils.aoa_to_sheet(summaryData);
        XLSX.utils.book_append_sheet(workbook, summarySheet, 'Summary');

        // Generate filename with timestamp
        const timestamp = new Date().toISOString().slice(0, 19).replace(/:/g, '-');
        const fileName = `Loan_Halt_Requests_${timestamp}.xlsx`;

        // Save the file
        XLSX.writeFile(workbook, fileName);

        // Clear loading toast
        toastr.clear(loadingToast);
        toastr.success(`Excel file "${fileName}" downloaded successfully!`);

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Excel export error:', error);
        toastr.error('Error exporting to Excel: ' + error.message);
    }
};


// Print function for Loan Halt Requests (without Status Distribution)
window.printLoanHaltRequests = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing print preview...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = loanHaltRequestTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to print');
            return;
        }

        // Calculate totals
        const totalPrinciple = tableData.reduce((sum, row) => sum + (parseFloat(row.principleAmount) || 0), 0);
        const totalLoan = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);

        // Create print content
        const printWindow = window.open('', '_blank');

        if (!printWindow) {
            toastr.clear(loadingToast);
            toastr.error('Please allow pop-ups to print');
            return;
        }

        // Generate HTML for print
        let printHTML = `
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <title>Loan Halt Requests Report - ${new Date().toLocaleDateString()}</title>
                            <style>
                                body {
                                    font-family: Arial, sans-serif;
                                    margin: 0;
                                    padding: 20px;
                                    font-size: 11pt;
                                }
                                .print-header {
                                    text-align: center;
                                    margin-bottom: 20px;
                                    border-bottom: 2px solid #333;
                                    padding-bottom: 10px;
                                }
                                .print-header h1 {
                                    margin: 0;
                                    font-size: 20pt;
                                    color: #333;
                                }
                                .print-header p {
                                    margin: 5px 0;
                                    color: #666;
                                }
                                .summary-container {
                                    display: flex;
                                    flex-wrap: wrap;
                                    gap: 20px;
                                    margin: 20px 0;
                                }
                                .summary-box {
                                    flex: 1;
                                    min-width: 200px;
                                    padding: 15px;
                                    background: #f8f9fa;
                                    border-radius: 5px;
                                    border: 1px solid #dee2e6;
                                }
                                .summary-title {
                                    font-size: 10pt;
                                    color: #666;
                                    margin-bottom: 10px;
                                    font-weight: bold;
                                }
                                .summary-value {
                                    font-size: 16pt;
                                    font-weight: bold;
                                    color: #333;
                                    margin-bottom: 5px;
                                }
                                .print-table {
                                    width: 100%;
                                    border-collapse: collapse;
                                    font-size: 9pt;
                                    margin-top: 20px;
                                }
                                .print-table th,
                                .print-table td {
                                    border: 1px solid #ddd;
                                    padding: 8px;
                                    text-align: left;
                                    word-wrap: break-word;
                                }
                                .print-table th {
                                    background-color: #FF9800;
                                    color: white;
                                    font-weight: bold;
                                    text-align: center;
                                }
                                .print-table tr:nth-child(even) {
                                    background-color: #f9f9f9;
                                }
                                .print-footer {
                                    margin-top: 30px;
                                    text-align: center;
                                    font-size: 9pt;
                                    color: #666;
                                    border-top: 1px solid #ddd;
                                    padding-top: 10px;
                                }
                                .amount-cell {
                                    text-align: right;
                                    font-family: monospace;
                                }
                                .status-badge {
                                    padding: 3px 8px;
                                    border-radius: 3px;
                                    font-size: 9pt;
                                    font-weight: bold;
                                    display: inline-block;
                                    text-align: center;
                                    min-width: 80px;
                                }
                                .status-pending { background-color: #FFF3CD; color: #856404; }
                                .status-approved { background-color: #D4EDDA; color: #155724; }
                                .status-rejected { background-color: #F8D7DA; color: #721C24; }
                                .status-in-approval { background-color: #D1ECF1; color: #0C5460; }
                                .totals-row {
                                    background-color: #fff8e1 !important;
                                    font-weight: bold;
                                }
                                @@media print {
                                    @@page { 
                                        margin: 0.5cm;
                                        size: landscape;
                                    }
                                    body {
                                        padding: 10px;
                                    }
                                    .print-table {
                                        font-size: 8pt;
                                    }
                                    .summary-container {
                                        flex-direction: column;
                                    }
                                }
                            </style>
                        </head>
                        <body>
                            <div class="print-header">
                                <h1>Loan Halt Requests Report</h1>
                                <p>Generated on: ${new Date().toLocaleString()}</p>
                                <p>Total Requests: ${tableData.length}</p>
                            </div>
                
                            <!-- Summary Container (without status distribution) -->
                            <div class="summary-container">
                                <div class="summary-box">
                                    <div class="summary-title">Financial Summary</div>
                                    <div class="summary-value">${formatCurrency(totalPrinciple.toFixed(2))}</div>
                                    <div style="font-size: 10pt; color: #666;">Total Principle Amount</div>
                        
                                    <div class="summary-value" style="margin-top: 15px;">${formatCurrency(totalLoan.toFixed(2))}</div>
                                    <div style="font-size: 10pt; color: #666;">Total Loan Amount</div>
                                </div>
                            </div>
                
                            <table class="print-table">
                                <thead>
                                    <tr>
                                        <th style="width: 3%;">SL</th>
                                        <th style="width: 8%;">Emp. Code</th>
                                        <th style="width: 15%;">Employee</th>
                                        <th style="width: 10%;">Loan Type</th>
                                        <th style="width: 9%;">Principle Amount</th>
                                        <th style="width: 9%;">Loan Amount</th>
                                        <th style="width: 12%;">Installment Month</th>
                                        <th style="width: 15%;">Remarks</th>
                                        <th style="width: 10%;">Status</th>
                                        <th style="width: 9%;">Docs</th>
                                    </tr>
                                </thead>
                                <tbody>
                    `;

        // Add table rows
        tableData.forEach((row, index) => {
            const loanProcessDate = row.loanProcessDate ? formatLoanDate(row.loanProcessDate) : 'N/A';
            const statusText = getLoanHaltStatusText(row.status);
            const statusClass = getStatusBadgeClass(statusText);

            const principleAmount = row.principleAmount ? parseFloat(row.principleAmount).toFixed(2) : '0.00';
            const loanAmount = row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00';
            const docCount = row.docPath ? row.docPath.split(',').filter(p => p.trim()).length : 0;

            printHTML += `
                            <tr>
                                <td style="text-align: center;">${index + 1}</td>
                                <td>${row.empCode || 'N/A'}</td>
                                <td>
                                    <strong>${row.empName || 'N/A'}</strong><br>
                                    <small>${row.designation || ''}</small><br>
                                    <small>${row.department || ''}</small>
                                </td>
                                <td>${row.loanName || 'N/A'}</td>
                                <td class="amount-cell">${formatCurrency(principleAmount)}</td>
                                <td class="amount-cell">${formatCurrency(loanAmount)}</td>
                                <td style="text-align: center;">${loanProcessDate}</td>
                                <td>${row.remarks || 'No remarks'}</td>
                                <td style="text-align: center;">
                                    <span class="status-badge ${statusClass}">${statusText}</span>
                                </td>
                                <td style="text-align: center;">${docCount}</td>
                            </tr>
                        `;
        });

        // Add totals row
        printHTML += `
                                </tbody>
                                <tfoot>
                                    <tr class="totals-row">
                                        <td colspan="4" style="text-align: right; font-weight: bold;">TOTALS:</td>
                                        <td class="amount-cell">${formatCurrency(totalPrinciple.toFixed(2))}</td>
                                        <td class="amount-cell">${formatCurrency(totalLoan.toFixed(2))}</td>
                                        <td colspan="4"></td>
                                    </tr>
                                </tfoot>
                            </table>
                
                            <div class="print-footer">
                                <p>This is a system-generated report of Loan Halt Requests</p>
                                <p>Report includes all loan halt requests regardless of status</p>
                                <p>&copy; ${new Date().getFullYear()} Halda Team. All rights reserved.</p>
                            </div>
                        </body>
                        </html>
                    `;

        // Write to print window
        printWindow.document.write(printHTML);
        printWindow.document.close();

        // Clear loading toast
        toastr.clear(loadingToast);

        // Wait for content to load, then print
        printWindow.onload = function () {
            setTimeout(() => {
                printWindow.print();
            }, 250);
        };

        toastr.success('Print preview opened');

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Print error:', error);
        toastr.error('Error preparing print preview');
    }
};


// Helper functions
function getLoanHaltStatusText(statusCode) {
    const statusMap = {
        5: 'Pending',
        4: 'Approved',
        3: 'Rejected',
        9: 'In Approval',
        8: 'Closed'
    };
    return statusMap[statusCode] || 'Unknown';
}

function getStatusBadgeClass(statusText) {
    const classMap = {
        'Pending': 'status-pending',
        'Approved': 'status-approved',
        'Rejected': 'status-rejected',
        'In Approval': 'status-in-approval',
        'Closed': 'status-pending' // Using pending style for closed
    };
    return classMap[statusText] || 'status-pending';
}

// Excel export function for Loan Returns
window.exportLoanReturnsToExcel = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing Excel file...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = loanReturnTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to export');
            return;
        }

        // Create Excel workbook
        const workbook = XLSX.utils.book_new();
        const worksheetName = 'Loan Returns';

        // Prepare data for Excel
        const excelData = tableData.map((row, index) => {
            // Format dates properly
            const joinDate = row.joinDate ? formatLoanDate(row.joinDate) : 'N/A';
            const returnDate = row.returnDate ? formatLoanDate(row.returnDate) : 'N/A';

            return {
                'SL No': index + 1,
                'Employee Code': row.empCode || 'N/A',
                'Employee Name': row.employeeName || 'N/A',
                'Designation': row.designation || 'N/A',
                'Department': row.department || 'N/A',
                'Join Date': joinDate,
                'Loan Type': row.loanType || 'N/A',
                'Return Amount': row.returnAmount ? parseFloat(row.returnAmount).toFixed(2) : '0.00',
                'Return Date': returnDate,
                'Status': row.status === 8 ? 'Successfully Closed' : 'Active'
            };
        });

        // Add totals row
        const totalReturnAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.returnAmount) || 0), 0);
        const closedCount = tableData.filter(row => row.status === 8).length;
        const activeCount = tableData.length - closedCount;

        excelData.push({}); // Empty row

        // Add totals row
        excelData.push({
            'Employee Code': 'TOTALS',
            'Return Amount': totalReturnAmount.toFixed(2),
            'Status': `Closed: ${closedCount} | Active: ${activeCount}`
        });

        // Convert to worksheet
        const worksheet = XLSX.utils.json_to_sheet(excelData);

        // Set column widths
        worksheet['!cols'] = [
            { wch: 6 },   // SL No
            { wch: 12 },  // Employee Code
            { wch: 25 },  // Employee Name
            { wch: 20 },  // Designation
            { wch: 20 },  // Department
            { wch: 15 },  // Join Date
            { wch: 15 },  // Loan Type
            { wch: 15 },  // Return Amount
            { wch: 15 },  // Return Date
            { wch: 15 }   // Status
        ];

        // Add header style (first row bold)
        const range = XLSX.utils.decode_range(worksheet['!ref']);
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: 0 };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true },
                fill: { fgColor: { rgb: "E0E0E0" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Style the totals row
        const totalsRow = excelData.length - 1;
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: totalsRow };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true, color: { rgb: "FFFFFF" } },
                fill: { fgColor: { rgb: "4CAF50" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Add worksheet to workbook
        XLSX.utils.book_append_sheet(workbook, worksheet, worksheetName);

        // Add summary sheet
        const summaryData = [
            ['Loan Returns Report'],
            ['Generated On', new Date().toLocaleString()],
            ['Total Records', tableData.length],
            ['Total Return Amount', totalReturnAmount.toFixed(2)],
            ['Closed Loans', closedCount],
            ['Active Loans', activeCount],
            [''],
            ['Monthly Return Distribution'],
            ...Object.entries(
                tableData.reduce((acc, row) => {
                    if (row.returnDate) {
                        const month = new Date(row.returnDate).toLocaleString('default', { month: 'long', year: 'numeric' });
                        if (!acc[month]) {
                            acc[month] = { count: 0, amount: 0 };
                        }
                        acc[month].count += 1;
                        acc[month].amount += parseFloat(row.returnAmount) || 0;
                    }
                    return acc;
                }, {})
            ).map(([month, data]) => [month, data.count, data.amount.toFixed(2)])
        ];

        const summarySheet = XLSX.utils.aoa_to_sheet(summaryData);
        XLSX.utils.book_append_sheet(workbook, summarySheet, 'Summary');

        // Generate filename with timestamp
        const timestamp = new Date().toISOString().slice(0, 19).replace(/:/g, '-');
        const fileName = `Loan_Returns_${timestamp}.xlsx`;

        // Save the file
        XLSX.writeFile(workbook, fileName);

        // Clear loading toast
        toastr.clear(loadingToast);
        toastr.success(`Excel file "${fileName}" downloaded successfully!`);

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Excel export error:', error);
        toastr.error('Error exporting to Excel: ' + error.message);
    }
};

// Print function for Loan Returns
window.printLoanReturns = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing print preview...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = loanReturnTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to print');
            return;
        }

        // Calculate totals and statistics
        const totalReturnAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.returnAmount) || 0), 0);
        const closedCount = tableData.filter(row => row.status === 8).length;
        const activeCount = tableData.length - closedCount;

        // Create print content
        const printWindow = window.open('', '_blank');

        if (!printWindow) {
            toastr.clear(loadingToast);
            toastr.error('Please allow pop-ups to print');
            return;
        }

        // Generate HTML for print
        let printHTML = `
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <title>Loan Returns Report - ${new Date().toLocaleDateString()}</title>
                            <style>
                                body {
                                    font-family: Arial, sans-serif;
                                    margin: 0;
                                    padding: 20px;
                                    font-size: 11pt;
                                }
                                .print-header {
                                    text-align: center;
                                    margin-bottom: 20px;
                                    border-bottom: 2px solid #333;
                                    padding-bottom: 10px;
                                }
                                .print-header h1 {
                                    margin: 0;
                                    font-size: 20pt;
                                    color: #333;
                                }
                                .print-header p {
                                    margin: 5px 0;
                                    color: #666;
                                }
                                .summary-container {
                                    display: grid;
                                    grid-template-columns: repeat(3, 1fr);
                                    gap: 15px;
                                    margin: 20px 0;
                                }
                                .summary-box {
                                    padding: 15px;
                                    background: #f8f9fa;
                                    border-radius: 5px;
                                    border: 1px solid #dee2e6;
                                    text-align: center;
                                }
                                .summary-title {
                                    font-size: 10pt;
                                    color: #666;
                                    margin-bottom: 5px;
                                }
                                .summary-value {
                                    font-size: 16pt;
                                    font-weight: bold;
                                    color: #333;
                                }
                                .print-table {
                                    width: 100%;
                                    border-collapse: collapse;
                                    font-size: 9pt;
                                    margin-top: 20px;
                                }
                                .print-table th,
                                .print-table td {
                                    border: 1px solid #ddd;
                                    padding: 8px;
                                    text-align: left;
                                    word-wrap: break-word;
                                }
                                .print-table th {
                                    background-color: #9C27B0;
                                    color: white;
                                    font-weight: bold;
                                    text-align: center;
                                }
                                .print-table tr:nth-child(even) {
                                    background-color: #f9f9f9;
                                }
                                .print-footer {
                                    margin-top: 30px;
                                    text-align: center;
                                    font-size: 9pt;
                                    color: #666;
                                    border-top: 1px solid #ddd;
                                    padding-top: 10px;
                                }
                                .amount-cell {
                                    text-align: right;
                                    font-family: monospace;
                                }
                                .status-badge {
                                    padding: 3px 8px;
                                    border-radius: 3px;
                                    font-size: 9pt;
                                    font-weight: bold;
                                    display: inline-block;
                                    text-align: center;
                                    min-width: 100px;
                                }
                                .status-closed { background-color: #D4EDDA; color: #155724; }
                                .status-active { background-color: #FFF3CD; color: #856404; }
                                .totals-row {
                                    background-color: #f3e5f5 !important;
                                    font-weight: bold;
                                }
                                @@media print {
                                    @@page { 
                                        margin: 0.5cm;
                                        size: landscape;
                                    }
                                    body {
                                        padding: 10px;
                                    }
                                    .print-table {
                                        font-size: 8pt;
                                    }
                                }
                            </style>
                        </head>
                        <body>
                            <div class="print-header">
                                <h1>Loan Returns Report</h1>
                                <p>Generated on: ${new Date().toLocaleString()}</p>
                                <p>Total Records: ${tableData.length}</p>
                            </div>
                
                            <!-- Summary Container -->
                            <div class="summary-container">
                                <div class="summary-box">
                                    <div class="summary-title">Total Return Amount</div>
                                    <div class="summary-value">${formatCurrency(totalReturnAmount.toFixed(2))}</div>
                                </div>
                                <div class="summary-box">
                                    <div class="summary-title">Closed Loans</div>
                                    <div class="summary-value">${closedCount}</div>
                                </div>
                                <div class="summary-box">
                                    <div class="summary-title">Active Loans</div>
                                    <div class="summary-value">${activeCount}</div>
                                </div>
                            </div>
                
                            <table class="print-table">
                                <thead>
                                    <tr>
                                        <th style="width: 3%;">SL</th>
                                        <th style="width: 8%;">Emp. Code</th>
                                        <th style="width: 15%;">Employee</th>
                                        <th style="width: 10%;">Join Date</th>
                                        <th style="width: 10%;">Loan Type</th>
                                        <th style="width: 12%;">Return Amount</th>
                                        <th style="width: 12%;">Return Date</th>
                                        <th style="width: 12%;">Status</th>
                                    </tr>
                                </thead>
                                <tbody>
                    `;

        // Add table rows
        tableData.forEach((row, index) => {
            const joinDate = row.joinDate ? formatLoanDate(row.joinDate) : 'N/A';
            const returnDate = row.returnDate ? formatLoanDate(row.returnDate) : 'N/A';
            const isClosed = row.status === 8;
            const statusText = isClosed ? 'Successfully Closed' : 'Active';
            const statusClass = isClosed ? 'status-closed' : 'status-active';

            const returnAmount = row.returnAmount ? parseFloat(row.returnAmount).toFixed(2) : '0.00';

            printHTML += `
                            <tr>
                                <td style="text-align: center;">${index + 1}</td>
                                <td>${row.empCode || 'N/A'}</td>
                                <td>
                                    <strong>${row.employeeName || 'N/A'}</strong><br>
                                    <small>${row.designation || ''}</small><br>
                                    <small>${row.department || ''}</small>
                                </td>
                                <td style="text-align: center;">${joinDate}</td>
                                <td>${row.loanType || 'N/A'}</td>
                                <td class="amount-cell">${formatCurrency(returnAmount)}</td>
                                <td style="text-align: center;">${returnDate}</td>
                                <td style="text-align: center;">
                                    <span class="status-badge ${statusClass}">${statusText}</span>
                                </td>
                            </tr>
                        `;
        });

        // Add totals row
        printHTML += `
                                </tbody>
                                <tfoot>
                                    <tr class="totals-row">
                                        <td colspan="5" style="text-align: right; font-weight: bold;">TOTALS:</td>
                                        <td class="amount-cell">${formatCurrency(totalReturnAmount.toFixed(2))}</td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr class="totals-row">
                                        <td colspan="5" style="text-align: right; font-weight: bold;">SUMMARY:</td>
                                        <td colspan="3" style="text-align: center;">
                                            Closed: ${closedCount} | Active: ${activeCount} | Total: ${tableData.length}
                                        </td>
                                    </tr>
                                </tfoot>
                            </table>
                
                            <div class="print-footer">
                                <p>This is a system-generated report of Loan Returns</p>
                                <p>Report includes all loan return records in the system</p>
                                <p>&copy; ${new Date().getFullYear()} Halda Team. All rights reserved.</p>
                            </div>
                        </body>
                        </html>
                    `;

        // Write to print window
        printWindow.document.write(printHTML);
        printWindow.document.close();

        // Clear loading toast
        toastr.clear(loadingToast);

        // Wait for content to load, then print
        printWindow.onload = function () {
            setTimeout(() => {
                printWindow.print();
            }, 250);
        };

        toastr.success('Print preview opened');

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Print error:', error);
        toastr.error('Error preparing print preview');
    }
};

// Excel export function for Closed Loans
window.exportClosedLoansToExcel = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing Excel file...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = closedLoanTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to export');
            return;
        }

        // Create Excel workbook
        const workbook = XLSX.utils.book_new();
        const worksheetName = 'Closed Loans';

        // Prepare data for Excel
        const excelData = tableData.map((row, index) => {
            // Format dates properly
            const startDate = row.startDate ? formatLoanDate(row.startDate) : 'N/A';
            const closedDate = row.closedDate ? formatLoanDate(row.closedDate) : 'N/A';

            // Calculate loan duration in months
            let durationInMonths = 'N/A';
            if (row.startDate && row.closedDate) {
                const start = new Date(row.startDate);
                const end = new Date(row.closedDate);
                if (!isNaN(start.getTime()) && !isNaN(end.getTime())) {
                    const months = (end.getFullYear() - start.getFullYear()) * 12 + (end.getMonth() - start.getMonth());
                    durationInMonths = months > 0 ? `${months} months` : '< 1 month';
                }
            }

            return {
                'SL No': index + 1,
                'Employee Code': row.empCode || 'N/A',
                'Employee Name': row.employeeName || 'N/A',
                'Designation': row.designation || 'N/A',
                'Department': row.department || 'N/A',
                'Loan Type': row.loanName || 'N/A',
                'Principle Amount': row.principleAmount ? parseFloat(row.principleAmount).toFixed(2) : '0.00',
                'Loan Amount': row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00',
                'Installments': row.installments || '0',
                'Start Date': startDate,
                'Closed Date': closedDate,
                'Loan Duration': durationInMonths,
                'Status': row.status || 'Closed'
            };
        });

        // Add summary statistics
        const totalPrinciple = tableData.reduce((sum, row) => sum + (parseFloat(row.principleAmount) || 0), 0);
        const totalLoan = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);

        // Calculate average loan duration
        let totalMonths = 0;
        let validDurations = 0;

        tableData.forEach(row => {
            if (row.startDate && row.closedDate) {
                const start = new Date(row.startDate);
                const end = new Date(row.closedDate);
                if (!isNaN(start.getTime()) && !isNaN(end.getTime())) {
                    const months = (end.getFullYear() - start.getFullYear()) * 12 + (end.getMonth() - start.getMonth());
                    if (months > 0) {
                        totalMonths += months;
                        validDurations++;
                    }
                }
            }
        });

        const avgDuration = validDurations > 0 ? (totalMonths / validDurations).toFixed(1) : 0;

        excelData.push({}); // Empty row

        // Add totals row
        excelData.push({
            'Employee Code': 'SUMMARY',
            'Principle Amount': totalPrinciple.toFixed(2),
            'Loan Amount': totalLoan.toFixed(2),
            'Installments': `Avg: ${(tableData.length > 0 ? (tableData.reduce((sum, row) => sum + (parseInt(row.installments) || 0), 0) / tableData.length).toFixed(1) : 0)}`,
            'Loan Duration': `Avg: ${avgDuration} months`,
            'Status': `Total: ${tableData.length} loans`
        });

        // Convert to worksheet
        const worksheet = XLSX.utils.json_to_sheet(excelData);

        // Set column widths
        worksheet['!cols'] = [
            { wch: 6 },   // SL No
            { wch: 12 },  // Employee Code
            { wch: 25 },  // Employee Name
            { wch: 20 },  // Designation
            { wch: 20 },  // Department
            { wch: 15 },  // Loan Type
            { wch: 15 },  // Principle Amount
            { wch: 15 },  // Loan Amount
            { wch: 12 },  // Installments
            { wch: 15 },  // Start Date
            { wch: 15 },  // Closed Date
            { wch: 15 },  // Loan Duration
            { wch: 12 }   // Status
        ];

        // Add header style (first row bold)
        const range = XLSX.utils.decode_range(worksheet['!ref']);
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: 0 };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true },
                fill: { fgColor: { rgb: "E0E0E0" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Style the summary row
        const summaryRow = excelData.length - 1;
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: summaryRow };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true, color: { rgb: "FFFFFF" } },
                fill: { fgColor: { rgb: "607D8B" } }, // Blue-gray for closed loans
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        // Add worksheet to workbook
        XLSX.utils.book_append_sheet(workbook, worksheet, worksheetName);

        // Add summary sheet
        const summaryData = [
            ['Closed Loans Report'],
            ['Generated On', new Date().toLocaleString()],
            ['Total Closed Loans', tableData.length],
            ['Total Principle Amount', totalPrinciple.toFixed(2)],
            ['Total Loan Amount', totalLoan.toFixed(2)],
            ['Average Loan Duration', `${avgDuration} months`],
            [''],
            ['Distribution by Loan Type'],
            ...Object.entries(
                tableData.reduce((acc, row) => {
                    const loanType = row.loanName || 'Unknown';
                    acc[loanType] = (acc[loanType] || 0) + 1;
                    return acc;
                }, {})
            ).map(([loanType, count]) => [loanType, count]),
            [''],
            ['Closed by Year'],
            ...Object.entries(
                tableData.reduce((acc, row) => {
                    if (row.closedDate) {
                        const year = new Date(row.closedDate).getFullYear();
                        acc[year] = (acc[year] || 0) + 1;
                    }
                    return acc;
                }, {})
            ).map(([year, count]) => [year, count]).sort((a, b) => a[0] - b[0])
        ];

        const summarySheet = XLSX.utils.aoa_to_sheet(summaryData);
        XLSX.utils.book_append_sheet(workbook, summarySheet, 'Summary');

        // Add performance sheet (monthly closures)
        const monthlyData = tableData.reduce((acc, row) => {
            if (row.closedDate) {
                const date = new Date(row.closedDate);
                const monthYear = date.toLocaleString('default', { month: 'short', year: 'numeric' });
                if (!acc[monthYear]) {
                    acc[monthYear] = { count: 0, amount: 0 };
                }
                acc[monthYear].count += 1;
                acc[monthYear].amount += parseFloat(row.loanAmount) || 0;
            }
            return acc;
        }, {});

        const performanceData = [
            ['Monthly Closure Performance'],
            ['Month', 'Loans Closed', 'Total Amount'],
            ...Object.entries(monthlyData)
                .map(([month, data]) => [month, data.count, data.amount.toFixed(2)])
                .sort((a, b) => {
                    // Sort by date
                    const dateA = new Date(a[0]);
                    const dateB = new Date(b[0]);
                    return dateA - dateB;
                })
        ];

        const performanceSheet = XLSX.utils.aoa_to_sheet(performanceData);
        XLSX.utils.book_append_sheet(workbook, performanceSheet, 'Monthly Performance');

        // Generate filename with timestamp
        const timestamp = new Date().toISOString().slice(0, 19).replace(/:/g, '-');
        const fileName = `Closed_Loans_${timestamp}.xlsx`;

        // Save the file
        XLSX.writeFile(workbook, fileName);

        // Clear loading toast
        toastr.clear(loadingToast);
        toastr.success(`Excel file "${fileName}" downloaded successfully!`);

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Excel export error:', error);
        toastr.error('Error exporting to Excel: ' + error.message);
    }
};

// Print function for Closed Loans
window.printClosedLoans = function () {
    // Show loading toast
    const loadingToast = toastr.info(
        '<i class="bi bi-arrow-clockwise spinning"></i> Preparing print preview...',
        'Please Wait',
        {
            timeOut: 0,
            extendedTimeOut: 0,
            closeButton: false,
            tapToDismiss: false,
            progressBar: false
        }
    );

    try {
        // Get all data from the table (respects current filters)
        const tableData = closedLoanTable.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to print');
            return;
        }

        // Calculate statistics
        const totalPrinciple = tableData.reduce((sum, row) => sum + (parseFloat(row.principleAmount) || 0), 0);
        const totalLoan = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);

        // Calculate average duration
        let totalMonths = 0;
        let validDurations = 0;

        tableData.forEach(row => {
            if (row.startDate && row.closedDate) {
                const start = new Date(row.startDate);
                const end = new Date(row.closedDate);
                if (!isNaN(start.getTime()) && !isNaN(end.getTime())) {
                    const months = (end.getFullYear() - start.getFullYear()) * 12 + (end.getMonth() - start.getMonth());
                    if (months > 0) {
                        totalMonths += months;
                        validDurations++;
                    }
                }
            }
        });

        const avgDuration = validDurations > 0 ? (totalMonths / validDurations).toFixed(1) : 0;

        // Loan type distribution
        const loanTypeDistribution = tableData.reduce((acc, row) => {
            const loanType = row.loanName || 'Unknown';
            acc[loanType] = (acc[loanType] || 0) + 1;
            return acc;
        }, {});

        // Create print content
        const printWindow = window.open('', '_blank');

        if (!printWindow) {
            toastr.clear(loadingToast);
            toastr.error('Please allow pop-ups to print');
            return;
        }

        // Generate HTML for print
        let printHTML = `
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <title>Closed Loans Report - ${new Date().toLocaleDateString()}</title>
                            <style>
                                body {
                                    font-family: Arial, sans-serif;
                                    margin: 0;
                                    padding: 20px;
                                    font-size: 11pt;
                                }
                                .print-header {
                                    text-align: center;
                                    margin-bottom: 20px;
                                    border-bottom: 2px solid #333;
                                    padding-bottom: 10px;
                                }
                                .print-header h1 {
                                    margin: 0;
                                    font-size: 20pt;
                                    color: #333;
                                }
                                .print-header p {
                                    margin: 5px 0;
                                    color: #666;
                                }
                                .stats-grid {
                                    display: grid;
                                    grid-template-columns: repeat(4, 1fr);
                                    gap: 15px;
                                    margin: 20px 0;
                                }
                                .stat-box {
                                    padding: 15px;
                                    background: #f8f9fa;
                                    border-radius: 5px;
                                    border: 1px solid #dee2e6;
                                    text-align: center;
                                }
                                .stat-title {
                                    font-size: 10pt;
                                    color: #666;
                                    margin-bottom: 5px;
                                }
                                .stat-value {
                                    font-size: 16pt;
                                    font-weight: bold;
                                    color: #333;
                                }
                                .loan-type-grid {
                                    display: grid;
                                    grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
                                    gap: 10px;
                                    margin: 20px 0;
                                }
                                .loan-type-item {
                                    display: flex;
                                    justify-content: space-between;
                                    padding: 8px;
                                    background: white;
                                    border-radius: 3px;
                                    border: 1px solid #e0e0e0;
                                    font-size: 9pt;
                                }
                                .loan-type-count {
                                    font-weight: bold;
                                    color: #607D8B;
                                }
                                .print-table {
                                    width: 100%;
                                    border-collapse: collapse;
                                    font-size: 9pt;
                                    margin-top: 20px;
                                }
                                .print-table th,
                                .print-table td {
                                    border: 1px solid #ddd;
                                    padding: 8px;
                                    text-align: left;
                                    word-wrap: break-word;
                                }
                                .print-table th {
                                    background-color: #607D8B;
                                    color: white;
                                    font-weight: bold;
                                    text-align: center;
                                }
                                .print-table tr:nth-child(even) {
                                    background-color: #f9f9f9;
                                }
                                .print-footer {
                                    margin-top: 30px;
                                    text-align: center;
                                    font-size: 9pt;
                                    color: #666;
                                    border-top: 1px solid #ddd;
                                    padding-top: 10px;
                                }
                                .amount-cell {
                                    text-align: right;
                                    font-family: monospace;
                                }
                                .duration-cell {
                                    text-align: center;
                                    font-style: italic;
                                    color: #666;
                                }
                                .status-closed {
                                    color: #155724;
                                    background-color: #d4edda;
                                    padding: 3px 8px;
                                    border-radius: 3px;
                                    font-weight: bold;
                                    display: inline-block;
                                    text-align: center;
                                    min-width: 80px;
                                }
                                .summary-row {
                                    background-color: #eceff1 !important;
                                    font-weight: bold;
                                }
                                @@media print {
                                    @@page { 
                                        margin: 0.5cm;
                                        size: landscape;
                                    }
                                    body {
                                        padding: 10px;
                                    }
                                    .print-table {
                                        font-size: 8pt;
                                    }
                                }
                            </style>
                        </head>
                        <body>
                            <div class="print-header">
                                <h1>Closed Loans Report</h1>
                                <p>Generated on: ${new Date().toLocaleString()}</p>
                                <p>Total Closed Loans: ${tableData.length}</p>
                            </div>
                
                            <!-- Statistics Grid -->
                            <div class="stats-grid">
                                <div class="stat-box">
                                    <div class="stat-title">Total Principle</div>
                                    <div class="stat-value">${formatCurrency(totalPrinciple.toFixed(2))}</div>
                                </div>
                                <div class="stat-box">
                                    <div class="stat-title">Total Loan Amount</div>
                                    <div class="stat-value">${formatCurrency(totalLoan.toFixed(2))}</div>
                                </div>
                                <div class="stat-box">
                                    <div class="stat-title">Avg Duration</div>
                                    <div class="stat-value">${avgDuration} months</div>
                                </div>
                                <div class="stat-box">
                                    <div class="stat-title">Loan Types</div>
                                    <div class="stat-value">${Object.keys(loanTypeDistribution).length}</div>
                                </div>
                            </div>
                
                            <!-- Loan Type Distribution -->
                            <div style="margin: 20px 0;">
                                <h3 style="font-size: 12pt; margin-bottom: 10px;">Loan Type Distribution</h3>
                                <div class="loan-type-grid">
                    `;

        // Add loan type distribution
        Object.entries(loanTypeDistribution)
            .sort((a, b) => b[1] - a[1])
            .forEach(([loanType, count]) => {
                const percentage = ((count / tableData.length) * 100).toFixed(1);
                printHTML += `
                                <div class="loan-type-item">
                                    <span>${loanType}</span>
                                    <span class="loan-type-count">${count} (${percentage}%)</span>
                                </div>
                            `;
            });

        printHTML += `
                                </div>
                            </div>
                
                            <table class="print-table">
                                <thead>
                                    <tr>
                                        <th style="width: 3%;">SL</th>
                                        <th style="width: 8%;">Emp. Code</th>
                                        <th style="width: 15%;">Employee</th>
                                        <th style="width: 10%;">Loan Type</th>
                                        <th style="width: 9%;">Principle Amount</th>
                                        <th style="width: 9%;">Loan Amount</th>
                                        <th style="width: 8%;">Installments</th>
                                        <th style="width: 10%;">Start Date</th>
                                        <th style="width: 10%;">Closed Date</th>
                                        <th style="width: 8%;">Duration</th>
                                        <th style="width: 10%;">Status</th>
                                    </tr>
                                </thead>
                                <tbody>
                    `;

        // Add table rows
        tableData.forEach((row, index) => {
            const startDate = row.startDate ? formatLoanDate(row.startDate) : 'N/A';
            const closedDate = row.closedDate ? formatLoanDate(row.closedDate) : 'N/A';

            // Calculate duration
            let duration = 'N/A';
            if (row.startDate && row.closedDate) {
                const start = new Date(row.startDate);
                const end = new Date(row.closedDate);
                if (!isNaN(start.getTime()) && !isNaN(end.getTime())) {
                    const months = (end.getFullYear() - start.getFullYear()) * 12 + (end.getMonth() - start.getMonth());
                    duration = months > 0 ? `${months} months` : '< 1 month';
                }
            }

            const principleAmount = row.principleAmount ? parseFloat(row.principleAmount).toFixed(2) : '0.00';
            const loanAmount = row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00';

            printHTML += `
                            <tr>
                                <td style="text-align: center;">${index + 1}</td>
                                <td>${row.empCode || 'N/A'}</td>
                                <td>
                                    <strong>${row.employeeName || 'N/A'}</strong><br>
                                    <small>${row.designation || ''}</small><br>
                                    <small>${row.department || ''}</small>
                                </td>
                                <td>${row.loanName || 'N/A'}</td>
                                <td class="amount-cell">${formatCurrency(principleAmount)}</td>
                                <td class="amount-cell">${formatCurrency(loanAmount)}</td>
                                <td style="text-align: center;">${row.installments || '0'}</td>
                                <td style="text-align: center;">${startDate}</td>
                                <td style="text-align: center;">${closedDate}</td>
                                <td class="duration-cell">${duration}</td>
                                <td style="text-align: center;">
                                    <span class="status-closed">Closed</span>
                                </td>
                            </tr>
                        `;
        });

        // Add summary row
        printHTML += `
                                </tbody>
                                <tfoot>
                                    <tr class="summary-row">
                                        <td colspan="4" style="text-align: right; font-weight: bold;">TOTALS:</td>
                                        <td class="amount-cell">${formatCurrency(totalPrinciple.toFixed(2))}</td>
                                        <td class="amount-cell">${formatCurrency(totalLoan.toFixed(2))}</td>
                                        <td colspan="5"></td>
                                    </tr>
                                </tfoot>
                            </table>
                
                            <div class="print-footer">
                                <p>This is a system-generated report of Closed Loans</p>
                                <p>Report includes all loans that have been successfully closed</p>
                                <p>&copy; ${new Date().getFullYear()} Halda Team. All rights reserved.</p>
                            </div>
                        </body>
                        </html>
                    `;

        // Write to print window
        printWindow.document.write(printHTML);
        printWindow.document.close();

        // Clear loading toast
        toastr.clear(loadingToast);

        // Wait for content to load, then print
        printWindow.onload = function () {
            setTimeout(() => {
                printWindow.print();
            }, 250);
        };

        toastr.success('Print preview opened');

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Print error:', error);
        toastr.error('Error preparing print preview');
    }
};