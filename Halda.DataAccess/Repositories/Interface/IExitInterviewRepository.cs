using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IExitInterviewRepository : IRepository<ExitInterview, string>
    {

        Task<IEnumerable<ExitInterviewTemplate>> GetAllTemplatesAsync();
        //ExitInterviewTemplate GetTemplateByDesignation(string designationId);
        //void CreateTemplate(ExitInterviewTemplate template);
        //List<ExitInterview> GetExitInterviewsByEmployee(string employeeId);
        //void SaveExitInterviewResponses(List<ExitInterview> exitInterviews);

        Task<ExitInterviewTemplate> CreateTemplateAsync(ExitInterviewTemplate template);
        Task<IEnumerable<ExitInterviewTemplate>> GetTemplatesByDesignationAsync(string companyId, string designationId);
        //public async Task<ExitInterviewTemplate> SaveTemplateAsync(ExitInterviewTemplate template);
        Task<ExitInterview> CreateInterviewAsync(ExitInterview interview);
        Task<IEnumerable<ExitInterview>> GetInterviewsByEmployeeAsync(string employeeId);
        Task<bool> DeleteTemplateAsync(string templateId);
        Task<ExitInterviewTemplate> UpdateTemplateAsync(ExitInterviewTemplate template);
        void Add(ExitInterviewTemplate template);
        Task AddAsync(ExitInterviewTemplate qTemplate);
        Task SaveChangesAsync();
        Task<ExitInterviewTemplate> GetByIdAsync(string id);

        Task<IEnumerable<ExitInterview>> GetInterviewAnswersByEmployeeAsync(string employeeId);
        Task UpdateInterviewAsync(ExitInterview interview);
        Task<List<Designation>> GetDesignationsAsync(string companyId);
        Task<IEnumerable<ExitInterviewTemplate>> GetTemplatesByCompanyAndDesignationAsync(string companyId, string designationId);
        Task DeleteTemplatesByDesignationAsync(string companyId, string designationId);
        Task<ExitInterview?> GetAnswerByEmployeeAndTemplate(string companyId, string employeeId, string templateId);
        Task<List<ExitInterview>> GetAnswersByEmployeeId(string companyId, string employeeId);
        Task<ExitInterview?> GetAnswerByEmployeeAndQuestion(string companyId, string employeeId, string question);
        Task CopyTemplatesAsync(string companyId, string designationId, string userId);
        Task AddTemplateDetailsAsync(ExitInterviewTemplateDetails details);
        Task<Designation> GetDesignationByIdAsync(string companyId, string designationId);
        Task<ExitInterviewTemplateDetails> GetTemplateDetailsByDesignationAsync(string companyId, string designationId);
        Task<IEnumerable<ExitInterviewTemplate>> GetTemplateByCompanyAndDesignationAsync(string companyId, string designationId);
    }
}
