using Halda.Core.DTO;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISkillMasterRepository : IRepository<SkillMaster, string>
    {
        Task<List<SkillMaster>> GetSkillMasterListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalSkillMasterCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllSkillMasterAsync(
    string searchTerm,
    string companyId,
    string selectedValue,
    CancellationToken token);

        Task<string> GetOrCreateSkillIdAsync(string skillName, string companyId, CancellationToken token);
    }

}
