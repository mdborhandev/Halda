using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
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
    public class AppraisalDocumentModuleRepository : BaseRepository<AppraisalDocumentModule, string>, IAppraisalDocumentModuleRepository
    {
        public AppraisalDocumentModuleRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<AppraisalDocumentViewModel>> GetEmployeeDocumentsAsync(
     string appraisalCycleId,
     string empId,
     string comid,
     string userid,
     CancellationToken token)
        {
            var documentData = await (from doc in _dbContext.appraisalDocumentModules
                                      join employee in _dbContext.Employees on doc.EmpID equals employee.Id
                                      join appraisalCycle in _dbContext.appraisalCycles on doc.AppraisalCycleId equals appraisalCycle.Id
                                      where doc.EmpID == empId
                                            && doc.CompanyId == comid
                                            && doc.AppraisalCycleId == appraisalCycleId
                                            && !doc.IsDelete
                                      select new AppraisalDocumentViewModel
                                      {
                                          Id = doc.Id,
                                          EmployeeId = doc.EmpID,
                                          AppraisalCycleId = appraisalCycle.Id,
                                          AppraisalCycleName = appraisalCycle.CycleName,
                                          DocumentName = doc.DocumentName,
                                          UserDocument = doc.UserDocument,
                                          Status = doc.Status,
                                          EmployeeComments = doc.EmployeeComments,
                                          Empscore = doc.Empscore,
                                          CompanyId = doc.CompanyId,
                                          UserId = doc.CreatedByUserId,
                                          IsDelete = doc.IsDelete
                                      })
                                    .AsNoTracking()
                                    .ToListAsync(token);

            return documentData ?? new List<AppraisalDocumentViewModel>();
        }

    }
}
