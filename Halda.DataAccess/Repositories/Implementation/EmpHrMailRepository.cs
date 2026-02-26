using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpHrMailRepository : BaseRepository<EmpHrEmail, string>, IEmpHrMailRepository
    {
        public EmpHrMailRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<EmpHrEmail>> GetByEmployeeIdAsync(string employeeId, CancellationToken token)
        {
            return await _dbContext.EmpHrEmails
                .Where(e => e.EmployeeId == employeeId)
                .ToListAsync(token);
        }
    }
}
