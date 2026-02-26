using Halda.Core.Models.PreOnboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;


namespace Halda.DataAccess.Repositories.Implementation
{
    public class PreonboardingQuizRepository : BaseRepository<PreonboardingQuiz, string>, IPreonboardingQuizRepository
    {
        public PreonboardingQuizRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

    }
}
