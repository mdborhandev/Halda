using Halda.Core.Models;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IRecruitmentVariableRepository : IRepository<RecruitmentVariable, string>
    {
        Task<List<JobMileStone>> PreOnBoardingVar(string jobPostId, CancellationToken token);
        Task<List<VariableData>> RejectOptions(CancellationToken token);
        Task<Dictionary<string, List<VariableData>>> SurveyOptions(CancellationToken token);
        Task<List<object>> GetPreProcessChecklistVar(string type, string comId, CancellationToken token);
        Task<string> GetShortlistId(CancellationToken token);
    }
}
