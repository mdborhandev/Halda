using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IVerificationRepository : IRepository<Verification, string>
    {
        Task<IList<Verification>> GetVerificationsByCompanyIdAsync(string companyId, CancellationToken token);
    }
}
