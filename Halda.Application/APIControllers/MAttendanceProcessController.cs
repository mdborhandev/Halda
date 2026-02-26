using Halda.Application.AuthorizationAttribute;
using Halda.Core.DTO.Attendance;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.APIControllers
{
    //[ChitraAuthorization]
    [Route("api/[controller]")]
    [ApiController]
    public class MAttendanceProcessController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRawQueryHelper _rawQueryHelper;


        public MAttendanceProcessController(IUnitOfWork unitOfWork, IRawQueryHelper rawQueryHelper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _rawQueryHelper = rawQueryHelper ?? throw new ArgumentNullException(nameof(rawQueryHelper));
        }

        [HttpPost("ProcessAttendance")]

        public async Task<IActionResult> AttendanceProcess(AttendanceProcessDTO attendanceProcessDTO, CancellationToken token)
        {
            try
            {
                if (attendanceProcessDTO == null)
                {
                    return BadRequest("Invalid input parameters.");
                }

                string? companyId = attendanceProcessDTO.CompanyId;

                if (companyId == null)
                {
                    return BadRequest("Company ID is required.");
                }

                string? date = attendanceProcessDTO.PrcDate;

                if (date == null)
                {
                    return BadRequest("Date is required.");
                }

                string query = $@"CALL prc_attendanceprocess('{companyId}', '{date}');";

                var result = await _rawQueryHelper.ExecuteAsync(query);

                return Ok(new
                {
                    success = true,
                    message = $"Attendance on {date} processed successfully"
                });
            }
            catch (Exception)
            {
                throw;
            }
        }
    }


}
