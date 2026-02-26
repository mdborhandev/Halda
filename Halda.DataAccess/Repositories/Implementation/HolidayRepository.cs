using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class HolidayRepository : BaseRepository<Holidays, string>, IHolidayRepository
    {

        public HolidayRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        // Function to get public holidays by company ID with optional search term
        public async Task<IList<Holidays>> GetPublicHolidaysByCompanyIdAsync(string companyId, string searchTerm, string startDate, string endDate, float timezoneOffset, CancellationToken token)
        {
            var query = _dbContext.Holidays
                .Where(h => h.CompanyId == companyId);

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(h => h.HolidaysName.ToLower().Contains(searchTerm));
            }
            if (DateOnly.TryParse(startDate, out var fromDate) && DateOnly.TryParse(endDate, out var toDate))
            {
                // Apply date filters
                query = query.Where(h =>
                    (fromDate <= h.FromDate && h.FromDate <= toDate) || (fromDate <= h.ToDate && h.ToDate <= toDate));
            }
            
            // Order by FromDate and then ToDate
            query = query.OrderBy(h => h.FromDate).ThenBy(h => h.ToDate);

            IList<Holidays> result = await query.ToListAsync(token);
            return result;
        }

        // Function to get public holidays by company ID without search term
        public async Task<IList<Holidays>> GetPublicHolidaysByCompanyIdAsync(string companyId, CancellationToken token)
        {
            // Query to get public holidays by company ID
            var query = _dbContext.Holidays
                .Where(h => h.CompanyId == companyId && h.HolidayType == "Public")
                .OrderBy(h => h.FromDate)
                .ThenBy(h => h.ToDate);

            return await query.ToListAsync(token);
        }
    }
}