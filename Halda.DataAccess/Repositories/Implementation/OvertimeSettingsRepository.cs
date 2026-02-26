using System.Diagnostics.Tracing;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class OvertimeSettingsRepository : BaseRepository<OvertimeSettings, string>, IOvertimeSettingsRepository
    {
        public OvertimeSettingsRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        // Method to get current overtime settings
        public async Task<OvertimeSettings?> GetOvertimeSettingsAsync(string companyId)
        {
            // Fetch the latest overtime settings without tracking
            OvertimeSettings? existingSettings = await _dbContext.OvertimeSettings.AsNoTracking()
                .FirstOrDefaultAsync(os => os.CompanyId == companyId && os.IsDelete == false);
            return existingSettings;
        }
        public async Task<EmpOvertime> GetEmpOvertimeByEmployeeIdAsync(string employeeId)
        {
            try
            {
                return await _dbContext.EmpOvertimes
                    .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving EmpOvertime for EmployeeId {employeeId}: {ex.Message}", ex);
            }
        }
        public async Task<List<EmpOvertime>> GetEmpOvertimeListAsync(string companyId)
        {
            try
            {
                return await _dbContext.EmpOvertimes
                    .Where(e => e.CompanyId == companyId)
                    .Select(e => new EmpOvertime
                    {                       
                        EmployeeId = e.EmployeeId,  
                        IsOtActive = e.IsOtActive,
                        EffectiveActiveDate = e.EffectiveActiveDate,
                        EffectiveInactiveDate = e.EffectiveInactiveDate,
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving EmpOvertime list for CompanyId {companyId}: {ex.Message}", ex);
            }
        }

        public async Task<EmpOvertime> CreateEmpOvertimeAsync(EmpOvertime empOvertime)
        {
            try
            {
                empOvertime.DateAdded = DateTime.UtcNow;
                _dbContext.EmpOvertimes.Add(empOvertime);
                await _dbContext.SaveChangesAsync();
                return empOvertime;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating EmpOvertime: {ex.Message}", ex);
            }
        }

        public async Task<EmpOvertime> UpdateEmpOvertimeAsync(EmpOvertime empOvertime)
        {
            try
            {
                empOvertime.DateUpdated = DateTime.UtcNow;
                _dbContext.EmpOvertimes.Update(empOvertime);
                await _dbContext.SaveChangesAsync();
                return empOvertime;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating EmpOvertime: {ex.Message}", ex);
            }
        }
     
    }
}
