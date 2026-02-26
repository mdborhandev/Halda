using Halda.Core.DTO;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SummaryQuestionnaireRepository : BaseRepository<SummaryQuestionnaire, string>, ISummaryQuestionnaireRepository
    {
        public SummaryQuestionnaireRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<SummaryQuestionnaire>> GetSummaryQuestionnaireListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 10)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));
            }

            var query = _dbContext.summaryQuestions.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.QuestionText.ToLower().Contains(searchTerm));
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Paginate the results
            var summaryQuestionnaires = await query
                .OrderBy(x => x.QuestionText)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return summaryQuestionnaires;
        }

        public async Task<int> GetTotalSummaryQuestionnaireCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));
            }

            var query = _dbContext.summaryQuestions.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.QuestionText.ToLower().Contains(searchTerm));
            }

            // Apply CompanyId filter
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            return await query.CountAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllSummaryQuestionsAsync(
            string searchTerm,
            string companyId,
            string selectedValue,
            CancellationToken token)
        {
            var query = _dbContext.summaryQuestions.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId && x.IsActive); // Filter by CompanyId and IsActive

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(q => q.QuestionText.ToLower().Contains(lowerCaseSearchTerm));
            }
            else
            {
                query = query.Take(10); // Limit to 10 results if no search term
            }

            query = query.OrderBy(q => q.QuestionText);

            var result = await query
                .Select(q => new SelectListdto
                {
                    Id = q.Id,
                    Text = q.QuestionText
                })
                .ToListAsync(token);

            return result;
        }
    }

}
