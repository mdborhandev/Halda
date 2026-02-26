using Halda.Core.Models.Setting_Configuration;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class BuyerOTSettingRepository : BaseRepository<BuyerOTSetting, string>, IBuyerOTSettingRepository
    {
        public BuyerOTSettingRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}