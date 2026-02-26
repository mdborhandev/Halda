using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmployeeBankRepository : BaseRepository<EmployeeBank, string>, IEmployeeBankRepository
    {
        public EmployeeBankRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task SaveOrUpdateAsync(EmployeeBank model, CancellationToken token)
        {
            var existingRecord = await _dbContext.EmployeeBanks
                .FirstOrDefaultAsync(e => e.EmployeeId == model.EmployeeId, token);

            if (existingRecord != null)
            {
                // Update only provided (non-null) fields
                if (model.AccType.HasValue) existingRecord.AccType = model.AccType;
                if (!string.IsNullOrEmpty(model.AccHolderName)) existingRecord.AccHolderName = model.AccHolderName;
                if (!string.IsNullOrEmpty(model.AccNumber)) existingRecord.AccNumber = model.AccNumber;
                if (!string.IsNullOrEmpty(model.ServiceProvider)) existingRecord.ServiceProvider = model.ServiceProvider;
                if (model.ExpiryDate.HasValue) existingRecord.ExpiryDate = model.ExpiryDate;
                if (!string.IsNullOrEmpty(model.CVV)) existingRecord.CVV = model.CVV;
                if (!string.IsNullOrEmpty(model.BankId)) existingRecord.BankId = model.BankId;
                if (!string.IsNullOrEmpty(model.BankbranchId)) existingRecord.BankbranchId = model.BankbranchId;

                // Always update meta info
                existingRecord.CompanyId = model.CompanyId;
                existingRecord.CreatedByUserId = model.CreatedByUserId;
                existingRecord.DateUpdated = DateTime.UtcNow;

                _dbContext.EmployeeBanks.Update(existingRecord);
            }
            else
            {
                // Create a new record
                model.Id = Guid.NewGuid().ToString();
                model.DateAdded = DateTime.UtcNow;

                await _dbContext.EmployeeBanks.AddAsync(model, token);
            }
        }



    }
}
