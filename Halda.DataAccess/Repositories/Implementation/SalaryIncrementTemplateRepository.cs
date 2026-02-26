using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryIncrementTemplateRepository : BaseRepository<SalaryIncrementTemplate, string>, ISalaryIncrementTemplateRepository
    {
        public SalaryIncrementTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        // ========================================
        // TEMPLATE METHODS
        // ========================================

        public async Task<List<SalaryIncrementTemplateListDto>> GetAllIncrementTemplatesAsync(
            string searchQuery,
            string companyId,
            int page,
            int size,
            CancellationToken token)
        {
            var query = _dbContext.SalaryIncrementTemplates
                .AsNoTracking()
                .Include(t => t.Rules)
                .Include(t => t.Assignments)
                .Where(t => t.CompanyId == companyId && !t.IsDelete);

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(searchQuery) ||
                    t.Code.ToLower().Contains(searchQuery) ||
                    (t.Description != null && t.Description.ToLower().Contains(searchQuery)));
            }

            var result = await query
                .OrderByDescending(t => t.IsDefault)
                .ThenBy(t => t.Name)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(t => new SalaryIncrementTemplateListDto
                {
                    TemplateId = t.Id,
                    Name = t.Name,
                    Code = t.Code,
                    Description = t.Description,
                    IsDefault = t.IsDefault,
                    RuleCount = t.Rules.Count(r => !r.IsDelete),
                    AssignmentCount = t.Assignments.Count(a => !a.IsDelete),
                    Rules = t.Rules
                        .Where(r => !r.IsDelete)
                        .OrderBy(r => r.DisplayOrder)
                        .ThenBy(r => r.MinScore)
                        .Select(r => new SalaryIncrementTemplateRuleDto
                        {
                            Id = r.Id,
                            MinScore = r.MinScore,
                            MaxScore = r.MaxScore,
                            IncrementType = r.IncrementType,
                            Value = r.Value,
                            DisplayOrder = r.DisplayOrder,
                            Remarks = r.Remarks
                        })
                        .ToList()
                })
                .ToListAsync(token);

            return result;
        }

        public async Task<int> GetTotalIncrementTemplateCountAsync(
            string searchQuery,
            string companyId,
            CancellationToken token)
        {
            var query = _dbContext.SalaryIncrementTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete);

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(searchQuery) ||
                    t.Code.ToLower().Contains(searchQuery) ||
                    (t.Description != null && t.Description.ToLower().Contains(searchQuery)));
            }

            return await query.CountAsync(token);
        }

        public async Task<SalaryIncrementTemplateDetailDto?> GetIncrementTemplateByIdAsync(
            string templateId,
            string companyId,
            CancellationToken token)
        {
            return await _dbContext.SalaryIncrementTemplates
                .AsNoTracking()
                .Where(t => t.Id == templateId && t.CompanyId == companyId && !t.IsDelete)
                .Select(t => new SalaryIncrementTemplateDetailDto
                {
                    TemplateId = t.Id,
                    Name = t.Name,
                    Code = t.Code,
                    Description = t.Description,
                    IsDefault = t.IsDefault,
                    Rules = t.Rules
                        .Where(r => !r.IsDelete)
                        .OrderBy(r => r.DisplayOrder)
                        .ThenBy(r => r.MinScore)
                        .Select(r => new SalaryIncrementTemplateRuleDto
                        {
                            Id = r.Id,
                            MinScore = r.MinScore,
                            MaxScore = r.MaxScore,
                            IncrementType = r.IncrementType,
                            Value = r.Value,
                            DisplayOrder = r.DisplayOrder,
                            Remarks = r.Remarks
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(token);
        }

        public async Task<string> SaveIncrementTemplateAsync(
            SaveSalaryIncrementTemplateDto dto,
            string companyId,
            string userId,
            CancellationToken token)
        {
            var isCreate = string.IsNullOrEmpty(dto.Id);
            SalaryIncrementTemplate template;

            if (isCreate)
            {
                // Create new template
                template = new SalaryIncrementTemplate
                {
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    IsDelete = false
                };
                await _dbContext.SalaryIncrementTemplates.AddAsync(template, token);
            }
            else
            {
                // Update existing template
                template = await _dbContext.SalaryIncrementTemplates
                    .Include(t => t.Rules)
                    .FirstOrDefaultAsync(t => t.Id == dto.Id && t.CompanyId == companyId && !t.IsDelete, token)
                    ?? throw new Exception("Increment template not found.");

                template.DateUpdated = DateTime.UtcNow;
                template.UpdateByUserId = userId;
            }

            // Update basic properties
            template.Name = dto.Name.Trim();
            template.Code = dto.Code.Trim();
            template.Description = dto.Description?.Trim();

            // Handle default template logic
            if (dto.IsDefault && !template.IsDefault)
            {
                // Unset other default templates
                var otherDefaults = await _dbContext.SalaryIncrementTemplates
                    .Where(t => t.CompanyId == companyId && t.IsDefault && t.Id != template.Id && !t.IsDelete)
                    .ToListAsync(token);

                foreach (var t in otherDefaults)
                {
                    t.IsDefault = false;
                    t.DateUpdated = DateTime.UtcNow;
                    t.UpdateByUserId = userId;
                }
            }

            template.IsDefault = dto.IsDefault;

            // Handle Rules - Remove old ones not in the new list
            if (!isCreate)
            {
                var existingRuleIds = dto.Rules
                    .Where(r => !string.IsNullOrEmpty(r.Id))
                    .Select(r => r.Id)
                    .ToList();

                var toRemove = template.Rules
                    .Where(r => !existingRuleIds.Contains(r.Id))
                    .ToList();

                _dbContext.SalaryIncrementTemplateRules.RemoveRange(toRemove);
            }

            // Add or update rules
            foreach (var rDto in dto.Rules)
            {
                SalaryIncrementTemplateRule rule;

                if (!string.IsNullOrEmpty(rDto.Id) && template.Rules.Any(r => r.Id == rDto.Id))
                {
                    // Update existing rule
                    rule = template.Rules.First(r => r.Id == rDto.Id);
                    rule.DateUpdated = DateTime.UtcNow;
                    rule.UpdateByUserId = userId;
                }
                else
                {
                    // Create new rule
                    rule = new SalaryIncrementTemplateRule
                    {
                        Id = Guid.NewGuid().ToString(),
                        TemplateId = template.Id,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        DateAdded = DateTime.UtcNow,
                        IsDelete = false
                    };
                    template.Rules.Add(rule);
                }

                // Update rule properties
                rule.MinScore = rDto.MinScore;
                rule.MaxScore = rDto.MaxScore;
                rule.IncrementType = rDto.IncrementType;
                rule.Value = rDto.Value;
                rule.DisplayOrder = rDto.DisplayOrder;
                rule.Remarks = rDto.Remarks?.Trim();
            }

            return template.Id;
        }

        public async Task DeleteIncrementTemplateAsync(
            string templateId,
            string companyId,
            CancellationToken token)
        {
            var template = await _dbContext.SalaryIncrementTemplates
                .FirstOrDefaultAsync(t => t.Id == templateId && t.CompanyId == companyId && !t.IsDelete, token);

            if (template != null)
            {
                template.IsDelete = true;
                template.DateUpdated = DateTime.UtcNow;
                _dbContext.SalaryIncrementTemplates.Update(template);
            }
        }

        // ========================================
        // ASSIGNMENT METHODS
        // ========================================

        public async Task<List<SalaryIncrementTemplateAssignmentListDto>> GetAllIncrementAssignmentsAsync(
            string companyId,
            string templateId,
            string searchTerm,
            int page,
            int size,
            CancellationToken token)
        {
            var query = _dbContext.SalaryIncrementTemplateAssignments
                .AsNoTracking()
                .Include(a => a.Template)
                .Include(a => a.AppraisalCycle)
                .Where(a => a.CompanyId == companyId && !a.IsDelete);

            // Filter by template if provided
            if (!string.IsNullOrWhiteSpace(templateId))
            {
                query = query.Where(a => a.TemplateId == templateId);
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(a =>
                    (a.Template != null && a.Template.Name.ToLower().Contains(searchTerm)) ||
                    (a.Template != null && a.Template.Code.ToLower().Contains(searchTerm)) ||
                    (a.AppraisalCycle != null && a.AppraisalCycle.CycleName.ToLower().Contains(searchTerm)));
            }

            return await query
                .OrderByDescending(a => a.DateAdded)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(a => new SalaryIncrementTemplateAssignmentListDto
                {
                    AssignmentId = a.Id,
                    TemplateId = a.TemplateId,
                    TemplateName = a.Template != null ? a.Template.Name : "N/A",
                    TemplateCode = a.Template != null ? a.Template.Code : "N/A",
                    AppraisalCycleId = a.AppraisalCycleId,
                    AppraisalCycleName = a.AppraisalCycle != null ? a.AppraisalCycle.CycleName : null,
                    DateAssigned = a.DateAdded
                })
                .ToListAsync(token);
        }

        public async Task<int> GetTotalIncrementAssignmentCountAsync(
            string companyId,
            string templateId,
            string searchTerm,
            CancellationToken token)
        {
            var query = _dbContext.SalaryIncrementTemplateAssignments
                .Where(a => a.CompanyId == companyId && !a.IsDelete);

            if (!string.IsNullOrWhiteSpace(templateId))
            {
                query = query.Where(a => a.TemplateId == templateId);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(a =>
                    (a.Template != null && a.Template.Name.ToLower().Contains(searchTerm)) ||
                    (a.Template != null && a.Template.Code.ToLower().Contains(searchTerm)) ||
                    (a.AppraisalCycle != null && a.AppraisalCycle.CycleName.ToLower().Contains(searchTerm)));
            }

            return await query.CountAsync(token);
        }

        public async Task<string> AssignIncrementTemplateAsync(
            SaveSalaryIncrementTemplateAssignmentDto dto,
            string companyId,
            string userId,
            CancellationToken token)
        {
            var assignment = new SalaryIncrementTemplateAssignment
            {
                Id = Guid.NewGuid().ToString(),
                TemplateId = dto.TemplateId,
                AppraisalCycleId = dto.AppraisalCycleId,
                CompanyId = companyId,
                CreatedByUserId = userId,
                DateAdded = DateTime.UtcNow,
                IsDelete = false
            };

            await _dbContext.SalaryIncrementTemplateAssignments.AddAsync(assignment, token);
            return assignment.Id;
        }

        public async Task DeleteIncrementAssignmentAsync(
            string assignmentId,
            string companyId,
            CancellationToken token)
        {
            var assignment = await _dbContext.SalaryIncrementTemplateAssignments
                .FirstOrDefaultAsync(a => a.Id == assignmentId && a.CompanyId == companyId && !a.IsDelete, token);

            if (assignment != null)
            {
                assignment.IsDelete = true;
                assignment.DateUpdated = DateTime.UtcNow;
                _dbContext.SalaryIncrementTemplateAssignments.Update(assignment);
            }
        }

        // ========================================
        // VALIDATION METHODS
        // ========================================

        public async Task<bool> IsIncrementTemplateCodeExistsAsync(
            string code,
            string companyId,
            string? excludedTemplateId,
            CancellationToken token)
        {
            var query = _dbContext.SalaryIncrementTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete && t.Code == code);

            if (!string.IsNullOrEmpty(excludedTemplateId))
            {
                query = query.Where(t => t.Id != excludedTemplateId);
            }

            return await query.AnyAsync(token);
        }

        public async Task<bool> IsIncrementTemplateNameExistsAsync(
            string name,
            string companyId,
            string? excludedTemplateId,
            CancellationToken token)
        {
            var query = _dbContext.SalaryIncrementTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete && t.Name == name);

            if (!string.IsNullOrEmpty(excludedTemplateId))
            {
                query = query.Where(t => t.Id != excludedTemplateId);
            }

            return await query.AnyAsync(token);
        }

        public async Task<bool> IsCycleAssignedToAnotherIncrementTemplateAsync(
            string appraisalCycleId,
            string currentTemplateId,
            string companyId,
            CancellationToken token)
        {
            return await _dbContext.SalaryIncrementTemplateAssignments
                .AnyAsync(a =>
                    a.CompanyId == companyId &&
                    !a.IsDelete &&
                    a.AppraisalCycleId == appraisalCycleId &&
                    a.TemplateId != currentTemplateId,
                    token);
        }

        public async Task<bool> HasDefaultIncrementTemplateAsync(
            string companyId,
            string? excludedTemplateId,
            CancellationToken token)
        {
            var query = _dbContext.SalaryIncrementTemplates
                .Where(t => t.CompanyId == companyId && !t.IsDelete && t.IsDefault);

            if (!string.IsNullOrEmpty(excludedTemplateId))
            {
                query = query.Where(t => t.Id != excludedTemplateId);
            }

            return await query.AnyAsync(token);
        }

        public async Task<bool> IsDuplicateIncrementAssignmentAsync(
            string templateId,
            string appraisalCycleId,
            string companyId,
            CancellationToken token)
        {
            return await _dbContext.SalaryIncrementTemplateAssignments
                .AnyAsync(a =>
                    a.CompanyId == companyId &&
                    !a.IsDelete &&
                    a.TemplateId == templateId &&
                    a.AppraisalCycleId == appraisalCycleId,
                    token);
        }

        public async Task<bool> HasActiveIncrementAssignmentsAsync(
            string templateId,
            CancellationToken token)
        {
            return await _dbContext.SalaryIncrementTemplateAssignments
                .AnyAsync(a => a.TemplateId == templateId && !a.IsDelete, token);
        }

        // ========================================
        // HELPER/UTILITY METHODS
        // ========================================

        /// <summary>
        /// Get all templates for dropdown selection
        /// </summary>
        public async Task<List<SalaryIncrementTemplateDropdownDto>> GetIncrementTemplatesForDropdownAsync(
            string companyId,
            CancellationToken token)
        {
            return await _dbContext.SalaryIncrementTemplates
                .AsNoTracking()
                .Where(t => t.CompanyId == companyId && !t.IsDelete)
                .OrderByDescending(t => t.IsDefault)
                .ThenBy(t => t.Name)
                .Select(t => new SalaryIncrementTemplateDropdownDto
                {
                    TemplateId = t.Id,
                    Name = t.Name,
                    Code = t.Code,
                    IsDefault = t.IsDefault
                })
                .ToListAsync(token);
        }

        /// <summary>
        /// Get default template for a company
        /// </summary>
        public async Task<SalaryIncrementTemplateDetailDto?> GetDefaultIncrementTemplateAsync(
            string companyId,
            CancellationToken token)
        {
            return await _dbContext.SalaryIncrementTemplates
                .AsNoTracking()
                .Where(t => t.CompanyId == companyId && !t.IsDelete && t.IsDefault)
                .Select(t => new SalaryIncrementTemplateDetailDto
                {
                    TemplateId = t.Id,
                    Name = t.Name,
                    Code = t.Code,
                    Description = t.Description,
                    IsDefault = t.IsDefault,
                    Rules = t.Rules
                        .Where(r => !r.IsDelete)
                        .OrderBy(r => r.DisplayOrder)
                        .ThenBy(r => r.MinScore)
                        .Select(r => new SalaryIncrementTemplateRuleDto
                        {
                            Id = r.Id,
                            MinScore = r.MinScore,
                            MaxScore = r.MaxScore,
                            IncrementType = r.IncrementType,
                            Value = r.Value,
                            DisplayOrder = r.DisplayOrder,
                            Remarks = r.Remarks
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(token);
        }

        /// <summary>
        /// Get template by appraisal cycle
        /// </summary>
        public async Task<SalaryIncrementTemplateDetailDto?> GetIncrementTemplateByAppraisalCycleAsync(
            string appraisalCycleId,
            string companyId,
            CancellationToken token)
        {
            var assignment = await _dbContext.SalaryIncrementTemplateAssignments
                .AsNoTracking()
                .Include(a => a.Template)
                    .ThenInclude(t => t.Rules)
                .Where(a => a.AppraisalCycleId == appraisalCycleId && a.CompanyId == companyId && !a.IsDelete)
                .FirstOrDefaultAsync(token);

            if (assignment?.Template == null)
                return null;

            var template = assignment.Template;
            return new SalaryIncrementTemplateDetailDto
            {
                TemplateId = template.Id,
                Name = template.Name,
                Code = template.Code,
                Description = template.Description,
                IsDefault = template.IsDefault,
                Rules = template.Rules
                    .Where(r => !r.IsDelete)
                    .OrderBy(r => r.DisplayOrder)
                    .ThenBy(r => r.MinScore)
                    .Select(r => new SalaryIncrementTemplateRuleDto
                    {
                        Id = r.Id,
                        MinScore = r.MinScore,
                        MaxScore = r.MaxScore,
                        IncrementType = r.IncrementType,
                        Value = r.Value,
                        DisplayOrder = r.DisplayOrder,
                        Remarks = r.Remarks
                    })
                    .ToList()
            };
        }

        /// <summary>
        /// Calculate increment for a given score and salary
        /// </summary>
        public async Task<IncrementCalculationResultDto?> CalculateIncrementAsync(
            string templateId,
            double score,
            decimal currentSalary,
            string companyId,
            CancellationToken token)
        {
            var template = await GetIncrementTemplateByIdAsync(templateId, companyId, token);
            if (template == null)
                return null;

            // Find matching rule
            var matchingRule = template.Rules
                .FirstOrDefault(r => score >= r.MinScore && score <= r.MaxScore);

            if (matchingRule == null)
            {
                return new IncrementCalculationResultDto
                {
                    IsEligible = false,
                    Score = score,
                    CurrentSalary = currentSalary,
                    IncrementType = string.Empty,
                    IncrementValue = 0,
                    IncrementAmount = 0,
                    NewSalary = currentSalary,
                    Remarks = "No matching rule found for this score",
                    RuleName = null
                };
            }

            decimal incrementAmount;
            if (matchingRule.IncrementType == "Percent")
            {
                incrementAmount = currentSalary * (matchingRule.Value / 100);
            }
            else // Fixed
            {
                incrementAmount = matchingRule.Value;
            }

            return new IncrementCalculationResultDto
            {
                IsEligible = true,
                Score = score,
                CurrentSalary = currentSalary,
                IncrementType = matchingRule.IncrementType,
                IncrementValue = matchingRule.Value,
                IncrementAmount = incrementAmount,
                NewSalary = currentSalary + incrementAmount,
                Remarks = matchingRule.Remarks,
                RuleName = $"{matchingRule.MinScore} - {matchingRule.MaxScore} Band"
            };
        }
    }
}
