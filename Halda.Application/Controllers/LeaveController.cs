using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class LeaveController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRawQueryHelper _rawQueryHelper;

        public LeaveController(IUnitOfWork unitOfWork, IRawQueryHelper rawQueryHelper, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _rawQueryHelper = rawQueryHelper;
        }


        [HttpGet]

        public IActionResult Index()
        {
            return Ok();
        }

        public async Task<IActionResult> CalculateELBalance(DateOnly effectiveDate, CancellationToken token)
        {
            try
            {
                // Get company ID from claims
                var companyId = User.GetCompanyId();

                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest("Invalid company ID");
                }

                //// Prepare parameters for the stored procedure
                //var parameters = new DynamicParameters();
                //parameters.Add("@comid", companyId, DbType.String);
                //parameters.Add("@employeeid", userId, DbType.String);
                //parameters.Add("@effectivedate", effectiveDate, DbType.Date);

                //// Execute stored procedure using Dapper
                //await _rawQueryHelper.ExecuteAsync(
                //    "sp_calculate_earnleave",
                //    parameters
                //);
                // Execute stored procedure using Dapper

                await _rawQueryHelper.ExecuteAsync(
                           $"CALL public.prc_leavebalancaupdate('{companyId}',NULL, '{effectiveDate}',CURRENT_DATE)"
                        );

                return Ok(new { Message = "Earned leave balance calculated successfully" });

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
