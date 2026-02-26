using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IApprovalDataReposiotry : IRepository<ApprovalData, string>
    {
        //Task<List<ApprovalData>> GetApprovallistAsync(string searchTerm, string companyId, string approverID, string approvalType, CancellationToken token);
        Task<ApprovalData> GetApprovalDataByTableValueAndApproverIdAsync(string tableValueId, string approverId, CancellationToken token);
        Task EditApprovalDataAsync(ApprovalData model, CancellationToken token);
        Task<IEnumerable<ApprovalData>> GetApprovalsByTableValueIdAsync(string tableValueId, CancellationToken token);
        Task EditAllApprovalDataAsync(IEnumerable<ApprovalData> approvalDataList, CancellationToken token);
        Task<bool> ExistsByTblvalueidAsync(string tbid);
        Task<List<ApprovalData>> GetApprovallistAsync(string searchTerm, string companyId, string approverID, string approvalType, CancellationToken token);

        Task<IEnumerable<ApprovalData>> GetNextApproversAsync(
    string tblvalueid,
    string approvalType,
    string companyId,
    string currentApproverId,
    CancellationToken token);
    }
}
