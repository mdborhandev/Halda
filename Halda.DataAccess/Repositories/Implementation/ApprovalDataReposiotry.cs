using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ApprovalDataReposiotry : BaseRepository<ApprovalData, string>, IApprovalDataReposiotry
    {
        public ApprovalDataReposiotry(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        //public async Task<List<ApprovalData>> GetApprovallistAsync(string searchTerm, string companyId, string approverID, string approvalType, CancellationToken token)
        //{
        //    if (string.IsNullOrEmpty(companyId))
        //        throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

        //    var query = _dbContext.approvalDatas
        //        .AsNoTracking()
        //        .AsQueryable();

        //    // Apply search filter if provided
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        searchTerm = searchTerm.ToLower();
        //        query = query.Where(x =>
        //            (x.ApprovalType != null && x.ApprovalType.ToLower().Contains(searchTerm) && x.IsDelete == false) ||
        //            (x.ApprovaerID != null && x.ApprovaerID.ToLower().Contains(searchTerm) && x.IsDelete == false)
        //        );
        //    }

        //    // Filter by CompanyId
        //    query = query.Where(x => x.CompanyId == companyId && x.IsDelete == false);

        //    // Filter by ApproverID if provided
        //    if (!string.IsNullOrEmpty(approverID))
        //    {
        //        query = query.Where(x => x.ApprovaerID == approverID && x.IsDelete == false);
        //    }

        //    // Filter by ApprovalType if provided
        //    if (!string.IsNullOrEmpty(approvalType))
        //    {
        //        query = query.Where(x => x.ApprovalType == approvalType && x.IsDelete == false);
        //    }

        //    // Filter by Status.Pending
        //    query = query.Where(x => x.Status == Status.Pending && x.IsDelete == false);

        //    // Return all results without pagination
        //    var approvallist = await query
        //        .OrderByDescending(x => x.Id)
        //        .ToListAsync(token);

        //    return approvallist;
        //}


        public async Task<EmpLeaveAvail> GetEmpLeaveAvailByIdAsync(string id, CancellationToken token)
        {
            return await _dbContext.EmpLeaveAvails
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.IsDelete == false, token);
        }

        public async Task<ApprovalData> GetApprovalDataByTableValueAndApproverIdAsync(string tableValueId, string approverId, CancellationToken token)
        {
            return await _dbContext.approvalDatas
                .Where(a => a.tblvalueid == tableValueId && a.ApprovaerID == approverId && a.IsDelete == false)
                .FirstOrDefaultAsync(token);
        }

        public async Task EditApprovalDataAsync(ApprovalData model, CancellationToken token)
        {
            // Find the existing record in the database based on the table value ID and approver ID
            var approvalData = await _dbContext.approvalDatas
                .Where(a => a.tblvalueid == model.tblvalueid && a.ApprovaerID == model.ApprovaerID && a.IsDelete == false)
                .FirstOrDefaultAsync(token);

            if (approvalData != null)
            {
                // Update the fields
                approvalData.Status = model.Status;

                // Save changes to the database
                await _dbContext.SaveChangesAsync(token);
            }
        }

        public async Task<IEnumerable<ApprovalData>> GetApprovalsByTableValueIdAsync(string tableValueId, CancellationToken token)
        {
            return await _dbContext.approvalDatas
                .Where(a => a.tblvalueid == tableValueId && a.IsDelete == false)
                .ToListAsync(token);
        }

        public async Task EditAllApprovalDataAsync(IEnumerable<ApprovalData> approvalDataList, CancellationToken token)
        {
            _dbContext.approvalDatas.UpdateRange(approvalDataList);
            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<bool> ExistsByTblvalueidAsync(string tbid)
        {
            return await _dbContext.approvalDatas
                                 .AnyAsync(a => a.tblvalueid == tbid && a.IsDelete == false);
        }


        public async Task<List<ApprovalData>> 
            GetApprovallistAsync(
     string searchTerm,
     string companyId,
     string approverID,
     string approvalType,
     CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.approvalDatas
                .AsNoTracking()
                .AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.ApprovalType != null && x.ApprovalType.ToLower().Contains(searchTerm) && !x.IsDelete) ||
                    (x.ApprovaerID != null && x.ApprovaerID.ToLower().Contains(searchTerm) && !x.IsDelete));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Filter by ApproverID if provided
            if (!string.IsNullOrEmpty(approverID))
            {
                query = query.Where(x => x.ApprovaerID == approverID && !x.IsDelete);
            }

            // Filter by ApprovalType if provided
            if (!string.IsNullOrEmpty(approvalType))
            {
                query = query.Where(x => x.ApprovalType == approvalType && !x.IsDelete);
            }

            // Filter by Pending approvals only
            query = query.Where(x => x.Status == Status.Pending && !x.IsDelete);

            // Order approvals (LevelOrder is important for sequence)
            var approvalList = await query
                .OrderBy(x => x.LevelOrder)
                .ThenByDescending(x => x.Id)
                .ToListAsync(token);

            // ✅ Now check if previous approvals for same tblvalueid are completed
            var validApprovals = new List<ApprovalData>();

            foreach (var approval in approvalList)
            {
                // Find any previous approvals for the same tblvalueid with lower LevelOrder
                var previousApprovals = await _dbContext.approvalDatas
                    .AsNoTracking()
                    .Where(x => x.tblvalueid == approval.tblvalueid
                                && x.LevelOrder < approval.LevelOrder
                                && !x.IsDelete)
                    .ToListAsync(token);

                // If there are no previous approvals OR all previous approvals are completed → allow this approval
                if (!previousApprovals.Any() || previousApprovals.All(p => p.Status == Status.Completed))
                {
                    validApprovals.Add(approval);
                }
            }

            return validApprovals;
        }


        public async Task<IEnumerable<ApprovalData>> GetNextApproversAsync(
    string tblvalueid,
    string approvalType,
    string companyId,
    string currentApproverId,
    CancellationToken token)
        {
            // Find the current approver’s level order
            var currentLevel = await _dbContext.approvalLevels
                .Where(al => al.ApprovalType == approvalType &&
                             al.CompanyId == companyId &&
                             al.ApproverId == currentApproverId)
                .Select(al => al.LevelOrder)
                .FirstOrDefaultAsync(token);

            var nextLevel = currentLevel + 1;

            // Query directly for next approvers at nextLevel
            var query = from ad in _dbContext.approvalDatas
                        join al in _dbContext.approvalLevels
                            on ad.ApprovaerID equals al.ApproverId
                        where ad.tblvalueid == tblvalueid
                              && ad.Status == Core.Enums.Status.Pending
                              && al.ApprovalType == approvalType
                              && al.CompanyId == companyId
                              && al.LevelOrder == nextLevel
                        select ad;

            return await query.ToListAsync(token);
        }


    }
}
