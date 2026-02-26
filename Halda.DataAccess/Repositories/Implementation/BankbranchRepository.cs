using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class BankbranchRepository : BaseRepository<Bankbranch, string>, IBankbranchRepository
    {
        public BankbranchRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<Bankbranch>> GetBankbranchListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            // Query the BankBranches table and include related Bank details
            var query = _dbContext.BankBranches
                .AsNoTracking() // Optimize for read-only queries
                .Include(b => b.Bank) // Include related Bank entity
                .Where(b => b.CompanyId == companyId && !b.IsDelete); // Filter by CompanyId

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(b =>
                    (b.BranchName != null && b.BranchName.ToLower().Contains(searchTerm)) ||
                    (b.BranchCode != null && b.BranchCode.ToLower().Contains(searchTerm)) ||
                    (b.BranchAddress != null && b.BranchAddress.ToLower().Contains(searchTerm)) ||
                    (b.Bank.BankName != null && b.Bank.BankName.ToLower().Contains(searchTerm)) // Search in BankName as well
                );
            }

            // Paginate the results
            var bankbranches = await query
                .OrderByDescending(b => b.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return bankbranches;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            // Query the BankBranches table and include related Bank details
            var query = _dbContext.BankBranches
                .AsNoTracking() // Optimize for read-only queries
                .Include(b => b.Bank) // Include related Bank entity
                .Where(b => b.CompanyId == companyId && !b.IsDelete); // Filter by CompanyId

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(b =>
                    (b.BranchName != null && b.BranchName.ToLower().Contains(searchTerm)) ||
                    (b.BranchCode != null && b.BranchCode.ToLower().Contains(searchTerm)) ||
                    (b.BranchAddress != null && b.BranchAddress.ToLower().Contains(searchTerm)) ||
                    (b.Bank.BankName != null && b.Bank.BankName.ToLower().Contains(searchTerm)) // Search in BankName as well
                );
            }

            // Return the total count
            return await query.CountAsync(token);
        }


        public async Task<List<SelectListdto>> GetAllBankBranches(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            var query = _dbContext.BankBranches.AsQueryable();

            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Check if searchTerm is null or empty, if so load the first 10 bank branches
            if (string.IsNullOrEmpty(searchTerm))
            {
                // Convert the result of GetAll() to IQueryable
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.BranchName.ToLower().Contains(lowerCaseSearchTerm) ||
                                          d.BranchCode.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = $"{d.BranchName}"
            }).ToListAsync(token);

            return result;
        }


        public async Task<List<SelectListdto>> GetAllBankBranchByBank(string searchTerm, string bankId, string companyId, string selectedValue, CancellationToken token)
        {
            var query = _dbContext.BankBranches.AsQueryable();

            // Filter by companyId
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete);

            // Filter by bankId
            if (!string.IsNullOrEmpty(bankId))
            {
                query = query.Where(x => x.BankId == bankId);
            }

            // Search functionality
            if (string.IsNullOrEmpty(searchTerm))
            {
                // Load the first 10 bank branches if no search term is provided
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.BranchName.ToLower().Contains(lowerCaseSearchTerm));
            }

            // Select into DTO
            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Id,
                Text = d.BranchName
            }).ToListAsync(token);

            return result;
        }


    }
}
