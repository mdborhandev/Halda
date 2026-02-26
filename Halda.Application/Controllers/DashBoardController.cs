using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class DashBoardController : BaseController
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IRawQueryHelper rawQuery;

        public DashBoardController(IUnitOfWork unitOfWork, IRawQueryHelper rawQuery, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.rawQuery = rawQuery;
        }
        public async Task<IActionResult> PreOnboardingData(CancellationToken token)
        {

            var result = await unitOfWork.applicantApplicationRepository.GetDashBoardData(User.GetCompanyId(), token);
            return Ok(result);
        }
        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> GetChartData(string type)
        //{
        //    try
        //    {
        //        var comid = User.GetCompanyId();
        //        if (string.IsNullOrEmpty(type))
        //        {
        //            return NoContent();
        //        }
        //        var result = new List<ChartData>();
        //        var dataset = new ChartDataSet();
        //        if (type == "byGender")
        //        {
        //            result.AddRange(await rawQuery.QueryAsync<ChartData>($"SELECT gender AS Labels, COUNT(*) AS Data FROM public.employees as e where e.companyid='{comid}' GROUP BY gender;"));
        //            if (result.Count() > 0)
        //            {
        //                dataset.Datas = result.Select(x => x.Data).ToArray();
        //                dataset.Labels = result.Select(x => x.Labels).ToArray();

        //            }

        //        }
        //        if (type == "byDepartment")
        //        {
        //            result.AddRange(await rawQuery.QueryAsync<ChartData>($"SELECT d.deptname  AS labels, COUNT(*) AS data FROM public.employees as e inner join departments d on d.id =e.departmentid where e.companyid='{comid}' GROUP BY departmentid,d.deptname;"));
        //            if (result.Count() > 0)
        //            {
        //                dataset.Datas = result.Select(x => x.Data).ToArray();
        //                dataset.Labels = result.Select(x => x.Labels).ToArray();

        //            }

        //        } 
        //        if (type == "byDesignation")
        //        {
        //            result.AddRange(await rawQuery.QueryAsync<ChartData>($"SELECT d.designame  AS labels, COUNT(*) AS data FROM public.employees as e inner join designations d on d.id =e.designationid where e.companyid='{comid}' GROUP BY designationid,d.designame;"));
        //            if (result.Count() > 0)
        //            {
        //                dataset.Datas = result.Select(x => x.Data).ToArray();
        //                dataset.Labels = result.Select(x => x.Labels).ToArray();

        //            }

        //        }
        //        return Ok(dataset);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }

        //}

        [HttpPost]
        public async Task<IActionResult> SaveMenuPreferences([FromBody] Dictionary<string, bool> preferences, CancellationToken token)
        {
            var userId = Request.GetEmployeeId();
            var companyId = User.GetCompanyId();

            // Convert the preferences dictionary to a JSON string
            var jsonPrefs = new
            {
                colDefs = preferences.Select(kv => new
                {
                    field = kv.Key,
                    title = kv.Key, // You can map to display title if needed
                    visible = kv.Value
                }).ToList()
            };

            string jsonString = JsonSerializer.Serialize(jsonPrefs);

            // Save the JSON string in a single column
            var userPref = await unitOfWork.columnFilterRepository.SingleOrDefaultAsync(selector: u => u, token,
                                predicate: u => u.CreatedByUserId == userId && u.CompanyId == companyId && u.ListName == "DBMenuOptions");
            if (userPref == null)
            {
                userPref = new ColumnFilterModel
                {
                    CreatedByUserId = userId,
                    CompanyId = companyId,
                    DateAdded = DateTime.UtcNow,
                    IsDelete = false,
                    ListName = "DBMenuOptions",
                    KeyValue = jsonString
                };
                await unitOfWork.columnFilterRepository.AddAsync(userPref);
            }
            else
            {
                userPref.KeyValue = jsonString;
                userPref.DateUpdated = DateTime.UtcNow;
                userPref.UpdateByUserId = userId;
                await unitOfWork.columnFilterRepository.EditAsync(userPref);

            }

            await unitOfWork.SaveAsync(token);
            return Ok();
        }


        // To load preferences on page load
        public async Task<IActionResult> GetMenuPreferences(CancellationToken token)
        {
            var userId = Request.GetEmployeeId();
            var companyId = User.GetCompanyId();
            var userPref = await unitOfWork.columnFilterRepository.SingleOrDefaultAsync(selector: u => u.KeyValue, token,
                    predicate: u => u.CreatedByUserId == userId && u.CompanyId == companyId && u.ListName == "DBMenuOptions");

            return Ok(userPref);

        }

    }
}
