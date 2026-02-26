using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmailConfigRepository : BaseRepository<EmailConfig, string>, IEmailConfigRepository
    {
        public EmailConfigRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<EmailConfig> GetEmailConfigAsync(string companyId, CancellationToken token)
        {
            return await _dbContext.EmailConfigs
                .Where(ec => ec.CompanyId == companyId)
                .OrderBy(ec => ec.UserName) // Optional ordering to select the "first" one in a consistent manner
                .FirstOrDefaultAsync(token);
        }

    }
}
