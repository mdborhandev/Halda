using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpVerificationsRepository : IRepository<EmpVerification, string>
    {
        Task<List<EmpVerification>> GetVerifiedlistAsync(string employeeId, string comid, string userid, CancellationToken token);
    }
}
