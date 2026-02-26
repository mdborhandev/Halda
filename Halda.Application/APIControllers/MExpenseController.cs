using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.APIControllers
{
    //[ChitraAuthorization]
    public class MExpenseController : MApiBaseController
    {
        private readonly IUnitOfWork unitOfWork;

        public MExpenseController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        [HttpPost("submitExpense")]
        public async Task<IActionResult> SubmitExpense([FromBody] EmpExpense expense, CancellationToken cancellationToken)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var companyId =  User.GetCompanyId();
                var UserId = User.GetUserId();

                expense.CompanyId = companyId;
                expense.CreatedByUserId = UserId;

                await unitOfWork.expenseRepository.CreateExpenseAsync(expense, cancellationToken);
                await unitOfWork.SaveAsync(cancellationToken);

                return Ok();

            }
            catch (Exception)
            {
                return BadRequest(
                    new
                    {
                        message = "An error occurred while submitting the expense."
                    }
                );
            }


        }
        [HttpGet("GetExpenseList")]
        public async Task<IActionResult> GetExpenseList(string id, CancellationToken token)
        {

            try
            {
                if (string.IsNullOrEmpty(id))
                    return BadRequest("Id is required");
                var companyId =  User.GetCompanyId();
                var UserId = User.GetUserId();

                var expenseList = await unitOfWork.expenseRepository.GetExpenseByIdAsync(UserId, token);
                if (expenseList == null)
                {
                    return NotFound();
                }
                return Ok(expenseList);
            }
            catch (Exception)
            {
                return BadRequest(
                    new
                    {
                        message = "An error occurred while fetching the expense list."
                    }
                );

            }
        }
    }
}
