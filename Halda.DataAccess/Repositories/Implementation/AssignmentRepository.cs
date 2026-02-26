using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Halda.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Halda.Core.Models.Administration;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AssignmentRepository : BaseRepository<Assignment, string>, IAssignmentRepository
    {
        public AssignmentRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task SaveMarks(AssignmentStatusDTO assignmentStatusDTOs, CancellationToken token)
        {
            try
            {
                var assignmentStatus = await _dbContext.ApplicantsAssignments
    .Where(x => x.ApplicantId == assignmentStatusDTOs.ApplicantId
        && x.JobPostId == assignmentStatusDTOs.JobPostId
        && x.Serial == assignmentStatusDTOs.Serial)
    .ToListAsync(token);

                foreach (var item in assignmentStatus)
                {
                    if (item != null)
                    {
                        item.Obtained = assignmentStatusDTOs.Obtained ?? 0;
                        item.Total = assignmentStatusDTOs.Total ?? 0;
                        item.IsApproved = true;
                        _dbContext.ApplicantsAssignments.Update(item);
                    }
                }
                await Task.CompletedTask;
            }
            catch (Exception)
            {
                throw;
            }

        }
    }

    public class DocTypeRepository : BaseRepository2nd<DocTypeModel, string>, IDocTypeRepository
    {
        public DocTypeRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
    }

    public class DocumentPrefixRepository : BaseRepository<DocPrefixModel, string>, IDocumentPrefixRepository
    {
        public DocumentPrefixRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public IQueryable<DocPrefixModel> GetAll()
        {
            return _dbContext.DocPrefix.AsQueryable();
        }

        public async Task<DocPrefixDTO?> GetDocPrefixForEntityAsync(string docType, string companyId, CancellationToken token)
        {
            var doctypeId = await _dbContext.DocType.Where(x => x.DocType == docType).Select(x => x.Id).FirstOrDefaultAsync();
            
            var docPrefix = await _dbContext.DocPrefix.Where(x => x.CompanyId == companyId && x.DocTypeId == doctypeId)
                .Select(dp => new DocPrefixDTO
                {
                    isManual = dp.IsManual,
                    DocPrefix = dp.DocPrefix,
                    LastDocNo = dp.LastDocNo,
                    FirstDocNo = dp.FirstDocNo,
                    YearSuffix = dp.YearSuffix,
                    MonthSuffix = dp.MonthSuffix,
                    DateSuffix = dp.DateSuffix,
                    LastGeneratedCode = dp.LastGeneratedCode,
                    Format = dp.Format
                }).FirstOrDefaultAsync(token);
            return docPrefix;
        }
    }

    public class ColumnFilterRepository : BaseRepository<ColumnFilterModel, string>, IColumnFilterRepository
    {
        public ColumnFilterRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
    }

   


}
