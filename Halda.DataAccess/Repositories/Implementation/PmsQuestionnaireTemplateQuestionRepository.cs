using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class PmsQuestionnaireTemplateQuestionRepository : BaseRepository<PmsQuestionnaireTemplateQuestion, string>, IPmsQuestionnaireTemplateQuestionRepository
    {
        public PmsQuestionnaireTemplateQuestionRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
