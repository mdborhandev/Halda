using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class ShiftEmpController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public ShiftEmpController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveShift([FromBody] Shift model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid shift data" });
            }

            try
            {
                var CompanyId =  User.GetCompanyId();;
                var UserId = User.GetUserId();

                var existingDesignation = await _unitOfWork.shiftRepository.SingleOrDefaultAsync(
                  d => d,
                  token,
                  predicate: d =>
                      d.ShiftName.ToLower() == model.ShiftName.ToLower() &&
                      d.CompanyId == CompanyId
                );

                if (existingDesignation != null)
                {
                    return BadRequest(new { error = true, message = "This name already exists in the Shift" });
                }

                model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
                await _unitOfWork.shiftRepository.AddAsync(model);
                await _unitOfWork.SaveAsync(token);
                return Ok(new { error = false, model.Id, model.ShiftName, message = "Saved successfully" });

            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
