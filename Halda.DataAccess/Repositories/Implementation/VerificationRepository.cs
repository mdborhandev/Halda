using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class VerificationRepository : BaseRepository<Verification, string>, IVerificationRepository
    {
        public VerificationRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IList<Verification>> GetVerificationsByCompanyIdAsync(string companyId, CancellationToken token)
        {
            return await _dbContext.Verifications
                .Where(v => v.CompanyId == companyId && !v.IsDelete)
                .ToListAsync(token);
        }
    }
}
