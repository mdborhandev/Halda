// loanManagementSetupLoan.js

// Store table reference globally within this file
let setupLoanTable = null;

// Function to initialize table reference - call this from your main script
function initializeSetupLoanTable(tableInstance) {
    setupLoanTable = tableInstance;
    console.log('Setup Loan Table initialized:', setupLoanTable);
}

// Make it available globally so the main script can call it
window.initializeSetupLoanTable = initializeSetupLoanTable;

// Print functionality
$(document).ready(function () {
    $('#printButton').click(function () {
        if (!setupLoanTable) {
            toastr.error('Table not initialized. Please refresh the page.');
            console.error('setupLoanTable is not defined');
            return;
        }

        const visibleColumns = setupLoanTable.getColumns().filter(function (col) {
            const field = col.getField();
            return col.isVisible() && field !== 'action' && field !== 'documents';
        });

        const allData = setupLoanTable.getData();

        if (allData.length === 0) {
            toastr.warning('No data available to print.');
            return;
        }

        let printContent = '<!DOCTYPE html><html><head><title>Setup Loan - Print</title><style>';
        printContent += 'body { font-family: Arial, sans-serif; margin: 20px; }';
        printContent += 'h2 { text-align: center; margin-bottom: 20px; color: #333; }';
        printContent += 'table { width: 100%; border-collapse: collapse; margin-top: 20px; }';
        printContent += 'th, td { border: 1px solid #ddd; padding: 8px; text-align: left; font-size: 11px; }';
        printContent += 'th { background-color: #198754; color: white; font-weight: bold; }';
        printContent += 'tr:nth-child(even) { background-color: #f9f9f9; }';
        printContent += '.print-date { text-align: right; margin-bottom: 10px; font-size: 11px; color: #666; }';
        printContent += '@media print { body { margin: 0; } @page { margin: 1cm; } }';
        printContent += '</style></head><body>';
        printContent += '<h2>Setup Loan Report</h2>';
        printContent += '<div class="print-date">Print Date: ' + new Date().toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' }) + '</div>';
        printContent += '<table><thead><tr>';

        visibleColumns.forEach(function (col) {
            printContent += '<th>' + col.getDefinition().title + '</th>';
        });
        printContent += '</tr></thead><tbody>';

        allData.forEach(function (row) {
            printContent += '<tr>';
            visibleColumns.forEach(function (col) {
                const field = col.getField();
                let value = row[field];

                // Format values based on field type
                if (field === 'amount' || field === 'payPerInstallment') {
                    if (row.calculationType === 1 && row.formula && field === 'amount') {
                        value = row.formula;
                    } else if (value !== null && value !== undefined && !isNaN(value)) {
                        value = formatCurrency(parseFloat(value).toFixed(2));
                    }
                } else if (field === 'jobDuration') {
                    const months = value;
                    if (months === 0 || months === '0') {
                        value = '0 Months';
                    } else if (months) {
                        const years = Math.floor(months / 12);
                        const remainingMonths = months % 12;
                        if (years > 0 && remainingMonths > 0) {
                            value = years + ' Year' + (years !== 1 ? 's' : '') + ' ' + remainingMonths + ' Month' + (remainingMonths !== 1 ? 's' : '');
                        } else if (years > 0) {
                            value = years + ' Year' + (years !== 1 ? 's' : '');
                        } else {
                            value = months + ' Month' + (months !== 1 ? 's' : '');
                        }
                    }
                } else if (field === 'minSalary') {
                    value = value === 0 || value === '0' ? '0' : (value || '');
                } else if (field === 'interestDetails') {
                    const calcType = row.interestCalculationType;
                    const interestRate = row.interestRate;
                    let calcTypeText = calcType === 0 || calcType === '0' ? 'Rate' : calcType === 1 || calcType === '1' ? 'Fixed' : 'Not Set';
                    let rateText = '';
                    if (interestRate !== null && interestRate !== undefined) {
                        rateText = calcType === 0 || calcType === '0' ? interestRate + '%' : formatCurrency(interestRate);
                    }
                    value = 'Type: ' + calcTypeText + (rateText ? ', ' + rateText : '');
                } else if (field === 'interestType') {
                    value = value === 0 || value === '0' ? 'Fixed Amount' : 'On Previous Amount';
                } else if (field === 'penaltyCost') {
                    value = value !== null && value !== undefined ? value.toFixed(2) + ' %' : '';
                } else if (field === 'processingTime') {
                    if (value === 0 || value === '0') {
                        value = '0 days';
                    } else if (value) {
                        value = value + ' days';
                    }
                } else if (field === 'effectiveDate') {
                    const date = value ? new Date(value) : new Date();
                    const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                    value = date.getDate().toString().padStart(2, '0') + ' ' + months[date.getMonth()] + ' ' + date.getFullYear();
                } else if (field === 'loanTypes') {
                    const types = { 0: 'Fixed', 1: 'Variable', 2: 'Special Rate' };
                    value = types[value] || 'Unknown';
                } else if (field === 'loanPeriod') {
                    const periods = { 0: 'Monthly', 1: 'Weekly', 2: 'Quarterly' };
                    value = periods[parseInt(value)] || 'Unknown';
                } else if (field === 'insPaymentMethod') {
                    value = parseInt(value) === 0 ? 'With Salary' : 'Without Salary';
                } else if (field === 'permissionEditOptions') {
                    if (!row.permissionForEdit) {
                        value = 'Not Enabled';
                    } else if (value === null || value === undefined) {
                        value = 'No Option Set';
                    } else {
                        switch (parseInt(value)) {
                            case 0: value = 'Loan Amount'; break;
                            case 1: value = 'Installment'; break;
                            case 2: value = 'Both Amount & Installment'; break;
                            default: value = 'Unknown';
                        }
                    }
                } else if (field === 'loanPolicy') {
                    value = value === 0 || value === '0' ? 'Logically' : 'Manually';
                } else if (field === 'amountRange') {
                    if (row.loanPolicy === 1 || row.loanPolicy === '1') {
                        if (row.minAmount !== null && row.maxAmount !== null) {
                            value = formatCurrency(row.minAmount) + ' - ' + formatCurrency(row.maxAmount);
                        } else {
                            value = 'N/A';
                        }
                    } else {
                        value = '-';
                    }
                } else if (field === 'installmentRange') {
                    if (row.loanPolicy === 1 || row.loanPolicy === '1') {
                        if (row.minInstallment !== null && row.maxInstallment !== null) {
                            value = row.minInstallment + ' - ' + row.maxInstallment;
                        } else {
                            value = 'N/A';
                        }
                    } else {
                        value = '-';
                    }
                } else if (field === 'isActive') {
                    value = value ? 'Active' : 'Inactive';
                }

                printContent += '<td>' + (value || '') + '</td>';
            });
            printContent += '</tr>';
        });

        printContent += '</tbody></table></body></html>';

        const printWindow = window.open('', '_blank');
        printWindow.document.write(printContent);
        printWindow.document.close();
        printWindow.focus();

        setTimeout(function () {
            printWindow.print();
        }, 250);
    });

    // Excel export functionality
    $('#excelButton').click(function () {
        if (!setupLoanTable) {
            toastr.error('Table not initialized. Please refresh the page.');
            console.error('setupLoanTable is not defined');
            return;
        }

        const visibleColumns = setupLoanTable.getColumns().filter(function (col) {
            const field = col.getField();
            return col.isVisible() && field !== 'action' && field !== 'documents';
        });

        const allData = setupLoanTable.getData();

        if (allData.length === 0) {
            toastr.warning('No data available to export.');
            return;
        }

        const excelData = [];
        const headers = visibleColumns.map(function (col) { return col.getDefinition().title; });
        excelData.push(headers);

        allData.forEach(function (row) {
            const rowData = [];
            visibleColumns.forEach(function (col) {
                const field = col.getField();
                let value = row[field];

                // Format values for Excel
                if (field === 'amount') {
                    if (row.calculationType === 1 && row.formula) {
                        value = row.formula;
                    } else if (value !== null && value !== undefined && !isNaN(value)) {
                        value = parseFloat(value).toFixed(2);
                    }
                } else if (field === 'payPerInstallment') {
                    value = (value !== null && value !== undefined && !isNaN(value)) ? parseFloat(value).toFixed(2) : '';
                } else if (field === 'jobDuration') {
                    const months = value;
                    if (months === 0 || months === '0') {
                        value = '0 Months';
                    } else if (months) {
                        const years = Math.floor(months / 12);
                        const remainingMonths = months % 12;
                        if (years > 0 && remainingMonths > 0) {
                            value = years + ' Year' + (years !== 1 ? 's' : '') + ' ' + remainingMonths + ' Month' + (remainingMonths !== 1 ? 's' : '');
                        } else if (years > 0) {
                            value = years + ' Year' + (years !== 1 ? 's' : '');
                        } else {
                            value = months + ' Month' + (months !== 1 ? 's' : '');
                        }
                    }
                } else if (field === 'minSalary') {
                    value = value === 0 || value === '0' ? '0' : (value || '');
                } else if (field === 'interestDetails') {
                    const calcType = row.interestCalculationType;
                    const interestRate = row.interestRate;
                    let calcTypeText = calcType === 0 || calcType === '0' ? 'Rate' : calcType === 1 || calcType === '1' ? 'Fixed' : 'Not Set';
                    let rateText = '';
                    if (interestRate !== null && interestRate !== undefined) {
                        rateText = calcType === 0 || calcType === '0' ? interestRate + '%' : interestRate;
                    }
                    value = 'Type: ' + calcTypeText + (rateText ? ', ' + rateText : '');
                } else if (field === 'interestType') {
                    value = value === 0 || value === '0' ? 'Fixed Amount' : 'On Previous Amount';
                } else if (field === 'penaltyCost') {
                    value = value !== null && value !== undefined ? value.toFixed(2) + ' %' : '';
                } else if (field === 'processingTime') {
                    if (value === 0 || value === '0') {
                        value = '0 days';
                    } else if (value) {
                        value = value + ' days';
                    }
                } else if (field === 'effectiveDate') {
                    const date = value ? new Date(value) : new Date();
                    const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                    value = date.getDate().toString().padStart(2, '0') + ' ' + months[date.getMonth()] + ' ' + date.getFullYear();
                } else if (field === 'loanTypes') {
                    const types = { 0: 'Fixed', 1: 'Variable', 2: 'Special Rate' };
                    value = types[value] || 'Unknown';
                } else if (field === 'loanPeriod') {
                    const periods = { 0: 'Monthly', 1: 'Weekly', 2: 'Quarterly' };
                    value = periods[parseInt(value)] || 'Unknown';
                } else if (field === 'insPaymentMethod') {
                    value = parseInt(value) === 0 ? 'With Salary' : 'Without Salary';
                } else if (field === 'permissionEditOptions') {
                    if (!row.permissionForEdit) {
                        value = 'Not Enabled';
                    } else if (value === null || value === undefined) {
                        value = 'No Option Set';
                    } else {
                        switch (parseInt(value)) {
                            case 0: value = 'Loan Amount'; break;
                            case 1: value = 'Installment'; break;
                            case 2: value = 'Both Amount & Installment'; break;
                            default: value = 'Unknown';
                        }
                    }
                } else if (field === 'loanPolicy') {
                    value = value === 0 || value === '0' ? 'Logically' : 'Manually';
                } else if (field === 'amountRange') {
                    if (row.loanPolicy === 1 || row.loanPolicy === '1') {
                        if (row.minAmount !== null && row.maxAmount !== null) {
                            value = parseFloat(row.minAmount).toFixed(2) + ' - ' + parseFloat(row.maxAmount).toFixed(2);
                        } else {
                            value = 'N/A';
                        }
                    } else {
                        value = '-';
                    }
                } else if (field === 'installmentRange') {
                    if (row.loanPolicy === 1 || row.loanPolicy === '1') {
                        if (row.minInstallment !== null && row.maxInstallment !== null) {
                            value = row.minInstallment + ' - ' + row.maxInstallment;
                        } else {
                            value = 'N/A';
                        }
                    } else {
                        value = '-';
                    }
                } else if (field === 'isActive') {
                    value = value ? 'Active' : 'Inactive';
                }

                rowData.push(value || '');
            });
            excelData.push(rowData);
        });

        // Create CSV content
        const csvContent = excelData.map(function (row) {
            return row.map(function (cell) {
                const cellStr = String(cell);
                if (cellStr.includes(',') || cellStr.includes('"') || cellStr.includes('\n')) {
                    return '"' + cellStr.replace(/"/g, '""') + '"';
                }
                return cellStr;
            }).join(',');
        }).join('\n');

        // Create and download the file
        const blob = new Blob(['\ufeff' + csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        const url = URL.createObjectURL(blob);

        link.setAttribute('href', url);
        link.setAttribute('download', 'Setup_Loan_' + new Date().toISOString().split('T')[0] + '.csv');
        link.style.visibility = 'hidden';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);

        toastr.success('Data exported successfully!');
    });
});