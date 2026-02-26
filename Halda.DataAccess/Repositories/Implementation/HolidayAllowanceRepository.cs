using Halda.Core.DTO;
using Halda.Core.Enums;
using Halda.Core.Models;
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
    public class HolidayAllowanceRepository : IHolidayAllowanceRepository
    {
        private readonly HaldaDbContext _dbContext;

        public HolidayAllowanceRepository(HaldaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<VariableData>> GetEmployeeTypesAsync(string companyId)
        {
            return await _dbContext.VariableData
                .Where(v => v.Type == "Employee Type" && v.CompanyId == companyId)
                .Select(v => new VariableData
                {
                    Id = v.Id,
                    Value = v.Value
                })
                .ToListAsync();
        }


        public async Task<bool> SaveHolidayAllowanceConfigAsync(List<HolidayAllowanceSetup> configurations)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var companyId = configurations.FirstOrDefault()?.CompanyId;
                if (!string.IsNullOrEmpty(companyId))
                {
                    // Soft delete existing configurations
                    var existingConfigs = await _dbContext.HolidayAllowanceSetups
                        .Where(h => h.CompanyId == companyId && h.IsDelete == false)
                        .ToListAsync();

                    foreach (var config in existingConfigs)
                    {
                        config.IsDelete = true;
                    }

                    await _dbContext.SaveChangesAsync();
                }

                // Add new configurations (stamp is already set in each configuration)
                await _dbContext.HolidayAllowanceSetups.AddRangeAsync(configurations);
                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error saving holiday allowance config: {ex.Message}");
                return false;
            }
        }

        public async Task DeleteExistingConfigurationsAsync(string companyId)
        {
            // Change this to soft delete
            var existingConfigs = await _dbContext.HolidayAllowanceSetups
                .Where(h => h.CompanyId == companyId && h.IsDelete == false)
                .ToListAsync();

            if (existingConfigs.Any())
            {
                foreach (var config in existingConfigs)
                {
                    config.IsDelete = true;
                }
                await _dbContext.SaveChangesAsync();
            }
        }

        // Update all Get methods to filter by IsDelete = false
        public async Task<List<HolidayAllowanceSetup>> GetExistingConfigurationsAsync(string companyId)
        {
            return await _dbContext.HolidayAllowanceSetups
                .Where(h => h.CompanyId == companyId && h.IsDelete == false)
                .ToListAsync();
        }

        public async Task<List<HolidayAllowanceSetup>> GetHolidayAllowanceConfigAsync(string companyId)
        {
            return await _dbContext.HolidayAllowanceSetups
                .Where(h => h.CompanyId == companyId && h.IsDelete == false)
                .OrderBy(h => h.HolidayAllowanceType)
                .ThenBy(h => h.EmployeeTypeId)
                .ThenBy(h => h.MinSalary)
                .ToListAsync();
        }

        public async Task<List<HolidayAllowanceSetup>> GetHolidayAllowanceConfigByEmployeeTypeAsync(string employeeTypeId, string companyId)
        {
            return await _dbContext.HolidayAllowanceSetups
                .Where(h => h.CompanyId == companyId && h.EmployeeTypeId == employeeTypeId && h.IsDelete == false)
                .OrderBy(h => h.HolidayAllowanceType)
                .ThenBy(h => h.MinSalary)
                .ToListAsync();
        }
        public async Task<decimal> GetEmployeeGrossSalaryAsync(string employeeId)
        {
            try
            {
                var salary = await _dbContext.Emp_Sals
                    .Where(e => e.EmployeeId == employeeId && e.IsActive == true)
                    .FirstOrDefaultAsync();

                if (salary == null) return 0;

                // Calculate gross salary (Base + all earnings)
                decimal gross = (decimal)salary.Base;

                // Add all earnings (earn1 to earn25)
                gross += (decimal)salary.earn1;
                gross += (decimal)salary.earn2;
                gross += (decimal)salary.earn3;
                gross += (decimal)salary.earn4;
                gross += (decimal)salary.earn5;
                gross += (decimal)salary.earn6;
                gross += (decimal)salary.earn7;
                gross += (decimal)salary.earn8;
                gross += (decimal)salary.earn9;
                gross += (decimal)salary.earn10;
                gross += (decimal)salary.earn11;
                gross += (decimal)salary.earn12;
                gross += (decimal)salary.earn13;
                gross += (decimal)salary.earn14;
                gross += (decimal)salary.earn15;
                gross += (decimal)salary.earn16;
                gross += (decimal)salary.earn17;
                gross += (decimal)salary.earn18;
                gross += (decimal)salary.earn19;
                gross += (decimal)salary.earn20;
                gross += (decimal)salary.earn21;
                gross += (decimal)salary.earn22;
                gross += (decimal)salary.earn23;
                gross += (decimal)salary.earn24;
                gross += (decimal)salary.earn25;

                return gross;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting gross salary for employee {employeeId}: {ex.Message}");
                return 0;
            }
        }

        public async Task<decimal> GetEmployeeBasicSalaryAsync(string employeeId)
        {
            try
            {
                var salary = await _dbContext.Emp_Sals
                    .Where(e => e.EmployeeId == employeeId && e.IsActive == true)
                    .FirstOrDefaultAsync();

                return salary != null ? (decimal)salary.Base : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting basic salary for employee {employeeId}: {ex.Message}");
                return 0;
            }
        }

        public async Task<bool> ProcessHolidayAllowanceAsync(List<string> employeeIds, string companyId, string userId, bool withSalary, string period, List<HolidayTypeConfigDto> configurations)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var currentMonth = DateTime.Now.Month.ToString();
                var currentYear = DateTime.Now.Year.ToString();
                int serialCounter = 1;

                foreach (var employeeId in employeeIds)
                {
                    // Get employee details
                    var employee = await _dbContext.Employees
                        .Where(e => e.Id == employeeId && e.CompanyId == companyId)
                        .FirstOrDefaultAsync();

                    if (employee == null) continue;

                    // Get employee type
                    var employeeTypeId = employee.EmployeeType;

                    if (string.IsNullOrEmpty(employeeTypeId)) continue;

                    // Get ALL holiday allowance configurations for this employee type
                    var holidayConfigs = await GetHolidayAllowanceConfigByEmployeeTypeAsync(employeeTypeId, companyId);

                    if (!holidayConfigs.Any()) continue;

                    // Find the CORRECT configuration based on employee's salary
                    HolidayAllowanceSetup? matchingConfig = null;
                    decimal? allowanceAmount = 0;

                    if (withSalary)
                    {
                        // Get employee's salary based on the configuration type
                        foreach (var config in holidayConfigs)
                        {
                            if (config.HolidayAllowanceType == HolidayAllowanceType.Balance)
                            {
                                // For Balance type, we need to find the matching salary range
                                if (config.SalaryType.HasValue &&
                                    config.MinSalary.HasValue &&
                                    config.MaxSalary.HasValue &&
                                    config.Percentage.HasValue)
                                {
                                    decimal salaryAmount = 0;

                                    if (config.SalaryType.Value == SalaryType.Gross)
                                    {
                                        salaryAmount = await GetEmployeeGrossSalaryAsync(employeeId);
                                    }
                                    else if (config.SalaryType.Value == SalaryType.Basic)
                                    {
                                        salaryAmount = await GetEmployeeBasicSalaryAsync(employeeId);
                                    }

                                    // Check if employee's salary falls within this range
                                    if (salaryAmount >= config.MinSalary.Value && salaryAmount <= config.MaxSalary.Value)
                                    {
                                        matchingConfig = config;
                                        allowanceAmount = salaryAmount * (config.Percentage.Value / 100);
                                        break; // Found the matching range, exit loop
                                    }
                                }
                            }
                            else if (config.HolidayAllowanceType == HolidayAllowanceType.Daily || config.HolidayAllowanceType == HolidayAllowanceType.Hourly)
                            {
                                // For Daily and Hourly types, use the first matching configuration
                                matchingConfig = config;
                                allowanceAmount = config.Rate ?? 0;
                                break; // Use the first Daily/Hourly configuration
                            }
                        }
                    }
                    else
                    {
                        // Without salary - use the first configuration
                        matchingConfig = holidayConfigs.First();
                        allowanceAmount = matchingConfig.Rate ?? 0;
                    }

                    // If no matching configuration found, skip this employee
                    if (matchingConfig == null)
                    {
                        Console.WriteLine($"No matching holiday allowance configuration found for employee {employeeId}");
                        continue;
                    }

                    // Calculate total days and hours based on holiday type
                    string totalDays = "0";
                    string totalHours = "0";

                    if (matchingConfig.HolidayAllowanceType == HolidayAllowanceType.Daily)
                    {
                        totalDays = "1";
                    }
                    else if (matchingConfig.HolidayAllowanceType == HolidayAllowanceType.Hourly)
                    {
                        totalHours = "8";
                    }
                    // For Balance type, keep default values "0" for both

                    // Save ONLY ONE RECORD to EmployeeHolidayAllowance table
                    var employeeHolidayAllowance = new EmployeeHolidayAllowance
                    {
                        EmployeeId = employeeId,
                        HolidaySetupId = matchingConfig.Id,
                        HolidayAllowanceAmount = allowanceAmount ?? 0,
                        Month = currentMonth,
                        Year = currentYear,
                        TotalDays = totalDays,
                        TotalHours = totalHours,
                        Serial = serialCounter++,
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    await _dbContext.EmployeeHolidayAllowances.AddAsync(employeeHolidayAllowance);
                }

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Failed to process holiday allowance: " + ex.Message, ex);
            }
        }



        //public async Task<bool> ProcessHolidayAllowanceWithSpAsync(List<string> employeeIds, string companyId, string userId)
        //{
        //    try
        //    {
        //        // Convert employee IDs to a comma-separated string with proper formatting
        //        var employeeIdsString = string.Join(",", employeeIds.Select(id => $"{id}"));

        //        // Log the parameters for debugging
        //        Console.WriteLine($"Calling stored procedure with:");
        //        Console.WriteLine($"Employee IDs: {employeeIdsString}");
        //        Console.WriteLine($"Company ID: {companyId}");
        //        Console.WriteLine($"User ID: {userId}");

        //        // Call the stored procedure using parameterized query
        //        var result = await _dbContext.Database.ExecuteSqlRawAsync(
        //            "CALL process_holiday_allowance({0}, {1}, {2})",
        //            employeeIdsString, companyId, userId
        //        );

        //        Console.WriteLine($"Stored procedure executed successfully. Rows affected: {result}");
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the detailed error
        //        Console.WriteLine($"Error in ProcessHolidayAllowanceWithSpAsync:");
        //        Console.WriteLine($"Message: {ex.Message}");
        //        Console.WriteLine($"Stack Trace: {ex.StackTrace}");

        //        if (ex.InnerException != null)
        //        {
        //            Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
        //        }

        //        throw new Exception($"Failed to process holiday allowance with stored procedure: {ex.Message}", ex);
        //    }
        //}

        //public async Task<bool> ProcessHolidayAllowanceWithSpAsync(List<string> employeeIds, string companyId, string userId)
        //{
        //    try
        //    {
        //        // Convert employee IDs to a comma-separated string with proper formatting
        //        var employeeIdsString = string.Join(",", employeeIds.Select(id => $"{id}"));

        //        // Log the parameters for debugging
        //        Console.WriteLine($"Calling stored procedure with:");
        //        Console.WriteLine($"Employee IDs: {employeeIdsString}");
        //        Console.WriteLine($"Company ID: {companyId}");
        //        Console.WriteLine($"User ID: {userId}");

        //        // Get count before calling stored procedure
        //        var countBefore = await _dbContext.EmployeeHolidayAllowances
        //            .CountAsync(e => e.CompanyId == companyId);

        //        // Call the stored procedure using parameterized query
        //        var result = await _dbContext.Database.ExecuteSqlRawAsync(
        //            "CALL process_holiday_allowance({0}, {1}, {2})",
        //            employeeIdsString, companyId, userId
        //        );

        //        Console.WriteLine($"Stored procedure executed. Rows affected: {result}");

        //        // Get count after calling stored procedure
        //        var countAfter = await _dbContext.EmployeeHolidayAllowances
        //            .CountAsync(e => e.CompanyId == companyId);

        //        var recordsCreated = countAfter - countBefore;
        //        Console.WriteLine($"Records created: {recordsCreated}");

        //        // Check if any records were actually inserted
        //        if (recordsCreated == 0)
        //        {
        //            throw new Exception("No holiday allowance records were created. Employees may not have the required holiday/weekend records in the specified period, or no matching configuration was found.");
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the detailed error
        //        Console.WriteLine($"Error in ProcessHolidayAllowanceWithSpAsync:");
        //        Console.WriteLine($"Message: {ex.Message}");
        //        Console.WriteLine($"Stack Trace: {ex.StackTrace}");

        //        if (ex.InnerException != null)
        //        {
        //            Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
        //        }

        //        throw new Exception($"Failed to process holiday allowance: {ex.Message}", ex);
        //    }
        //}

        //public async Task<(bool success, string message)> ProcessHolidayAllowanceWithSpAsync(List<string> employeeIds, string companyId, string userId)
        //{
        //    try
        //    {
        //        // Convert employee IDs to a comma-separated string with proper formatting
        //        var employeeIdsString = string.Join(",", employeeIds.Select(id => $"{id}"));

        //        // Log the parameters for debugging
        //        Console.WriteLine($"Calling stored procedure with:");
        //        Console.WriteLine($"Employee IDs: {employeeIdsString}");
        //        Console.WriteLine($"Company ID: {companyId}");
        //        Console.WriteLine($"User ID: {userId}");

        //        // Get count before calling stored procedure
        //        var countBefore = await _dbContext.EmployeeHolidayAllowances
        //            .CountAsync(e => e.CompanyId == companyId);

        //        // Call the stored procedure using parameterized query
        //        var result = await _dbContext.Database.ExecuteSqlRawAsync(
        //            "CALL process_holiday_allowance({0}, {1}, {2})",
        //            employeeIdsString, companyId, userId
        //        );

        //        Console.WriteLine($"Stored procedure executed. Rows affected: {result}");

        //        // Get count after calling stored procedure
        //        var countAfter = await _dbContext.EmployeeHolidayAllowances
        //            .CountAsync(e => e.CompanyId == companyId);

        //        var recordsCreated = countAfter - countBefore;
        //        Console.WriteLine($"Records created: {recordsCreated}");

        //        // Check if any records were actually inserted
        //        if (recordsCreated == 0)
        //        {
        //            return (false, "Warning: No holiday allowance records were created. Employees may not have the required holiday/weekend records in the specified period, or no matching configuration was found.");
        //        }

        //        return (true, "Holiday allowance processed successfully!");
        //    }
        //    catch (Exception ex)
        //    {
        //        // Check if it's the "no records" warning from stored procedure
        //        if (ex.Message.Contains("No holiday allowance records were created"))
        //        {
        //            return (false, ex.Message);
        //        }

        //        // Log the detailed error for actual errors
        //        Console.WriteLine($"Error in ProcessHolidayAllowanceWithSpAsync:");
        //        Console.WriteLine($"Message: {ex.Message}");
        //        Console.WriteLine($"Stack Trace: {ex.StackTrace}");

        //        if (ex.InnerException != null)
        //        {
        //            Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
        //        }

        //        return (false, $"Failed to process holiday allowance: {ex.Message}");
        //    }
        //}

        public async Task<(bool success, string message)> ProcessHolidayAllowanceWithSpAsync(List<string> employeeIds, string companyId, string userId)
        {
            try
            {
                // Convert employee IDs to a comma-separated string with proper formatting
                var employeeIdsString = string.Join(",", employeeIds.Select(id => $"{id}"));

                // Get count before calling stored procedure
                var countBefore = await _dbContext.EmployeeHolidayAllowances
                    .CountAsync(e => e.CompanyId == companyId);

                // Call the stored procedure using parameterized query
                var result = await _dbContext.Database.ExecuteSqlRawAsync(
                    "CALL process_holiday_allowance({0}, {1}, {2})",
                    employeeIdsString, companyId, userId
                );

                // Get count after calling stored procedure
                var countAfter = await _dbContext.EmployeeHolidayAllowances
                    .CountAsync(e => e.CompanyId == companyId);

                var recordsCreated = countAfter - countBefore;

                // Check if any records were actually inserted
                if (recordsCreated == 0)
                {
                    // Get employee details with EmployeeCode for better error message
                    var employeeDetails = await _dbContext.Employees
                        .Where(e => employeeIds.Contains(e.Id) && e.CompanyId == companyId)
                        .Select(e => new {
                            e.Id,
                            e.EmployeeCode,
                            Name = e.FirstName + " " + e.LastName
                        })
                        .ToListAsync();

                    // Create a list of employee display names with EmployeeCode
                    var employeeList = new List<string>();
                    foreach (var emp in employeeDetails)
                    {
                        if (!string.IsNullOrEmpty(emp.EmployeeCode))
                        {
                            employeeList.Add($"{emp.Name} (Emp Code: {emp.EmployeeCode})");
                        }
                        else
                        {
                            employeeList.Add($"{emp.Name} (No Employee Code)");
                        }
                    }

                    // If no employees found in the database, use the original IDs
                    if (!employeeList.Any())
                    {
                        employeeList = employeeIds.Select(id => $"Employee ID: {id}").ToList();
                    }

                    var employeeListString = string.Join(", ", employeeList);

                    return (false, $"Warning: No holiday allowance records were created for the selected employees: {employeeListString}. Employees may not have the required holiday/weekend records in the specified period, or no matching configuration was found.");
                }

                return (true, "Holiday allowance processed successfully!");
            }
            catch (Exception ex)
            {
                // Check if it's the "no records" warning from stored procedure
                if (ex.Message.Contains("No holiday allowance records were created"))
                {
                    // Get employee details with EmployeeCode for better error message
                    var employeeDetails = await _dbContext.Employees
                        .Where(e => employeeIds.Contains(e.Id) && e.CompanyId == companyId)
                        .Select(e => new {
                            e.Id,
                            e.EmployeeCode,
                            Name = e.FirstName + " " + e.LastName
                        })
                        .ToListAsync();

                    // Create a list of employee display names with EmployeeCode
                    var employeeList = new List<string>();
                    foreach (var emp in employeeDetails)
                    {
                        if (!string.IsNullOrEmpty(emp.EmployeeCode))
                        {
                            employeeList.Add($"{emp.Name} (Emp Code: {emp.EmployeeCode})");
                        }
                        else
                        {
                            employeeList.Add($"{emp.Name} (No Employee Code)");
                        }
                    }

                    // If no employees found in the database, use the original IDs
                    if (!employeeList.Any())
                    {
                        employeeList = employeeIds.Select(id => $"Employee ID: {id}").ToList();
                    }

                    var employeeListString = string.Join(", ", employeeList);

                    return (false, $"Warning: No holiday allowance records were created for the selected employees: {employeeListString}. Employees may not have the required holiday/weekend records in the specified period, or no matching configuration was found.");
                }

                return (false, $"Failed to process holiday allowance: {ex.Message}");
            }
        }

        public async Task<List<EmployeeHolidayAllowanceDto>> GetEmployeeHolidayAllowancesAsync(string companyId, HolidayAllowanceFilterDto filter = null)
        {
            try
            {
                var query = _dbContext.EmployeeHolidayAllowances
                    .Where(eha => eha.CompanyId == companyId && eha.IsDelete == false)
                    .Join(_dbContext.Employees,
                        eha => eha.EmployeeId,
                        emp => emp.Id,
                        (eha, emp) => new { eha, emp })
                    .GroupJoin(_dbContext.VariableData,
                        x => x.emp.EmployeeType,
                        vd => vd.Id,
                        (x, vd) => new { x.eha, x.emp, vd })
                    .SelectMany(x => x.vd.DefaultIfEmpty(),
                        (x, vd) => new EmployeeHolidayAllowanceDto
                        {
                            Id = x.eha.Id,
                            EmployeeId = x.eha.EmployeeId,
                            EmployeeName = x.emp.FirstName + " " + x.emp.LastName,
                            EmployeeCode = x.emp.EmployeeCode,
                            EmployeeType = vd != null ? vd.Value : "N/A",
                            HolidayAllowanceAmount = x.eha.HolidayAllowanceAmount ?? 0,
                            TotalDays = x.eha.TotalDays,
                            TotalHours = x.eha.TotalHours,
                            Month = x.eha.Month,
                            Year = x.eha.Year,
                            HolidayType = x.eha.HolidaySetup != null ? x.eha.HolidaySetup.HolidayAllowanceType.ToString() : "N/A",
                            DayType = x.eha.HolidaySetup != null ? x.eha.HolidaySetup.HolidayAllowanceDay.ToString() : "N/A"
                        });

                // Fetch data to client side to handle int.Parse
                var results = await query.ToListAsync();

                // Apply filters client-side
                if (filter != null && filter.Year.HasValue)
                {
                    if (filter.FilterType == "monthly" && filter.Month.HasValue)
                    {
                        results = results.Where(x => int.Parse(x.Year) == filter.Year.Value && int.Parse(x.Month) == filter.Month.Value).ToList();
                    }
                    else if (filter.FilterType == "quarterly" && !string.IsNullOrEmpty(filter.Quarter))
                    {
                        var (startMonth, endMonth) = GetQuarterMonths(filter.Quarter);
                        results = results.Where(x => int.Parse(x.Year) == filter.Year.Value && int.Parse(x.Month) >= startMonth && int.Parse(x.Month) <= endMonth).ToList();
                    }
                    else if (filter.FilterType == "annually")
                    {
                        results = results.Where(x => int.Parse(x.Year) == filter.Year.Value).ToList();
                    }
                }

                return results
                    .OrderByDescending(x => int.Parse(x.Year))
                    .ThenByDescending(x => int.Parse(x.Month))
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching EmployeeHolidayAllowances: {ex.Message}");
                throw;
            }
        }

        private (int startMonth, int endMonth) GetQuarterMonths(string quarter)
        {
            return quarter switch
            {
                "Q1" => (1, 3),   // January - March
                "Q2" => (4, 6),   // April - June
                "Q3" => (7, 9),   // July - September
                "Q4" => (10, 12), // October - December
                _ => (1, 12)      // Default to full year
            };
        }

        public async Task<bool> SoftDeleteEmployeeHolidayAllowanceAsync(string id, string companyId)
        {
            try
            {
                var record = await _dbContext.EmployeeHolidayAllowances
                    .FirstOrDefaultAsync(eha => eha.Id == id && eha.CompanyId == companyId && eha.IsDelete == false);

                if (record == null)
                {
                    return false;
                }

                record.IsDelete = true;
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error soft deleting EmployeeHolidayAllowance: {ex.Message}");
                throw;
            }
        }
    }
}