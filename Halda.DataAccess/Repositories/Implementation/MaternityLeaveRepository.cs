using Halda.Core.DTO;
using Halda.Core.DTO.Payroll;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Process;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class MaternityLeaveRepository : BaseRepository<MaternityLeave, string>, IMaternityLeaveRepository
    {
        public MaternityLeaveRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<MaternityLeaveSettings> GetSettingsAsync(string companyId)
        {
            var settings = await _dbContext.MaternityLeaveSettings
                .Where(s => s.CompanyId == companyId && !s.IsDelete)
                .Select(s => new MaternityLeaveSettings
                {
                    Id = s.Id,
                    CompanyId = s.CompanyId,
                    SalaryPeriodMonths = s.SalaryPeriodMonths,
                    SalaryType = s.SalaryType,
                    AllowedLeaveDays = s.AllowedLeaveDays,
                    MaternityProcessType = s.MaternityProcessType, // Add this line
                    CreatedByUserId = s.CreatedByUserId,
                    UpdateByUserId = s.UpdateByUserId,
                    IsDelete = s.IsDelete,
                    DateDeleted = s.DateDeleted,
                    DateAdded = s.DateAdded,
                    DateUpdated = s.DateUpdated
                })
                .FirstOrDefaultAsync();

            return settings ?? new MaternityLeaveSettings
            {
                CompanyId = companyId,
                SalaryPeriodMonths = 1,
                SalaryType = SalaryType.Gross,
                AllowedLeaveDays = 112,
                MaternityProcessType = MaternityProcessType.SingleProcess, // Default to SingleProcess
                DateAdded = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow
            };
        }
        public async Task SaveSettingsAsync(MaternityLeaveSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings), "Settings cannot be null");
            }

            if (string.IsNullOrEmpty(settings.CompanyId))
            {
                throw new ArgumentException("CompanyId cannot be null or empty", nameof(settings));
            }

            var existing = await _dbContext.MaternityLeaveSettings
                .FirstOrDefaultAsync(s => s.CompanyId == settings.CompanyId && s.IsDelete == false);

            if (existing == null)
            {
                var now = DateTime.UtcNow;
                settings.Id = Guid.NewGuid().ToString();
                settings.DateAdded = now;
                settings.DateUpdated = now;
                _dbContext.MaternityLeaveSettings.Add(settings);
            }
            else
            {
                existing.SalaryPeriodMonths = settings.SalaryPeriodMonths;
                existing.SalaryType = settings.SalaryType;
                existing.AllowedLeaveDays = settings.AllowedLeaveDays;
                existing.MaternityProcessType = settings.MaternityProcessType;
                existing.UpdateByUserId = settings.UpdateByUserId ?? existing.UpdateByUserId;
                existing.DateUpdated = DateTime.UtcNow;
                _dbContext.MaternityLeaveSettings.Update(existing);
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task ProcessMaternityLeaveAsync(
    string companyId,
    string employeeId,
    int processType,
    int salaryPeriod,
    SalaryType salaryType,
    int leaveDays,
    string dateRange,
    string payment,
    string paymentType,
    int maternityProcessType = 1,
    string eddDate = null)
        {
            try
            {
                Console.WriteLine($"=== ProcessMaternityLeaveAsync Called ===");
                Console.WriteLine($"Employee ID: {employeeId}");
                Console.WriteLine($"Leave Days: {leaveDays}");
                Console.WriteLine($"Date Range: {dateRange}");

                if (string.IsNullOrEmpty(employeeId))
                {
                    throw new ArgumentException("Employee ID is required");
                }

                if (processType != 0 && processType != 1 && processType != 2 && processType != 3)
                {
                    throw new ArgumentException("Invalid process type");
                }

                // Parse date range with better error handling
                string[] dates;
                if (string.IsNullOrEmpty(dateRange))
                {
                    throw new ArgumentException("Date range is required");
                }
                else if (dateRange.Contains(" to "))
                {
                    dates = dateRange.Split(" to ");
                }
                else if (dateRange.Contains(" - "))
                {
                    dates = dateRange.Split(" - ");
                }
                else
                {
                    throw new ArgumentException("Invalid date range format. Expected format: 'YYYY-MM-DD to YYYY-MM-DD' or 'YYYY-MM-DD - YYYY-MM-DD'");
                }

                // Validate that we have exactly two dates
                if (dates.Length != 2)
                {
                    throw new ArgumentException("Date range must contain exactly two dates");
                }

                // Try to parse the dates and ensure they're UTC
                if (!DateTime.TryParse(dates[0].Trim(), out DateTime startDate) ||
                    !DateTime.TryParse(dates[1].Trim(), out DateTime endDate))
                {
                    throw new ArgumentException("Invalid date format in date range");
                }

                // Convert dates to UTC
                startDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
                endDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);

                // Calculate ACTUAL leave days from the date range
                var actualLeaveDays = (endDate - startDate).Days + 1;

                Console.WriteLine($"Parsed Date Range: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
                Console.WriteLine($"Calculated Leave Days: {actualLeaveDays}");
                Console.WriteLine($"Provided Leave Days Parameter: {leaveDays}");

                // Use the calculated days, not the parameter (parameter might be wrong)
                if (leaveDays > 0 && leaveDays != actualLeaveDays)
                {
                    Console.WriteLine($"WARNING: Provided leaveDays ({leaveDays}) doesn't match calculated days ({actualLeaveDays}). Using calculated value.");
                }

                // Always use the calculated value
                leaveDays = actualLeaveDays;

                var settings = await GetSettingsAsync(companyId);
                var allowedLeaveDays = settings?.AllowedLeaveDays ?? 112;

                // IMPORTANT: Use actualLeaveDays for calculation, not settings allowedLeaveDays
                // The allowedLeaveDays is just a maximum limit
                if (actualLeaveDays > allowedLeaveDays)
                {
                    throw new ArgumentException($"Leave days ({actualLeaveDays}) cannot exceed maximum allowed days ({allowedLeaveDays})");
                }

                Console.WriteLine($"Max Allowed Days: {allowedLeaveDays}, Actual Leave Days: {actualLeaveDays}");

                // Update settings if provided (but don't override actual leave days)
                await SaveSettingsAsync(new MaternityLeaveSettings
                {
                    CompanyId = companyId,
                    SalaryPeriodMonths = salaryPeriod,
                    SalaryType = salaryType,
                    AllowedLeaveDays = allowedLeaveDays, // Keep the max allowed
                    MaternityProcessType = (MaternityProcessType)maternityProcessType,
                    UpdateByUserId = "system"
                });

                var maternityLeaveId = await _dbContext.Leaves
                    .Where(l => l.CompanyId == companyId && l.LeaveName == "Maternity Leave" && l.IsActive)
                    .Select(l => l.Id)
                    .FirstOrDefaultAsync();

                if (maternityLeaveId == null)
                {
                    throw new Exception("Maternity Leave type not found in the leaves table");
                }

                if (processType == 1)
                {
                    var existingRecord = await _dbContext.MaternityLeave
                        .FirstOrDefaultAsync(ml => ml.CompanyId == companyId && ml.EmployeeId == employeeId && !ml.IsDelete);
                    if (existingRecord != null)
                    {
                        _dbContext.MaternityLeave.Remove(existingRecord);
                        await _dbContext.SaveChangesAsync();
                    }
                }

                var now = DateTime.UtcNow;
                var maternityLeave = await _dbContext.MaternityLeave
                    .FirstOrDefaultAsync(ml => ml.CompanyId == companyId && ml.EmployeeId == employeeId && !ml.IsDelete);

                // Parse EDD Date if provided and convert to UTC
                DateTime? eddDateTime = null;
                if (!string.IsNullOrEmpty(eddDate) && DateTime.TryParse(eddDate, out DateTime parsedEddDate))
                {
                    eddDateTime = DateTime.SpecifyKind(parsedEddDate, DateTimeKind.Utc);
                }

                if (maternityLeave == null)
                {
                    maternityLeave = new MaternityLeave
                    {
                        Id = Guid.NewGuid().ToString(),
                        CompanyId = companyId,
                        EmployeeId = employeeId,
                        LeaveId = maternityLeaveId,
                        InputDate = now,
                        StartDate = startDate,
                        EndDate = endDate,
                        TotalDays = actualLeaveDays, // Use actual leave days
                        LeaveType = "Maternity",
                        IsApproved = true,
                        FirstPaymentStatus = payment == "Advance",
                        FinalPaymentStatus = payment == "Final",
                        NoPay = processType == 0,
                        SalaryPeriodMonths = salaryPeriod,
                        SalaryType = salaryType,
                        AllowedLeaveDays = allowedLeaveDays, // Store max allowed for reference
                        DateRange = dateRange,
                        PaymentType = paymentType,
                        MaternityProcessType = (MaternityProcessType)maternityProcessType,
                        EddDate = eddDateTime,
                        DateAdded = now,
                        DateUpdated = now
                    };
                    _dbContext.MaternityLeave.Add(maternityLeave);
                    Console.WriteLine($"Created new maternity leave record with {actualLeaveDays} days");
                }
                else
                {
                    maternityLeave.InputDate = now;
                    maternityLeave.StartDate = startDate;
                    maternityLeave.EndDate = endDate;
                    maternityLeave.TotalDays = actualLeaveDays; // Use actual leave days
                    maternityLeave.SalaryPeriodMonths = salaryPeriod;
                    maternityLeave.SalaryType = salaryType;
                    maternityLeave.AllowedLeaveDays = allowedLeaveDays; // Store max allowed for reference
                    maternityLeave.DateRange = dateRange;
                    maternityLeave.PaymentType = paymentType;
                    maternityLeave.MaternityProcessType = (MaternityProcessType)maternityProcessType;
                    maternityLeave.EddDate = eddDateTime;
                    maternityLeave.FirstPaymentStatus = payment == "Advance" ? true : maternityLeave.FirstPaymentStatus;
                    maternityLeave.FinalPaymentStatus = payment == "Final" ? true : maternityLeave.FinalPaymentStatus;
                    maternityLeave.NoPay = processType == 0;
                    maternityLeave.DateUpdated = now;
                    _dbContext.MaternityLeave.Update(maternityLeave);
                    Console.WriteLine($"Updated maternity leave record with {actualLeaveDays} days");
                }

                await _dbContext.SaveChangesAsync();

                // Convert EDD date to the proper format for PostgreSQL
                string eddDateParam = eddDateTime.HasValue ? eddDateTime.Value.ToString("yyyy-MM-dd") : null;

                Console.WriteLine($"Calling stored procedure with:");
                Console.WriteLine($"  Company ID: {companyId}");
                Console.WriteLine($"  Leave ID: {maternityLeave.LeaveId}");
                Console.WriteLine($"  Process Type: {processType}");
                Console.WriteLine($"  Maternity Process Type: {maternityProcessType}");
                Console.WriteLine($"  Payment Type: {paymentType}");
                Console.WriteLine($"  EDD Date: {eddDateParam}");
                Console.WriteLine($"  Actual Leave Days in DB: {actualLeaveDays}");

                // Call the stored procedure
                await _dbContext.Database.ExecuteSqlRawAsync(
                    "CALL hr_process_maternity_leave({0}, {1}, {2}, {3}, {4}, {5})",
                    companyId, maternityLeave.LeaveId, processType, maternityProcessType, paymentType, eddDateParam);

                Console.WriteLine("Stored procedure completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ProcessMaternityLeaveAsync: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<List<MaternityLeaveDTO>> GetMaternityLeaveListAsync(
        string companyId,
        string filterType,
        int? month,
        string quarter,
        int? year)
        {
            try
            {
                var query = _dbContext.MaternityLeave
                    .Where(ml => ml.CompanyId == companyId && !ml.IsDelete)
                    .Join(_dbContext.Employees,
                        ml => ml.EmployeeId,
                        emp => emp.Id,
                        (ml, emp) => new { MaternityLeave = ml, Employee = emp })
                    .GroupJoin(_dbContext.Designations,
                        x => x.MaternityLeave.DesignationId,
                        des => des.Id,
                        (x, des) => new { x.MaternityLeave, x.Employee, Designations = des })
                    .SelectMany(
                        x => x.Designations.DefaultIfEmpty(),
                        (x, des) => new MaternityLeaveDTO
                        {
                            EmployeeName = x.Employee.EmpFullName,
                            EmpCode = x.Employee.EmployeeCode,
                            DesignationName = des != null ? des.DesigName : "N/A",
                            StartDate = x.MaternityLeave.StartDate,
                            EndDate = x.MaternityLeave.EndDate,
                            TotalDays = x.MaternityLeave.TotalDays,
                            AllowedLeaveDays = x.MaternityLeave.AllowedLeaveDays,
                            SalaryPeriodMonths = x.MaternityLeave.SalaryPeriodMonths,
                            SalaryType = x.MaternityLeave.SalaryType,
                            FirstPaymentStatus = x.MaternityLeave.FirstPaymentStatus,
                            FinalPaymentStatus = x.MaternityLeave.FinalPaymentStatus,
                            PaymentType = x.MaternityLeave.PaymentType,
                            NoPay = x.MaternityLeave.NoPay,
                            IsApproved = x.MaternityLeave.IsApproved,
                            NetPayable = x.MaternityLeave.NetPayable,
                            FirstPayment = x.MaternityLeave.FirstPayment,
                            FinalPayment = x.MaternityLeave.FinalPayment,
                            TotalAmount = x.MaternityLeave.TotalAmount,
                            Remarks = x.MaternityLeave.Remarks
                        });

                if (filterType == "monthly" && month.HasValue && year.HasValue)
                {
                    query = query.Where(x => x.StartDate.Year == year.Value && x.StartDate.Month == month.Value);
                }
                else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter) && year.HasValue)
                {
                    var quarterMonths = quarter switch
                    {
                        "Q1" => new[] { 1, 2, 3 },
                        "Q2" => new[] { 4, 5, 6 },
                        "Q3" => new[] { 7, 8, 9 },
                        "Q4" => new[] { 10, 11, 12 },
                        _ => Array.Empty<int>()
                    };
                    query = query.Where(x => x.StartDate.Year == year.Value && quarterMonths.Contains(x.StartDate.Month));
                }
                else if (filterType == "annually" && year.HasValue)
                {
                    query = query.Where(x => x.StartDate.Year == year.Value);
                }

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetMaternityLeaveListAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<List<EmpLeaveAvailDto>> GetMaternityLeaveApplicationsAsync(string companyId)
        {
            try
            {
                // Get maternity leave type ID
                var maternityLeaveTypeId = await _dbContext.Leaves
                    .Where(l => l.CompanyId == companyId && l.LeaveName == "Maternity Leave" && l.IsActive)
                    .Select(l => l.Id)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(maternityLeaveTypeId))
                    return new List<EmpLeaveAvailDto>();

                var applications = await (from leave in _dbContext.EmpLeaveAvails
                                          join emp in _dbContext.Employees on leave.EmployeeId equals emp.Id
                                          join dept in _dbContext.Departments on emp.DepartmentId equals dept.Id into deptGroup
                                          from dept in deptGroup.DefaultIfEmpty()
                                          join desig in _dbContext.Designations on emp.DesignationId equals desig.Id into desigGroup
                                          from desig in desigGroup.DefaultIfEmpty()
                                          where leave.CompanyId == companyId
                                                && leave.LeaveTypeId == maternityLeaveTypeId
                                                && !leave.IsDelete
                                                && (leave.LeaveStatus == Core.Enums.Status.Pending ||
                                                    leave.LeaveStatus == Core.Enums.Status.Approved)
                                          select new EmpLeaveAvailDto
                                          {
                                              Id = leave.Id,
                                              EmployeeId = leave.EmployeeId,
                                              EmployeeCode = emp.EmployeeCode,
                                              EmployeeName = emp.EmpFullName ?? emp.FirstName + " " + emp.LastName, // Added fallback
                                              DepartmentName = dept != null ? dept.DeptName : "N/A",
                                              DesignationName = desig != null ? desig.DesigName : "N/A",
                                              InputDate = leave.InputDate,
                                              FromDate = leave.FromDate,
                                              ToDate = leave.ToDate,
                                              TotalDays = leave.TotalDays,
                                              LeaveStatus = leave.LeaveStatus,
                                              LeaveName = "Maternity Leave",
                                              PhotoPath = emp.PhotoPath,
                                              CompanyId = leave.CompanyId,
                                              Remarks = leave.Remarks
                                          }).ToListAsync();

                return applications;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetMaternityLeaveApplicationsAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<EmpLeaveAvailDto> GetMaternityLeaveApplicationDetailsAsync(string applicationId, string companyId)
        {
            try
            {
                var application = await (from leave in _dbContext.EmpLeaveAvails
                                         join emp in _dbContext.Employees on leave.EmployeeId equals emp.Id
                                         join dept in _dbContext.Departments on emp.DepartmentId equals dept.Id into deptGroup
                                         from dept in deptGroup.DefaultIfEmpty()
                                         join desig in _dbContext.Designations on emp.DesignationId equals desig.Id into desigGroup
                                         from desig in desigGroup.DefaultIfEmpty()
                                         where leave.Id == applicationId && leave.CompanyId == companyId && !leave.IsDelete
                                         select new EmpLeaveAvailDto
                                         {
                                             Id = leave.Id,
                                             EmployeeId = leave.EmployeeId,
                                             EmployeeCode = emp.EmployeeCode,
                                             EmployeeName = emp.EmpFullName ?? emp.FirstName + " " + emp.LastName, // Added fallback
                                             DepartmentName = dept != null ? dept.DeptName : "N/A",
                                             DesignationName = desig != null ? desig.DesigName : "N/A",
                                             InputDate = leave.InputDate,
                                             FromDate = leave.FromDate,
                                             ToDate = leave.ToDate,
                                             TotalDays = leave.TotalDays,
                                             LeaveStatus = leave.LeaveStatus,
                                             LeaveName = "Maternity Leave",
                                             PhotoPath = emp.PhotoPath,
                                             Remarks = leave.Remarks,
                                             CompanyId = leave.CompanyId
                                         }).FirstOrDefaultAsync();

                return application;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetMaternityLeaveApplicationDetailsAsync: {ex.Message}");
                throw;
            }
        }
    }
}