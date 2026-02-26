using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class CountryRepository : BaseRepository2nd<Country, string>, ICountryRepository
    {
        public CountryRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<SelectListdto>> GetAllCountry(
            string searchTerm,
            string selectedvalue,
            string companyId,
            CancellationToken token)
        {
            // 1. Determine which country must be selected and shown first
            string targetCountryName = "N/A";

            if (!string.IsNullOrWhiteSpace(selectedvalue))
            {
                targetCountryName = selectedvalue.Trim();
            }
            else if (!string.IsNullOrWhiteSpace(companyId))
            {
                var name = await _dbContext.Companys
                    .Where(c => c.Id == companyId)
                    .Select(c => c.Country.CountryName)
                    .FirstOrDefaultAsync(token);

                if (!string.IsNullOrWhiteSpace(name))
                    targetCountryName = name.Trim();
            }

            bool hasSearch = !string.IsNullOrWhiteSpace(searchTerm);
            string search = hasSearch ? searchTerm.Trim().ToLowerInvariant() : "";

            // 2. Load ALL countries once (very fast, usually < 250 rows)
            var allCountries = await _dbContext.Countries
                .OrderBy(c => c.Serial ?? 999999)
                .Select(c => new SelectListdto
                {
                    Id = c.CountryId,
                    Text = c.CountryName.Trim(),
                    Selected = false
                })
                .ToListAsync(token);

            // 3. Apply search filter (or take top 10 when no search)
            var filtered = hasSearch
                ? allCountries.Where(c => c.Text.ToLowerInvariant().Contains(search)).ToList()
                : allCountries.Take(10).ToList();

            // 4. Force the target country to be first + selected
            SelectListdto targetItem = null;

            // Try to find it in filtered list first
            targetItem = filtered.FirstOrDefault(x =>
                string.Equals(x.Text, targetCountryName, StringComparison.OrdinalIgnoreCase));

            // If not found in filtered → get from full list
            if (targetItem == null)
            {
                targetItem = allCountries.FirstOrDefault(x =>
                    string.Equals(x.Text, targetCountryName, StringComparison.OrdinalIgnoreCase));
            }

            // If target exists → remove from current position and put first
            if (targetItem != null)
            {
                filtered.RemoveAll(x => x.Id == targetItem.Id);
                targetItem.Selected = true;
                filtered.Insert(0, targetItem);
            }

            // 5. Final limit: 11 items only when no search
            if (!hasSearch)
            {
                filtered = filtered.Take(11).ToList();
            }

            return filtered;
        }
    }
}
