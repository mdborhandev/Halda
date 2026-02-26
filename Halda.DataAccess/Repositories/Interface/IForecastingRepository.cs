using Halda.Core.DTO.Budgeting;
using Halda.Core.Models.Budgeting;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IForecastingRepository : IBaseRepository<Forecasting, string>
    {
        Task<IEnumerable<EmpSalaryViewModel>> GetEmpSalaryViewModelsAsync(CancellationToken token);
        Task AddForecastingAsync(Forecasting forecasting, CancellationToken token);
        Task<IEnumerable<Forecasting>> GetAllAsync(CancellationToken token);
        Task UpdateForecastingAsync(Forecasting model, CancellationToken token);
        Task<IEnumerable<Forecasting>> GetForecastsByBatchIdAsync(string batchId, string companyId, CancellationToken token);
        Task<IEnumerable<Forecasting>> GetForecastsByBatchNameAsync(string batchName, string companyId, CancellationToken token);
        IEnumerable<ForecastingDetailsDto> GetByBatchId(string batchId);
        bool DoesBatchExist(string batchId);
        Task<bool> DeleteBatchAsync(string batchId, CancellationToken token);
        Task<Forecasting?> GetLatestForecastByDesignation(string designationId, string companyId, CancellationToken token);
        Task<ForecastingApprovalDto> GetForecastingDetailsForApprovalAsync(string batchId, CancellationToken token);
        //
    }
}
