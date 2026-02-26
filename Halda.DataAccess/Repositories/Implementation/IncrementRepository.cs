using Halda.Core.Models;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class IncrementRepository : BaseRepository<Increment, string>, IIncrementRepository
    {
        public IncrementRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Increment>> GetIncrementsByEmployeeId(string employeeId)
        {
            return await _dbContext.Increments
                .Where(i => i.EmployeeId == employeeId && i.IsDelete == false)
                .Include(i => i.Employee)
                .Include(i => i.OldDesignation)
                .Include(i => i.NewDesignation)
                .Include(i => i.OldSection)
                .Include(i => i.NewSection)
                .OrderByDescending(i => i.EffectiveDate)
                .ToListAsync();
        }

        public async Task<List<Increment>> GetAllIncrementsWithEmployee(string companyId)
        {
            return await _dbContext.Increments
                .Include(i => i.Employee)
                .Include(i => i.OldDesignation)
                .Include(i => i.NewDesignation)
                .Include(i => i.OldSection)
                .Include(i => i.NewSection)
                .Where(i => i.Employee.CompanyId == companyId && i.IsDelete == false)
                .OrderByDescending(i => i.EffectiveDate)
                .ToListAsync();
        }

        public async Task<List<Increment>> GetIncrementsByType(string employeeId, IncrementType type)
        {
            return await _dbContext.Increments
                .Where(i => i.EmployeeId == employeeId && i.Type == type && i.IsDelete == false)
                .Include(i => i.Employee)
                .Include(i => i.OldDesignation)
                .Include(i => i.NewDesignation)
                .Include(i => i.OldSection)
                .Include(i => i.NewSection)
                .OrderByDescending(i => i.EffectiveDate)
                .ToListAsync();
        }

        public async Task<Increment?> GetRecordByEmployeeAndDate(string employeeId, DateTime date)
        {
            return await _dbContext.Increments
                .Include(i => i.Employee)
                .Include(i => i.OldDesignation)
                .Include(i => i.NewDesignation)
                .Include(i => i.OldSection)
                .Include(i => i.NewSection)
                .FirstOrDefaultAsync(i =>
                    i.EmployeeId == employeeId && i.IsDelete == false &&
                    i.EffectiveDate == DateOnly.FromDateTime(date));
        }
    }
}
