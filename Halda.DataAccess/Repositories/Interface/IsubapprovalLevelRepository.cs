using Halda.Core.DTO.FilterDTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IsubapprovalLevelRepository : IRepository<SubApprovalLevel, string>
    {
        Task<List<SubApprovalLevel>> GetByEmployeesAndApprovalTypeAsync(List<string> employeeIds, string approvalType, string companyId, CancellationToken token);
        Task<IEnumerable<SubApprovalLevelDto>> GetSubApprovalLevelsByTypeAndEmployeeId(
    string approvalType,
    string employeeId,
    string companyId,
    CancellationToken cancellationToken);

        Task<List<SubApprovalLevelViewDto>> GetSubApprovalLevelListAsync(
                    string searchTerm,
                    string companyId,
                    string approvalType,
                    string associatedType,
                    CancellationToken token,
                    int page = 1,
                    int size = 5,
                    Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<int> GetTotalRecordCountAsync(
    string searchTerm,
    string companyId,
    string approvalType,
    string associatedType,
    CancellationToken token,
    Dictionary<string, FilterDTO.FilterField> filters = null);

        Task<List<SubApprovalLevel>> GetByApprovalTypeAsync(string approvalType, string companyId, CancellationToken token);
        Task<List<SubApprovalLevel>> GetByApprovalTypeAndAssociationAsync(
    string approvalType,
    string associatedType,
    string associatedId,
    string companyId,
    CancellationToken token);
        Task<EmployeeSubApprovalLevelResponseDto> GetSubApprovalLevelsWithEmployeeInfoAsync(
         string employeeId,
         string approvalType,
         string associatedType,
         string associatedId,
         CancellationToken token);

        Task<IEnumerable<SubApprovalLevel>> GetByEmployeeAndApprovalTypeAsync(
    string employeeId,
    string approvalType,
    string companyId,
    CancellationToken token);

        Task AddOrUpdateApprovalLevelsAsync(
               List<SubApprovalLevelList> approvalLevelDtos,
               string userId,
               string companyId,
               CancellationToken token);
    }
}
