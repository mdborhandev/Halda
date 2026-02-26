using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Halda.Core.Models.Attendance;
using Halda.Core.Enums;
using Halda.Core.DTO.Attendance;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class QueryProcessHistoryRepository : BaseRepository2nd<QueryProcessHistory, string>, IQueryProcessHistoryRepository
    {
        public QueryProcessHistoryRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        // Function to add a new QueryProcessHistory record
        public async Task AddAsync(DateOnly startDate, DateOnly endDate, DateOnly requestDate, string query, string queryType, DateTime queryStartTime, DateTime queryEndTime, Status status, string errorMessage, string companyId, string userId, string employeeId, CancellationToken token)
        {
            QueryProcessHistory newHistory = new()
            {
                StartDate = startDate,
                EndDate = endDate,
                RequestDate = requestDate,
                Query = query,
                QueryType = queryType,
                QueryStartTime = queryStartTime,
                QueryEndTime = queryEndTime,
                Status = status,
                Remarks = errorMessage,
                CompanyId = companyId,
                CreatedByUserId = userId,
                EmployeeId = employeeId
            };

            await _dbContext.QueryProcessHistories.AddAsync(newHistory, token);
        }

        // Function to retrieve desired QueryProcessHistory records
        public async Task<PaginatedList<QueryProcessHistoryDto>> GetQueryProcessHistoriesAsync(string companyId, string queryType, int page, int size, CancellationToken token)
        {
            // Prepare the query
            IQueryable<QueryProcessHistory> query = _dbContext.QueryProcessHistories
                .AsQueryable()
                .Where(qph => qph.CompanyId == companyId && qph.QueryType == queryType && qph.IsDelete != true)
                .OrderByDescending(qph => qph.StartDate)
                .ThenByDescending(qph => qph.EndDate);
            // Get the total number of desired records
            int totalRecords = await query.CountAsync(token);
            // Calculate the number of pages needed to display all of the records
            int lastPage = size == 0 ? 1 : (int)Math.Ceiling((double)totalRecords / size);
            // Skip records to get to the desired page
            if (page > 1)
            {
                int recordsToSkip = (page - 1) * size;
                query = query.Skip(recordsToSkip);
            }
            // Take only the number of records needed for the desired page
            if (size > 0)
            {
                query = query.Take(size);
            }
            // Execute the query
            List<QueryProcessHistoryDto> histories = await query.Join(_dbContext.Employees
                    .Select(emp => new { emp.Id, emp.FirstName, emp.LastName }),
                    qph => qph.EmployeeId,
                    emp => emp.Id,
                    (qph, emp) => new { qph, emp })
                .Select(hoap => new QueryProcessHistoryDto
                {
                    ProcessDate = $"{hoap.qph.StartDate.ToString("dd-MMM-yyyy")} - {hoap.qph.EndDate.ToString("dd-MMM-yyyy")}",
                    UserName = $"{hoap.emp.FirstName} {hoap.emp.LastName}",
                    RequestDate = hoap.qph.RequestDate.ToString("dd-MMM-yyyy"),
                    QueryStartTime = hoap.qph.QueryStartTime.ToString("hh:mm tt"),
                    QueryEndTime = hoap.qph.QueryEndTime.ToString("hh:mm tt"),
                    Status = hoap.qph.Status.ToString()
                })
                .ToListAsync(token);
            // Return the result
            return new PaginatedList<QueryProcessHistoryDto>(
                histories,
                totalRecords,
                page,
                size,
                lastPage
            );
        }

        // Function to get the last date for which a specific type of processing was done
        public async Task<DateOnly?> GetLastProcessedDateAsync(string queryType, string companyId, CancellationToken token)
        {
            DateOnly? lastDate = await _dbContext.QueryProcessHistories
                .Where(qph => qph.CompanyId == companyId && qph.QueryType == queryType && qph.IsDelete != true)
                .MaxAsync(qph => (DateOnly?)qph.EndDate, token);
            return lastDate;
        }
    }
}