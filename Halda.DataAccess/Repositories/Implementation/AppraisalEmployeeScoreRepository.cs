using Halda.Core.DTO.Performance;
using Halda.Core.Models;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AppraisalEmployeeScoreRepository : BaseRepository<AppraisalEmployeeScore, string>, IAppraisalEmployeeScoreRepository
    {
        public AppraisalEmployeeScoreRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<EmployeeScoreDto>> GetEmployeeScoresByCycleAsync(string cycleId, string companyId, CancellationToken token)
        {
            return await _dbContext.appraisalEmployeeScores
                .AsNoTracking()
                .Where(x => x.AppraisalCycleId == cycleId && !x.IsDelete)
                .Join(
                    _dbContext.Employees,
                    score => score.EmpId,
                    employee => employee.Id,
                    (score, employee) => new EmployeeScoreDto
                    {
                        EmployeeId = employee.Id,
                        FirstName = employee.FirstName ?? string.Empty,
                        LastName = employee.LastName ?? string.Empty,
                        EmployeeCode = employee.EmployeeCode ?? string.Empty,
                        Score = score.OverallAverageScore ?? 0
                    })
                .Where(x => x.EmployeeId != null && x.EmployeeId != string.Empty) // Ensure valid employee data
                .ToListAsync(token);
        }
    }
}
