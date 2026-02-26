using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IApprovalLevelRepository : IRepository<ApprovalLevel, string>
    {
        Task<IEnumerable<ApprovalLevelDto>> GetApprovalLevelsByTypeAndCompanyId(string approvalType, string companyId, CancellationToken token);

        Task<List<GETApprovalLevelDTO>> GetApprovalLevelListAsync(
            string searchTerm,
            string companyId,
            string associatedType,
            CancellationToken token,
            int page = 1,
            int size = 5);
        Task<int> GetTotalApprovalLevelCountAsync(
            string searchTerm,
            string companyId,
            string associatedType,
            CancellationToken token);
        Task<bool> IsApproverInApprovalLevelAsync(string approverId, string approvalType, CancellationToken token);
        Task<int?> GetApprovalLevelOrderAsync(string approverId, string approvalType, string associatedId, CancellationToken token);
        Task<bool> IsPreviousLevelCompletedAsync(
            string tblValueId,
            int currentLevelOrder,
            string approvalType,
            string approverId,
            string companyId,
            string? associatedId,
            CancellationToken token);
        Task<ApprovalLevel?> GetNextApproverDataAsync(string approverid, string type);
        Task<ApprovalLevel?> GetFirstApproverDataAsync(string type, string companyId, string requestedEmployeeid);

        Task<List<SelectListdto>> GetAllApprovalTypes(string searchTerm, string approverId, CancellationToken token);
        Task<List<SelectListdto>> GetAllAssociatedTypesByApprovalType(string searchTerm, string approverId, string approvalType, CancellationToken token);
        Task<List<SelectListdto>> GetAllAssociatedNamesByApprovalAndAssociatedType(string searchTerm, string approverId, string approvalType, string associatedType, CancellationToken token);
        Task<bool> ExistsAsync(Expression<Func<ApprovalLevel, bool>> predicate, CancellationToken cancellationToken = default);
        Task<int> ProcessPendingRecruitmentApprovals(string companyId, string userId, CancellationToken token);

        Task GenerateSubApprovalLevelsAsync(string employeeId, string companyId, string? specificApprovalType = null);
    }
}
