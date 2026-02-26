using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICountryRepository : IRepository2nd<Country, string>
    {
        Task<List<SelectListdto>> GetAllCountry(
            string searchTerm,
            string selectedvalue,
            string companyId, // make sure you pass this from controller
            CancellationToken token);
    }
}
