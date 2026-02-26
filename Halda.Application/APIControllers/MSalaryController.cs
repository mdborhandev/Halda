using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Repositories;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class MSalaryController : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;

        public MSalaryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        [HttpGet]
        [Route("GetSalarySheet")]
        public async Task<IActionResult> GetSalarySheet(int month, int year, CancellationToken token = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                //companyId = "e9f5604f-9829-4399-9b0d-fec74950b328";
                //employeeId = "3f3e630e-5188-49be-a23d-69120c8a738b";
                // Get dynamic salary component definitions for this company
                var userId = User.GetUserId();
                var employeeId = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);

                var salaryComponents = await _unitOfWork.salaryComponentRepository
                    .GetAsync(sc => sc.CompanyId == companyId, include: null, isTrackingOff: false);

                // Get ALL attendance statuses first 
                var allAttendanceStatuses = await _unitOfWork.variableRepository.GetAsync(
                    v => v.CompanyId == companyId
                         && v.Type == "Attendance Status",
                    orderBy: q => q.OrderBy(v => v.Order),
                    include: null,
                    isTrackingOff: false);

                // Create a dictionary to map Order to field name
                var orderToFieldMap = new Dictionary<int, string>();
                for (int i = 0; i < allAttendanceStatuses.Count; i++)
                {
                    orderToFieldMap[allAttendanceStatuses[i].Order] = $"Attn{i + 1}";
                }

                // Then filter as you did before
                var attendanceStatuses = allAttendanceStatuses
                    .Where(v => !(v.Value.EndsWith("L") && v.Value.Length > 1))
                    .ToList();

                var leaveTypes = allAttendanceStatuses
                    .Where(v => v.Value.EndsWith("L") && v.Value.Length > 1)
                    .ToList();

                var allowanceVariables = await _unitOfWork.allowanceVariableRepository
                    .GetAsync(av => av.CompanyId == companyId,
                              orderBy: q => q.OrderBy(av => av.Serial),
                              include: null,
                              isTrackingOff: false);

                // Create mapping from Serial to Allow1-25 field names
                var serialToAllowFieldMap = new Dictionary<int, string>();
                foreach (var av in allowanceVariables.Where(av => av.Serial.HasValue))
                {
                    int serial = av.Serial.Value;

                    // Map to the correct field name based on serial ranges
                    if (serial >= 1 && serial <= 10)
                        serialToAllowFieldMap[serial] = $"AllowAdd{serial}";
                    else if (serial >= 11 && serial <= 20)
                        serialToAllowFieldMap[serial] = $"AllowDed{serial - 10}";
                    else if (serial >= 21 && serial <= 30)
                        serialToAllowFieldMap[serial] = $"AttnAllowAdd{serial - 20}";
                    else if (serial >= 31 && serial <= 40)
                        serialToAllowFieldMap[serial] = $"AttnAllowDed{serial - 30}";
                }

                // Create dictionary of allowance components
                var allowanceComponents = allowanceVariables
                    .Where(av => av.Serial.HasValue && av.Serial.Value <= 40)
                    .Select(av => new
                    {
                        Name = av.Name,
                        ShortName = av.ShortName,
                        Field = GetAllowanceFieldName(av.Serial.Value) // Use helper method to map serial to field name
                    })
                    .Where(a => !string.IsNullOrEmpty(a.Field)) // Skip any invalid field mappings
                    .ToDictionary(a => a.Field, a => a);


                string GetAllowanceFieldName(int serial)
                {
                    if (serial >= 1 && serial <= 10)
                        return $"AllowAdd{serial}";
                    else if (serial >= 11 && serial <= 20)
                        return $"AllowDed{serial - 10}";
                    else if (serial >= 21 && serial <= 30)
                        return $"AttnAllowAdd{serial - 20}";
                    else if (serial >= 31 && serial <= 40)
                        return $"AttnAllowDed{serial - 30}";
                    return null; // Invalid serial
                }

                // Build the filter expression based on whether employeeId is provided
                System.Linq.Expressions.Expression<Func<SalaryProcessedData, bool>> salaryFilter;

                if (!string.IsNullOrEmpty(employeeId))
                {
                    // Filter for a specific employee
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year && s.EmpId == employeeId;
                }
                else
                {
                    // Filter for all employees
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year;
                }

                // Get salary data with the constructed filter
                var salaryData = await _unitOfWork.salaryProcessedDataRepository
                                 .GetAsync(
                                     token,
                                     salaryFilter,
                                     include: q => q
                                         .Include(s => s.Department)
                                         .Include(s => s.Designation)
                                         .Include(s => s.Section)
                                         .Include(s => s.Line)
                                         .Include(s => s.Floor)
                                         .Include(s => s.Shift)
                                         .Include(s => s.SubSection)
                                 );

                // If we're looking for a specific employee but didn't find them, return NotFound
                if (!string.IsNullOrEmpty(employeeId) && !salaryData.Any())
                {
                    return NotFound($"No salary data found for employee ID {employeeId} for {month}/{year}");
                }

                // Get employee details for enriching the data
                var employeeIds = salaryData.Select(s => s.EmpId).Distinct().ToList();
                var employeesList = await _unitOfWork.employeeRepository.GetAsync(
                     filter: e => employeeIds.Contains(e.Id),
                     include: q => q.Include(e => e.EmployeeBank), // Include EmployeeBank
                     isTrackingOff: true // Optional: disable tracking for better performance
                 );

                // Now apply Select on the retrieved list
                var employees = employeesList.Select(e => new
                {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.JoiningDate,
                    AccountNo = e.EmployeeBank != null ? e.EmployeeBank.AccNumber : null // Get Account Number
                }).ToList();


                // Map salary components to their field names based on CType
                var additionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Addition)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Add1", "Add2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                var deductionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Deduction)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Ded1", "Ded2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                var earningsComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Earning)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName // This should be in the form "Earn1", "Earn2", etc.

                    })
                    .ToDictionary(c => c.Field, c => c);

                // Map attendance statuses to their field names
                var attendanceMapping = attendanceStatuses
                    .Select((a, i) => new { Name = a.Value, Field = $"Attn{i + 1}" })
                    .ToDictionary(a => a.Field, a => a.Name);

                // Create SalarySheetItem objects with the necessary data
                var salaryItems = new List<SalarySheetItemDTO>();

                foreach (var salary in salaryData)
                {
                    var employee = employees.FirstOrDefault(e => e.Id == salary.EmpId);
                    if (employee == null) continue;

                    var item = new SalarySheetItemDTO
                    {
                        Id = salary.Id,
                        EmployeeId = salary.EmpId,
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        EmpType = salary.EmpType ?? string.Empty,
                        EmployeeCode = salary.EmployeeCode ?? string.Empty,
                        Designation = salary?.Designation?.DesigName ?? string.Empty,
                        Department = salary?.Department?.DeptName ?? string.Empty,
                        Section = salary?.Section?.SecName ?? string.Empty,
                        Line = salary?.Line?.LineName ?? string.Empty,
                        Floor = salary?.Floor?.FloorName ?? string.Empty,
                        Shift = salary?.Shift?.ShiftName ?? string.Empty,
                        SubSection = salary?.SubSection?.SubSectionName ?? string.Empty,
                        JoiningDate = employee?.JoiningDate ?? DateTime.MinValue,
                        AccountNo = employee.AccountNo,
                        Month = salary.Month,
                        Year = salary.Year,

                        // Initialize component dictionaries
                        Additions = new Dictionary<string, double>(),
                        Deductions = new Dictionary<string, double>(),
                        Earnings = new Dictionary<string, double>(),
                        Attendance = new Dictionary<string, int>(),
                        Leaves = new Dictionary<string, int>(), // New dictionary for leave data
                        Allowances = new Dictionary<string, double>(),
                        //
                        NetPayable = salary.NetPayable ?? 0,
                        WorkingDays = salary.WorkingDays ?? 0,
                        TotalAdditions = salary.TotalAddition ?? 0,
                        TotalDeductions = salary.TotalDeduction ?? 0,

                        TotalOtHours = salary.TotalOTHours ?? 0,
                        OTRate = salary.OTRate ?? 0,
                        TotalOTAmount = salary.TotalOTAmount ?? 0,

                        Payrollvalue = salary.PayrollValue ?? 0,
                        AttendanceBonus = salary.AttendanceBonus ?? 0,

                        AbsentDeduction = salary.AbsentDeduction ?? 0,
                        LateDeduction = salary.LateDeduction ?? 0,

                    };

                    // Fill in additions
                    foreach (var add in additionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                        .FirstOrDefault(p => string.Equals(p.Name, add.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                        {
                            item.Additions[add.Value.Name] = Convert.ToDouble(propValue);
                        }
                    }

                    // Fill in deductions
                    foreach (var ded in deductionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                        .FirstOrDefault(p => string.Equals(p.Name, ded.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                        {
                            item.Deductions[ded.Value.Name] = Convert.ToDouble(propValue);
                        }
                    }

                    // Fill in earnings
                    foreach (var earn in earningsComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, earn.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                        {
                            item.Earnings[earn.Value.Name] = Convert.ToDouble(propValue);
                        }
                    }

                    // Process attendance (non-leave types)
                    foreach (var att in attendanceStatuses)
                    {
                        // Use the order to get the correct attn field
                        var fieldName = orderToFieldMap[att.Order];
                        var propValue = typeof(SalaryProcessedData).GetProperty(fieldName)?.GetValue(salary);
                        if (propValue != null && Convert.ToInt32(propValue) != 0) // Only include non-zero values
                        {
                            item.Attendance[att.Value] = Convert.ToInt32(propValue);
                        }
                    }

                    // Process leave data separately from attendance statuses that end with "L"
                    foreach (var leave in leaveTypes)
                    {
                        // Use the order to get the correct attn field
                        var fieldName = orderToFieldMap[leave.Order];
                        var propValue = typeof(SalaryProcessedData).GetProperty(fieldName)?.GetValue(salary);
                        if (propValue != null && Convert.ToInt32(propValue) != 0) // Only include non-zero values
                        {
                            item.Leaves[leave.Value] = Convert.ToInt32(propValue);
                        }
                    }

                    foreach (var allow in allowanceComponents)
                    {
                        // Make sure to use case-insensitive property name matching
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, allow.Key, StringComparison.OrdinalIgnoreCase));

                        if (propertyInfo != null)
                        {
                            var propValue = propertyInfo.GetValue(salary);

                            if (propValue != null && Convert.ToDouble(propValue) != 0) // Only include non-zero values
                            {
                                double value = Convert.ToDouble(propValue);

                                // Set negative if it's a deduction
                                if (allow.Key.Contains("AllowDed", StringComparison.OrdinalIgnoreCase))
                                {
                                    value = -Math.Abs(value);
                                }
                                else
                                {
                                    value = Math.Abs(value);
                                }

                                item.Allowances[allow.Value.Name] = value;
                            }
                        }
                    }


                    // Calculate totals
                    item.TotalAllowances = item.Allowances.Values.Sum();

                    salaryItems.Add(item);
                }

                //// Calculate summary data
                //var summaryData = new SalarySummary
                //{
                //    TotalEmployees = salaryItems.Count,
                //    TotalAdditions = salaryItems.Sum(i => i.TotalAdditions),
                //    TotalDeductions = salaryItems.Sum(i => i.TotalDeductions),
                //    TotalAllowances = salaryItems.Sum(i => i.TotalAllowances),
                //    TotalNetPayable = salaryItems.Sum(i => i.NetPayable)
                //};

                // Create column definitions for the UI
                var columnDefinitions = new List<ColumnDef>
        {
            new ColumnDef { Field = "empType", Title = "Employee Type", Type = "text" },
            new ColumnDef { Field = "firstName", Title = "First Name", Type = "text" },
            new ColumnDef { Field = "lastName", Title = "Last Name", Type = "text" },
            new ColumnDef { Field = "designation", Title = "Designation", Type = "text" },
            new ColumnDef { Field = "department", Title = "Department", Type = "text" },
            new ColumnDef { Field = "netPayable", Title = "Net Payable", Type = "money" },
            new ColumnDef { Field = "attendanceBonus", Title = "Attendance Bonus", Type = "money" },
            new ColumnDef { Field = "workingDays", Title = "Working Days", Type = "money" },
            new ColumnDef { Field = "lateDeduction", Title = "Late Deduction", Type = "money" },
            new ColumnDef { Field = "absentDeduction", Title = "Absent Deduction", Type = "money" },

        };

                // Add dynamic columns for earnings
                foreach (var earn in earningsComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"earnings.{earn.Name}",  // Keep original spacing in property access
                        Title = earn.ShortName ?? earn.Name,
                        Type = "money"
                    });
                }

                // Add dynamic columns for additions
                foreach (var add in additionComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"additions.{add.Name}",
                        Title = add.ShortName ?? add.Name,
                        Type = "money"
                    });
                }

                // Add total additions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalAdditions",
                    Title = "Total Additions",
                    Type = "money"
                });

                // Add dynamic columns for deductions
                foreach (var ded in deductionComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"deductions.{ded.Name}", // Keep original spacing in property access
                        Title = ded.ShortName ?? ded.Name,
                        Type = "money"
                    });
                }

                // Add total deductions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalDeductions",
                    Title = "Total Deductions",
                    Type = "money"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalOtHours",
                    Title = "Total OT Hours",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "otRate",
                    Title = "OT Rate",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalOtAmount",
                    Title = "Total OT Amount",
                    Type = "number"
                });

                columnDefinitions.Add(new ColumnDef
                {
                    Field = "payrollvalue",
                    Title = "PayrollValue",
                    Type = "number"
                });

                // Add attendance columns
                foreach (var att in attendanceStatuses)
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"attendance.{att.Value}", // Keep original spacing in property access
                        Title = att.Value,
                        Type = "number"
                    });
                }

                // Add leave columns
                foreach (var leave in leaveTypes)
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"leaves.{leave.Value}", // Keep original spacing in property access
                        Title = $"{leave.Value}",
                        Type = "number"
                    });
                }

                foreach (var allow in allowanceComponents.Values.OrderBy(c => c.Name))
                {
                    columnDefinitions.Add(new ColumnDef
                    {
                        Field = $"allowances.{allow.Name}",
                        Title = allow.ShortName ?? allow.Name,
                        Type = "money"
                    });
                }

                // Add total allowances column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "totalAllowances",
                    Title = "Total Allowances",
                    Type = "money"
                });

                // Add actions column
                columnDefinitions.Add(new ColumnDef
                {
                    Field = "actions",
                    Title = "Actions",
                    Type = "actions"
                });

                // Create response
                var response = new SalarySheetResponse
                {
                    Data = salaryItems,
                    //Summary = summaryData,
                    Columns = columnDefinitions,
                    SalaryComponents = new
                    {
                        Additions = additionComponents.Values.Select(c => c.Name).OrderBy(n => n),
                        Deductions = deductionComponents.Values.Select(c => c.Name).OrderBy(n => n),
                        Earnings = earningsComponents.Values.Select(c => c.Name).OrderBy(n => n),
                        Allowances = allowanceComponents.Values.Select(c => c.Name).OrderBy(n => n)
                    },
                    AttendanceStatuses = attendanceMapping.Values.OrderBy(n => n),
                    LeaveTypes = leaveTypes.Select(l => l.Value).OrderBy(n => n)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetSalarySheetPdf")]
        public async Task<IActionResult> GetSalarySheetPdf(int month, int year, CancellationToken token = default)
        {
            try
            {
                var companyId = User.GetCompanyId();
                var userId = User.GetUserId();
                //var employeeId = await _unitOfWork.employeeRepository.GetEmployeeId(userId, companyId, token);
                var employeeId = "53555efe-eaa9-4dbf-9390-c44e5dd09d35";

                // Fetch salary components, attendance statuses, and allowance variables
                var salaryComponents = await _unitOfWork.salaryComponentRepository
                    .GetAsync(sc => sc.CompanyId == companyId, include: null, isTrackingOff: false);

                var allAttendanceStatuses = await _unitOfWork.variableRepository.GetAsync(
                    v => v.CompanyId == companyId && v.Type == "Attendance Status",
                    orderBy: q => q.OrderBy(v => v.Order),
                    include: null,
                    isTrackingOff: false);

                var orderToFieldMap = new Dictionary<int, string>();
                for (int i = 0; i < allAttendanceStatuses.Count; i++)
                {
                    orderToFieldMap[allAttendanceStatuses[i].Order] = $"Attn{i + 1}";
                }

                var attendanceStatuses = allAttendanceStatuses
                    .Where(v => !(v.Value.EndsWith("L") && v.Value.Length > 1))
                    .ToList();

                var leaveTypes = allAttendanceStatuses
                    .Where(v => v.Value.EndsWith("L") && v.Value.Length > 1)
                    .ToList();

                var allowanceVariables = await _unitOfWork.allowanceVariableRepository
                    .GetAsync(av => av.CompanyId == companyId,
                              orderBy: q => q.OrderBy(av => av.Serial),
                              include: null,
                              isTrackingOff: false);

                var serialToAllowFieldMap = new Dictionary<int, string>();
                foreach (var av in allowanceVariables.Where(av => av.Serial.HasValue))
                {
                    int serial = av.Serial.Value;
                    if (serial >= 1 && serial <= 10)
                        serialToAllowFieldMap[serial] = $"AllowAdd{serial}";
                    else if (serial >= 11 && serial <= 20)
                        serialToAllowFieldMap[serial] = $"AllowDed{serial - 10}";
                    else if (serial >= 21 && serial <= 30)
                        serialToAllowFieldMap[serial] = $"AttnAllowAdd{serial - 20}";
                    else if (serial >= 31 && serial <= 40)
                        serialToAllowFieldMap[serial] = $"AttnAllowDed{serial - 30}";
                }

                var allowanceComponents = allowanceVariables
                    .Where(av => av.Serial.HasValue && av.Serial.Value <= 40)
                    .Select(av => new
                    {
                        Name = av.Name,
                        ShortName = av.ShortName,
                        Field = GetAllowanceFieldName(av.Serial.Value)
                    })
                    .Where(a => !string.IsNullOrEmpty(a.Field))
                    .ToDictionary(a => a.Field, a => a);

                string GetAllowanceFieldName(int serial)
                {
                    if (serial >= 1 && serial <= 10)
                        return $"AllowAdd{serial}";
                    else if (serial >= 11 && serial <= 20)
                        return $"AllowDed{serial - 10}";
                    else if (serial >= 21 && serial <= 30)
                        return $"AttnAllowAdd{serial - 20}";
                    else if (serial >= 31 && serial <= 40)
                        return $"AttnAllowDed{serial - 30}";
                    return null;
                }

                // Build salary filter
                System.Linq.Expressions.Expression<Func<SalaryProcessedData, bool>> salaryFilter;
                if (!string.IsNullOrEmpty(employeeId))
                {
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year && s.EmpId == employeeId;
                }
                else
                {
                    salaryFilter = s => s.CompanyId == companyId && s.Month == month && s.Year == year;
                }

                // Fetch salary data
                var salaryData = await _unitOfWork.salaryProcessedDataRepository
                    .GetAsync(
                        token,
                        salaryFilter,
                        include: q => q
                            .Include(s => s.Department)
                            .Include(s => s.Designation)
                            .Include(s => s.Section)
                            .Include(s => s.Line)
                            .Include(s => s.Floor)
                            .Include(s => s.Shift)
                            .Include(s => s.SubSection)
                    );

                if (!string.IsNullOrEmpty(employeeId) && !salaryData.Any())
                {
                    return NotFound($"No salary data found for employee ID {employeeId} for {month}/{year}");
                }

                // Fetch employee details
                var employeeIds = salaryData.Select(s => s.EmpId).Distinct().ToList();
                var employeesList = await _unitOfWork.employeeRepository.GetAsync(
                    filter: e => employeeIds.Contains(e.Id),
                    include: q => q.Include(e => e.EmployeeBank),
                    isTrackingOff: true
                );

                var employees = employeesList.Select(e => new
                {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.JoiningDate,
                    AccountNo = e.EmployeeBank != null ? e.EmployeeBank.AccNumber : null
                }).ToList();

                // Map salary components
                var additionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Addition)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName
                    })
                    .ToDictionary(c => c.Field, c => c);

                var deductionComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Deduction)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName
                    })
                    .ToDictionary(c => c.Field, c => c);

                var earningsComponents = salaryComponents
                    .Where(c => c.CType == ComponentType.Earning)
                    .Select(c => new
                    {
                        Name = c.SalaryComponentName,
                        ShortName = c.SalaryComponentShortName,
                        Field = c.ColumnName
                    })
                    .ToDictionary(c => c.Field, c => c);

                var attendanceMapping = attendanceStatuses
                    .Select((a, i) => new { Name = a.Value, Field = $"Attn{i + 1}" })
                    .ToDictionary(a => a.Field, a => a.Name);

                // Create SalarySheetItem objects
                var salaryItems = new List<SalarySheetItemDTO>();
                foreach (var salary in salaryData)
                {
                    var employee = employees.FirstOrDefault(e => e.Id == salary.EmpId);
                    if (employee == null) continue;

                    var item = new SalarySheetItemDTO
                    {
                        Id = salary.Id,
                        EmployeeId = salary.EmpId,
                        CompanyName = salary.CompanyName,
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        EmpType = salary.EmpType ?? string.Empty,
                        EmployeeCode = salary.EmployeeCode ?? string.Empty,
                        Designation = salary?.Designation?.DesigName ?? string.Empty,
                        Department = salary?.Department?.DeptName ?? string.Empty,
                        Section = salary?.Section?.SecName ?? string.Empty,
                        Line = salary?.Line?.LineName ?? string.Empty,
                        Floor = salary?.Floor?.FloorName ?? string.Empty,
                        Shift = salary?.Shift?.ShiftName ?? string.Empty,
                        SubSection = salary?.SubSection?.SubSectionName ?? string.Empty,
                        JoiningDate = employee?.JoiningDate ?? DateTime.MinValue,
                        AccountNo = employee.AccountNo,
                        Month = salary.Month,
                        Year = salary.Year,
                        Additions = new Dictionary<string, double>(),
                        Deductions = new Dictionary<string, double>(),
                        Earnings = new Dictionary<string, double>(),
                        Attendance = new Dictionary<string, int>(),
                        Leaves = new Dictionary<string, int>(),
                        Allowances = new Dictionary<string, double>(),
                        NetPayable = salary.NetPayable ?? 0,
                        WorkingDays = salary.WorkingDays ?? 0,
                        TotalAdditions = salary.TotalAddition ?? 0,
                        TotalDeductions = salary.TotalDeduction ?? 0,
                        TotalOtHours = salary.TotalOTHours ?? 0,
                        OTRate = salary.OTRate ?? 0,
                        TotalOTAmount = salary.TotalOTAmount ?? 0,
                        Payrollvalue = salary.PayrollValue ?? 0,
                        AttendanceBonus = salary.AttendanceBonus ?? 0,
                        AbsentDeduction = salary.AbsentDeduction ?? 0,
                        LateDeduction = salary.LateDeduction ?? 0,
                    };

                    // Fill in additions, deductions, earnings, attendance, leaves, and allowances
                    foreach (var add in additionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, add.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        if (propValue != null && Convert.ToDouble(propValue) != 0)
                        {
                            item.Additions[add.Value.Name] = Convert.ToDouble(propValue);
                        }
                    }

                    foreach (var ded in deductionComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, ded.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        if (propValue != null && Convert.ToDouble(propValue) != 0)
                        {
                            item.Deductions[ded.Value.Name] = Convert.ToDouble(propValue);
                        }
                    }

                    foreach (var earn in earningsComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, earn.Key, StringComparison.OrdinalIgnoreCase));
                        var propValue = propertyInfo?.GetValue(salary);
                        if (propValue != null && Convert.ToDouble(propValue) != 0)
                        {
                            item.Earnings[earn.Value.Name] = Convert.ToDouble(propValue);
                        }
                    }

                    foreach (var att in attendanceStatuses)
                    {
                        var fieldName = orderToFieldMap[att.Order];
                        var propValue = typeof(SalaryProcessedData).GetProperty(fieldName)?.GetValue(salary);
                        if (propValue != null && Convert.ToInt32(propValue) != 0)
                        {
                            item.Attendance[att.Value] = Convert.ToInt32(propValue);
                        }
                    }

                    foreach (var leave in leaveTypes)
                    {
                        var fieldName = orderToFieldMap[leave.Order];
                        var propValue = typeof(SalaryProcessedData).GetProperty(fieldName)?.GetValue(salary);
                        if (propValue != null && Convert.ToInt32(propValue) != 0)
                        {
                            item.Leaves[leave.Value] = Convert.ToInt32(propValue);
                        }
                    }

                    foreach (var allow in allowanceComponents)
                    {
                        var propertyInfo = typeof(SalaryProcessedData).GetProperties()
                            .FirstOrDefault(p => string.Equals(p.Name, allow.Key, StringComparison.OrdinalIgnoreCase));
                        if (propertyInfo != null)
                        {
                            var propValue = propertyInfo.GetValue(salary);
                            if (propValue != null && Convert.ToDouble(propValue) != 0)
                            {
                                double value = Convert.ToDouble(propValue);
                                if (allow.Key.Contains("AllowDed", StringComparison.OrdinalIgnoreCase))
                                {
                                    value = -Math.Abs(value);
                                }
                                else
                                {
                                    value = Math.Abs(value);
                                }
                                item.Allowances[allow.Value.Name] = value;
                            }
                        }
                    }

                    item.TotalAllowances = item.Allowances.Values.Sum();
                    salaryItems.Add(item);
                }

                // Generate PDF
                using var memoryStream = new MemoryStream();
                using (var writer = new PdfWriter(memoryStream))
                {
                    using var pdf = new PdfDocument(writer);
                    var document = new Document(pdf, PageSize.A4); // Portrait orientation for payslip
                    document.SetMargins(30, 20, 30, 20);

                    // Define styles
                    var font = PdfFontFactory.CreateFont("Helvetica", PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
                    var boldFont = PdfFontFactory.CreateFont("Helvetica-Bold", PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
                    var headerColor = new DeviceRgb(200, 220, 255); // Light blue for headers
                    var border = new SolidBorder(1);
                    var thinBorder = new SolidBorder(0.5f);

                    foreach (var item in salaryItems)
                    {
                        // Header: Company branding and payslip title
                        var headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 })).UseAllAvailableWidth();
                        headerTable.AddCell(new Cell()
                            .Add(new Paragraph(item.CompanyName ?? "")
                                .SetFont(boldFont)
                                .SetFontSize(14))
                            .SetBorder(Border.NO_BORDER));
                        headerTable.AddCell(new Cell()
                            .Add(new Paragraph($"Payslip for {month}/{year}")
                                .SetFont(boldFont)
                                .SetFontSize(14)
                                .SetTextAlignment(TextAlignment.RIGHT))
                            .SetBorder(Border.NO_BORDER));
                        headerTable.AddCell(new Cell()
                            .Add(new Paragraph("123 Corporate Lane, Business City")
                                .SetFont(font)
                                .SetFontSize(10))
                            .SetBorder(Border.NO_BORDER));
                        headerTable.AddCell(new Cell()
                            .Add(new Paragraph($"Date: {DateTime.Now:dd/MM/yyyy}")
                                .SetFont(font)
                                .SetFontSize(10)
                                .SetTextAlignment(TextAlignment.RIGHT))
                            .SetBorder(Border.NO_BORDER));
                        document.Add(headerTable);
                        document.Add(new Paragraph(" ").SetMarginBottom(10));

                        // Employee Details
                        var employeeTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 })).UseAllAvailableWidth();
                        employeeTable.SetBorder(border);
                        employeeTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Employee Details").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        employeeTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Employment Details").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        employeeTable.AddCell(new Cell()
                            .Add(new Paragraph($"Name: {item.FirstName} {item.LastName}").SetFont(font).SetFontSize(10))
                            .SetBorder(thinBorder));
                        employeeTable.AddCell(new Cell()
                            .Add(new Paragraph($"Designation: {item.Designation}").SetFont(font).SetFontSize(10))
                            .SetBorder(thinBorder));
                        employeeTable.AddCell(new Cell()
                            .Add(new Paragraph($"Employee Code: {item.EmployeeCode}").SetFont(font).SetFontSize(10))
                            .SetBorder(thinBorder));
                        employeeTable.AddCell(new Cell()
                            .Add(new Paragraph($"Department: {item.Department}").SetFont(font).SetFontSize(10))
                            .SetBorder(thinBorder));
                        employeeTable.AddCell(new Cell()
                            .Add(new Paragraph($"Account No: {item.AccountNo ?? "N/A"}").SetFont(font).SetFontSize(10))
                            .SetBorder(thinBorder));
                        employeeTable.AddCell(new Cell()
                            .Add(new Paragraph($"Joining Date: {item.JoiningDate:dd/MM/yyyy}").SetFont(font).SetFontSize(10))
                            .SetBorder(thinBorder));
                        document.Add(employeeTable);
                        document.Add(new Paragraph(" ").SetMarginBottom(10));

                        // Earnings and Additions
                        var earningsTable = new Table(UnitValue.CreatePercentArray(new float[] { 70, 30 })).UseAllAvailableWidth();
                        earningsTable.SetBorder(border);
                        earningsTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Earnings & Additions").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        earningsTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Amount").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        foreach (var earn in earningsComponents.Values.OrderBy(c => c.Name))
                        {
                            if (item.Earnings.ContainsKey(earn.Name) && item.Earnings[earn.Name] != 0)
                            {
                                earningsTable.AddCell(new Cell()
                                    .Add(new Paragraph(earn.ShortName ?? earn.Name).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                                earningsTable.AddCell(new Cell()
                                    .Add(new Paragraph(item.Earnings[earn.Name].ToString("C")).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                            }
                        }
                        foreach (var add in additionComponents.Values.OrderBy(c => c.Name))
                        {
                            if (item.Additions.ContainsKey(add.Name) && item.Additions[add.Name] != 0)
                            {
                                earningsTable.AddCell(new Cell()
                                    .Add(new Paragraph(add.ShortName ?? add.Name).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                                earningsTable.AddCell(new Cell()
                                    .Add(new Paragraph(item.Additions[add.Name].ToString("C")).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                            }
                        }
                        earningsTable.AddCell(new Cell()
                            .Add(new Paragraph("Total Additions").SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        earningsTable.AddCell(new Cell()
                            .Add(new Paragraph(item.TotalAdditions.ToString("C")).SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        document.Add(earningsTable);
                        document.Add(new Paragraph(" ").SetMarginBottom(10));

                        // Deductions and Allowances
                        var deductionsTable = new Table(UnitValue.CreatePercentArray(new float[] { 70, 30 })).UseAllAvailableWidth();
                        deductionsTable.SetBorder(border);
                        deductionsTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Deductions & Allowances").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        deductionsTable.AddCell(new Cell()
                            .Add(new Paragraph("Amount").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        foreach (var ded in deductionComponents.Values.OrderBy(c => c.Name))
                        {
                            if (item.Deductions.ContainsKey(ded.Name) && item.Deductions[ded.Name] != 0)
                            {
                                deductionsTable.AddCell(new Cell()
                                    .Add(new Paragraph(ded.ShortName ?? ded.Name).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                                deductionsTable.AddCell(new Cell()
                                    .Add(new Paragraph(item.Deductions[ded.Name].ToString("C")).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                            }
                        }
                        foreach (var allow in allowanceComponents.Values.OrderBy(c => c.Name))
                        {
                            if (item.Allowances.ContainsKey(allow.Name) && item.Allowances[allow.Name] != 0)
                            {
                                deductionsTable.AddCell(new Cell()
                                    .Add(new Paragraph(allow.ShortName ?? allow.Name).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                                deductionsTable.AddCell(new Cell()
                                    .Add(new Paragraph(item.Allowances[allow.Name].ToString("C")).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                            }
                        }
                        deductionsTable.AddCell(new Cell()
                            .Add(new Paragraph("Total Deductions").SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        deductionsTable.AddCell(new Cell()
                            .Add(new Paragraph(item.TotalDeductions.ToString("C")).SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        deductionsTable.AddCell(new Cell()
                            .Add(new Paragraph("Total Allowances").SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        deductionsTable.AddCell(new Cell()
                            .Add(new Paragraph(item.TotalAllowances.ToString("C")).SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        document.Add(deductionsTable);
                        document.Add(new Paragraph(" ").SetMarginBottom(10));

                        // Attendance and Leaves
                        var attendanceTable = new Table(UnitValue.CreatePercentArray(new float[] { 70, 30 })).UseAllAvailableWidth();
                        attendanceTable.SetBorder(border);
                        attendanceTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Attendance & Leaves").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        attendanceTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Days").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        foreach (var att in attendanceStatuses.OrderBy(a => a.Value))
                        {
                            if (item.Attendance.ContainsKey(att.Value) && item.Attendance[att.Value] != 0)
                            {
                                attendanceTable.AddCell(new Cell()
                                    .Add(new Paragraph(att.Value).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                                attendanceTable.AddCell(new Cell()
                                    .Add(new Paragraph(item.Attendance[att.Value].ToString()).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                            }
                        }
                        foreach (var leave in leaveTypes.OrderBy(l => l.Value))
                        {
                            if (item.Leaves.ContainsKey(leave.Value) && item.Leaves[leave.Value] != 0)
                            {
                                attendanceTable.AddCell(new Cell()
                                    .Add(new Paragraph(leave.Value).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                                attendanceTable.AddCell(new Cell()
                                    .Add(new Paragraph(item.Leaves[leave.Value].ToString()).SetFont(font).SetFontSize(10))
                                    .SetBorder(thinBorder));
                            }
                        }
                        attendanceTable.AddCell(new Cell()
                            .Add(new Paragraph("Working Days").SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        attendanceTable.AddCell(new Cell()
                            .Add(new Paragraph(item.WorkingDays.ToString()).SetFont(boldFont).SetFontSize(10))
                            .SetBorder(thinBorder));
                        document.Add(attendanceTable);
                        document.Add(new Paragraph(" ").SetMarginBottom(10));

                        // Overtime and Totals
                        var totalsTable = new Table(UnitValue.CreatePercentArray(new float[] { 70, 30 })).UseAllAvailableWidth();
                        totalsTable.SetBorder(border);
                        totalsTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Overtime & Totals").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        totalsTable.AddHeaderCell(new Cell()
                            .Add(new Paragraph("Amount").SetFont(boldFont).SetFontSize(12))
                            .SetBackgroundColor(headerColor)
                            .SetBorder(thinBorder));
                        if (item.TotalOtHours > 0)
                        {
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph("Total OT Hours").SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(item.TotalOtHours.ToString()).SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph("OT Rate").SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(item.OTRate.ToString("C")).SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph("Total OT Amount").SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(item.TotalOTAmount.ToString("C")).SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                        }
                        if (item.AttendanceBonus > 0)
                        {
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph("Attendance Bonus").SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(item.AttendanceBonus.ToString("C")).SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                        }
                        if (item.AbsentDeduction > 0)
                        {
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph("Absent Deduction").SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(item.AbsentDeduction.ToString("C")).SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                        }
                        if (item.LateDeduction > 0)
                        {
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph("Late Deduction").SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                            totalsTable.AddCell(new Cell()
                                .Add(new Paragraph(item.LateDeduction.ToString("C")).SetFont(font).SetFontSize(10))
                                .SetBorder(thinBorder));
                        }
                        totalsTable.AddCell(new Cell()
                            .Add(new Paragraph("Net Payable").SetFont(boldFont).SetFontSize(12))
                            .SetBorder(thinBorder));
                        totalsTable.AddCell(new Cell()
                            .Add(new Paragraph(item.NetPayable.ToString("C")).SetFont(boldFont).SetFontSize(12))
                            .SetBorder(thinBorder));
                        document.Add(totalsTable);

                        // Add page break for next employee (except for the last one)
                        if (item != salaryItems.Last())
                        {
                            document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                        }
                    }

                    // Add footer with page number
                    int numberOfPages = pdf.GetNumberOfPages();
                    for (int i = 1; i <= numberOfPages; i++)
                    {
                        document.ShowTextAligned(
                            new Paragraph($"Page {i} of {numberOfPages}")
                                .SetFont(font)
                                .SetFontSize(8),
                            570, 20, i, TextAlignment.RIGHT, VerticalAlignment.BOTTOM, 0);
                    }

                    document.Close();
                }

                // Return PDF as file
                return File(memoryStream.ToArray(), "application/pdf", $"Payslips_{month}_{year}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}