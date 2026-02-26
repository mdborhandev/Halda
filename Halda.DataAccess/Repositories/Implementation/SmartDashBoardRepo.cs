using Halda.Core.DTO.SmartDashBoard;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class DyDashBoardRepository : BaseRepository<DyDashBoardModel, string>, IDyDashBoardRepository
    {
        public DyDashBoardRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        

       public async Task<DasboardViewDto> GetDashBoardConfig(string comid,string userid)
        {

            var dashview = new DasboardViewDto();            
            var result = await _dbContext.DyDashBoard.Where(x =>x.CompanyId==comid&& x.Isvisible == true && x.IsSystem == false && x.Type != "Custom" && x.Type != "Statement" && x.Type != "Inventory").Select(item =>
                        new ChartDataResult()
                        {
                            Id = item.Id,
                            Additionalfilter = item.AdditionalFilter,
                            Additionalfilterdata = item.AdditionalFilterValue,
                            Groupby = item.Grouptitle,
                            Groupfilterid = item.GroupFilterValue,
                            SelectColums = item.GroupBy,
                            Timepreriod = item.TimePriod,
                            Type = item.Type,
                            IsSystem = item.IsSystem,
                            ChartTitle = item.ChartTitle,
                            ChartType = item.ChartType,
                            Grouptitle=item.Grouptitle,
                        }).ToListAsync();
            dashview.Charts = result;
            dashview.LayoutOrders = _dbContext.DashBoardLayoutOrder.Where(x => x.CompanyId == comid).ToList();
            return dashview;
        }
    }

    public class DyDashVariableRepository : BaseRepository2nd<DyVariableModel, string>, IDyDashVariableRepository
    {
        public DyDashVariableRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<DyVariableModel> GetAll()
        {
            return _dbContext.DyVariable.AsQueryable();
        }

    }

    public class DashBoardLayoutOrderRepository : BaseRepository<DashBoardLayoutOrder, string>, IDashBoardLayoutOrderRepository
    {
        public DashBoardLayoutOrderRepository(HaldaDbContext context) : base(context)
        {
        }

    }
}
