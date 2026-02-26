using Halda.Core.DTO.Onboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class BankDetailsRepository : BaseRepository<EmployeeBank, string>, IBankDetailsRepository
    {
        public BankDetailsRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<EmployeeBankDTO> GetBankDetailData(string employeeId, CancellationToken token)
        {
            // Fetch the employee data by employeeId
            var employeeData = await _dbContext.EmployeeBanks
                .Where(x => x.EmployeeId == employeeId)
                .Select(x => new EmployeeBankDTO
                {
                    Id = x.Id,
                    AccHolderName = x.AccHolderName,
                    AccType = x.AccType,
                    AccTypeText = x.AccType.HasValue ? x.AccType.ToString() : null,
                    AccNumber = x.AccNumber,
                    
                    
                    EmployeeId = x.EmployeeId
                })
                .FirstOrDefaultAsync(token);



            return employeeData;
        }

        public async Task<EmployeeBankDTO> GetBankDetailDataOnChange(string employeeId, int accType, CancellationToken token)
        {
            var accountType = (AccountType)accType;
            // Fetch the employee data by employeeId
            var employeeData = await _dbContext.EmployeeBanks
                .Where(x => x.EmployeeId == employeeId && x.AccType == accountType)
                .Select(x => new EmployeeBankDTO
                {
                    Id = x.Id,
                    AccHolderName = x.AccHolderName,
                    AccType = x.AccType,
                    AccTypeText = x.AccType.HasValue ? x.AccType.ToString() : null,
                    AccNumber = x.AccNumber,
                    EmployeeId = x.EmployeeId
                })
                .FirstOrDefaultAsync(token);



            return employeeData;
        }


    }
}
