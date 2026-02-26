using Halda.Core.Models.Attendance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IHolidayRepository : IRepository<Holidays, string>
    {
        Task<IList<Holidays>> GetPublicHolidaysByCompanyIdAsync(string companyId, string searchTerm, string startDate, string endDate, float timezoneOffset, CancellationToken token);
        Task<IList<Holidays>> GetPublicHolidaysByCompanyIdAsync(string companyId, CancellationToken token);
    }
}
