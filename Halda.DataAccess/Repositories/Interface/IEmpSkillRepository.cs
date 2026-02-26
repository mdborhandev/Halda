using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpSkillRepository : IRepository<EmpSkill, string>
    {
        Task<List<SelectListdto>> GetAllSkill(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
    }
}
