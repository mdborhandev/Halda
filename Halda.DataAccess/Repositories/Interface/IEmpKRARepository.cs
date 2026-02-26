using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpKRARepository : IRepository<KRAEmp, string>
    {
        Task<List<KRAEmployeeViewModel>> GetEmployeeKRAsAsync(
             string appraisalCycleId,
             string empId,
             string comid,
             string userid,
             CancellationToken token);
    }
}
