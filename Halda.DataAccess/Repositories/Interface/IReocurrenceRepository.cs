using Halda.Core.Models.Learning;
using Halda.Core.Models.Report;
using Halda.DataAccess.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IReocurrenceRepository : IBaseRepository<Reocurrence, string>
    {
        Task AddOrUpdateRecurrenceAsync(Reocurrence recurrence);
        Task<IEnumerable<Reocurrence>> GetReocurrencesByCompanyIdAsync(string companyId);

        Task<Reocurrence> GetReocurrencesByCourseIdAsync(string courseid);
    }
}
