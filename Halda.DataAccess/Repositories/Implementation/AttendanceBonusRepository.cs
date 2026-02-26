using Halda.Core.Models.Setting_Configuration;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AttendanceBonusRepository : BaseRepository<AttendanceBonusSetting, string>, IAttendanceBonusRepository
    {
        public AttendanceBonusRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}