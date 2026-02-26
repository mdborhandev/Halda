using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpVerificationsRepository : BaseRepository<EmpVerification, string>, IEmpVerificationsRepository
    {
        public EmpVerificationsRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<EmpVerification>> GetVerifiedlistAsync(string employeeId, string comid, string userid, CancellationToken token)
        {
            var existingTasks = await _dbContext.EmpVerifications
                .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId).AnyAsync();
            if (!existingTasks)
            {
                var checklistAdmins = await _dbContext.Verifications
              .Where(x => x.CompanyId == comid).ToListAsync(token);

                var newChecklists = checklistAdmins
               .Select(admin => new EmpVerification
               {
                   EmployeeId = employeeId,
                   Type = admin.Type.Trim(),
                   IsRequired = false,
                   CompanyId = comid,
                   Serial = admin.Serial,
                   CreatedByUserId = userid,
                   DateAdded = DateTime.UtcNow,
                   DateUpdated = DateTime.UtcNow,
                   IsDelete = false
               }).ToList();

                await _dbContext.EmpVerifications.AddRangeAsync(newChecklists);
                await _dbContext.SaveChangesAsync(token);

            }


            // Fetch the employee data by employeeId
            var employeeData = await _dbContext.EmpVerifications
                .Where(x => x.EmployeeId == employeeId && x.CompanyId == comid)
                .OrderBy(x => x.DateAdded)
                .Select(x => new EmpVerification
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    Type = x.Type,
                    IsRequired = x.IsRequired

                })
                .ToListAsync(token);



            return employeeData;
        }

    }
}
