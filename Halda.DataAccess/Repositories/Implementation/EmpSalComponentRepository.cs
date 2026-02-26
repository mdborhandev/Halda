using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpSalComponentRepository : BaseRepository<Emp_Sal_Component, string>, IEmpSalComponentRepository
    {
        public EmpSalComponentRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task DeactivateExistingComponents(string employeeId)
        {
            var existingComponents = await _dbContext.Emp_Sal_Components
                .Where(x => x.EmployeeId == employeeId && x.IsActive == true)
                .ToListAsync();

            foreach (var component in existingComponents)
            {
                component.IsActive = false;
                component.IsDelete = true;
                component.DateUpdated = DateTime.UtcNow;
            }
        }






    }
}
