using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryTemplateRepository : BaseRepository<SalaryTemplate, string>, ISalaryTemplateRepository

    {
        public SalaryTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }



       

        //public async Task RemoveComponentFromTemplatesAsync(string componentId)
        //{
        //    var templateswithcomponent = await _dbContext.salaryTemplates.Where(st => st.ComponentId == componentId).ToListAsync();
        //    if (templateswithcomponent.Any())
        //    {
        //        _dbContext.salaryTemplates.RemoveRange(templateswithcomponent);
        //    }
        //}
    }

}
