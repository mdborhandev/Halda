using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ReocurrenceRepository : BaseRepository<Reocurrence, string>, IReocurrenceRepository
    {
        public ReocurrenceRepository(HaldaDbContext dbContext) : base(dbContext)
        {


        }

        public async Task AddOrUpdateRecurrenceAsync(Reocurrence recurrence)
        {
            if (recurrence == null)
                throw new ArgumentNullException(nameof(recurrence));

            var existing = await _dbContext.Reocurrence
            .Where(r => r.RefId == recurrence.RefId)
            .FirstOrDefaultAsync();


            if (existing == null)
            {
                await _dbContext.Reocurrence.AddAsync(recurrence);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                existing.EveryValue = recurrence.EveryValue;
                existing.EveryUnit = recurrence.EveryUnit;
                existing.RepeatOn = recurrence.RepeatOn;
                existing.RepeatDate = recurrence.RepeatDate;
                existing.RepeatDay = recurrence.RepeatDay;
                existing.Repeatvalue = recurrence.Repeatvalue;
                existing.StartFrom = recurrence.StartFrom;

                existing.EndType = recurrence.EndType;
                existing.OnDate = recurrence.OnDate;
                existing.AfterTimes = recurrence.AfterTimes;

                existing.Typefor = recurrence.Typefor;
                existing.RefId = recurrence.RefId;
                await _dbContext.SaveChangesAsync();

            }


        }

        public async Task<IEnumerable<Reocurrence>> GetReocurrencesByCompanyIdAsync(string companyId)
        {
            return await _dbContext.Reocurrence
                .Where(c => c.CompanyId == companyId)
                .ToListAsync();
        }

        public async Task<Reocurrence> GetReocurrencesByCourseIdAsync(string courseid)
        {
            return await _dbContext.Reocurrence
                .Where(c => c.RefId == courseid)
                .FirstOrDefaultAsync();
        }
    }


}

