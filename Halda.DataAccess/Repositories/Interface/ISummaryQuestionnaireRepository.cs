using Halda.Core.DTO;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISummaryQuestionnaireRepository: IRepository<SummaryQuestionnaire, string>
    {
        Task<List<SummaryQuestionnaire>> GetSummaryQuestionnaireListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 10);
        Task<int> GetTotalSummaryQuestionnaireCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllSummaryQuestionsAsync(
            string searchTerm,
            string companyId,
            string selectedValue,
            CancellationToken token);
    }
}
    