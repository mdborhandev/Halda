using Halda.Core.DTO.Learning;
using Halda.Core.Models.Learning;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICareerPathRepository : IBaseRepository<CareerPath, string>
    {
        Task<IEnumerable<CareerPathDto>> GetCareerPathsByCompanyIdAsync(string companyId);
        Task<CareerPath> UpdateAsync(CareerPath careerPath);
        Task<List<CareerPathDto>> GetCareerPathsByCompanyIdAndDesignationIdAsync(string companyId, string designationId);
        Task<IEnumerable<CareerProgress>> GetCareerProgressByEmployeeIdAsync(string employeeId, string title);
        Task<bool> DeleteCareerPathAsync(string careerPathId);
        Task AssignCareerPathToEmployeesAsync(string companyId, string userid, string careerPathId);

        Task<string> GetCareerPathIdByDesignationIdAsync(string desigId);

        Task<IEnumerable<Paths>> GetCareerPathModulesAsync(string careerPathId);
        Task<CareerPath> GetFirstOrDefaultAsync(Expression<Func<CareerPath, bool>> predicate);

        
    }


}
