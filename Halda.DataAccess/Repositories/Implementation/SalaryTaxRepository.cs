using Halda.Core.Models;
using Halda.Core.Models.Process;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryTaxRepository : ISalaryTaxRepository
    {
        private readonly HaldaDbContext _dbContext;

        public SalaryTaxRepository(HaldaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> SaveSalaryTaxConfigurationAsync(List<SalaryTaxConfiguration> configurations, CancellationToken cancellationToken = default)
        {
            try
            {
                if (configurations == null || !configurations.Any()) return false;

                var companyId = configurations.First().CompanyId;

                var existing = await _dbContext.SalaryTaxConfiguration
                    .AnyAsync(c => c.CompanyId == companyId && !c.IsDelete, cancellationToken);

                if (existing)
                    return await UpdateSalaryTaxConfigurationAsync(companyId, configurations, cancellationToken);

                await _dbContext.SalaryTaxConfiguration.AddRangeAsync(configurations, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> UpdateSalaryTaxConfigurationAsync(string companyId, List<SalaryTaxConfiguration> configurations, CancellationToken cancellationToken = default)
        {
            using var tx = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var existing = await _dbContext.SalaryTaxConfiguration
                    .Where(c => c.CompanyId == companyId && !c.IsDelete)
                    .ToListAsync(cancellationToken);

                if (existing.Any())
                {
                    foreach (var e in existing)
                    {
                        e.IsDelete = true;
                        e.DateUpdated = DateTime.UtcNow;
                    }
                    _dbContext.SalaryTaxConfiguration.UpdateRange(existing);
                }

                if (configurations?.Any() == true)
                {
                    foreach (var c in configurations)
                    {
                        c.Id = Guid.NewGuid().ToString();
                        c.DateAdded = DateTime.UtcNow;
                        c.IsDelete = false;
                    }
                    await _dbContext.SalaryTaxConfiguration.AddRangeAsync(configurations, cancellationToken);
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                return false;
            }
        }

        public async Task<List<SalaryTaxConfiguration>> GetSalaryTaxConfigurationsAsync(string companyId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _dbContext.SalaryTaxConfiguration
                    .Where(c => c.CompanyId == companyId && c.IsDelete == false)
                    .Include(c => c.Genders) // Include Gender data
                    .OrderBy(c => c.GenderId)
                    .ThenBy(c => c.FromAmount)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                return new List<SalaryTaxConfiguration>();
            }
        }

        public async Task<bool> HasExistingConfigurationAsync(string companyId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _dbContext.SalaryTaxConfiguration
                    .AnyAsync(c => c.CompanyId == companyId && c.IsDelete == false, cancellationToken);
            }
            catch (Exception)
            {
                return false;
            }
        }


        public async Task<List<VariableData>> GetGenderTypesAsync(string companyId, CancellationToken cancellationToken = default)
        {
            try
            {
                Console.WriteLine($"Querying genders for CompanyId: {companyId}");

                var result = await _dbContext.VariableData
                    .Where(v => v.CompanyId == companyId &&
                               v.Type == "Gender" &&
                               (v.IsDelete == false || v.IsDelete == null))  // Handle null values
                    .OrderBy(v => v.Order)  // Order by the Order column, not Value
                    .ToListAsync(cancellationToken);

                Console.WriteLine($"Found {result.Count} gender records");

                if (result.Count == 0)
                {
                    // Debug: Try without filters to see what's happening
                    var allRecords = await _dbContext.VariableData
                        .Where(v => v.Type == "Gender")
                        .Select(v => new { v.Id, v.Value, v.CompanyId, v.IsDelete })
                        .ToListAsync(cancellationToken);

                    Console.WriteLine($"All Gender records: {string.Join(", ", allRecords.Select(r => $"{r.Value} ({r.CompanyId}, IsDelete={r.IsDelete})"))}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetGenderTypesAsync: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return new List<VariableData>();
            }
        }

        public async Task<bool> ProcessSalaryTaxAsync(string companyId, List<string> employeeIds, string userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var connection = _dbContext.Database.GetDbConnection();
                await using var command = connection.CreateCommand();

                command.CommandText = "CALL sp_process_salary_tax(@p_company_id, @p_employee_ids, @p_user_id)";
                command.CommandType = System.Data.CommandType.Text;

                command.Parameters.Add(new NpgsqlParameter("@p_company_id", companyId));
                command.Parameters.Add(new NpgsqlParameter("@p_employee_ids", NpgsqlDbType.Array | NpgsqlDbType.Text)
                {
                    Value = employeeIds.ToArray()
                });
                command.Parameters.Add(new NpgsqlParameter("@p_user_id", userId));

                if (connection.State != System.Data.ConnectionState.Open)
                    await connection.OpenAsync(cancellationToken);

                await command.ExecuteNonQueryAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine($"Error in ProcessSalaryTaxAsync: {ex.Message}");
                return false;
            }
        }

        //    public async Task<List<EmployeeSalaryTaxDto>> GetEmployeeSalaryTaxDataAsync(
        //string companyId,
        //string filterType,
        //int? month,
        //string quarter,
        //int? year,
        //CancellationToken cancellationToken)
        //    {
        //        var query = _dbContext.EmployeeSalaryTax
        //            .Where(t => t.CompanyId == companyId && !t.IsDelete)
        //            .Include(t => t.Employee)
        //            .Include(t => t.SalaryTaxConfiguration)
        //            .AsQueryable();

        //        // Apply filters based on DateAdded
        //        if (year.HasValue)
        //        {
        //            query = query.Where(t => t.DateAdded.Value.Year == year.Value);
        //        }

        //        if (filterType == "monthly" && month.HasValue)
        //        {
        //            query = query.Where(t => t.DateAdded.Value.Month == month.Value);
        //        }
        //        else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter))
        //        {
        //            var (start, end) = quarter switch
        //            {
        //                "Q1" => (1, 3),
        //                "Q2" => (4, 6),
        //                "Q3" => (7, 9),
        //                "Q4" => (10, 12),
        //                _ => (1, 12)
        //            };
        //            query = query.Where(t => t.DateAdded.Value.Month >= start && t.DateAdded.Value.Month <= end);
        //        }

        //        var result = await query
        //            .OrderByDescending(t => t.DateAdded)
        //            .Select(t => new EmployeeSalaryTaxDto
        //            {
        //                Id = t.Id,
        //                EmployeeName = $"{t.Employee.FirstName} {t.Employee.LastName}".Trim(),
        //                EmployeeCode = t.Employee.EmployeeCode,
        //                SalaryType = t.SalaryTaxConfiguration.SalaryType.ToString(),
        //                SalaryTaxAmount = t.SalaryTaxAmount ?? 0,
        //                DateAdded = t.DateAdded ?? DateTime.UtcNow
        //            })
        //            .ToListAsync(cancellationToken);

        //        return result;
        //    }

        //    public async Task<List<EmployeeSalaryTaxDto>> GetEmployeeSalaryTaxDataAsync(
        //string companyId,
        //string filterType,
        //int? month,
        //string quarter,
        //int? year,
        //CancellationToken cancellationToken)
        //    {
        //        // 1. Build query
        //        var query = _dbContext.EmployeeSalaryTax
        //            .Where(t => t.CompanyId == companyId && !t.IsDelete)
        //            .Include(t => t.Employee)
        //            .Include(t => t.SalaryTaxConfiguration)
        //            .AsQueryable();

        //        // 2. Apply filters on DateAdded
        //        if (year.HasValue)
        //        {
        //            query = query.Where(t => t.DateAdded.HasValue && t.DateAdded.Value.Year == year.Value);
        //        }

        //        if (filterType == "monthly" && month.HasValue)
        //        {
        //            query = query.Where(t => t.DateAdded.HasValue && t.DateAdded.Value.Month == month.Value);
        //        }
        //        else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter))
        //        {
        //            var (start, end) = quarter switch
        //            {
        //                "Q1" => (1, 3),
        //                "Q2" => (4, 6),
        //                "Q3" => (7, 9),
        //                "Q4" => (10, 12),
        //                _ => (1, 12)
        //            };
        //            query = query.Where(t => t.DateAdded.HasValue &&
        //                                    t.DateAdded.Value.Month >= start &&
        //                                    t.DateAdded.Value.Month <= end);
        //        }

        //        // 3. Execute query → List
        //        var records = await query
        //            .OrderByDescending(t => t.DateAdded)
        //            .ToListAsync(cancellationToken); // Fixed: ToListAsync

        //        // 4. Load Gender lookup (ONE query)
        //        var genderTypes = await _dbContext.VariableData
        //            .Where(v => v.CompanyId == companyId
        //     && v.Type == "Gender"
        //     && v.IsDelete == false)   // or: !v.IsDelete.HasValue || !v.IsDelete.Value
        //            .ToDictionaryAsync(v => v.Id, v => v.Value, cancellationToken);

        //        // 5. Map to DTO
        //        var result = records.Select(t => new EmployeeSalaryTaxDto
        //        {
        //            Id = t.Id,
        //            EmployeeName = $"{t.Employee?.FirstName} {t.Employee?.LastName}".Trim(),
        //            EmployeeCode = t.Employee?.EmployeeCode ?? "—",
        //            SalaryType = t.SalaryTaxConfiguration?.SalaryType.ToString() ?? "—",
        //            SalaryTaxAmount = t.SalaryTaxAmount ?? 0,
        //            MonthlySalaryTaxAmount = t.MonthlySalaryTaxAmount ?? 0,
        //            InvestmentRebateAmount = t.InvestmentRebateAmount ?? 0,
        //            FinalTaxAmount = t.FinalTaxAmount ?? 0,
        //            DateAdded = t.DateAdded ?? DateTime.UtcNow,
        //            Gender = !string.IsNullOrEmpty(t.Employee?.Gender) &&
        //                     genderTypes.TryGetValue(t.Employee.Gender, out var genderName)
        //                     ? genderName
        //                     : "—"
        //        }).ToList();

        //        return result;
        //    }

        public async Task<List<EmployeeSalaryTaxDto>> GetEmployeeSalaryTaxDataAsync(
    string companyId,
    string filterType,
    int? month,
    string quarter,
    int? year,
    CancellationToken cancellationToken)
        {
            // 1. Build query
            var query = _dbContext.EmployeeSalaryTax
                .Where(t => t.CompanyId == companyId && !t.IsDelete)
                .Include(t => t.Employee)
                .Include(t => t.SalaryTaxConfiguration)
                .AsQueryable();

            // 2. Apply filters on DateAdded
            if (year.HasValue)
            {
                query = query.Where(t => t.DateAdded.HasValue && t.DateAdded.Value.Year == year.Value);
            }

            if (filterType == "monthly" && month.HasValue)
            {
                query = query.Where(t => t.DateAdded.HasValue && t.DateAdded.Value.Month == month.Value);
            }
            else if (filterType == "quarterly" && !string.IsNullOrEmpty(quarter))
            {
                var (start, end) = quarter switch
                {
                    "Q1" => (1, 3),
                    "Q2" => (4, 6),
                    "Q3" => (7, 9),
                    "Q4" => (10, 12),
                    _ => (1, 12)
                };
                query = query.Where(t => t.DateAdded.HasValue &&
                                        t.DateAdded.Value.Month >= start &&
                                        t.DateAdded.Value.Month <= end);
            }

            // 3. Execute query → List
            var records = await query
                .OrderByDescending(t => t.DateAdded)
                .ToListAsync(cancellationToken);

            // 4. Load Gender lookup (ONE query) - FIX: Remove IsDelete filter or handle it properly
            var genderTypes = await _dbContext.VariableData
                .Where(v => v.CompanyId == companyId && v.Type == "Gender")
                // Remove IsDelete filter since your database has NULL/empty values, not false
                .ToDictionaryAsync(v => v.Id, v => v.Value, cancellationToken);

            Console.WriteLine($"Loaded {genderTypes.Count} genders: {string.Join(", ", genderTypes.Select(g => $"{g.Key}={g.Value}"))}");

            // 5. Map to DTO
            var result = records.Select(t => {
                var genderValue = "—";

                if (!string.IsNullOrEmpty(t.Employee?.Gender))
                {
                    if (genderTypes.TryGetValue(t.Employee.Gender, out var genderName))
                    {
                        genderValue = genderName;
                    }
                    else
                    {
                        Console.WriteLine($"Gender ID '{t.Employee.Gender}' not found in lookup for employee {t.Employee.EmployeeCode}");
                    }
                }

                return new EmployeeSalaryTaxDto
                {
                    Id = t.Id,
                    EmployeeName = $"{t.Employee?.FirstName} {t.Employee?.LastName}".Trim(),
                    EmployeeCode = t.Employee?.EmployeeCode ?? "—",
                    SalaryType = t.SalaryTaxConfiguration?.SalaryType.ToString() ?? "—",
                    SalaryTaxAmount = t.SalaryTaxAmount ?? 0,
                    MonthlySalaryTaxAmount = t.MonthlySalaryTaxAmount ?? 0,
                    InvestmentRebateAmount = t.InvestmentRebateAmount ?? 0,
                    FinalTaxAmount = t.FinalTaxAmount ?? 0,
                    DateAdded = t.DateAdded ?? DateTime.UtcNow,
                    Gender = genderValue
                };
            }).ToList();

            Console.WriteLine($"Returning {result.Count} records with genders");
            return result;
        }

        public async Task<bool> DeleteEmployeeSalaryTaxAsync(string companyId, string id, CancellationToken cancellationToken)
        {
            var record = await _dbContext.EmployeeSalaryTax
                .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDelete, cancellationToken);

            if (record == null) return false;

            record.IsDelete = true;
            record.DateUpdated = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

       
    }
}