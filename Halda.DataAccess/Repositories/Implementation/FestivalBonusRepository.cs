using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Process;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class FestivalBonusRepository : IFestivalBonusRepository
    {
        private readonly HaldaDbContext _dbContext;

        public FestivalBonusRepository(HaldaDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<CommonDataTypeDto>> GetBonusTypesByCompanyAsync(string companyId)
        {
            return await _dbContext.VariableData
                .Where(x => x.CompanyId == companyId && x.Type == "Bonus")
                .OrderBy(x => x.Order)
                .Select(x => new CommonDataTypeDto
                {
                    Id = x.Id,
                    Text = x.Value
                })
                .ToListAsync();
        }

        public async Task<bool> CheckBonusTypeExistsAsync(string companyId, string bonusTypeName)
        {
            return await _dbContext.VariableData
                .AnyAsync(x => x.CompanyId == companyId
                    && x.Type == "Bonus"
                    && x.Value.ToLower() == bonusTypeName.ToLower());
        }

        public async Task<int> GetMaxOrderByTypeAsync(string companyId, string type)
        {
            var maxOrder = await _dbContext.VariableData
                .Where(x => x.CompanyId == companyId && x.Type == type)
                .MaxAsync(x => (int?)x.Order);

            return maxOrder ?? 0;
        }

        public async Task AddAsync(VariableData variableData)
        {
            await _dbContext.VariableData.AddAsync(variableData);
        }

        public async Task<(bool success, int processedCount, string message)> ProcessFestivalBonusAsync(
     string companyId,
     List<string> employeeIds,
     string bonusTypeId,
     DateTime bonusDate,
     SalaryType salaryType,
     List<ServiceLengthRangeDto> serviceLengthRanges, decimal stamp)
        {
            try
            {
                var connection = _dbContext.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = "sp_process_festival_bonus";
                command.CommandType = CommandType.StoredProcedure;

                // Convert service length ranges to JSON
                var rangesJson = System.Text.Json.JsonSerializer.Serialize(serviceLengthRanges.Select(r => new
                {
                    min_months = r.MinServiceLength,
                    max_months = r.MaxServiceLength,
                    percentage = r.Percentage
                }));

                // Input parameters
                command.Parameters.Add(new NpgsqlParameter("p_company_id", NpgsqlDbType.Varchar) { Value = companyId });
                command.Parameters.Add(new NpgsqlParameter("p_employee_ids", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = employeeIds.ToArray() });
                command.Parameters.Add(new NpgsqlParameter("p_bonus_type_id", NpgsqlDbType.Varchar) { Value = bonusTypeId });
                command.Parameters.Add(new NpgsqlParameter("p_bonus_date", NpgsqlDbType.TimestampTz) { Value = DateTime.SpecifyKind(bonusDate, DateTimeKind.Utc) });
                command.Parameters.Add(new NpgsqlParameter("p_salary_type", NpgsqlDbType.Integer) { Value = (int)salaryType });
                command.Parameters.Add(new NpgsqlParameter("p_service_length_ranges", NpgsqlDbType.Jsonb) { Value = rangesJson });
                command.Parameters.Add(new NpgsqlParameter("p_stamp", NpgsqlDbType.Numeric) { Value = stamp });

                // Output parameters (INOUT)
                var successParam = new NpgsqlParameter("p_success", NpgsqlDbType.Boolean)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = false
                };
                command.Parameters.Add(successParam);

                var processedCountParam = new NpgsqlParameter("p_processed_count", NpgsqlDbType.Integer)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = 0
                };
                command.Parameters.Add(processedCountParam);

                var messageParam = new NpgsqlParameter("p_message", NpgsqlDbType.Text)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = string.Empty
                };
                command.Parameters.Add(messageParam);

                // Execute the stored procedure
                await command.ExecuteNonQueryAsync();

                // Get output values
                var success = (bool)successParam.Value;
                var processedCount = (int)processedCountParam.Value;
                var message = messageParam.Value?.ToString() ?? string.Empty;

                Console.WriteLine($"Stored procedure result - Success: {success}, Processed: {processedCount}, Message: {message}");

                await connection.CloseAsync();

                return (success, processedCount, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ProcessFestivalBonusAsync: {ex.ToString()}");
                return (false, 0, $"Error: {ex.Message}");
            }
        }

        //public async Task<List<FestivalBonusProcessDataDto>> GetFestivalBonusDataAsync(string companyId)
        //{
        //    return await _dbContext.FestivalBonusProcessDatas
        //        .Where(x => x.CompanyId == companyId && !x.IsDelete)
        //        .Include(x => x.Emp)
        //        .Include(x => x.VariableData)
        //        .Select(x => new FestivalBonusProcessDataDto
        //        {
        //            Id = x.Id,
        //            EmployeeName = x.Emp != null ? $"{x.Emp.FirstName} {x.Emp.LastName}".Trim() : "N/A",
        //            EmployeeCode = x.Emp != null ? x.Emp.EmployeeCode : "N/A",
        //            BonusType = x.VariableData != null ? x.VariableData.Value : "N/A",
        //            ServiceLength = x.ServiceLength ?? "N/A",
        //            ServiceLengthRange = x.ServiceLengthRange, // Added this line
        //            BonusDate = x.BonusDate,
        //            SalaryType = x.SalaryType.ToString(),
        //            Percentage = x.Percentage,
        //            FestivalBonusAmount = x.FestivalBonusAmount
        //        })
        //        .ToListAsync();
        //}

        public async Task<bool> DeleteFestivalBonusAsync(string id, string companyId)
        {
            try
            {
                var bonusRecord = await _dbContext.FestivalBonusProcessDatas
                    .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDelete);

                if (bonusRecord == null)
                {
                    return false;
                }

                bonusRecord.IsDelete = true;
                bonusRecord.DateUpdated = DateTime.UtcNow; // Optional: Track when the record was updated
                _dbContext.FestivalBonusProcessDatas.Update(bonusRecord);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteFestivalBonusAsync: {ex.ToString()}");
                throw;
            }
        }

        public async Task<List<FestivalBonusProcessDataDto>> GetFestivalBonusDataAsync(
    string companyId,
    FestivalBonusFilterDto filter)
        {
            var query = _dbContext.FestivalBonusProcessDatas
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .AsQueryable();

            // Apply date filters based on filter type
            if (filter.Year.HasValue)
            {
                if (filter.FilterType == "monthly" && filter.Month.HasValue)
                {
                    // Filter by specific month and year
                    query = query.Where(x => x.BonusDate.HasValue
                        && x.BonusDate.Value.Year == filter.Year.Value
                        && x.BonusDate.Value.Month == filter.Month.Value);
                }
                else if (filter.FilterType == "quarterly" && !string.IsNullOrEmpty(filter.Quarter))
                {
                    // Filter by quarter
                    var (startMonth, endMonth) = GetQuarterMonths(filter.Quarter);
                    query = query.Where(x => x.BonusDate.HasValue
                        && x.BonusDate.Value.Year == filter.Year.Value
                        && x.BonusDate.Value.Month >= startMonth
                        && x.BonusDate.Value.Month <= endMonth);
                }
                else if (filter.FilterType == "annually")
                {
                    // Filter by year only
                    query = query.Where(x => x.BonusDate.HasValue
                        && x.BonusDate.Value.Year == filter.Year.Value);
                }
            }

            return await query
                .Include(x => x.Emp)
                .Include(x => x.VariableData)
                .OrderByDescending(x => x.BonusDate)
                .Select(x => new FestivalBonusProcessDataDto
                {
                    Id = x.Id,
                    EmployeeName = x.Emp != null ? $"{x.Emp.FirstName} {x.Emp.LastName}".Trim() : "N/A",
                    EmployeeCode = x.Emp != null ? x.Emp.EmployeeCode : "N/A",
                    BonusType = x.VariableData != null ? x.VariableData.Value : "N/A",
                    ServiceLength = x.ServiceLength ?? "N/A",
                    ServiceLengthRange = x.ServiceLengthRange,
                    BonusDate = x.BonusDate,
                    SalaryType = x.SalaryType.ToString(),
                    Percentage = x.Percentage,
                    FestivalBonusAmount = x.FestivalBonusAmount,
                    Stamp = x.Stamp
                })
                .ToListAsync();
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
    }
}