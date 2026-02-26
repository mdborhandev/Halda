using GTR.Halda.Models.Dto;
using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Services.MobileService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.APIControllers
{

    //[ChitraAuthorization]
    public class MDashboardController : MApiBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDashBoardService dashBoardService;

        public MDashboardController(IUnitOfWork unitOfWork, IDashBoardService dashBoardService)
        {
            _unitOfWork = unitOfWork;
            this.dashBoardService = dashBoardService;
        }



        //[HttpGet]
        //[Route("GetDashBoardModel")]
        //public async Task<ActionResult<DashboardModel>> GetDashBoardModel()
        //{
        //    var companyId =  User.GetCompanyId();
        //    var CreatedByUserId = User.GetUserId();


        //    try
        //    {
        //        var emp = await _unitOfWork.employeeRepository.Single(e => e.EmpUserId == CreatedByUserId && e.CompanyId == companyId);

        //        var menuList = new List<MenuModel>
        //{
        //    new MenuModel { Text = "Attendance", Value = "attendance" },
        //    new MenuModel { Text = "Payslip", Value = "payslip" },
        //    new MenuModel { Text = "Expense", Value = "expense" },
        //    new MenuModel { Text = "Documents", Value = "documents" },
        //    new MenuModel { Text = "Company", Value = "company" }
        //};

        //        // Construct the DashboardModel response.
        //        var dashboardList = new DashboardModel
        //        {
        //            MenuItem = menuList
        //        };
        //        return Ok(dashboardList);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception or handle it appropriately
        //        return StatusCode(500, "Internal Server Error");
        //    }

        //}





        [HttpGet]
        [Route("GetDashBoardModel")]
        public async Task<ActionResult<DashboardModel>> GetDashBoardModel()
        {
            var companyId = User.GetCompanyId();
            var UserId = User.GetUserId();

            try
            {
                var emp = await _unitOfWork.employeeRepository.Single(e => e.EmpUserId == UserId && e.CompanyId == companyId);
                if (emp is null)
                {
                    var emptyDashboard = new DashboardModel
                    {
                        MonthlyAttendanceSummary = new List<MonthlyAttendanceSummary>(),
                        MenuItem = new List<MenuModel>()
                    };
                    return Ok(emptyDashboard);
                }

                var DashboardList = dashBoardService.GetDashboardData(companyId!, emp.Id);

                await Task.CompletedTask;
                return Ok(DashboardList);
            }
            catch (Exception ex)
            {
                // Log the exception or handle it appropriately
                return StatusCode(500, "Internal Server Error");
            }
        }
    }

}