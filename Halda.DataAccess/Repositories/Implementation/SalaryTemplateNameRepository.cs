using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryTemplateNameRepository : BaseRepository<SalaryTemplateName, string>, ISalaryTemplateNameRepository

    {
        public SalaryTemplateNameRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }




    }

}
