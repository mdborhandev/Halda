using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class PmsQuestionnaireTemplateAssignmentRepository : BaseRepository<PmsQuestionnaireTemplateAssignment, string>, IPmsQuestionnaireTemplateAssignmentRepository
    {
        public PmsQuestionnaireTemplateAssignmentRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
