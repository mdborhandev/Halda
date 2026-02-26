using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryTemplateComponentRepository : BaseRepository<SalaryTemplateComponent, string>, ISalaryTemplateComponentRepository

    {
        public SalaryTemplateComponentRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<List<GetTemplateDto>> GetActiveSalaryTemplatesByCompanyAsync(string companyId)
        {
            return await (from t in _dbContext.Set<SalaryTemplate>()
                          join tn in _dbContext.Set<SalaryTemplateName>()
            on t.TemplateNameId equals tn.Id
                          join tc in _dbContext.Set<SalaryTemplateComponent>()
            on t.Id equals tc.TemplateId
                          join sc in _dbContext.Set<SalaryComponent>()
                              on tc.ComponentId equals sc.Id
                          where t.CompanyId == companyId
                          where !t.IsDelete
                          select new GetTemplateDto
                          {
                              TemplateId=t.Id,
                              TemplateNameId = t.TemplateNameId,
                              TemplateName = tn.TemplateName,
                              BankPercentage = t.BankPercentage,
                              CashPercentage = t.CashPercentage,
                              ComponentId = tc.ComponentId,
                              ComponentName = sc.SalaryComponentName,
                              ComponentType = sc.CType,
                              ComponentTypeString = sc.CType == ComponentType.Addition ? "Addition" :
                                                    sc.CType == ComponentType.Deduction ? "Deduction" :
                                                    sc.CType == ComponentType.Earning ? "Earning" :
                                                    "Unknown",
                              IsFixedAmt = tc.IsFixedAmt,
                              FixedAmount = tc.FixedAmount,
                              Formula = tc.Formula,
                              ColumnFormula = tc.ColumnFormula,
                              Remarks = tc.Remarks,
                              Column = sc.ColumnName,
                              IsBase = tc.IsBase,
                              Reference = tc.Reference,
                              IsActive = t.IsActive
                          }).ToListAsync();
        }


        public async Task<List<GetTemplateDto>> GetTemplateComponentsByTemplateIdAsync(string templateId)
        {
            return await (from t in _dbContext.Set<SalaryTemplate>()
                          join tn in _dbContext.Set<SalaryTemplateName>()
                              on t.TemplateNameId equals tn.Id
                          join tc in _dbContext.Set<SalaryTemplateComponent>()
                              on t.Id equals tc.TemplateId
                          join sc in _dbContext.Set<SalaryComponent>()
                              on tc.ComponentId equals sc.Id
                           where t.Id == templateId
                          where !t.IsDelete
                          select new GetTemplateDto
                          {
                              TemplateId = t.Id,
                              TemplateNameId = t.TemplateNameId,
                              TemplateName = tn.TemplateName,
                              CashPercentage = t.CashPercentage,
                              BankPercentage = t.BankPercentage,
                              ComponentId = tc.ComponentId,
                              ComponentName = sc.SalaryComponentName,
                              ComponentType = sc.CType,
                              ComponentTypeString = sc.CType == ComponentType.Addition ? "Addition" :
                                                  sc.CType == ComponentType.Deduction ? "Deduction" :
                                                  sc.CType == ComponentType.Earning ? "Earning" :
                                                  "Unknown",
                              FixedAmount = tc.FixedAmount,
                              Formula = tc.Formula,
                              ColumnFormula = tc.ColumnFormula,
                              Remarks = tc.Remarks,
                              Column = sc.ColumnName,
                              IsFixedAmt = tc.IsFixedAmt,
                              IsBase = tc.IsBase,
                              Reference = tc.Reference
                          }).ToListAsync();
        }

    }

}
