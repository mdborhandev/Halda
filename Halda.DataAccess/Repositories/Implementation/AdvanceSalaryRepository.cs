using Halda.Core.Models.Payroll;
using Halda.Core.Models.Process;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories
{
    public class AdvanceSalaryRepository : BaseRepository<AdvanceSalary, string>, IAdvanceSalaryRepository
    {
        public AdvanceSalaryRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<AdvanceSalarySetting?> GetSettingAsync(string companyId)
            => await _dbContext.Set<AdvanceSalarySetting>()
                .FirstOrDefaultAsync(x => x.CompanyId == companyId);

        public async Task SaveSettingAsync(AdvanceSalarySetting setting)
        {
            var existingSetting = await _dbContext.Set<AdvanceSalarySetting>()
                .FirstOrDefaultAsync(x => x.CompanyId == setting.CompanyId);

            if (existingSetting != null)
            {
                existingSetting.AdvanceType = setting.AdvanceType;
                existingSetting.AdvanceBasis = setting.AdvanceBasis;
                existingSetting.Percentage = setting.Percentage;
                existingSetting.FixedAmount = setting.FixedAmount;
                existingSetting.DateUpdated = DateTime.UtcNow;
                existingSetting.UpdateByUserId = setting.UpdateByUserId;
            }
            else
            {
                setting.Id = Guid.NewGuid().ToString();
                setting.DateAdded = DateTime.UtcNow;
                _dbContext.Add(setting);
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteSettingAsync(string id)
        {
            var setting = await _dbContext.Set<AdvanceSalarySetting>().FindAsync(id);
            if (setting != null)
            {
                _dbContext.Remove(setting);
                await _dbContext.SaveChangesAsync();
            }
        }

        // In AdvanceSalaryRepository.cs
        public async Task GenerateAdvanceSalaryForEmployeesAsync(
            string companyId,
            IReadOnlyCollection<string> employeeIds,
            DateTime fromDate,
            DateTime toDate)
        {
            // Create PostgreSQL array format with proper escaping
            var escapedIds = employeeIds.Select(id => id.Replace("'", "''"));
            var empIdsArray = $"ARRAY['{string.Join("','", escapedIds)}']";

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                // Explicitly specify DateTime kind as Unspecified for timestamp without time zone
                var fromDateUnspecified = DateTime.SpecifyKind(fromDate, DateTimeKind.Unspecified);
                var toDateUnspecified = DateTime.SpecifyKind(toDate, DateTimeKind.Unspecified);

                // Create parameters with explicit types
                var companyIdParam = new NpgsqlParameter("companyId", companyId);
                var fromDateParam = new NpgsqlParameter("fromDate", fromDateUnspecified) { NpgsqlDbType = NpgsqlDbType.Timestamp };
                var toDateParam = new NpgsqlParameter("toDate", toDateUnspecified) { NpgsqlDbType = NpgsqlDbType.Timestamp };

                await _dbContext.Database.ExecuteSqlRawAsync(
                    $"CALL public.generate_advance_salary_for_employees(@companyId, @fromDate, @toDate, {empIdsArray})",
                    companyIdParam, fromDateParam, toDateParam);

                await transaction.CommitAsync();
                Console.WriteLine($"✓ Successfully processed {employeeIds.Count} employees for {fromDate:dd MMM yyyy} to {toDate:dd MMM yyyy}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"✗ Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"✗ Inner Error: {ex.InnerException.Message}");
                }
                throw;
            }
        }
    }
}