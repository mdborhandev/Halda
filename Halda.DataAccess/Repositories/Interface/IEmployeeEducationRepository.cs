using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeEducationRepository : IRepository<EmpEdu, string>
    {
        Task<IEnumerable<EmpEdu>> GetEducationByEmployeeIdAsync(string employeeId, CancellationToken token);
        Task<bool> UpdateEducationRecordAsync(EmpEdu educationRecord, CancellationToken token);
        Task<List<string>> GetInstituteSuggestionsAsync(string query);
        Task<List<string>> GetDegreeSuggestionsAsync(string query);
        Task<List<string>> GetSubjectSuggestionsAsync(string query);

    }

}
