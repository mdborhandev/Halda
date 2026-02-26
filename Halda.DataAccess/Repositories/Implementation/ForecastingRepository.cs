using Halda.Core.DTO.Budgeting;
using Halda.Core.Enums;
using Halda.Core.Models.Budgeting;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ForecastingRepository : BaseRepository<Forecasting, string>, IForecastingRepository
    {
        public ForecastingRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<EmpSalaryViewModel>> GetEmpSalaryViewModelsAsync(CancellationToken token)
        {
            // Project only the needed fields first
            var query = await _dbContext.Emp_Sals
                .Where(e => e.IsActive == true)
                .Select(e => new
                {
                    CompanyId = e.Employee.CompanyId ?? string.Empty,
                    CompanyName = e.Employee.Company.CompanyName ?? string.Empty,
                    EmployeeName = string.Concat(e.Employee.FirstName, " ", e.Employee.LastName),
                    DeptId = e.Employee.DepartmentId ?? string.Empty,
                    DepartmentName = e.Employee.Department.DeptName ?? string.Empty,
                    DesgId = e.Employee.DesignationId ?? string.Empty,
                    DesignationName = e.Employee.Designation.DesigName ?? string.Empty,
                    Base = e.Base
                })
                .ToListAsync(token);

            // Group in memory after getting only the required data
            return query
                .GroupBy(e => new
                {
                    e.CompanyId,
                    e.CompanyName,
                    e.EmployeeName,
                    e.DeptId,
                    e.DepartmentName,
                    e.DesgId,
                    e.DesignationName
                })
                .Select(g => new EmpSalaryViewModel
                {
                    CompanyId = g.Key.CompanyId,
                    CompanyName = g.Key.CompanyName,
                    EmployeeName = g.Key.EmployeeName,
                    DeptId = g.Key.DeptId,
                    DepartmentName = g.Key.DepartmentName,
                    DesgId = g.Key.DesgId,
                    DesignationName = g.Key.DesignationName,
                    BaseSalary = g.First().Base,
                    MaxSalary = g.Max(e => e.Base),
                    MinSalary = g.Min(e => e.Base)
                })
                .ToList();
        }
        public async Task AddForecastingAsync(Forecasting forecasting, CancellationToken token)
        {
            await _dbContext.Forecastings.AddAsync(forecasting, token);
            await _dbContext.SaveChangesAsync(token);
        }
        public async Task<IEnumerable<Forecasting>> GetAllAsync(CancellationToken token)
        {
            return await _dbContext.Forecastings
                .OrderByDescending(f => f.DateAdded)
                .ToListAsync(token);
        }
        public async Task UpdateForecastingAsync(Forecasting model, CancellationToken token)
        {
            var existing = await _dbContext.Forecastings
                .FirstOrDefaultAsync(f => f.BatchId == model.BatchId && f.DeptId == model.DeptId && f.DesgId == model.DesgId && f.CompanyId == model.CompanyId, token);

            if (existing != null)
            {
                // Update Base Model properties
                //existing.Id = model.Id;
                existing.CompanyId = model.CompanyId;
                existing.Serial = model.Serial;
                existing.CreatedByUserId = model.CreatedByUserId;
                existing.UpdateByUserId = model.UpdateByUserId;
                existing.IsDelete = model.IsDelete;
                existing.DateUpdated = model.DateUpdated;

                // Update Forecasting specific properties
                existing.BatchId = model.BatchId;
                existing.BatchName = model.BatchName;
                existing.DeptId = model.DeptId;
                existing.DesgId = model.DesgId;
                existing.Growth = model.Growth;
                existing.FiscalYear = model.FiscalYear;
                existing.frequency = model.frequency;
                existing.StartDate = model.StartDate;
                existing.EndDate = model.EndDate;
                existing.dept_type = model.dept_type;
                existing.chart_type = model.chart_type;
                existing.CurrentManPower = model.CurrentManPower;
                existing.CurrentSalary = model.CurrentSalary;
                existing.ForecastedManPower = model.ForecastedManPower;
                existing.ForecastedSalary = model.ForecastedSalary;
                existing.MaximumSalary = model.MaximumSalary;
                existing.MinimumSalary = model.MinimumSalary;
                existing.status = model.status;
                existing.approved_by = model.approved_by;

                // Mark as modified
                // _dbContext.Entry(existing).State = EntityState.Modified;
                _dbContext.Forecastings.Update(existing);
            }
        }
        public async Task<IEnumerable<Forecasting>> GetForecastsByBatchIdAsync(
            string batchId,
            string companyId,
            CancellationToken token = default)
        {
            return await _dbContext.Forecastings
                .Where(f => f.BatchId == batchId
                            && f.CompanyId == companyId
                            && !f.IsDelete)
                .ToListAsync(token);
        }
        public async Task<IEnumerable<Forecasting>> GetForecastsByBatchNameAsync(string batchName, string companyId, CancellationToken token)
        {
            return await _dbContext.Forecastings
             .Where(f => f.BatchName == batchName && f.CompanyId == companyId && f.IsDelete == false
             //&& (!f.IsDelete.HasValue || f.IsDelete.Value == false)
             )
             .ToListAsync(token);
        }
        public IEnumerable<ForecastingDetailsDto> GetByBatchId(string batchId)
        {
            if (string.IsNullOrEmpty(batchId))
                return Enumerable.Empty<ForecastingDetailsDto>();

            var query = from f in _dbContext.Forecastings
                        join c in _dbContext.Companys on f.CompanyId equals c.Id into companyJoin
                        from c in companyJoin.DefaultIfEmpty()
                        join d in _dbContext.Departments on f.DeptId equals d.Id into deptJoin
                        from d in deptJoin.DefaultIfEmpty()
                        join des in _dbContext.Designations on f.DesgId equals des.Id into desigJoin
                        from des in desigJoin.DefaultIfEmpty()
                        where f.BatchId == batchId
                        select new ForecastingDetailsDto
                        {
                            Id = f.Id,
                            BatchId = f.BatchId,
                            CompanyId = f.CompanyId,
                            CompanyName = c.CompanyName,
                            DeptId = f.DeptId,
                            DepartmentName = d.DeptName,
                            DesgId = f.DesgId,
                            DesignationName = des.DesigName,
                            Growth = f.Growth,
                            FiscalYear = f.FiscalYear,
                            Frequency = f.frequency,
                            StartDate = f.StartDate,
                            EndDate = f.EndDate,
                            DeptType = f.dept_type,
                            ChartType = f.chart_type,
                            ForecastedManPower = f.ForecastedManPower,
                            ForecastedSalary = f.ForecastedSalary,
                            CurrentManPower = f.CurrentManPower,
                            CurrentSalary = f.CurrentSalary,
                            MaxSalary = f.MaximumSalary,
                            MinSalary = f.MinimumSalary,
                            Status = f.status ?? default(Status),
                            ApprovedBy = f.approved_by,
                            DateAdded = f.DateAdded,
                            DateUpdated = f.DateUpdated
                        };
            return query.ToList();
        }
        public bool DoesBatchExist(string batchId)
        {
            if (string.IsNullOrEmpty(batchId))
                return false;

            return _dbContext.Forecastings.Any(f => f.BatchId == batchId);
        }
        public async Task<bool> DeleteBatchAsync(string batchId, CancellationToken token)
        {
            try
            {
                // Get all forecasts with the specified batch ID
                var forecasts = await _dbContext.Forecastings
                    .Where(f => f.BatchId == batchId)
                    .ToListAsync(token);
                if (!forecasts.Any())
                {
                    return false;
                }

                // Soft delete if using soft delete pattern
                foreach (var forecast in forecasts)
                {
                    _dbContext.Forecastings.RemoveRange(forecasts);
                }

                // Or use this for hard delete
                // _dbContext.Forecastings.RemoveRange(forecasts);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<Forecasting?> GetLatestForecastByDesignation(string designationId, string companyId, CancellationToken token)
        {
            return await _dbContext.Forecastings
                .Where(f => f.DesgId == designationId && f.CompanyId == companyId
                //&&(!f.IsDelete.HasValue || f.IsDelete.Value == false)
                )
                .OrderByDescending(f => f.DateAdded)
                .FirstOrDefaultAsync(token);
        }

        public async Task<ForecastingApprovalDto> GetForecastingDetailsForApprovalAsync(string batchId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(batchId))
                return null;

            var query = from f in _dbContext.Forecastings
                        where f.BatchId == batchId
                        select new ForecastingApprovalDto
                        {
                            BatchId = f.BatchId,
                            FiscalYear = f.FiscalYear,
                            StartDate = f.StartDate,
                            EndDate = f.EndDate,
                            DateAdded = f.DateAdded.HasValue
                                ? f.DateAdded.Value.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)
                                : "N/A"
                        };

            return await query.FirstOrDefaultAsync(token);
        }
    }
}
