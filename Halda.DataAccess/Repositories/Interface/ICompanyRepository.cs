using Halda.Core.DTO.Administration;
using Halda.Core.DTO.Report;
using Halda.Core.Models;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICompanyRepository : IRepository2nd<Company, string>
    {
        Task<CompanyDto> GetCompanyByIdAsync(string id, CancellationToken cancellationToken);
        Task UpdateCompanyAsync(string companyId, CompanyDto model, CancellationToken token);
        Task<CompanyShortDataDTO> GetCompanyShortDataByIdAsync(string companyId, CancellationToken token);
        Task<CompanyDetailsDto> GetCompanyDetailsAsync(string companyId, CancellationToken token);
    }
}
