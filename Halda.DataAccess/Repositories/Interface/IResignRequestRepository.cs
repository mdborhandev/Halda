using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

namespace Halda.DataAccess.Repositories.Interface
{
    // Updated Interface
    public interface IResignRequestRepository : IRepository<ResignRequest, string>
    {
        Task<IEnumerable<ResignRequestDetailsDTO>> GetResignRequestsWithDetailsAsync(string comId, string searchTerm, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<IEnumerable<ResignRequestDetailsDTO>> GetResignRequestsDetailsEmployee(string resignRequestId, string comId);

        Task<(bool success, string message)> UpsertResignRequestAsync(
             ResignRequest request,
             List<string> removedResignLetters = null,
             List<string> removedSupportingDocs = null);
        
        //Task<bool> CreateResignRequestAsync(ResignRequest request); // User & Admin
        Task<EmployeeDto> GetEmployeeByIdAsync(string id, string comId, CancellationToken cancellationToken);
        Task<string> GetEmployeeId(string userId, string comId, CancellationToken token);
        Task<bool> SaveEmployeeDocumentAsync(OffboardingDocumentUploadDTO document, string companyId);
        Task<List<OffboardingEmployeeDocumentDTO>> GetEmployeeDocumentsAsync(string employeeId, string companyId);
        Task<bool> SaveEmployeeDocumentsAsync(List<OffboardingDocumentUploadDTO> documents, string companyId);
        Task<List<OffboardingEmployeeDocumentDTO>> GetResignationFilesByEmployeeIdAsync(string employeeId, string companyId);

        Task<bool> UpdateResignRequestStatusAsync(string id, Status status, string remarks);
        //Task<IEnumerable<DocumentViewModel>> GetHandoverDocumentsAsync(string employeeId);
        //Task<ExitInterviewViewModel> GetExitInterviewAsync(string employeeId);
        Task<ResignRequest> GetResignRequestByEmployeeIdAsync(string employeeId, string companyId, CancellationToken cancellationToken);
        Task<string> GetEmployeeIdByCodeAndCompany(string employeeCode, string companyId, CancellationToken cancellationToken);
        Task<bool> UpdateResignRequestOnReleaseDeleteAsync(string empId);
        Task<bool> SaveApprovalDataForResignationAsync(string resignRequestId, string companyId, string userId, CancellationToken cancellationToken);

        Task<bool> UpdateResignRequestStatusAsync(string id, Status status, string remarks, CancellationToken cancellationToken = default);
        Task<int?> GetNoticePeriodAsync(string companyId);
        Task<bool> UpdateNoticePeriodAsync(string companyId, string userId, int noticePeriod);
    }
}
