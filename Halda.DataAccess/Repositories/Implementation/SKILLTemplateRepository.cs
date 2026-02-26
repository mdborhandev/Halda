using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SKILLTemplateRepository : BaseRepository<SkillTemplate, string>, ISKILLTemplateRepository
    {


        public SKILLTemplateRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        public async Task AddOrUpdateRangeAsync(List<SkillTemplateDto> models, string companyId, string userId, CancellationToken token)
        {
            if (models == null || !models.Any())
            {
                return; // Early exit for empty or null input
            }

            foreach (var model in models)
            {
                if (model == null)
                {
                    continue; // Skip null DTOs
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    throw new ArgumentException($"Name is required for skill template with ID {model.Id ?? "new"}");
                }

                var isNew = string.IsNullOrEmpty(model.Id);
                var template = new SkillTemplate
                {
                    Id = isNew ? Guid.NewGuid().ToString() : model.Id,
                    SkillId = model.SkillId,
                    DocumentFilePath = model.DocumentFilePath, // Directly use DTO's DocumentFilePath
                    Weightage = model.Weightage,
                    DesignationID = model.DesignationId,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    Applicable = model.Applicable,
                    DateAdded = isNew ? DateTime.UtcNow : null,
                    DateUpdated = DateTime.UtcNow
                };

                if (isNew)
                {
                    await _dbContext.SkillTemplates.AddAsync(template, token);
                }
                else
                {
                    var exists = await _dbContext.SkillTemplates.AnyAsync(x => x.Id == model.Id, token);
                    if (!exists)
                    {
                        throw new InvalidOperationException($"Skill template with ID {model.Id} not found");
                    }

                    var existingTemplate = await _dbContext.SkillTemplates.FindAsync(new object[] { model.Id }, token);
                    if (existingTemplate != null)
                    {
                        // Update existing template properties
                        existingTemplate.SkillId = template.SkillId;
                        existingTemplate.DocumentFilePath = template.DocumentFilePath;
                        existingTemplate.Weightage = template.Weightage;
                        existingTemplate.DesignationID = template.DesignationID;
                        existingTemplate.Applicable = template.Applicable;
                        existingTemplate.DateUpdated = DateTime.UtcNow;

                        _dbContext.SkillTemplates.Update(existingTemplate);
                    }
                }
            }

            await _dbContext.SaveChangesAsync(token);
        }
        public async Task<List<SkillTemplate>> GetSKILLTemplateAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            return await _dbContext.SkillTemplates
                .Where(x => x.CompanyId == companyId)
                .Include(x => x.Skill) // Ensure KRAMaster is included
                .OrderByDescending(x => x.Id)
                .Select(template => new SkillTemplate
                {
                    Id = template.Id,
                    SkillId = template.SkillId,
                    Skill = template.Skill, // Directly map KRAMaster
                    Weightage = template.Weightage,
                    DesignationID = template.DesignationID,
                    Designation = template.Designation,
                    CompanyId = template.CompanyId,
                    CreatedByUserId = template.CreatedByUserId
                })
                .ToListAsync(token);
        }
        public async Task<List<DesignationSKILLTemplateViewModel>> GetSkillTemplatesByDesignationAsync(
    string searchTerm,
    string companyId,
    CancellationToken token,
    int page,
    int size)
        {
            var query = _dbContext.SkillTemplates
                .Include(x => x.Designation)
                .Include(x => x.Skill)
                .Where(x => x.Designation != null)
                .AsQueryable();

            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // LEFT JOIN for ApplicableText
            // LEFT JOIN for ApplicableText - 100% null-safe
            var dataWithText = from template in query
                               join appl in _dbContext.VariableData.Where(v => v.Type == "Applicable Skill Type")
                                   on template.Applicable equals appl.Id into applGj
                               from appl in applGj.DefaultIfEmpty()
                               select new
                               {
                                   template,
                                   ApplicableText = appl != null ? appl.Value :
                                                   (template.Applicable == null ? "Not Set" : "N/A")
                               };

            // Group by Designation
            var groupedData = dataWithText
                .GroupBy(x => x.template.Designation)
                .Select(designationGroup => new DesignationSKILLTemplateViewModel
                {
                    DesignationId = designationGroup.Key.Id,
                    DesignationName = designationGroup.Key.DesigName,
                    SkillTemplate = designationGroup.Select(x => new SkillTemplateViewModel
                    {
                        Id = x.template.Id,
                        DesignationId = x.template.DesignationID,
                        DesignationName = x.template.Designation.DesigName,
                        Designation = x.template.Designation,
                        SkillId = x.template.SkillId,
                        Skill = x.template.Skill,
                        Name = x.template.Skill.Name,
                        DocumentFilePath = x.template.DocumentFilePath,
                        Type = x.template.Skill.Type,
                        Color = x.template.Skill.Color,
                        Description = x.template.Skill.Description,
                        Weightage = x.template.Weightage,

                        // শুধু এই দুটো যোগ হয়েছে
                        Applicable = x.template.Applicable,
                        ApplicableText = x.ApplicableText,

                        AdminExpectation = x.template.AdminExpectation,
                        AdminComments = x.template.AdminComments
                    }).ToList()
                });

            // Apply pagination
            var pagedData = await groupedData
                .OrderBy(x => x.DesignationName)
                .Skip((page - 1) * size)
                .Take(size)
                .AsNoTracking()
                .ToListAsync(token);

            return pagedData;
        }

        //public async Task<List<DesignationSKILLTemplateViewModel>> GetSkillTemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size)
        //{
        //    var query = _dbContext.SkillTemplates
        //        .Include(x => x.Designation) // Include designation for grouping
        //        .Include(x => x.Skill) // Include KRA for KRAMaster data
        //        .Where(x => x.Designation != null) // Ensure Designation is not null
        //        .AsQueryable();

        //    // Apply search filter (optional)
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        searchTerm = searchTerm.ToLower();
        //        query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
        //    }

        //    // Filter by CompanyId
        //    query = query.Where(x => x.CompanyId == companyId);

        //    // Group data by Designation and ResourceTemplate
        //    var groupedData = query
        //        .GroupBy(x => x.Designation)
        //        .Select(designationGroup => new DesignationSKILLTemplateViewModel
        //        {
        //            DesignationId = designationGroup.Key.Id,
        //            DesignationName = designationGroup.Key.DesigName,
        //            SkillTemplate = designationGroup
        //                .Select(SkillTemplate => new SkillTemplateViewModel
        //                {
        //                    Designation = SkillTemplate.Designation,
        //                    SkillId = SkillTemplate.SkillId,
        //                    Name = SkillTemplate.Skill.Name,
        //                    Applicable=SkillTemplate.Applicable,
        //                    DocumentFilePath=SkillTemplate.DocumentFilePath,
        //                    Type = SkillTemplate.Skill.Type,
        //                    Color = SkillTemplate.Skill.Color,
        //                    Description = SkillTemplate.Skill.Description,
        //                    Weightage = SkillTemplate.Weightage
        //                }).ToList()
        //        });
        //    // Apply pagination
        //    var pagedData = await groupedData
        //        .OrderBy(x => x.DesignationName)
        //        .Skip((page - 1) * size)
        //        .Take(size)
        //        .ToListAsync(token);

        //    return pagedData;
        //    // Return all the data (no pagination)
        //    //return await groupedData
        //    //    .OrderBy(x => x.DesignationName) // Order by DesignationName
        //    //    .ToListAsync(token);
        //}

        public async Task<List<SkillTemplateViewModel>> GetSkillTemplatesAsync(
            string designationId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(designationId))
                return new List<SkillTemplateViewModel>();

            var query = _dbContext.SkillTemplates
                .Include(x => x.Designation)
                .Include(x => x.Skill)
                .Where(x => x.DesignationID == designationId);

            var skillTemplates = await (
                from template in query

                    // LEFT JOIN: AdminExpectation → VariableData
                join adminVar in _dbContext.VariableData
                    on new { Id = template.AdminExpectation, Type = "Skill Expectation" }
                    equals new { Id = adminVar.Id, Type = adminVar.Type } into adminGj
                from adminVar in adminGj.DefaultIfEmpty()

                    // LEFT JOIN: Applicable → VariableData (Type = "Applicable Skill Type")
                join applicableVar in _dbContext.VariableData
                    on new { Id = template.Applicable, Type = "Applicable Skill Type" }
                    equals new { Id = applicableVar.Id, Type = applicableVar.Type } into applGj
                from applicableVar in applGj.DefaultIfEmpty()

                select new SkillTemplateViewModel
                {
                    Id = template.Id,
                    SkillId = template.SkillId,
                    Name = template.Skill.Name,
                    Applicable = template.Applicable,                     // ID
                    ApplicableText = applicableVar != null ? applicableVar.Value : null, // TEXT
                    Weightage = template.Weightage,
                    DocumentFilePath = template.DocumentFilePath,
                    AdminComments = template.AdminComments,
                    AdminExpectation = template.AdminExpectation,               // ID
                    AdminExpectationText = adminVar != null ? adminVar.Value : null, // TEXT
                    DesignationId = template.DesignationID,
                    DesignationName = template.Designation.DesigName
                })
                .AsNoTracking()
                .ToListAsync(token);

            return skillTemplates;
        }
        public async Task<int> GetTotalSkillRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.SkillTemplates
                .Include(x => x.Designation)
                .Where(x => x.Designation != null)
                .AsQueryable();

            // Apply search filter (optional)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Designation != null && x.Designation.DesigName.ToLower().Contains(searchTerm));
            }

            // Filter by CompanyId
            query = query.Where(x => x.CompanyId == companyId);

            // Count distinct designations
            var totalCount = await query
                .GroupBy(x => x.Designation.Id)
                .CountAsync(token);
            Console.WriteLine($"Calculated totalRecordCount: {totalCount}");

            return totalCount;
        }


        public async Task<IEnumerable<SkillTemplate>> GetSkillTemplatesByDesignationIdAsync(string designationId, CancellationToken token)
        {
            return await _dbContext.SkillTemplates
                .Where(e => e.DesignationID == designationId)
                .ToListAsync(token);
        }


    }
}
