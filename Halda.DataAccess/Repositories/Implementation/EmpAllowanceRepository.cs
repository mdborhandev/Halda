using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpAllowanceRepository : BaseRepository<EmpAllowance, string>, IEmpAllowanceRepository
    {
        public EmpAllowanceRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task<bool> CheckIfEmployeeHasAnyAllowance(string employeeId, string comid, CancellationToken token)
        {
            return await _dbContext.EmpAllowances
                .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId && !x.IsDelete)
                .AnyAsync(token);
        }

        public async Task DeletePreviousAndSetNewTemplate(string employeeId, string templateName, string comid, string userid, CancellationToken token)
        {
            // Get existing allowances for this employee
            var existingAllowances = await _dbContext.EmpAllowances
                .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId && !x.IsDelete)
                .ToListAsync(token);

            // Mark existing allowances as deleted
            foreach (var allowance in existingAllowances)
            {
                allowance.IsDelete = true;
                allowance.DateUpdated = DateTime.UtcNow;
            }

            // Get allowance templates matching the new template name
            var allowanceTemplates = await _dbContext.AllowanceTemplates
                .Where(x => x.TemplateName == templateName && x.CompanyId == comid)
                .ToListAsync(token);

            // Create new employee allowances based on the templates
            var newAllowances = allowanceTemplates
                .Select(template => new EmpAllowance
                {
                    EmployeeId = employeeId,
                    TemplateName = template.TemplateName,
                    HasAllowance = template.HasAllowance,
                    IsTemplateActive = template.IsTemplateActive,
                    ActivationDate = template.ActivationDate,
                    DeactivationDate = template.DeactivationDate,
                    Description = template.Description,
                    CompanyId = comid,
                    CreatedByUserId = userid,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsDelete = false
                }).ToList();

            await _dbContext.EmpAllowances.AddRangeAsync(newAllowances);
            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<List<AllowancetemplateDTO>> GetAllowancelistAsync(string employeeId, string templateName, string comid, string userid, CancellationToken token)
        {
            if (string.IsNullOrEmpty(templateName))
            {
                var existingAllowances = await _dbContext.EmpAllowances
                    .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId && x.IsTemplateActive == true)
                    .OrderBy(x => x.DateAdded)
                    .Select(x => new AllowancetemplateDTO
                    {
                        Id = x.Id,
                        EmployeeId = x.EmployeeId,
                        AllowanceId = x.AllowanceId,
                        TemplateName = x.TemplateName,
                        HasAllowance = x.HasAllowance,
                        IsTemplateActive = x.IsTemplateActive,
                        ActivationDate = x.ActivationDate,
                        DeactivationDate = x.DeactivationDate,
                        Description = x.Description,
                        IsFixed = x.IsFixed,
                        Amount = x.Amount ?? 0,
                        Formula = x.Formula,
                        ColumnFormula=x.ColumnFormula,
                        AllowanceName = x.Allowance.Name,  // ✅ Include Allowance Name
                        AllowanceShortName = x.Allowance.ShortName  // ✅ Include Short Name
                    })
                    .ToListAsync(token);

                return existingAllowances;
            }
            else
            {
                var existingTemplateAllowances = await _dbContext.EmpAllowances
                    .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId && x.TemplateName == templateName)
                    .AnyAsync(token);

                if (existingTemplateAllowances)
                {
                    var existingAllowances = await _dbContext.EmpAllowances
                        .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId && x.TemplateName == templateName)
                        .OrderBy(x => x.DateAdded)
                        .Select(x => new AllowancetemplateDTO
                        {
                            Id = x.Id,
                            EmployeeId = x.EmployeeId,
                            AllowanceId = x.AllowanceId,
                            TemplateName = x.TemplateName,
                            HasAllowance = x.HasAllowance,
                            IsTemplateActive = x.IsTemplateActive,
                            ActivationDate = x.ActivationDate,
                            DeactivationDate = x.DeactivationDate,
                            Description = x.Description,
                            IsFixed = x.IsFixed,
                            Amount = x.Amount ?? 0,
                            Formula = x.Formula,
                            ColumnFormula = x.ColumnFormula,
                            AllowanceName = x.Allowance.Name,  // ✅ Include Allowance Name
                            AllowanceShortName = x.Allowance.ShortName  // ✅ Include Short Name
                        })
                        .ToListAsync(token);

                    return existingAllowances;
                }

                var allExistingAllowances = await _dbContext.EmpAllowances
                    .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId)
                    .ToListAsync(token);

                var allowanceTemplates = await _dbContext.AllowanceTemplates
                    .Where(x => x.TemplateName == templateName && x.CompanyId == comid)
                    .ToListAsync(token);

                var newAllowances = allowanceTemplates
                    .Select(template => new EmpAllowance
                    {
                        EmployeeId = employeeId,
                        TemplateName = template.TemplateName,
                        AllowanceId = template.AllowanceId,
                        HasAllowance = template.HasAllowance,
                        IsTemplateActive = template.IsTemplateActive,
                        ActivationDate = template.ActivationDate,
                        DeactivationDate = template.DeactivationDate,
                        Description = template.Description,
                        IsFixed = template.IsFixed,
                        Amount = template.Amount,
                        Formula = template.Formula,
                        ColumnFormula = template.ColumnFormula,
                        CompanyId = comid,
                        CreatedByUserId = userid,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow
                    }).ToList();

                using (var transaction = await _dbContext.Database.BeginTransactionAsync(token))
                {
                    try
                    {
                        if (allExistingAllowances.Any())
                        {
                            _dbContext.EmpAllowances.RemoveRange(allExistingAllowances);
                        }

                        if (newAllowances.Any())
                        {
                            await _dbContext.EmpAllowances.AddRangeAsync(newAllowances, token);
                        }

                        await _dbContext.SaveChangesAsync(token);
                        await transaction.CommitAsync(token);
                    }
                    catch
                    {
                        await transaction.RollbackAsync(token);
                        throw;
                    }
                }

                var employeeAllowances = await _dbContext.EmpAllowances
                    .Where(x => x.EmployeeId == employeeId && x.CompanyId == comid && x.TemplateName == templateName)
                    .OrderBy(x => x.DateAdded)
                    .Select(x => new AllowancetemplateDTO
                    {
                        Id = x.Id,
                        EmployeeId = x.EmployeeId,
                        AllowanceId = x.AllowanceId,
                        TemplateName = x.TemplateName,
                        HasAllowance = x.HasAllowance,
                        IsTemplateActive = x.IsTemplateActive,
                        ActivationDate = x.ActivationDate,
                        DeactivationDate = x.DeactivationDate,
                        Description = x.Description,
                        IsFixed = x.IsFixed,
                        Amount = x.Amount ?? 0,
                        Formula = x.Formula,
                        ColumnFormula = x.ColumnFormula,
                        AllowanceName = x.Allowance.Name,  // ✅ Include Allowance Name
                        AllowanceShortName = x.Allowance.ShortName  // ✅ Include Short Name
                    })
                    .ToListAsync(token);

                return employeeAllowances;
            }
        }


        public async Task<List<EmployeeAllowanceDTO>> GetActiveAllowancesAsync(string employeeId, string comid, CancellationToken token)
        {
            var activeAllowances = await _dbContext.EmpAllowances
                .Where(x =>
                    x.EmployeeId == employeeId &&
                    x.CompanyId == comid &&
                    x.HasAllowance == true)  // Only get allowances that are active
                .OrderBy(x => x.Description)
                .Select(x => new EmployeeAllowanceDTO
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    TemplateName = x.TemplateName,
                    HasAllowance = x.HasAllowance,
                    IsTemplateActive = x.IsTemplateActive,
                    ActivationDate = x.ActivationDate,
                    DeactivationDate = x.DeactivationDate,
                    Description = x.Description,
                    // Access related Allowance Variable properties
                    AllowanceName = x.Allowance.Name,       // Getting the Name from Allowance Variable
                    AllowanceShortName = x.Allowance.ShortName, // Getting the Short Name from Allowance Variable
                    AllowanceDescription = x.Description,  // You already have this in the EmpAllowance
                    Amount = x.Amount ?? 0                       // Amount is already in EmpAllowance
                })
                .ToListAsync(token);

            return activeAllowances;
        }


    }
}
