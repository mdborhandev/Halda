using Halda.Core.DTO.Administration;
using Halda.Core.DTO.Report;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;


namespace Halda.DataAccess.Repositories.Implementation
{
    public class CompanyRepository : BaseRepository2nd<Company, string>, ICompanyRepository
    {
        public CompanyRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<CompanyDto> GetCompanyByIdAsync(string id, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            var company = await _dbContext.Companys
                .AsNoTracking()
                .Include(c => c.Country)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (company == null)
            {
                return null;
            }

            return new CompanyDto
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                CompanyNameBangla = company.CompanyNameBangla,
                CompanyShortName = company.CompanyShortName,
                PrimaryAddress = company.PrimaryAddress,
                CompanyAddressBangla = company.CompanyAddressBangla,
                SecoundaryAddress = company.SecoundaryAddress,
                comPhone = company.comPhone,
                comPhone2 = company.comPhone2,
                comFax = company.comFax,
                Rawdays = company.Rawdays,
                BusinessType = company.BusinessType,
                VoucherNoCreated = company.VoucherNoCreated,
                comEmail = company.comEmail,
                comWeb = company.comWeb,
                ContPerson = company.ContPerson,
                ContDesig = company.ContDesig,
                ProbationMonth = company.ProbationMonth,
                LogoImagePath = company.LogoImagePath,
                HeaderImagePath = company.HeaderImagePath,
                SignImagePath = company.SignImagePath,
                IsEPZ = company.IsEPZ,
                IsShowCurrencySymbol = company.IsShowCurrencySymbol,
                IsInActive = company.IsInActive,
                IsGroup = company.IsGroup,
                IsDoller = company.IsDoller,
                isBarcode = company.isBarcode,
                isProduct = company.isProduct,
                isCorporate = company.isCorporate,
                isPOSprint = company.isPOSprint,
                IsService = company.IsService,
                isOldDue = company.isOldDue,
                isShortcutSale = company.isShortcutSale,
                isRestaurantSale = company.isRestaurantSale,
                isTouch = company.isTouch,
                isShoeSale = company.isShoeSale,
                isIMEISale = company.isIMEISale,
                isMultipleWh = company.isMultipleWh,
                isMultiCurrency = company.isMultiCurrency,
                isMultiDebitCredit = company.isMultiDebitCredit,
                isVoucherDistributionEntry = company.isVoucherDistributionEntry,
                isChequeDetails = company.isChequeDetails,
                CountryId = company.CountryId,
                Country = company.Country?.CountryName
            };
        }

        public async Task UpdateCompanyAsync(string companyId, CompanyDto model, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                throw new ArgumentException("Company ID is required.");
            }

            var existingCompany = await _dbContext.Companys.FindAsync(new object[] { companyId }, token);
            if (existingCompany == null)
            {
                throw new ArgumentException("Company not found.");
            }

            // Update fields, allowing empty strings to overwrite existing values
            existingCompany.CompanyName = model.CompanyName;
            existingCompany.CompanyNameBangla = model.CompanyNameBangla ?? "";
            existingCompany.CompanyShortName = model.CompanyShortName ?? "";
            existingCompany.PrimaryAddress = model.PrimaryAddress ?? "";
            existingCompany.CompanyAddressBangla = model.CompanyAddressBangla ?? "";
            existingCompany.SecoundaryAddress = model.SecoundaryAddress ?? "";
            existingCompany.comPhone = model.comPhone;
            existingCompany.comPhone2 = model.comPhone2 ?? "";
            existingCompany.comFax = model.comFax ?? "";
            existingCompany.Rawdays = model.Rawdays;
            existingCompany.BusinessType = model.BusinessType ?? "";
            existingCompany.VoucherNoCreated = model.VoucherNoCreated ?? "";
            existingCompany.comEmail = model.comEmail;
            existingCompany.comWeb = model.comWeb ?? "";
            existingCompany.ContPerson = model.ContPerson ?? "";
            existingCompany.ContDesig = model.ContDesig ?? "";
            existingCompany.CountryId = model.CountryId;
            existingCompany.ProbationMonth = model.ProbationMonth ?? "3";

            // Update file paths
            existingCompany.LogoImagePath = model.LogoImagePath ?? existingCompany.LogoImagePath;
            existingCompany.HeaderImagePath = model.HeaderImagePath ?? existingCompany.HeaderImagePath;
            existingCompany.SignImagePath = model.SignImagePath ?? existingCompany.SignImagePath;

            // Update boolean fields, defaulting to false if not provided
            existingCompany.IsEPZ = model.IsEPZ ?? false;
            existingCompany.IsShowCurrencySymbol = model.IsShowCurrencySymbol ?? false;
            existingCompany.IsInActive = model.IsInActive ?? false;
            existingCompany.IsGroup = model.IsGroup ?? false;
            existingCompany.IsDoller = model.IsDoller ?? false;
            existingCompany.isBarcode = model.isBarcode ?? false;
            existingCompany.isProduct = model.isProduct ?? false;
            existingCompany.isCorporate = model.isCorporate ?? false;
            existingCompany.isPOSprint = model.isPOSprint ?? false;
            existingCompany.IsService = model.IsService ?? false;
            existingCompany.isOldDue = model.isOldDue ?? false;
            existingCompany.isShortcutSale = model.isShortcutSale ?? false;
            existingCompany.isRestaurantSale = model.isRestaurantSale ?? false;
            existingCompany.isTouch = model.isTouch ?? false;
            existingCompany.isShoeSale = model.isShoeSale ?? false;
            existingCompany.isIMEISale = model.isIMEISale ?? false;
            existingCompany.isMultipleWh = model.isMultipleWh ?? false;
            existingCompany.isMultiCurrency = model.isMultiCurrency ?? false;
            existingCompany.isMultiDebitCredit = model.isMultiDebitCredit ?? false;
            existingCompany.isVoucherDistributionEntry = model.isVoucherDistributionEntry ?? false;
            existingCompany.isChequeDetails = model.isChequeDetails ?? false;

            existingCompany.DateUpdated = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(token);
        }

        public async Task<CompanyShortDataDTO> GetCompanyShortDataByIdAsync(string companyId, CancellationToken token)
        {
            return await _dbContext.Companys
                .Where(c => c.Id == companyId)
                .Select(c => new CompanyShortDataDTO
                {
                    CompanyName = c.CompanyName,
                    LogoImagePath = c.LogoImagePath,
                    PrimaryAddress = c.PrimaryAddress
                })
                .FirstOrDefaultAsync(token);
        }


        public async Task<CompanyDetailsDto> GetCompanyDetailsAsync(string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var companyDetails = await _dbContext.Companys
                .AsNoTracking()
                .Where(x => x.Id == companyId) // Assuming IsInActive is used instead of IsDelete
                .Join(_dbContext.Countries,
                      company => company.CountryId,
                      country => country.CountryId,
                      (company, country) => new CompanyDetailsDto
                      {
                          CompanyId = company.Id,
                          Country = country.CountryName,
                          CountryCode = country.CountryCode,
                          CurrencySymbol = country.CurrencySymbol
                      })
                .FirstOrDefaultAsync(token);

            return companyDetails;
        }
    }
}
