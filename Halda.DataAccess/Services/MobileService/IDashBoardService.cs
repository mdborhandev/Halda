using GTR.Halda.Models.Dto;

namespace Halda.DataAccess.Services.MobileService
{
    public interface IDashBoardService
    {

        DashboardModel GetDashboardData(string comid, string userid);

    }

}
