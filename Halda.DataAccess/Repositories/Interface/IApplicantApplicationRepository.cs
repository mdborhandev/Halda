using Halda.Core.DTO.DashBoard;
using Halda.Core.Models;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IApplicantApplicationRepository : IRepository2nd<ApplicantApplicationStatus, string>
    {
        Task<DashBoardDto> GetDashBoardData(string comid,CancellationToken token);
        Task<int> GetOnProcessCountAsync(string companyId);

    }
}
