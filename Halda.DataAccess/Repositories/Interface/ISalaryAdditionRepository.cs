using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryAdditionRepository : IRepository<Designation, string>
    {
        Task<List<SelectListdto>> GetAllEmployee(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<DateTime?> GetJoiningDateAsync(string id, string companyId);
    }
}
