using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.DTO.Attendance;
using System.Net.Http.Json;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IQueryProcessHistoryRepository : IRepository2nd<QueryProcessHistory, string>
    {
        Task AddAsync(DateOnly startDate, DateOnly endDate, DateOnly requestDate, string query, string queryType, DateTime queryStartTime, DateTime queryEndTime, Status status, string errorMessage, string companyId, string userId, string employeeId, CancellationToken token);
        Task<PaginatedList<QueryProcessHistoryDto>> GetQueryProcessHistoriesAsync(string companyId, string queryType, int page, int size, CancellationToken token);
        Task<DateOnly?> GetLastProcessedDateAsync(string queryType, string companyId, CancellationToken token);
    }
}