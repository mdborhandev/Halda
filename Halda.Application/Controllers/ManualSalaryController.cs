using Halda.Application.AuthorizationAttribute;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class ManualSalaryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public ManualSalaryController(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public IActionResult ManualSalary()
        {
            return View("~/Views/processIndex/ManualSalary.cshtml");
        }

        public IActionResult ManualSalaryView()
        {
            return View("~/Views/processIndex/ManualSalaryView.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetManualSalarySheet(int month, int year)
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company not found in session" });
                }

                // Get manual salary data
                var manualSalaries = await _unitOfWork.manualSalaryRepository
                    .GetManualSalariesByMonthYear(companyId, month, year);

                if (!manualSalaries.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "No manual salary data found. Process salary first."
                    });
                }

                // Get salary components for dynamic mapping
                var salaryComponents = await _unitOfWork.salaryComponentRepository
                    .GetActiveComponents(companyId);

                // Build column definitions dynamically
                var columns = BuildDynamicColumns(salaryComponents);

                // Map data to match frontend structure
                var mappedData = manualSalaries.Select(ms => MapManualSalaryToDto(ms, salaryComponents)).ToList();

                return Json(new
                {
                    success = true,
                    data = mappedData,
                    columns = columns
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Error loading manual salary sheet: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessManualSalary([FromBody] ProcessManualSalaryRequest request)
        {
            try
            {
                var companyId = User?.FindFirst("CompanyId")?.Value;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company not found in session" });
                }

                if (request.EmployeeIds == null || !request.EmployeeIds.Any())
                {
                    return Json(new { success = false, message = "No employees selected" });
                }

                // Prepare edited rows JSON
                var editedRowsJson = JsonSerializer.Serialize(request.EditedRows ?? new List<EditedRowData>());

                // Call stored procedure
                await _unitOfWork.manualSalaryRepository.ProcessManualSalaryAsync(
                    companyId,
                    request.FromDate,
                    request.ToDate,
                    request.EmployeeIds.ToArray(),
                    editedRowsJson
                );

                return Json(new
                {
                    success = true,
                    message = $"Successfully processed manual salary for {request.EmployeeIds.Count} employee(s)"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Error processing manual salary: {ex.Message}",
                    stackTrace = ex.StackTrace
                });
            }
        }

        private List<ColumnDefinition> BuildDynamicColumns(IEnumerable<SalaryComponent> components)
        {
            var columns = new List<ColumnDefinition>();

            // Group components by type
            var earnings = components.Where(c => c.CType == ComponentType.Earning).OrderBy(c => c.Serial);
            var additions = components.Where(c => c.CType == ComponentType.Addition).OrderBy(c => c.Serial);
            var deductions = components.Where(c => c.CType == ComponentType.Deduction).OrderBy(c => c.Serial);

            // Add earnings columns
            foreach (var component in earnings)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = component.SalaryComponentShortName ?? component.SalaryComponentName,
                    Field = $"earnings.{component.ColumnName}",
                    Group = "Earnings",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add additions columns
            foreach (var component in additions)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = component.SalaryComponentShortName ?? component.SalaryComponentName,
                    Field = $"additions.{component.ColumnName}",
                    Group = "Additions",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add deductions columns
            foreach (var component in deductions)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = component.SalaryComponentShortName ?? component.SalaryComponentName,
                    Field = $"deductions.{component.ColumnName}",
                    Group = "Deductions",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add allowance additions columns
            for (int i = 1; i <= 10; i++)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = $"Allow Add {i}",
                    Field = $"allowAdditions.allowadd{i}",
                    Group = "Allowance Additions",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add allowance deductions columns
            for (int i = 1; i <= 10; i++)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = $"Allow Ded {i}",
                    Field = $"allowDeductions.allowded{i}",
                    Group = "Allowance Deductions",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add attendance count columns
            for (int i = 1; i <= 20; i++)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = $"Attn Count {i}",
                    Field = $"attnCounts.attncount{i}",
                    Group = "Attendance Counts",
                    HozAlign = "center",
                    Editor = "number"
                });
            }

            // Add attendance allowance columns
            for (int i = 1; i <= 20; i++)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = $"Attn Allow {i}",
                    Field = $"attnAllows.attnallow{i}",
                    Group = "Attendance Allowances",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add attendance allowance additions columns
            for (int i = 1; i <= 10; i++)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = $"Attn Allow Add {i}",
                    Field = $"attnAllowAdditions.attnallowadd{i}",
                    Group = "Attendance Allowance Additions",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add attendance allowance deductions columns
            for (int i = 1; i <= 10; i++)
            {
                columns.Add(new ColumnDefinition
                {
                    Title = $"Attn Allow Ded {i}",
                    Field = $"attnAllowDeductions.attnallowded{i}",
                    Group = "Attendance Allowance Deductions",
                    HozAlign = "right",
                    Formatter = "money",
                    Editor = "number"
                });
            }

            // Add standard columns
            columns.AddRange(new[]
            {
                new ColumnDefinition { Title = "Present", Field = "attendance.present", Group = "Attendance", HozAlign = "center" },
                new ColumnDefinition { Title = "Absent", Field = "attendance.absent", Group = "Attendance", HozAlign = "center" },
                new ColumnDefinition { Title = "Late", Field = "attendance.late", Group = "Attendance", HozAlign = "center", Editor = "number" },
                new ColumnDefinition { Title = "Total OT Hours", Field = "totalOtHours", Group = "OT", HozAlign = "right", Formatter = "money", Editor = "number" },
                new ColumnDefinition { Title = "Total OT Amount", Field = "totalOTAmount", Group = "OT", HozAlign = "right", Formatter = "money", Editor = "number" },
                new ColumnDefinition { Title = "Attendance Bonus", Field = "attendanceBonus", Group = "Additions", HozAlign = "right", Formatter = "money", Editor = "number" },
                new ColumnDefinition { Title = "Loan", Field = "loan", Group = "Deductions", HozAlign = "right", Formatter = "money", Editor = "number" },
                new ColumnDefinition { Title = "Late Deduction", Field = "lateDeduction", Group = "Deductions", HozAlign = "right", Formatter = "money", Editor = "number" },
                new ColumnDefinition { Title = "Absent Deduction", Field = "absentDeduction", Group = "Deductions", HozAlign = "right", Formatter = "money", Editor = "number" },
                new ColumnDefinition { Title = "Total Additions", Field = "totalAdditions", Group = "Summary", HozAlign = "right", Formatter = "money" },
                new ColumnDefinition { Title = "Total Deductions", Field = "totalDeductions", Group = "Summary", HozAlign = "right", Formatter = "money" },
                new ColumnDefinition { Title = "Net Payable", Field = "netPayable", Group = "Summary", HozAlign = "right", Formatter = "money", CssClass = "net-payable-cell" }
            });

            return columns;
        }

        private object MapManualSalaryToDto(ManualSalary ms, IEnumerable<SalaryComponent> components)
        {
            // Get employee details from the database
            var employee = _unitOfWork.employeeRepository.GetByIdAsync(ms.EmpId, CancellationToken.None).Result;
            var employeeBank = _unitOfWork.employeeBankRepository.GetByConditionAsync(eb => eb.EmployeeId == ms.EmpId, CancellationToken.None).Result.FirstOrDefault();

            // Map earnings dynamically
            var earnings = new Dictionary<string, double?>();
            foreach (var component in components.Where(c => c.CType == ComponentType.Earning))
            {
                var value = GetPropertyValue(ms, component.ColumnName);
                earnings[component.ColumnName] = value;
            }

            // Map additions dynamically
            var additions = new Dictionary<string, double?>();
            foreach (var component in components.Where(c => c.CType == ComponentType.Addition))
            {
                var value = GetPropertyValue(ms, component.ColumnName);
                additions[component.ColumnName] = value;
            }

            // Map deductions dynamically
            var deductions = new Dictionary<string, double?>();
            foreach (var component in components.Where(c => c.CType == ComponentType.Deduction))
            {
                var value = GetPropertyValue(ms, component.ColumnName);
                deductions[component.ColumnName] = value;
            }

            // Map allowance additions dynamically
            var allowAdditions = new Dictionary<string, double?>();
            for (int i = 1; i <= 10; i++)
            {
                var propertyName = $"AllowAdd{i}";
                var value = GetPropertyValue(ms, propertyName);
                allowAdditions[propertyName.ToLower()] = value;
            }

            // Map allowance deductions dynamically
            var allowDeductions = new Dictionary<string, double?>();
            for (int i = 1; i <= 10; i++)
            {
                var propertyName = $"AllowDed{i}";
                var value = GetPropertyValue(ms, propertyName);
                allowDeductions[propertyName.ToLower()] = value;
            }

            // Map attendance count fields dynamically
            var attnCounts = new Dictionary<string, double?>();
            for (int i = 1; i <= 20; i++)
            {
                var propertyName = $"AttnCount{i}";
                var value = GetPropertyValue(ms, propertyName);
                attnCounts[propertyName.ToLower()] = value;
            }

            // Map attendance allowance fields dynamically
            var attnAllows = new Dictionary<string, double?>();
            for (int i = 1; i <= 20; i++)
            {
                var propertyName = $"AttnAllow{i}";
                var value = GetPropertyValue(ms, propertyName);
                attnAllows[propertyName.ToLower()] = value;
            }

            // Map attendance allowance additions dynamically
            var attnAllowAdditions = new Dictionary<string, double?>();
            for (int i = 1; i <= 10; i++)
            {
                var propertyName = $"AttnAllowAdd{i}";
                var value = GetPropertyValue(ms, propertyName);
                attnAllowAdditions[propertyName.ToLower()] = value;
            }

            // Map attendance allowance deductions dynamically
            var attnAllowDeductions = new Dictionary<string, double?>();
            for (int i = 1; i <= 10; i++)
            {
                var propertyName = $"AttnAllowDed{i}";
                var value = GetPropertyValue(ms, propertyName);
                attnAllowDeductions[propertyName.ToLower()] = value;
            }

            return new
            {
                ms.Id,
                employeeId = ms.EmpId,
                employeeCode = ms.EmployeeCode,
                fullName = $"{employee?.FirstName ?? ""} {employee?.LastName ?? ""}".Trim(),
                department = ms.Department?.DeptName ?? "",
                designation = ms.Designation?.DesigName ?? "",
                joiningDate = employee?.JoiningDate,
                accountNo = employeeBank?.AccNumber ?? "",
                earnings,
                additions,
                deductions,
                allowAdditions,
                allowDeductions,
                attnCounts,
                attnAllows,
                attnAllowAdditions,
                attnAllowDeductions,
                attendance = new
                {
                    present = ms.Present ?? 0,
                    absent = ms.Absent ?? 0,
                    late = ms.Late ?? 0
                },
                totalOtHours = ms.TotalOTHours ?? 0,
                totalOTAmount = ms.TotalOTAmount ?? 0,
                attendanceBonus = ms.AttendanceBonus ?? 0,
                loan = ms.Loan ?? 0,
                lateDeduction = ms.LateDeduction ?? 0,
                absentDeduction = ms.AbsentDeduction ?? 0,
                totalAdditions = ms.TotalAddition ?? 0,
                totalDeductions = ms.TotalDeduction ?? 0,
                netPayable = ms.NetPayable ?? 0
            };
        }
        private double? GetPropertyValue(ManualSalary ms, string propertyName)
        {
            var property = typeof(ManualSalary).GetProperty(
                propertyName,
                System.Reflection.BindingFlags.IgnoreCase |
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance
            );

            if (property != null)
            {
                var value = property.GetValue(ms);
                return value as double?;
            }

            return null;
        }

        private List<EditedField> getEditedFields(string employeeId, object currentData, object originalData)
        {
            var editedFields = new List<EditedField>();

            void findDifferences(object current, object original, string path = "")
            {
                if (current == null || original == null)
                {
                    if (current != original)
                    {
                        editedFields.Add(new EditedField
                        {
                            FieldName = path,
                            NewValue = current?.ToString()
                        });
                    }
                    return;
                }

                var currentType = current.GetType();
                var originalType = original.GetType();

                if (currentType.IsPrimitive || currentType == typeof(string) || currentType == typeof(decimal))
                {
                    if (!current.Equals(original))
                    {
                        editedFields.Add(new EditedField
                        {
                            FieldName = path,
                            NewValue = current.ToString()
                        });
                    }
                    return;
                }

                // Handle dictionaries
                if (current is System.Collections.IDictionary currentDict && original is System.Collections.IDictionary originalDict)
                {
                    foreach (DictionaryEntry entry in currentDict)
                    {
                        var key = entry.Key.ToString();
                        if (originalDict.Contains(key))
                        {
                            var originalValue = originalDict[key];
                            var currentValue = entry.Value;

                            if (!Equals(currentValue, originalValue))
                            {
                                var newPath = $"{path}.{key}";

                                // Special handling for allowance fields
                                if (path.StartsWith("allowAdditions"))
                                {
                                    editedFields.Add(new EditedField
                                    {
                                        FieldName = $"allowadd{key.Replace("allowadd", "")}",
                                        NewValue = currentValue?.ToString()
                                    });
                                }
                                else if (path.StartsWith("allowDeductions"))
                                {
                                    editedFields.Add(new EditedField
                                    {
                                        FieldName = $"allowded{key.Replace("allowded", "")}",
                                        NewValue = currentValue?.ToString()
                                    });
                                }
                                else if (path.StartsWith("attnCounts"))
                                {
                                    editedFields.Add(new EditedField
                                    {
                                        FieldName = $"attncount{key.Replace("attncount", "")}",
                                        NewValue = currentValue?.ToString()
                                    });
                                }
                                else if (path.StartsWith("attnAllows"))
                                {
                                    editedFields.Add(new EditedField
                                    {
                                        FieldName = $"attnallow{key.Replace("attnallow", "")}",
                                        NewValue = currentValue?.ToString()
                                    });
                                }
                                else if (path.StartsWith("attnAllowAdditions"))
                                {
                                    editedFields.Add(new EditedField
                                    {
                                        FieldName = $"attnallowadd{key.Replace("attnallowadd", "")}",
                                        NewValue = currentValue?.ToString()
                                    });
                                }
                                else if (path.StartsWith("attnAllowDeductions"))
                                {
                                    editedFields.Add(new EditedField
                                    {
                                        FieldName = $"attnallowded{key.Replace("attnallowded", "")}",
                                        NewValue = currentValue?.ToString()
                                    });
                                }
                                else
                                {
                                    findDifferences(currentValue, originalValue, newPath);
                                }
                            }
                        }
                    }
                    return;
                }

                // Handle objects
                var properties = currentType.GetProperties();
                foreach (var prop in properties)
                {
                    var newPath = string.IsNullOrEmpty(path) ? prop.Name : $"{path}.{prop.Name}";
                    var originalProp = originalType.GetProperty(prop.Name);

                    if (originalProp != null)
                    {
                        var currentValue = prop.GetValue(current);
                        var originalValue = originalProp.GetValue(original);

                        findDifferences(currentValue, originalValue, newPath);
                    }
                }
            }

            findDifferences(currentData, originalData);
            return editedFields;
        }
    }

    // Request models
    public class ProcessManualSalaryRequest
    {
        public List<string> EmployeeIds { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<EditedRowData> EditedRows { get; set; }
    }

    public class EditedRowData
    {
        public string EmployeeId { get; set; }
        public List<EditedField> EditedFields { get; set; }
    }

    public class EditedField
    {
        public string FieldName { get; set; }
        public string NewValue { get; set; }
    }

    public class ColumnDefinition
    {
        public string Title { get; set; }
        public string Field { get; set; }
        public string Group { get; set; }
        public string HozAlign { get; set; } = "left"; // Default to left alignment
        public string Formatter { get; set; } // For formatting like "money"
        public string Editor { get; set; } // For editor type like "number"
        public string CssClass { get; set; } // For CSS styling
    }
}