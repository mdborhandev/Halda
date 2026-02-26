using Halda.Core.DTO;
using Halda.Core.DTO.Report;
using Halda.Core.Models.Report;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ReportArchiveRepository : BaseRepository<ReportArchive, string>, IReportArchiveRepository
    {
        public ReportArchiveRepository(HaldaDbContext dbContext) : base(dbContext)
        {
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

        public async Task<List<ReportModel>> GetArchiveReportListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            // ReportArchive থেকে শুরু + Reports এর সাথে JOIN
            var query = _dbContext.Set<ReportArchive>()
                .AsQueryable()
                .Join(
                    _dbContext.Set<ReportModel>(),
                    archive => archive.ReportId,
                    report => report.Id,
                    (archive, report) => new { Archive = archive, Report = report }
                );

            query = query.Where(x => x.Archive.IsActive == true);


            // CompanyId ফিল্টার (দুই টেবিলের যেকোনো একটাতে মিললেই চলবে)
            query = query.Where(x =>
                x.Archive.CompanyId == companyId ||
                x.Report.CompanyId == companyId ||
                x.Report.CompanyId == null);

            // সার্চ ফিল্টার (ReportName বা ReportLink)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower().Trim();

                query = query.Where(x =>
                    (x.Archive.ReportName != null && x.Archive.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.Report.ReportName != null && x.Report.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.Report.ReportLink != null && x.Report.ReportLink.ToLower().Contains(searchTerm)) ||
                    x.Report.Id.ToLower() == searchTerm.ToLower() ||
                    x.Archive.ReportId.ToLower() == searchTerm.ToLower()
                );
            }

            // পেজিনেশন + ফাইনাল সিলেক্ট
            var archivedReports = await query
                .OrderBy(x => x.Archive.ReportName ?? x.Report.ReportName)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new ReportModel
                {
                    Id = x.Report.Id,
                    ReportName = x.Archive.ReportName ?? x.Report.ReportName,
                    ReportLink = x.Report.ReportLink,
                    GroupId = x.Report.GroupId,
                    CustomValue = x.Archive.CustomValueArchive,
                    StartDate = x.Report.StartDate,
                    EndDate = x.Report.EndDate,
                    Category = x.Report.Category,
                    IsArchive = true,
                })
                .ToListAsync(token);

            return archivedReports;
        }

        public async Task<int> GetArchiveReportTotalRecordCountAsync(
            string searchTerm,
            string companyId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Set<ReportArchive>()
                .Join(
                    _dbContext.Set<ReportModel>(),
                    archive => archive.ReportId,
                    report => report.Id,
                    (archive, report) => new { Archive = archive, Report = report }
                );

            query = query.Where(x =>
                x.Archive.CompanyId == companyId ||
                x.Report.CompanyId == companyId ||
                x.Report.CompanyId == null);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.Archive.ReportName != null && x.Archive.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.Report.ReportName != null && x.Report.ReportName.ToLower().Contains(searchTerm)) ||
                    (x.Report.ReportLink != null && x.Report.ReportLink.ToLower().Contains(searchTerm))
                );
            }

            return await query.CountAsync(token);
        }

        public async Task<ReportArchiveRequestDTO> GetArchivedReportByIdAsync(string id, CancellationToken cancellationToken)
        {
            var report = await _dbContext.Set<ReportArchive>()
                .AsNoTracking()
                .Include(r => r.ReportGroup)
                .FirstOrDefaultAsync(r => r.ReportId == id, cancellationToken);

            if (report == null)
            {
                return null;
            }

            return new ReportArchiveRequestDTO
            {
                Id = report.Id,
                ReportId = report.ReportId,
                ReportName = report.ReportName,
                GroupId = report.GroupId,
                IsActive = report.IsActive,
                CustomValueArchive = report.CustomValueArchive
            };
        }

        public async Task DeleteByIdAsync(string reportId, CancellationToken token = default)
        {
            if (string.IsNullOrEmpty(reportId))
                throw new ArgumentException("Archive ID cannot be null or empty.", nameof(reportId));

            var sql = @"DELETE FROM ""reportarchives"" WHERE ""reportid"" = @p0";

            await _dbContext.Database.ExecuteSqlRawAsync(sql, new object[] { reportId }, token);
        }
    }
}