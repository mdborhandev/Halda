using Halda.Core.DTO;
using Halda.Core.DTO.Requisitions;
using Halda.Core.Models.Budgeting;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
namespace Halda.DataAccess.Repositories.Implementation
{
    public class HiringBudgetTemplateRepository : BaseRepository<HiringBudgetTemplate, string>, IHiringBudgetTemplateRepository
    {
        private readonly HaldaDbContext _dbContext;

        public HiringBudgetTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        // Method to get all hiring budget templates for a specific company
        public async Task<IEnumerable<HiringBudgetTemplate>> GetAllAsync(string? companyId)
        {
            return await _dbContext.HiringBudgetTemplates
                .Where(hbt => hbt.CompanyId == companyId)
                .Include(t => t.Stages)
                    .ThenInclude(s => s.Categories)
                        .ThenInclude(c => c.Items)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        // Method to get a hiring budget template by its ID for a specific company
        public async Task<HiringBudgetTemplate> GetByIdAsync(string id, string? companyId)
        {
            return await _dbContext.HiringBudgetTemplates
                .Where(hbt => hbt.CompanyId == companyId)
                .Include(t => t.Stages)
                    .ThenInclude(s => s.Categories)
                        .ThenInclude(c => c.Items)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        // Method to get hiring budget templates by designation
        public async Task<IEnumerable<HiringBudgetTemplate>> GetByDesignationAsync(string designation)
        {
            try
            {
                return await _dbContext.HiringBudgetTemplates
                    .Where(t => t.Designation.ToLower() == designation.ToLower())
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving templates for designation {designation}", ex);
            }
        }

        // Method to add a new hiring budget template
        public async Task AddAsync(HiringBudgetTemplate template)
        {
            try
            {
                // Validate template
                if (template == null)
                    throw new ArgumentNullException(nameof(template));

                // Set creation timestamp
                template.CreatedAt = DateTime.UtcNow;

                await _dbContext.HiringBudgetTemplates.AddAsync(template);
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding hiring budget template", ex);
            }
        }

        // Method to update an existing hiring budget template
        public void Update(HiringBudgetTemplate template)
        {
            try
            {
                // Validate template
                if (template == null)
                    throw new ArgumentNullException(nameof(template));

                // Set update timestamp
                template.UpdatedAt = DateTime.UtcNow;

                _dbContext.HiringBudgetTemplates.Update(template);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating hiring budget template with ID {template?.Id}", ex);
            }
        }

        // Method to remove a hiring budget template
        public void Remove(HiringBudgetTemplate template)
        {
            try
            {
                if (template == null)
                    throw new ArgumentNullException(nameof(template));

                _dbContext.HiringBudgetTemplates.Remove(template);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error removing hiring budget template with ID {template?.Id}", ex);
            }
        }

        // Method to calculate the total budget across all templates
        public async Task<decimal> GetTotalBudgetAsync()
        {
            try
            {
                return await _dbContext.HiringBudgetTemplates.SumAsync(t => t.TotalBudget);
            }
            catch (Exception ex)
            {
                throw new Exception("Error calculating total budget", ex);
            }
        }

        // Method to check if a hiring budget template exists by ID
        public async Task<bool> ExistsAsync(string id)
        {
            try
            {
                return await _dbContext.HiringBudgetTemplates.AnyAsync(t => t.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking existence of template with ID {id}", ex);
            }
        }

        // Method to get active hiring budget templates (e.g., those created/updated within the last year)
        public async Task<IEnumerable<HiringBudgetTemplate>> GetActiveTemplatesAsync()
        {
            try
            {
                // Assuming active templates are those created/updated within the last year
                var oneYearAgo = DateTime.UtcNow.AddYears(-1);

                return await _dbContext.HiringBudgetTemplates
                    .Where(t => t.CreatedAt >= oneYearAgo || (t.UpdatedAt.HasValue && t.UpdatedAt >= oneYearAgo))
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving active templates", ex);
            }
        }

        // Method to get designations for a specific company
        public async Task<List<Core.DTO.Requisitions.DesignationViewModel>> GetDesignationsAsync(string companyId)
        {
            return await _dbContext.Designations
                            .Where(d => d.CompanyId == companyId)
                            .Select(d => new Core.DTO.Requisitions.DesignationViewModel
                            {
                                Id = d.Id,
                                DesigName = d.DesigName,
                                DeptId = d.DepartmentId
                            })  // Select only the designame column
                            .ToListAsync();  // Convert to a list asynchronously
        }
    }
}