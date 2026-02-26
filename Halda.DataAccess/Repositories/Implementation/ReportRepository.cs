using Halda.Core.DTO;
using Halda.Core.DTO.Report;
using Halda.Core.Models.Report;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ReportRepository : BaseRepository<ReportModel, string>, IReportRepository
    {

        public ReportRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IList<ReportModel>> GetByConditionWithGroupAsync(Expression<Func<ReportModel, bool>> predicate, CancellationToken token)
        {
            return await _dbContext.Set<ReportModel>()
                .Include(x => x.ReportGroup)
                .Where(predicate)
                .ToListAsync(token)
                .ConfigureAwait(false);
        }

        public async Task<List<SelectListdto>> GetAllReports(string searchTerm, string selectedValue, CancellationToken token)
        {
            var query = _dbContext.Reports.AsQueryable();

            // Filter by Category = 1
            query = query.Where(x => x.Category == (ReportCategory)1);

            // Check if searchTerm is null or empty, if so load the first 10 reports
            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(r => r.ReportName.ToLower().Contains(lowerCaseSearchTerm));
            }

            query = query.OrderBy(r => r.ReportName);

            var result = await query.Select(r => new SelectListdto
            {
                Id = r.ReportLink, // Using ReportLink instead of Id
                Text = r.ReportName
            }).ToListAsync(token);

            return result;
        }

        //public async Task<List<ReportModel>> GetCustomReportListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, string permittedReportIds)
        //{
        //    if (string.IsNullOrEmpty(companyId))
        //        throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

        //    var query = _dbContext.Set<ReportModel>().AsQueryable();

        //    // Apply category filter (Custom only)
        //    query = query.Where(x => x.Category == ReportCategory.Custom);

        //    // Apply search filter
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        searchTerm = searchTerm.ToLower();
        //        query = query.Where(x =>
        //            (x.ReportName != null && x.ReportName.ToLower().Contains(searchTerm)) ||
        //            (x.ReportLink != null && x.ReportLink.ToLower().Contains(searchTerm))
        //        );
        //    }

        //    // Apply CompanyId filter
        //    query = query.Where(x => x.CompanyId == companyId);

        //    // Paginate the results
        //    var reports = await query
        //        .OrderBy(x => x.ReportName)
        //        .Skip((page - 1) * size)
        //        .Take(size)
        //        .Select(x => new ReportModel
        //        {
        //            Id = x.Id,
        //            ReportName = x.ReportName,
        //            ReportLink = x.ReportLink
        //        })
        //        .ToListAsync(token);

        //    return reports;
        //}


        public async Task<List<ReportModel>> GetCustomReportListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, List<string> permittedReportIds=null) // ← Changed type here
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Set<ReportModel>().AsQueryable();

            // 🔹 Filter only Custom category
            query = query.Where(x => x.Category == ReportCategory.Custom);

            // 🔹 Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.ReportName != null && x.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.ReportLink != null && x.ReportLink.ToLower().Contains(searchTerm))
                );
            }

            // 🔹 Apply CompanyId filter (and allow global reports if desired)
            query = query.Where(x => x.CompanyId == companyId || x.CompanyId == null);

            // 🔹 Apply Permission filter
            if (permittedReportIds != null && permittedReportIds.Any())
            {
                query = query.Where(x => permittedReportIds.Contains(x.Id));
            }

            // 🔹 Paginate the results
            var reports = await query
                .OrderBy(x => x.ReportName)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new ReportModel
                {
                    Id = x.Id,
                    ReportName = x.ReportName,
                    ReportLink = x.ReportLink
                })
                .ToListAsync(token);

            return reports;
        }

        //public async Task<int> GetCustomReportTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        //{
        //    if (string.IsNullOrEmpty(companyId))
        //        throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

        //    var query = _dbContext.Set<ReportModel>().AsQueryable();

        //    // Apply category filter (Custom only)
        //    query = query.Where(x => x.Category == ReportCategory.Custom);

        //    // Apply search filter
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        searchTerm = searchTerm.ToLower();
        //        query = query.Where(x =>
        //            (x.ReportName != null && x.ReportName.ToLower().Contains(searchTerm)) ||
        //            (x.ReportLink != null && x.ReportLink.ToLower().Contains(searchTerm))
        //        );
        //    }

        //    // Apply CompanyId filter
        //    query = query.Where(x => x.CompanyId == companyId);

        //    // Return the total count
        //    return await query.CountAsync(token);
        //}


        public async Task<int> GetCustomReportTotalRecordCountAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            List<string> permittedReportIds)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Set<ReportModel>().AsQueryable();

            // 🔹 Apply category filter (Custom only)
            query = query.Where(x => x.Category == ReportCategory.Custom);

            // 🔹 Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.ReportName != null && x.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.ReportLink != null && x.ReportLink.ToLower().Contains(searchTerm))
                );
            }

            // 🔹 Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId || x.CompanyId == null);

            // 🔹 Apply Permission filter
            if (permittedReportIds != null && permittedReportIds.Any())
            {
                query = query.Where(x => permittedReportIds.Contains(x.Id));
            }

            // 🔹 Return total count
            return await query.CountAsync(token);
        }



        public async Task<List<ReportModel>> GetManagementReportListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Set<ReportModel>().AsQueryable();

            // Apply category filter (Management only)
            query = query.Where(x => x.Category == ReportCategory.Management);

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.ReportName != null && x.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.ReportLink != null && x.ReportLink.ToLower().Contains(searchTerm))
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId);

            // Paginate the results
            var reports = await query
                .OrderBy(x => x.ReportName)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new ReportModel
                {
                    Id = x.Id,
                    ReportName = x.ReportName,
                    ReportLink = x.ReportLink
                })
                .ToListAsync(token);

            return reports;
        }

        public async Task<int> GetManagementReportTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Set<ReportModel>().AsQueryable();

            // Apply category filter (Management only)
            query = query.Where(x => x.Category == ReportCategory.Management);

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.ReportName != null && x.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.ReportLink != null && x.ReportLink.ToLower().Contains(searchTerm))
                );
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId);

            // Return the total count
            return await query.CountAsync(token);
        }

        public async Task<ReportDto> GetReportByIdAsync(string id, CancellationToken cancellationToken)
        {
            var report = await _dbContext.Set<ReportModel>()
                .AsNoTracking()
                .Include(r => r.ReportGroup)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (report == null)
            {
                return null;
            }

            return new ReportDto
            {
                Id = report.Id,
                ReportName = report.ReportName,
                ReportLink = report.ReportLink,
                GroupId = report.GroupId,
                ReportGroupName = report.ReportGroup?.ReportGroupName,
                InActive = report.InActive,
                IsNew = report.IsNew,
                IsManagement = report.IsManagement,
                Category = report.Category,
                CustomValue = report.CustomValue,
                IsArchive = report.IsArchive,
                StartDate = report.StartDate,
                EndDate = report.EndDate,
                ReportQuery = report.ReportQuery,
                Type = report.Type,
                ParentId = report.ParentId
            };
        }
    }
}
