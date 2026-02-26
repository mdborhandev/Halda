using Halda.Core.DTO.SmartDashBoard;
using Halda.Core.Models;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IDyDashVariableRepository : IRepository2nd<DyVariableModel, string>
    {
        IQueryable<DyVariableModel> GetAll();
    }

    public interface IDyDashBoardRepository : IRepository<DyDashBoardModel, string>
    {
        Task<DasboardViewDto> GetDashBoardConfig(string comid, string userid);
    }

    public interface IDashBoardLayoutOrderRepository : IRepository<DashBoardLayoutOrder, string>
    {

    }
}
