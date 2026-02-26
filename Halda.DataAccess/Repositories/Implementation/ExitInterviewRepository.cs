using Halda.Core.DTO.Offboarding;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ExitInterviewRepository : BaseRepository<ExitInterview, string>, IExitInterviewRepository
    {
        public ExitInterviewRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<ExitInterviewTemplate>> GetAllTemplatesAsync()
        {
            return await _dbContext.ExitInterviewTemplates.Include(t => t.Designation).ToListAsync();
        }

        public void Add(ExitInterviewTemplate entity)
        {
            _dbContext.Set<ExitInterviewTemplate>().Add(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public async Task<ExitInterviewTemplate> GetByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentNullException(nameof(id));
            }

            return await _dbContext.ExitInterviewTemplates
                .Include(t => t.Designation)  // Include the related Designation entity
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<ExitInterviewTemplate> CreateTemplateAsync(ExitInterviewTemplate template)
        {
            template.DateAdded = DateTime.UtcNow;
            template.IsDelete = false;

            await _dbContext.ExitInterviewTemplates.AddAsync(template);
            await _dbContext.SaveChangesAsync();

            return template;
        }

        //public async Task<IList<Designation>> GetAllForDropDownAsync(CancellationToken token)
        //{
        //    return await _dbContext.Designations.ToListAsync(token);
        //}
        public async Task SaveTemplateAsync(ExitInterviewTemplateDTO templateDTO)
        {
            var query = _dbContext.ExitInterviewTemplates
                .Include(t => t.Designation)
                .AsQueryable();
            // var template  = templateDTO.

        }


        public async Task<IEnumerable<ExitInterviewTemplate>> GetTemplatesByDesignationAsync(string companyId, string designationId)
        {
            if (string.IsNullOrEmpty(companyId) || string.IsNullOrEmpty(designationId))
            {
                return Enumerable.Empty<ExitInterviewTemplate>();
            }

            return await _dbContext.ExitInterviewTemplates
                .Where(t => t.DesignationId == designationId && t.Designation.CompanyId == companyId)
                .Include(t => t.Designation)
                .OrderBy(t => t.Serial)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExitInterviewTemplate>> GetTemplatesByCompanyAndDesignationAsync(string companyId, string designationId)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                throw new ArgumentNullException(nameof(companyId));
            }
            var query = _dbContext.ExitInterviewTemplates
                .Include(t => t.Designation)
                .Where(t => t.Designation.CompanyId == companyId && !t.IsDelete); // Exclude deleted templates
            if (!string.IsNullOrEmpty(designationId))
            {
                query = query.Where(t => t.DesignationId == designationId);
            }
            return await query.OrderBy(t => t.Serial).ToListAsync();
        }


        public async Task<IEnumerable<ExitInterviewTemplate>> GetTemplateByCompanyAndDesignationAsync(string companyId, string designationId)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                throw new ArgumentNullException(nameof(companyId));
            }

            // Get current date and time in UTC to compare with EffectiveDate
            var currentDateTime = DateTime.UtcNow;

            // Fetch all templates for the company and designation
            var query = _dbContext.ExitInterviewTemplates
                .Where(t => t.Designation.CompanyId == companyId && !t.IsDelete);

            if (!string.IsNullOrEmpty(designationId))
            {
                query = query.Where(t => t.DesignationId == designationId);
            }

            var templates = await query
                .Include(t => t.Designation)
                .OrderBy(t => t.Serial)
                .ToListAsync();

            // Fetch the latest ExitInterviewTemplateDetails for each designation
            var templateDetails = await _dbContext.ExitInterviewTemplateDetails
                .Where(d => d.CompanyId == companyId && !d.IsDelete)
                .GroupBy(d => d.DesignationId)
                .Select(g => g.OrderByDescending(d => d.DateAdded).FirstOrDefault())
                .ToListAsync();

            // Filter templates based on details (in memory)
            var filteredTemplates = templates
                .Where(t =>
                {
                    var details = templateDetails.FirstOrDefault(d => d.DesignationId == t.DesignationId);
                    if (details == null)
                    {
                        // No details exist, template is usable by default
                        return true;
                    }
                    else if (details.IsActive)
                    {
                        // Template is active, check if effective date is on or before current date
                        return details.EffectiveDate.HasValue ? details.EffectiveDate.Value <= currentDateTime : true;
                    }
                    else
                    {
                        // Template is inactive, check if effective date is after current date
                        // If effective date is null or in the future, template is still usable
                        return !details.EffectiveDate.HasValue || details.EffectiveDate.Value > currentDateTime;
                    }
                })
                .ToList();

            return filteredTemplates;
        }


        //public async Task<ExitInterview> CreateInterviewAsync(ExitInterview interview)
        //{
        //    interview.DateAdded = DateTime.UtcNow;
        //    interview.IsDelete = false;

        //    await _dbContext.ExitInterviews.AddAsync(interview);
        //    await _dbContext.SaveChangesAsync();

        //    return interview;
        //}

        public async Task<IEnumerable<ExitInterview>> GetInterviewsByEmployeeAsync(string employeeId)
        {
            return await _dbContext.ExitInterviews
                .Where(i => i.EmployeeId == employeeId
                //&& !i.IsDelete.GetValueOrDefault()
                )
                .Include(i => i.Employee)
                //.Include(i => i.Designation)
                //.OrderBy(i => i.SerialNo)
                .ToListAsync();
        }

        public async Task<bool> DeleteTemplateAsync(string id)
        {
            var template = await _dbContext.ExitInterviewTemplates.FindAsync(id);
            if (template == null)
            {
                return false;
            }
            template.IsDelete = true;
            template.DateUpdated = DateTime.UtcNow;
            return true;
        }
        public async Task<ExitInterviewTemplate> UpdateTemplateAsync(ExitInterviewTemplate template)
        {
            var existingTemplate = await _dbContext.ExitInterviewTemplates.FindAsync(template.Id);
            if (existingTemplate == null) return null;

            existingTemplate.Question = template.Question;
            existingTemplate.DesignationId = template.DesignationId;
            existingTemplate.QuestionType = template.QuestionType;
            existingTemplate.Options = template.Options;
            existingTemplate.DateUpdated = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return existingTemplate;
        }

        public async Task DeleteTemplatesByDesignationAsync(string companyId, string designationId)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                throw new ArgumentNullException(nameof(companyId));
            }
            if (string.IsNullOrEmpty(designationId))
            {
                throw new ArgumentNullException(nameof(designationId));
            }
            var templates = await _dbContext.ExitInterviewTemplates
                .Include(t => t.Designation)
                .Where(t => t.Designation.CompanyId == companyId && t.DesignationId == designationId && !t.IsDelete)
                .ToListAsync();
            if (templates.Any())
            {
                foreach (var template in templates)
                {
                    template.IsDelete = true;
                    template.DateUpdated = DateTime.UtcNow;
                }
            }
        }

        public async Task AddAsync(ExitInterviewTemplate template)
        {
            if (template == null) throw new ArgumentNullException(nameof(template));
            await _dbContext.Set<ExitInterviewTemplate>().AddAsync(template);
        }


        //public async Task<ExitInterview> GetAnswerByEmployeeAndQuestion(string employeeId, string question)
        //{
        //    return await _dbContext.ExitInterviews
        //        .Where(x => x.EmployeeId == employeeId)
        //        .Where(x => x.Question == question)
        //        .Where(x => (bool)!x.IsDelete)
        //        .FirstOrDefaultAsync();
        //}

        public async Task<IEnumerable<ExitInterview>> GetInterviewAnswersByEmployeeAsync(string employeeId)
        {
            return await _dbContext.ExitInterviews
                .Where(e => e.EmployeeId == employeeId)
                .OrderByDescending(e => e.DateAdded)
                .ToListAsync();
        }

        //public async Task UpdateInterviewAsync(ExitInterview interview)
        //{
        //    _dbContext.ExitInterviews.Update(interview);
        //    await _dbContext.SaveChangesAsync();
        //}

        public async Task<List<Designation>> GetDesignationsAsync(string companyId)
        {
            return await _dbContext.Designations
                            .Where(d => d.CompanyId == companyId)
                            .ToListAsync();  // Return full Designation objects
        }





        public async Task<ExitInterview?> GetAnswerByEmployeeAndQuestion(string companyId, string employeeId, string question)
        {
            return await _dbContext.ExitInterviews
                .FirstOrDefaultAsync(e => e.CompanyId == companyId &&
                                          e.EmployeeId == employeeId &&
                                          e.Question == question &&
                                          !e.IsDelete);
        }

        public async Task<ExitInterview?> GetAnswerByEmployeeAndTemplate(string companyId, string employeeId, string templateId)
        {
            return await _dbContext.ExitInterviews
                .FirstOrDefaultAsync(e => e.CompanyId == companyId &&
                                          e.EmployeeId == employeeId &&
                                          e.ExitInterviewTemplateId == templateId &&
                                          !e.IsDelete);
        }

        public async Task UpdateInterviewAsync(ExitInterview interview)
        {
            interview.DateUpdated = DateTime.UtcNow;
            _dbContext.ExitInterviews.Update(interview);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<ExitInterview> CreateInterviewAsync(ExitInterview interview)
        {
            interview.DateAdded = DateTime.UtcNow;
            interview.IsDelete = false;

            await _dbContext.ExitInterviews.AddAsync(interview);
            await _dbContext.SaveChangesAsync();

            return interview;
        }

        public async Task<List<ExitInterview>> GetAnswersByEmployeeId(string companyId, string employeeId)
        {
            return await _dbContext.ExitInterviews
                .Include(e => e.ExitInterviewTemplate)
                .Where(e => e.CompanyId == companyId &&
                            e.EmployeeId == employeeId &&
                            !e.IsDelete)
                .OrderByDescending(e => e.DateUpdated ?? e.DateAdded)
                .ToListAsync();
        }
        public async Task CopyTemplatesAsync(string companyId, string designationId, string userId)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentNullException(nameof(companyId));

            if (string.IsNullOrEmpty(designationId))
                throw new ArgumentNullException(nameof(designationId));

            if (string.IsNullOrEmpty(userId))
                throw new ArgumentNullException(nameof(userId));

            var sourceTemplates = await _dbContext.ExitInterviewTemplates
                .Where(t => t.DesignationId == designationId && t.Designation.CompanyId == companyId && !t.IsCopy)
                .ToListAsync();

            foreach (var sourceTemplate in sourceTemplates)
            {
                var newTemplate = new ExitInterviewTemplate
                {
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DesignationId = designationId,
                    Question = sourceTemplate.Question,
                    QuestionType = sourceTemplate.QuestionType,
                    Options = sourceTemplate.Options != null ? new List<string>(sourceTemplate.Options) : new List<string>(),
                    Serial = sourceTemplate.Serial,
                    DateAdded = DateTime.UtcNow,
                    IsDelete = false,
                    IsCopy = true
                };

                await _dbContext.ExitInterviewTemplates.AddAsync(newTemplate);
            }

            await _dbContext.SaveChangesAsync();
        }
        public async Task AddTemplateDetailsAsync(ExitInterviewTemplateDetails details)
        {
            if (details == null) throw new ArgumentNullException(nameof(details));
            await _dbContext.Set<ExitInterviewTemplateDetails>().AddAsync(details);
        }

        public async Task<Designation> GetDesignationByIdAsync(string companyId, string designationId)
        {
            return await _dbContext.Set<Designation>()
                .Where(d => d.CompanyId == companyId && d.Id == designationId && !d.IsDelete)
                .FirstOrDefaultAsync();
        }

        public async Task<ExitInterviewTemplateDetails> GetTemplateDetailsByDesignationAsync(string companyId, string designationId)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentNullException(nameof(companyId));
            if (string.IsNullOrEmpty(designationId))
                throw new ArgumentNullException(nameof(designationId));

            return await _dbContext.Set<ExitInterviewTemplateDetails>()
                .Where(d => d.CompanyId == companyId && d.DesignationId == designationId && !d.IsDelete)
                .Include(d => d.Designation)
                .OrderByDescending(d => d.DateAdded)
                .FirstOrDefaultAsync();
        }
    }

}




