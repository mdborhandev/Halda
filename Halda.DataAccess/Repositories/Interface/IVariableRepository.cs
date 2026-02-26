using Halda.Core.DTO;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IVariableRepository : IRepository2nd<VariableData, string>
    {
        Task<IList<VariableData>> GetAllForDropDownAsync(CancellationToken token);
        Task<List<SelectListdto>> GetAllVariableData(string type, string searchTerm, CancellationToken token);

        Task<List<SelectListdto>> GetApplicaitonFilter(string jobPostId, string type, string comId, CancellationToken token);
        Task<PaginatedResult<JobApplicationWithStatus>> GetApplicants(GetApplicantsDTO request, CancellationToken token);
        Task<List<SelectListdto>> GetAllVariableDataByCom(string type, string searchTerm, string companyId, CancellationToken token);
        Task<List<VariableData>> GetCommonDataListAsync(
                    string searchTerm,
                    string companyId,
                    CancellationToken token,
                    int page = 1,
                    int size = 5,
                    string type = "");
        Task<int> GetTotalRecordCountAsync(
           string searchTerm,
           string companyId,
           CancellationToken token,
           string type = "");
        Task<List<VariableData>> GetAttendanceStatusDataAsync(string companyId);
        Task<bool> UpdateVariableDataAsync(VariableData model);
        Task<bool> AddVariableDataAsync(VariableData model);
        List<CommonDataTypeDto> GetAllCommonDataType(string searchTerm = null, string type = null);
        List<CommonDataTypeDto> GetAllCommonDataPMSType(string searchTerm = null, string type = null);
        Task<string> GetOrCreateVariableValueAsync(string type, string value, string companyId, CancellationToken token);
        Task<int?> GetSLNo(string comid, string type, CancellationToken token);
        Task<string[]> GetOrCreateJobTypeAsync(string jobTypeName, string jobSubTypeName, string companyId, CancellationToken token);

        Task<List<SelectListdto>> GetAllVariableDataWithCom(string type, string searchTerm, string? comId, CancellationToken token);
        Task<int> GetPMSRecordCountAsync(
    string searchTerm,
    string companyId,
    CancellationToken token);
        Task<List<VariableData>> GetPMSCommonDataAsync(
    string searchTerm,
    string companyId,
    CancellationToken token,
    int page = 1,
    int size = 10);
    }
}
