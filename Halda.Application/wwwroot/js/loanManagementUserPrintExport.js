// Excel export function for Opened Loans (User View)
window.exportOpenedLoansToExcelUser = function () {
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
        // Get all data from the table
        const table = Tabulator.findTable("#tabulator-loans")[0];
        if (!table) {
            toastr.clear(loadingToast);
            toastr.warning('Table not found');
            return;
        }

        const tableData = table.getData();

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
            return {
                'SL No': index + 1,
                'Loan Type': row.loanType || 'N/A',
                'Loan Amount': row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00',
                'Paid Amount': row.paidAmount ? parseFloat(row.paidAmount).toFixed(2) : '0.00',
                'Due Amount': row.dueAmount ? parseFloat(row.dueAmount).toFixed(2) : '0.00',
                'Loan Start Date': row.loanStartDate ? formatTabulatorDate(row.loanStartDate) : 'N/A',
                'End Date': row.endDate ? formatTabulatorDate(row.endDate) : 'N/A'
            };
        });

        // Add totals row
        const totalLoanAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const totalPaidAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.paidAmount) || 0), 0);
        const totalDueAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.dueAmount) || 0), 0);

        excelData.push({}); // Empty row

        // Add totals row
        excelData.push({
            'Loan Type': 'TOTALS',
            'Loan Amount': totalLoanAmount.toFixed(2),
            'Paid Amount': totalPaidAmount.toFixed(2),
            'Due Amount': totalDueAmount.toFixed(2)
        });

        // Convert to worksheet
        const worksheet = XLSX.utils.json_to_sheet(excelData);

        // Set column widths
        worksheet['!cols'] = [
            { wch: 6 },   // SL No
            { wch: 20 },  // Loan Type
            { wch: 15 },  // Loan Amount
            { wch: 15 },  // Paid Amount
            { wch: 15 },  // Due Amount
            { wch: 15 },  // Loan Start Date
            { wch: 15 }   // End Date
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
            ['Opened Loans Report - User View'],
            ['Generated On', new Date().toLocaleString()],
            ['Total Loans', tableData.length],
            ['Total Loan Amount', totalLoanAmount.toFixed(2)],
            ['Total Paid Amount', totalPaidAmount.toFixed(2)],
            ['Total Due Amount', totalDueAmount.toFixed(2)],
            ['Overall Repayment', totalLoanAmount > 0 ? ((totalPaidAmount / totalLoanAmount) * 100).toFixed(1) + '%' : '0%'],
            [''],
            ['Loan Type Distribution'],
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
        const fileName = `My_Opened_Loans_${timestamp}.xlsx`;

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

// Print function for Opened Loans (User View)
window.printOpenedLoansUser = function () {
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
        // Get all data from the table
        const table = Tabulator.findTable("#tabulator-loans")[0];
        if (!table) {
            toastr.clear(loadingToast);
            toastr.warning('Table not found');
            return;
        }

        const tableData = table.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to print');
            return;
        }

        // Calculate totals
        const totalLoanAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const totalPaidAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.paidAmount) || 0), 0);
        const totalDueAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.dueAmount) || 0), 0);
        const totalProgress = totalLoanAmount > 0 ? ((totalPaidAmount / totalLoanAmount) * 100).toFixed(1) : 0;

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
                        <title>My Opened Loans - ${new Date().toLocaleDateString()}</title>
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
                                grid-template-columns: repeat(3, 1fr);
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
                            <h1>My Opened Loans Report</h1>
                            <p>Generated on: ${new Date().toLocaleString()}</p>
                            <p>Total Active Loans: ${tableData.length}</p>
                        </div>
                
                        <!-- Summary Statistics -->
                        <div class="summary-stats">
                            <div class="stat-box">
                                <div class="stat-label">Total Loan Amount</div>
                                <div class="stat-value">${formatCurrency(totalLoanAmount.toFixed(2))}</div>
                            </div>
                            <div class="stat-box">
                                <div class="stat-label">Total Paid</div>
                                <div class="stat-value">${formatCurrency(totalPaidAmount.toFixed(2))}</div>
                            </div>
                            <div class="stat-box">
                                <div class="stat-label">Total Due</div>
                                <div class="stat-value">${formatCurrency(totalDueAmount.toFixed(2))}</div>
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
                                    <th style="width: 25%;">Loan Type</th>
                                    <th style="width: 15%;">Loan Amount</th>
                                    <th style="width: 15%;">Paid Amount</th>
                                    <th style="width: 15%;">Due Amount</th>
                                    <th style="width: 13%;">Start Date</th>
                                    <th style="width: 14%;">End Date</th>
                                </tr>
                            </thead>
                            <tbody>
                `;

        // Add table rows
        tableData.forEach((row, index) => {
            const loanStartDate = row.loanStartDate ? formatTabulatorDate(row.loanStartDate) : 'N/A';
            const endDate = row.endDate ? formatTabulatorDate(row.endDate) : 'N/A';

            const loanAmount = row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00';
            const paidAmount = row.paidAmount ? parseFloat(row.paidAmount).toFixed(2) : '0.00';
            const dueAmount = row.dueAmount ? parseFloat(row.dueAmount).toFixed(2) : '0.00';

            printHTML += `
                        <tr>
                            <td style="text-align: center;">${index + 1}</td>
                            <td>${row.loanType || 'N/A'}</td>
                            <td class="amount-cell">${formatCurrency(loanAmount)}</td>
                            <td class="amount-cell">${formatCurrency(paidAmount)}</td>
                            <td class="amount-cell">${formatCurrency(dueAmount)}</td>
                            <td style="text-align: center;">${loanStartDate}</td>
                            <td style="text-align: center;">${endDate}</td>
                        </tr>
                    `;
        });

        // Add totals row
        printHTML += `
                            </tbody>
                            <tfoot>
                                <tr class="totals-row">
                                    <td colspan="2" style="text-align: right; font-weight: bold;">TOTALS:</td>
                                    <td class="amount-cell">${formatCurrency(totalLoanAmount.toFixed(2))}</td>
                                    <td class="amount-cell">${formatCurrency(totalPaidAmount.toFixed(2))}</td>
                                    <td class="amount-cell">${formatCurrency(totalDueAmount.toFixed(2))}</td>
                                    <td colspan="2"></td>
                                </tr>
                            </tfoot>
                        </table>
                
                        <div class="print-footer">
                            <p>This is a personal loan report from Loan Management System</p>
                            <p>Report includes all your currently active (opened) loans</p>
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


// Excel export function for Loan History (User View)
window.exportLoanHaltRequestsToExcelUser = function () {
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
        // Get all data from the table
        const table = Tabulator.findTable("#loan-history-tabulator")[0];
        if (!table) {
            toastr.clear(loadingToast);
            toastr.warning('Table not found');
            return;
        }

        const tableData = table.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to export');
            return;
        }

        // Create Excel workbook
        const workbook = XLSX.utils.book_new();
        const worksheetName = 'Loan History';

        // Prepare data for Excel
        const excelData = tableData.map((row, index) => {
            return {
                'SL No': index + 1,
                'Loan Name': row.loanName || 'N/A',
                'Loan Amount': row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00',
                'No. of Installments': row.installments || '0',
                'Start Date': row.startDate ? formatTabulatorDate(row.startDate) : 'N/A',
                'Closed Date': row.closedDate ? formatTabulatorDate(row.closedDate) : 'Active',
                'Status': row.status || 'N/A'
            };
        });

        // Add totals row
        const totalLoanAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const closedLoans = tableData.filter(row => row.closedDate && row.closedDate !== 'Active').length;
        const activeLoans = tableData.length - closedLoans;

        excelData.push({}); // Empty row

        // Add totals row
        excelData.push({
            'Loan Name': 'SUMMARY',
            'Loan Amount': totalLoanAmount.toFixed(2),
            'No. of Installments': `Active: ${activeLoans}, Closed: ${closedLoans}`,
            'Status': `Total: ${tableData.length} loans`
        });

        // Convert to worksheet
        const worksheet = XLSX.utils.json_to_sheet(excelData);

        // Set column widths
        worksheet['!cols'] = [
            { wch: 6 },   // SL No
            { wch: 25 },  // Loan Name
            { wch: 15 },  // Loan Amount
            { wch: 15 },  // Installments
            { wch: 15 },  // Start Date
            { wch: 15 },  // Closed Date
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
            ['Loan History Report - User View'],
            ['Generated On', new Date().toLocaleString()],
            ['Total Loans', tableData.length],
            ['Active Loans', activeLoans],
            ['Closed Loans', closedLoans],
            ['Total Loan Amount', totalLoanAmount.toFixed(2)],
            [''],
            ['Status Distribution'],
            ...Object.entries(
                tableData.reduce((acc, row) => {
                    const status = row.status || 'Unknown';
                    acc[status] = (acc[status] || 0) + 1;
                    return acc;
                }, {})
            ).map(([status, count]) => [status, count])
        ];

        const summarySheet = XLSX.utils.aoa_to_sheet(summaryData);
        XLSX.utils.book_append_sheet(workbook, summarySheet, 'Summary');

        // Generate filename with timestamp
        const timestamp = new Date().toISOString().slice(0, 19).replace(/:/g, '-');
        const fileName = `My_Loan_History_${timestamp}.xlsx`;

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

// Print function for Loan History (User View)
window.printLoanHaltRequestsUser = function () {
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
        // Get all data from the table
        const table = Tabulator.findTable("#loan-history-tabulator")[0];
        if (!table) {
            toastr.clear(loadingToast);
            toastr.warning('Table not found');
            return;
        }

        const tableData = table.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No data to print');
            return;
        }

        // Calculate statistics
        const totalLoanAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const closedLoans = tableData.filter(row => row.closedDate && row.closedDate !== 'Active').length;
        const activeLoans = tableData.length - closedLoans;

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
                        <title>My Loan History - ${new Date().toLocaleDateString()}</title>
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
                                grid-template-columns: repeat(3, 1fr);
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
                            .status-badge {
                                padding: 3px 8px;
                                border-radius: 3px;
                                font-size: 9pt;
                                font-weight: bold;
                                display: inline-block;
                                text-align: center;
                            }
                            .status-active { background-color: #D4EDDA; color: #155724; }
                            .status-closed { background-color: #E2E3E5; color: #383D41; }
                            .status-pending { background-color: #FFF3CD; color: #856404; }
                            .totals-row {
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
                            <h1>My Loan History Report</h1>
                            <p>Generated on: ${new Date().toLocaleString()}</p>
                            <p>Total Loans: ${tableData.length}</p>
                        </div>
                
                        <!-- Statistics Grid -->
                        <div class="stats-grid">
                            <div class="stat-box">
                                <div class="stat-title">Total Loan Amount</div>
                                <div class="stat-value">${formatCurrency(totalLoanAmount.toFixed(2))}</div>
                            </div>
                            <div class="stat-box">
                                <div class="stat-title">Active Loans</div>
                                <div class="stat-value">${activeLoans}</div>
                            </div>
                            <div class="stat-box">
                                <div class="stat-title">Closed Loans</div>
                                <div class="stat-value">${closedLoans}</div>
                            </div>
                        </div>
                
                        <table class="print-table">
                            <thead>
                                <tr>
                                    <th style="width: 3%;">SL</th>
                                    <th style="width: 25%;">Loan Name</th>
                                    <th style="width: 15%;">Loan Amount</th>
                                    <th style="width: 12%;">Installments</th>
                                    <th style="width: 15%;">Start Date</th>
                                    <th style="width: 15%;">Closed Date</th>
                                    <th style="width: 15%;">Status</th>
                                </tr>
                            </thead>
                            <tbody>
                `;

        // Add table rows
        tableData.forEach((row, index) => {
            const startDate = row.startDate ? formatTabulatorDate(row.startDate) : 'N/A';
            const closedDate = row.closedDate ? formatTabulatorDate(row.closedDate) : 'Active';
            const loanAmount = row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00';

            // Determine status badge
            let statusBadge = '';
            const status = row.status || '';
            if (status.includes('Active')) {
                statusBadge = '<span class="status-badge status-active">Active</span>';
            } else if (status.includes('Closed')) {
                statusBadge = '<span class="status-badge status-closed">Closed</span>';
            } else if (status.includes('Pending')) {
                statusBadge = '<span class="status-badge status-pending">Pending</span>';
            } else {
                statusBadge = status;
            }

            printHTML += `
                        <tr>
                            <td style="text-align: center;">${index + 1}</td>
                            <td>${row.loanName || 'N/A'}</td>
                            <td class="amount-cell">${formatCurrency(loanAmount)}</td>
                            <td style="text-align: center;">${row.installments || '0'}</td>
                            <td style="text-align: center;">${startDate}</td>
                            <td style="text-align: center;">${closedDate}</td>
                            <td style="text-align: center;">${statusBadge}</td>
                        </tr>
                    `;
        });

        // Add totals row
        printHTML += `
                            </tbody>
                            <tfoot>
                                <tr class="totals-row">
                                    <td colspan="2" style="text-align: right; font-weight: bold;">TOTALS:</td>
                                    <td class="amount-cell">${formatCurrency(totalLoanAmount.toFixed(2))}</td>
                                    <td colspan="4"></td>
                                </tr>
                            </tfoot>
                        </table>
                
                        <div class="print-footer">
                            <p>This is a personal loan history report from Loan Management System</p>
                            <p>Report includes all your loan records</p>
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



window.exportLoanHaltRequestToExcelUser = function () {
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
        const table = window.table;
        if (!table) {
            toastr.clear(loadingToast);
            toastr.warning('Loan Halt Request table not found');
            return;
        }

        const tableData = table.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No loan halt request data to export');
            return;
        }

        const workbook = XLSX.utils.book_new();
        const worksheetName = 'Loan Halt Requests';

        // Prepare data for Excel with FIXED installment duration and Remarks
        const excelData = tableData.map((row, index) => {
            // Format installment duration properly
            let installmentDuration = "N/A";
            if (row.installmentStartDate && row.installmentEndDate) {
                const startDateFormatted = formatTabulatorDate(row.installmentStartDate);
                const endDateFormatted = formatTabulatorDate(row.installmentEndDate);

                // Only create duration string if both dates are valid
                if (startDateFormatted !== "N/A" && endDateFormatted !== "N/A") {
                    installmentDuration = `${startDateFormatted} - ${endDateFormatted}`;
                }
            }

            // Get status text
            let statusText = '';
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            const isPaid = row.isPaid || false;

            if (isPaid) {
                statusText = 'Already paid';
            } else if (statusCode === 4 || status === "approved" || status === "4") {
                statusText = 'Approved';
            } else if (statusCode === 5 || statusCode === 9 || status === "pending" || status === "5" || status === "inapproval" || status === "9") {
                statusText = 'Wait for approval';
            } else {
                statusText = 'Request Available';
            }

            const docCount = row.docPath ? row.docPath.split(',').filter(path => path.trim()).length : 0;

            return {
                'SL No': index + 1,
                'Loan Name': row.loanName || 'N/A',
                'Loan Amount': row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00',
                'Process Date': formatTabulatorDate(row.processDate),
                'Installment Duration': installmentDuration,
                'Amount per Month': row.instAmountPerMonth ? parseFloat(row.instAmountPerMonth).toFixed(2) : '0.00',
                'Installment Number': row.installmentNumber ? getOrdinal(row.installmentNumber) : 'N/A',
                'Remarks': row.remarks || '', // Add Remarks column
                'Documents Count': docCount,
                'Status': statusText
            };
        });

        // Calculate totals
        const totalLoanAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const totalMonthlyAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.instAmountPerMonth) || 0), 0);
        const totalDocuments = tableData.reduce((sum, row) => {
            return sum + (row.docPath ? row.docPath.split(',').filter(path => path.trim()).length : 0);
        }, 0);

        const approvedCount = tableData.filter(row => {
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            return statusCode === 4 || status === "approved" || status === "4";
        }).length;

        const pendingCount = tableData.filter(row => {
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            return statusCode === 5 || statusCode === 9 || status === "pending" || status === "5" || status === "inapproval" || status === "9";
        }).length;

        const availableCount = tableData.filter(row => {
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            const isPaid = row.isPaid || false;
            return !isPaid && statusCode !== 4 && status !== "approved" && status !== "4" &&
                statusCode !== 5 && status !== "pending" && status !== "5" &&
                status !== "inapproval" && status !== "9";
        }).length;

        excelData.push({});

        excelData.push({
            'Loan Name': 'SUMMARY STATISTICS',
            'Loan Amount': totalLoanAmount.toFixed(2),
            'Amount per Month': totalMonthlyAmount.toFixed(2),
            'Documents Count': totalDocuments,
            'Status': `Approved: ${approvedCount} | Pending: ${pendingCount} | Available: ${availableCount}`
        });

        const worksheet = XLSX.utils.json_to_sheet(excelData);

        worksheet['!cols'] = [
            { wch: 6 },   // SL No
            { wch: 25 },  // Loan Name
            { wch: 15 },  // Loan Amount
            { wch: 15 },  // Process Date
            { wch: 30 },  // Installment Duration - wider for full dates
            { wch: 15 },  // Amount per Month
            { wch: 15 },  // Installment Number
            { wch: 40 },  // Remarks - wider column for notes
            { wch: 10 },  // Documents Count
            { wch: 15 }   // Status
        ];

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

        const totalsRow = excelData.length - 1;
        for (let C = range.s.c; C <= range.e.c; ++C) {
            const cell_address = { c: C, r: totalsRow };
            const cell_ref = XLSX.utils.encode_cell(cell_address);
            if (!worksheet[cell_ref]) continue;

            worksheet[cell_ref].s = {
                font: { bold: true, color: { rgb: "FFFFFF" } },
                fill: { fgColor: { rgb: "FF9800" } },
                alignment: { vertical: "center", horizontal: "center" }
            };
        }

        XLSX.utils.book_append_sheet(workbook, worksheet, worksheetName);

        const summaryData = [
            ['Loan Halt Requests Report - User View'],
            ['Generated On', new Date().toLocaleString()],
            ['Total Requests', tableData.length],
            ['Total Loan Amount', totalLoanAmount.toFixed(2)],
            ['Total Monthly Amount', totalMonthlyAmount.toFixed(2)],
            ['Total Documents', totalDocuments],
            [''],
            ['Status Distribution'],
            ['Approved Requests', approvedCount],
            ['Pending Approval', pendingCount],
            ['Available for Request', availableCount],
            ['Already Paid', tableData.filter(row => row.isPaid).length]
        ];

        const summarySheet = XLSX.utils.aoa_to_sheet(summaryData);
        XLSX.utils.book_append_sheet(workbook, summarySheet, 'Summary');

        const timestamp = new Date().toISOString().slice(0, 19).replace(/:/g, '-');
        const fileName = `My_Loan_Halt_Requests_${timestamp}.xlsx`;

        XLSX.writeFile(workbook, fileName);

        toastr.clear(loadingToast);
        toastr.success(`Excel file "${fileName}" downloaded successfully!`);

    } catch (error) {
        toastr.clear(loadingToast);
        console.error('Excel export error:', error);
        toastr.error('Error exporting to Excel: ' + error.message);
    }
};


window.printLoanHaltRequestUser = function () {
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
        const table = window.table;
        if (!table) {
            toastr.clear(loadingToast);
            toastr.warning('Loan Halt Request table not found');
            return;
        }

        const tableData = table.getData();

        if (!tableData || tableData.length === 0) {
            toastr.clear(loadingToast);
            toastr.warning('No loan halt request data to print');
            return;
        }

        // Calculate statistics
        const totalLoanAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.loanAmount) || 0), 0);
        const totalMonthlyAmount = tableData.reduce((sum, row) => sum + (parseFloat(row.instAmountPerMonth) || 0), 0);
        const totalDocuments = tableData.reduce((sum, row) => {
            return sum + (row.docPath ? row.docPath.split(',').filter(path => path.trim()).length : 0);
        }, 0);

        const approvedCount = tableData.filter(row => {
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            return statusCode === 4 || status === "approved" || status === "4";
        }).length;

        const pendingCount = tableData.filter(row => {
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            return statusCode === 5 || statusCode === 9 || status === "pending" || status === "5" || status === "inapproval" || status === "9";
        }).length;

        const availableCount = tableData.filter(row => {
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            const isPaid = row.isPaid || false;
            return !isPaid && statusCode !== 4 && status !== "approved" && status !== "4" &&
                statusCode !== 5 && status !== "pending" && status !== "5" &&
                status !== "inapproval" && status !== "9";
        }).length;

        const printWindow = window.open('', '_blank');

        if (!printWindow) {
            toastr.clear(loadingToast);
            toastr.error('Please allow pop-ups to print');
            return;
        }

        let printHTML = `
            <!DOCTYPE html>
            <html>
            <head>
                <title>My Loan Halt Requests - ${new Date().toLocaleDateString()}</title>
                <style>
                    body { font-family: Arial, sans-serif; margin: 0; padding: 20px; font-size: 11pt; }
                    .print-header { text-align: center; margin-bottom: 20px; border-bottom: 2px solid #333; padding-bottom: 10px; }
                    .print-header h1 { margin: 0; font-size: 20pt; color: #333; }
                    .print-header p { margin: 5px 0; color: #666; }
                    .stats-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 15px; margin: 20px 0; }
                    .stat-box { padding: 15px; background: #f8f9fa; border-radius: 5px; border: 1px solid #dee2e6; text-align: center; }
                    .stat-title { font-size: 10pt; color: #666; margin-bottom: 5px; }
                    .stat-value { font-size: 16pt; font-weight: bold; color: #333; }
                    .print-table { width: 100%; border-collapse: collapse; font-size: 9pt; margin-top: 20px; }
                    .print-table th, .print-table td { border: 1px solid #ddd; padding: 8px; text-align: left; word-wrap: break-word; }
                    .print-table th { background-color: #FF9800; color: white; font-weight: bold; text-align: center; }
                    .print-table tr:nth-child(even) { background-color: #f9f9f9; }
                    .print-footer { margin-top: 30px; text-align: center; font-size: 9pt; color: #666; border-top: 1px solid #ddd; padding-top: 10px; }
                    .amount-cell { text-align: right; font-family: monospace; }
                    .status-badge { padding: 3px 8px; border-radius: 3px; font-size: 9pt; font-weight: bold; display: inline-block; text-align: center; min-width: 100px; }
                    .status-approved { background-color: #D4EDDA; color: #155724; }
                    .status-pending { background-color: #FFF3CD; color: #856404; }
                    .status-available { background-color: #D1ECF1; color: #0C5460; }
                    .status-paid { background-color: #E2E3E5; color: #383D41; }
                    .document-count { background-color: #6c757d; color: white; padding: 2px 6px; border-radius: 10px; font-size: 0.8em; }
                    .remarks-cell { max-width: 200px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
                    .totals-row { background-color: #fff8e1 !important; font-weight: bold; }
                    .summary-row { background-color: #e8f5e9 !important; font-weight: bold; }
                    @@media print {
                        @@page { margin: 0.5cm; size: landscape; }
                        body { padding: 10px; }
                        .print-table { font-size: 8pt; }
                        .stats-grid { grid-template-columns: repeat(2, 1fr); }
                        .remarks-cell { white-space: normal; max-width: none; }
                    }
                </style>
            </head>
            <body>
                <div class="print-header">
                    <h1>My Loan Halt Requests</h1>
                    <p>Generated on: ${new Date().toLocaleString()}</p>
                    <p>Total Requests: ${tableData.length}</p>
                </div>
        
                <div class="stats-grid">
                    <div class="stat-box">
                        <div class="stat-title">Total Loan Amount</div>
                        <div class="stat-value">${formatCurrency(totalLoanAmount.toFixed(2))}</div>
                    </div>
                    <div class="stat-box">
                        <div class="stat-title">Total Monthly Payment</div>
                        <div class="stat-value">${formatCurrency(totalMonthlyAmount.toFixed(2))}</div>
                    </div>
                    <div class="stat-box">
                        <div class="stat-title">Total Documents</div>
                        <div class="stat-value">${totalDocuments}</div>
                    </div>
                    <div class="stat-box">
                        <div class="stat-title">Approved Requests</div>
                        <div class="stat-value">${approvedCount}</div>
                    </div>
                </div>
        
                <table class="print-table">
                    <thead>
                        <tr>
                            <th style="width: 3%;">SL</th>
                            <th style="width: 16%;">Loan Name</th>
                            <th style="width: 10%;">Loan Amount</th>
                            <th style="width: 10%;">Process Date</th>
                            <th style="width: 18%;">Installment Duration</th>
                            <th style="width: 10%;">Amount/Month</th>
                            <th style="width: 8%;">Installment No</th>
                            <th style="width: 15%;">Remarks</th>
                            <th style="width: 6%;">Docs</th>
                            <th style="width: 10%;">Status</th>
                        </tr>
                    </thead>
                    <tbody>
        `;

        // Add table rows with FIXED installment duration formatting
        tableData.forEach((row, index) => {
            // Format installment duration properly
            let installmentDuration = "N/A";
            if (row.installmentStartDate && row.installmentEndDate) {
                const startDateFormatted = formatTabulatorDate(row.installmentStartDate);
                const endDateFormatted = formatTabulatorDate(row.installmentEndDate);

                // Only create duration string if both dates are valid
                if (startDateFormatted !== "N/A" && endDateFormatted !== "N/A") {
                    installmentDuration = `${startDateFormatted} - ${endDateFormatted}`;
                }
            }

            // Get status badge
            let statusBadge = '';
            let statusClass = '';
            const status = String(row.status || "").toLowerCase();
            const statusCode = Number(row.statusCode || row.status || 0);
            const isPaid = row.isPaid || false;

            if (isPaid) {
                statusBadge = 'Already paid';
                statusClass = 'status-paid';
            } else if (statusCode === 4 || status === "approved" || status === "4") {
                statusBadge = 'Approved';
                statusClass = 'status-approved';
            } else if (statusCode === 5 || statusCode === 9 || status === "pending" || status === "5" || status === "inapproval" || status === "9") {
                statusBadge = 'Wait for approval';
                statusClass = 'status-pending';
            } else {
                statusBadge = 'Request Available';
                statusClass = 'status-available';
            }

            const loanAmount = row.loanAmount ? parseFloat(row.loanAmount).toFixed(2) : '0.00';
            const monthlyAmount = row.instAmountPerMonth ? parseFloat(row.instAmountPerMonth).toFixed(2) : '0.00';
            const docCount = row.docPath ? row.docPath.split(',').filter(path => path.trim()).length : 0;
            const processDate = formatTabulatorDate(row.processDate);
            const installmentNumber = row.installmentNumber ? getOrdinal(row.installmentNumber) : 'N/A';
            const remarks = row.remarks || '';

            printHTML += `
                <tr>
                    <td style="text-align: center;">${index + 1}</td>
                    <td>${row.loanName || 'N/A'}</td>
                    <td class="amount-cell">${formatCurrency(loanAmount)}</td>
                    <td style="text-align: center;">${processDate}</td>
                    <td style="text-align: center; font-size: 8pt;">${installmentDuration}</td>
                    <td class="amount-cell">${formatCurrency(monthlyAmount)}</td>
                    <td style="text-align: center;">${installmentNumber}</td>
                    <td class="remarks-cell" title="${remarks}">${remarks}</td>
                    <td style="text-align: center;">
                        ${docCount > 0 ? `<span class="document-count">${docCount}</span>` : '-'}
                    </td>
                    <td style="text-align: center;">
                        <span class="status-badge ${statusClass}">${statusBadge}</span>
                    </td>
                </tr>
            `;
        });

        printHTML += `
                    </tbody>
                    <tfoot>
                        <tr class="totals-row">
                            <td colspan="2" style="text-align: right; font-weight: bold;">FINANCIAL TOTALS:</td>
                            <td class="amount-cell">${formatCurrency(totalLoanAmount.toFixed(2))}</td>
                            <td colspan="2"></td>
                            <td class="amount-cell">${formatCurrency(totalMonthlyAmount.toFixed(2))}</td>
                            <td colspan="4"></td>
                        </tr>
                        <tr class="summary-row">
                            <td colspan="2" style="text-align: right; font-weight: bold;">SUMMARY:</td>
                            <td colspan="8" style="text-align: center;">
                                Approved: ${approvedCount} | Pending: ${pendingCount} | Available: ${availableCount} | Paid: ${tableData.filter(row => row.isPaid).length} | Total: ${tableData.length}
                            </td>
                        </tr>
                    </tfoot>
                </table>
        
                <div class="print-footer">
                    <p>This is a personal loan halt request report from Loan Management System</p>
                    <p>Report includes all your loan halt requests and their current status</p>
                    <p>&copy; ${new Date().getFullYear()} Halda Team. All rights reserved.</p>
                </div>
            </body>
            </html>
        `;

        printWindow.document.write(printHTML);
        printWindow.document.close();

        toastr.clear(loadingToast);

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