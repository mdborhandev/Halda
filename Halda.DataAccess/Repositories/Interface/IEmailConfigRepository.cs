using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmailConfigRepository : IRepository<EmailConfig, string>
    {
        Task<EmailConfig> GetEmailConfigAsync(string companyId, CancellationToken token);

    }
}
