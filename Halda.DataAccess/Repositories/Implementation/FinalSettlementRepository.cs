using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Npgsql;
using NpgsqlTypes;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class FinalSettlementRepository : BaseRepository<FinalSettlement, string>, IFinalSettlementRepository
    {
        public FinalSettlementRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<SalaryComponent>> GetSalaryComponentsByTypeAndCompany(string companyId, int componentType)
        {
            if (componentType == 0)
            {
                return await _dbContext.SalaryComponents
                    .Where(sc => ((int)sc.CType == 0 || (int)sc.CType == 2)
                              && sc.IsActive
                              && sc.CompanyId == companyId
                              && sc.ColumnName != "ded25")
                    .Select(sc => new SalaryComponent
                    {
                        Id = sc.Id,
                        SalaryComponentName = sc.SalaryComponentName,
                        ColumnName = sc.ColumnName,
                        CType = sc.CType,
                        IsActive = sc.IsActive,
                        CompanyId = sc.CompanyId
                    })
                    .ToListAsync();
            }
            else
            {
                return await _dbContext.SalaryComponents
                    .Where(sc => ((int)sc.CType == componentType || (sc.ColumnName == "ded25" && componentType == 1))
                              && sc.IsActive
                              && sc.CompanyId == companyId)
                    .Select(sc => new SalaryComponent
                    {
                        Id = sc.Id,
                        SalaryComponentName = sc.SalaryComponentName,
                        ColumnName = sc.ColumnName,
                        CType = sc.CType,
                        IsActive = sc.IsActive,
                        CompanyId = sc.CompanyId
                    })
                    .ToListAsync();
            }
        }

        public async Task<SalaryTemplateComponent> GetSalaryTemplateComponentByComponentId(string componentId, string companyId)
        {
            return await _dbContext.SalaryTemplateComponents
                .Where(stc => stc.ComponentId == componentId && stc.CompanyId == companyId)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<FinalSettlement>> GetByTemplateName(string templateName, string companyId)
        {
            return await _dbContext.FinalSettlements
                .Where(fs => fs.TemplateName == templateName && fs.CompanyId == companyId && fs.IsDelete == false)
                .Include(fs => fs.SalaryComponent)
                .Include(fs => fs.NewComponent)
                .ToListAsync();
        }

        public async Task<List<dynamic>> GetAllTemplatesByCompany(string companyId, string searchTerm = "", bool forDropdown = false)
        {
            // Fetch all templates
            var query = _dbContext.FinalSettlements
                .Where(fs => fs.CompanyId == companyId && !fs.IsDelete);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(fs => fs.TemplateName.ToLower().Contains(searchTerm));
            }

            var templateNames = await query
                .Select(fs => fs.TemplateName)
                .Distinct()
                .ToListAsync();

            // Apply filtering only if forDropdown is true
            IEnumerable<string> filteredTemplateNames = templateNames;
            if (forDropdown)
            {
                // Fetch the latest template details for each TemplateName based on DateAdded
                var templateDetails = await _dbContext.FinalSettlementDetails
                    .Where(d => d.CompanyId == companyId && !d.IsDelete)
                    .GroupBy(d => d.TemplateName)
                    .Select(g => g.OrderByDescending(d => d.DateAdded).FirstOrDefault())
                    .ToListAsync();

                // Get current date for comparison
                var currentDate = DateTime.Today;

                // Filter template names based on latest details
                filteredTemplateNames = templateNames
                    .Where(name =>
                    {
                        var detail = templateDetails.FirstOrDefault(d => d.TemplateName == name);
                        if (detail == null)
                        {
                            return true; // Include templates without details
                        }

                        if (detail.IsActive)
                        {
                            // For active templates, include only if EffectiveDate is null or today/past
                            return !detail.EffectiveDate.HasValue || detail.EffectiveDate.Value.Date <= currentDate;
                        }
                        else
                        {
                            // For inactive templates, exclude if EffectiveDate is today/past or null
                            return detail.EffectiveDate.HasValue && detail.EffectiveDate.Value.Date > currentDate;
                        }
                    })
                    .ToList();
            }

            var templates = new List<dynamic>();

            foreach (var templateName in filteredTemplateNames)
            {
                var templateItems = await _dbContext.FinalSettlements
                    .Where(fs => fs.TemplateName == templateName && fs.CompanyId == companyId && !fs.IsDelete)
                    .Include(fs => fs.SalaryComponent)
                    .Include(fs => fs.NewComponent)
                    .Include(fs => fs.ComponentName)
                    .Include(fs => fs.LeaveName)
                    .Include(fs => fs.AllowanceComponent) // Include AllowanceVariable navigation property
                    .Select(fs => new
                    {
                        fs.Id,
                        fs.TemplateName,
                        fs.Amount,
                        fs.Formula,
                        fs.Condition,
                        fs.FinalSettlementTemplateType,
                        fs.SettlementProcessType,
                        fs.SalaryComponentId,
                        fs.NewComponentId,
                        fs.FixedComponentId,
                        fs.LeaveID,
                        fs.AllowanceComponentId, // Include AllowanceComponentId
                        fs.Attachments,
                        fs.Installment,
                        fs.IsCopy,
                        fs.PerDayRatePolicy,
                        SalaryComponentName = fs.SalaryComponent != null
                            ? fs.SalaryComponent.SalaryComponentName
                            : fs.NewComponent != null
                                ? fs.NewComponent.ComponentName
                                : fs.ComponentName != null
                                    ? fs.ComponentName.ComponentName
                                    : fs.LeaveName != null
                                        ? fs.LeaveName.LeaveName
                                        : fs.AllowanceComponent != null
                                            ? fs.AllowanceComponent.Name // Use AllowanceVariable Name
                                            : "Unknown" // Default to "Unknown" for debugging
                    })
                    .ToListAsync();

                // Log cases where SalaryComponentName is "Unknown"
                foreach (var item in templateItems)
                {
                    if (item.SalaryComponentName == "Unknown")
                    {
                        Console.WriteLine($"Unknown component for Template: {item.TemplateName}, ID: {item.Id}, " +
                                          $"SalaryComponentId: {item.SalaryComponentId}, NewComponentId: {item.NewComponentId}, " +
                                          $"FixedComponentId: {item.FixedComponentId}, LeaveID: {item.LeaveID}, " +
                                          $"AllowanceComponentId: {item.AllowanceComponentId}");
                    }
                }

                templates.AddRange(templateItems);
            }

            return templates;
        }
        public async Task<bool> SoftDeleteTemplateAsync(string templateName, string companyId)
        {
            try
            {
                var settlements = await _dbContext.FinalSettlements
                    .Where(fs => fs.TemplateName == templateName && fs.CompanyId == companyId)
                    .ToListAsync();

                if (!settlements.Any())
                    return false;

                foreach (var settlement in settlements)
                {
                    settlement.IsDelete = true;
                }

                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<EmployeeDTO>> GetEmployeesByCompany(string companyId, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Log received parameters for debugging
            Console.WriteLine($"GetEmployeesByCompany called with companyId: {companyId}, searchTerm: {searchTerm}, filters: {System.Text.Json.JsonSerializer.Serialize(filters)}");

            // Start with base query
            var query = _dbContext.EmpReleases
                .Where(er => er.Emp.CompanyId == companyId && !er.IsDelete)
                .Include(er => er.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(er => er.Emp)
                    .ThenInclude(e => e.Department)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                Console.WriteLine($"Applying search term: {searchTerm}");
                searchTerm = searchTerm.ToLower();
                if (searchTerm == "n/a")
                {
                    query = query.Where(er =>
                        er.Emp.EmployeeCode == null ||
                        er.Emp.FirstName == null ||
                        er.Emp.LastName == null ||
                        er.Emp.Department.DeptName == null ||
                        er.Emp.Designation.DesigName == null);
                }
                else
                {
                    query = query.Where(er =>
                        (er.Emp.EmployeeCode != null && er.Emp.EmployeeCode.ToLower().Contains(searchTerm)) ||
                        (er.Emp.FirstName != null && er.Emp.FirstName.ToLower().Contains(searchTerm)) ||
                        (er.Emp.LastName != null && er.Emp.LastName.ToLower().Contains(searchTerm)) ||
                        (er.Emp.Department != null && er.Emp.Department.DeptName != null &&
                            er.Emp.Department.DeptName.ToLower().Contains(searchTerm)) ||
                        (er.Emp.Designation != null && er.Emp.Designation.DesigName != null &&
                            er.Emp.Designation.DesigName.ToLower().Contains(searchTerm)));
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    Console.WriteLine($"Applying filter: field={field}, values={System.Text.Json.JsonSerializer.Serialize(values)}");

                    if (values == null || !values.Any())
                        continue;

                    bool containsNAValue = values.Any(v => v == "N/A");

                    switch (field)
                    {
                        case "employeecode":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Emp.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.Emp.EmployeeCode != null && x.Emp.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Emp.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Emp.EmployeeCode != null &&
                                    values.Any(v => x.Emp.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "fullname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => (x.Emp.FirstName == null && x.Emp.LastName == null) ||
                                        nonNAValues.Any(v =>
                                            (x.Emp.FirstName + " " + x.Emp.LastName).ToLower().Contains(v.ToLower()) ||
                                            x.Emp.FirstName.ToLower().Contains(v.ToLower()) ||
                                            x.Emp.LastName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Emp.FirstName == null && x.Emp.LastName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => values.Any(v =>
                                    (x.Emp.FirstName + " " + x.Emp.LastName).ToLower().Contains(v.ToLower()) ||
                                    x.Emp.FirstName.ToLower().Contains(v.ToLower()) ||
                                    x.Emp.LastName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                    }
                }
            }

            // Log the generated query for debugging
            Console.WriteLine("Executing query...");
            var employees = await query
                .Select(er => new EmployeeDTO
                {
                    EmpId = er.EmpId,
                    FullName = er.Emp.FirstName + " " + er.Emp.LastName,
                    Designation = er.Emp.Designation != null ? er.Emp.Designation.DesigName : "N/A",
                    Department = er.Emp.Department != null ? er.Emp.Department.DeptName : "N/A",
                    EmployeeCode = er.Emp.EmployeeCode ?? "N/A",
                    PhotoPath = er.Emp.PhotoPath ?? ""
                })
                .ToListAsync();

            Console.WriteLine($"Query returned {employees.Count} employees");
            return employees;
        }

        //public async Task AddRangeAsync(IEnumerable<UserFinalSettlement> entities)
        //{
        //    await _dbContext.UserFinalSettlements.AddRangeAsync(entities);
        //}

        //public async Task<List<UserFinalSettlement>> GetUserFinalSettlementsByEmployeeIdAsync(
        //    string employeeId,
        //    string companyId,
        //    string finalSettlementId = null)
        //{
        //    Console.WriteLine($"Fetching settlements for employee: {employeeId}, company: {companyId}, finalSettlementId: {finalSettlementId ?? "all"}");

        //    var query = _dbContext.UserFinalSettlements
        //        .Where(ufs => ufs.EmployeeId == employeeId &&
        //                      ufs.CompanyId == companyId &&
        //                      !ufs.IsDelete);

        //    if (!string.IsNullOrEmpty(finalSettlementId))
        //    {
        //        query = query.Where(ufs => ufs.FinalSettlementId == finalSettlementId);
        //    }

        //    var latestDate = await query
        //        .MaxAsync(ufs => ufs.DateAdded);

        //    if (!latestDate.HasValue)
        //    {
        //        Console.WriteLine("No settlements found for this employee.");
        //        return new List<UserFinalSettlement>();
        //    }

        //    Console.WriteLine($"Latest settlement date found: {latestDate}");

        //    var startDate = latestDate.Value.AddSeconds(-1);
        //    var endDate = latestDate.Value.AddSeconds(1);

        //    query = _dbContext.UserFinalSettlements
        //        .Where(ufs => ufs.EmployeeId == employeeId &&
        //                      ufs.CompanyId == companyId &&
        //                      ufs.DateAdded >= startDate &&
        //                      ufs.DateAdded <= endDate &&
        //                      !ufs.IsDelete);

        //    if (!string.IsNullOrEmpty(finalSettlementId))
        //    {
        //        query = query.Where(ufs => ufs.FinalSettlementId == finalSettlementId);
        //    }

        //    var settlements = await query
        //        .Include(ufs => ufs.FinalSettlement)
        //            .ThenInclude(fs => fs.SalaryComponent)
        //        .Include(ufs => ufs.FinalSettlement)
        //            .ThenInclude(fs => fs.NewComponent)
        //        .Include(ufs => ufs.Employee)
        //        .ToListAsync();

        //    Console.WriteLine($"Found {settlements.Count} settlements with date around {latestDate}");

        //    return settlements;
        //}

        //public async Task<List<UserFinalSettlementDTO>> GetUserFinalSettlementsByEmployeeIdAsyncAdmin(string employeeId, string companyId)
        //{
        //    // Step 1: Find the latest date for this employee's settlements
        //    var latestDate = await _dbContext.UserFinalSettlements
        //        .Where(ufs => ufs.EmployeeId == employeeId &&
        //                      ufs.CompanyId == companyId &&
        //                      !ufs.IsDelete)
        //        .MaxAsync(ufs => (DateTime?)ufs.DateAdded);

        //    if (!latestDate.HasValue)
        //    {
        //        return new List<UserFinalSettlementDTO>();
        //    }

        //    // Step 2: Get UserFinalSettlements within the time window
        //    var startDate = latestDate.Value.AddSeconds(-1);
        //    var endDate = latestDate.Value.AddSeconds(1);

        //    var userSettlements = await _dbContext.UserFinalSettlements
        //        .Where(ufs => ufs.EmployeeId == employeeId &&
        //                      ufs.CompanyId == companyId &&
        //                      !ufs.IsDelete &&
        //                      ufs.DateAdded >= startDate &&
        //                      ufs.DateAdded <= endDate)
        //        .ToListAsync();

        //    if (!userSettlements.Any())
        //    {
        //        return new List<UserFinalSettlementDTO>();
        //    }

        //    // Step 3: Get the Final Settlement IDs we need
        //    var finalSettlementIds = userSettlements.Select(u => u.FinalSettlementId).ToList();

        //    // Step 4: Get the related FinalSettlements
        //    var finalSettlements = await _dbContext.FinalSettlements
        //        .Where(fs => finalSettlementIds.Contains(fs.Id))
        //        .ToListAsync();

        //    // Step 5: Get all the related SalaryComponentIds
        //    var salaryComponentIds = finalSettlements
        //        .Where(fs => fs.SalaryComponentId != null)
        //        .Select(fs => fs.SalaryComponentId)
        //        .ToList();

        //    // Step 6: Get all the NewComponentIds
        //    var newComponentIds = finalSettlements
        //        .Where(fs => fs.NewComponentId != null)
        //        .Select(fs => fs.NewComponentId)
        //        .ToList();

        //    // Step 7: Load the actual salary components
        //    var salaryComponents = salaryComponentIds.Any()
        //        ? await _dbContext.SalaryComponents
        //            .Where(sc => salaryComponentIds.Contains(sc.Id))
        //            .ToListAsync()
        //        : new List<SalaryComponent>();

        //    // Step 8: Load the new components
        //    var newComponents = newComponentIds.Any()
        //        ? await _dbContext.Set<NewComponent>()
        //            .Where(nc => newComponentIds.Contains(nc.Id))
        //            .ToListAsync()
        //        : new List<NewComponent>();

        //    // Step 9: Build the final result by joining in memory
        //    var result = new List<UserFinalSettlementDTO>();

        //    foreach (var userSettlement in userSettlements)
        //    {
        //        var finalSettlement = finalSettlements.FirstOrDefault(fs => fs.Id == userSettlement.FinalSettlementId);
        //        if (finalSettlement == null) continue;

        //        string componentName = null;
        //        string columnName = null;

        //        // Try to find the component name from either SalaryComponent or NewComponent
        //        if (finalSettlement.SalaryComponentId != null)
        //        {
        //            var salaryComponent = salaryComponents.FirstOrDefault(sc => sc.Id == finalSettlement.SalaryComponentId);
        //            if (salaryComponent != null)
        //            {
        //                componentName = salaryComponent.SalaryComponentName;
        //                columnName = salaryComponent.ColumnName;
        //            }
        //        }
        //        else if (finalSettlement.NewComponentId != null)
        //        {
        //            var newComponent = newComponents.FirstOrDefault(nc => nc.Id == finalSettlement.NewComponentId);
        //            if (newComponent != null)
        //            {
        //                componentName = newComponent.ComponentName;
        //                columnName = newComponent.ColumnName;
        //            }
        //        }

        //        result.Add(new UserFinalSettlementDTO
        //        {
        //            Id = userSettlement.Id,
        //            EmployeeId = userSettlement.EmployeeId,
        //            Amount = userSettlement.Amount,
        //            FinalSettlementId = userSettlement.FinalSettlementId,
        //            ComponentName = componentName,
        //            TemplateName = finalSettlement.TemplateName,
        //            Type = userSettlement.UserFinalSettlementType,
        //            IsDelete = userSettlement.IsDelete,
        //            Formula = finalSettlement.Formula,
        //            ColumnName = columnName
        //        });
        //    }

        //    return result;
        //}

        public async Task<List<FinalSettlement>> GetTemplateDetailsByName(string templateName, string companyId)
        {
            return await _dbContext.FinalSettlements
                .Where(fs => fs.TemplateName == templateName &&
                             fs.CompanyId == companyId &&
                             !fs.IsDelete)
                .Include(fs => fs.SalaryComponent)
                .Include(fs => fs.NewComponent)
                 .Include(fs => fs.LeaveName)
                  .Include(fs => fs.AllowanceComponent)
                .ToListAsync();
        }

        public async Task<NewComponent> SingleOrDefaultNewComponentAsync(Expression<Func<NewComponent, NewComponent>> selector, CancellationToken cancellationToken, Expression<Func<NewComponent, bool>> predicate = null)
        {
            IQueryable<NewComponent> query = _dbContext.Set<NewComponent>();

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.Select(selector).SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<int> CountNewComponentsAsync(Expression<Func<NewComponent, bool>> predicate, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<NewComponent>()
                .Where(predicate)
                .CountAsync(cancellationToken);
        }

        public async Task AddNewComponentAsync(NewComponent entity, CancellationToken cancellationToken)
        {
            await _dbContext.Set<NewComponent>().AddAsync(entity, cancellationToken);
        }

        public async Task<IQueryable<NewComponent>> GetAllNewComponents(
            Expression<Func<NewComponent, NewComponent>> selector,
            CancellationToken cancellationToken)
        {
            return await Task.FromResult(_dbContext.Set<NewComponent>()
                .Where(nc => !nc.IsDelete)
                .AsQueryable()
                .Select(selector));
        }

        public async Task<List<string>> ValidateSalaryComponentIds(List<string> componentIds, string companyId)
        {
            return await _dbContext.SalaryComponents
                .Where(sc => componentIds.Contains(sc.Id) && sc.CompanyId == companyId && sc.IsActive)
                .Select(sc => sc.Id)
                .ToListAsync();
        }

        public async Task<List<string>> ValidateNewComponentIds(List<string> componentIds, string companyId)
        {
            return await _dbContext.Set<NewComponent>()
                .Where(nc => componentIds.Contains(nc.Id) && nc.CompanyId == companyId && !nc.IsDelete)
                .Select(nc => nc.Id)
                .ToListAsync();
        }

        
        public async Task ProcessFinalSettlement(
    string templateName,
    string employeeIds,
    string companyId,
    string componentIds)
        {
            try
            {
                var parameters = new[]
                {
            new NpgsqlParameter("p_template_name", templateName),
            new NpgsqlParameter("p_employee_ids", employeeIds),
            new NpgsqlParameter("p_company_id", companyId),
            new NpgsqlParameter("p_component_ids", componentIds)
        };

                await _dbContext.Database.ExecuteSqlRawAsync(
                    //"CALL sp_ProcessFinalSettlement(@p_template_name, @p_employee_ids, @p_company_id, @p_component_ids)",
                    "CALL settlement_process_data(@p_template_name, @p_employee_ids, @p_company_id, @p_component_ids)",
                    parameters
                );
            }
            catch (Exception ex)
            {
                throw new Exception($"Error processing settlement: {ex.Message}", ex);
            }
        }

        public async Task<List<dynamic>> GetSystemComponents(string companyId)
        {
            var systemComponents = new List<dynamic>
            {
                new
                {
                    Id = "system_ServiceLength",
                    SalaryComponentName = "ServiceLength",
                    ColumnName = "ServiceLength",
                    ComponentType = "System",
                    Source = "EmpRelease"
                },
                new
                {
                    Id = "system_NoticeDayServed",
                    SalaryComponentName = "NoticeDayServed",
                    ColumnName = "NoticeDayServed",
                    ComponentType = "System",
                    Source = "EmpRelease"
                },
                new
                {
                    Id = "system_PerDaySalary",
                    SalaryComponentName = "PerDaySalary",
                    ColumnName = "PerDaySalary",
                    ComponentType = "System",
                    Source = "Calculated"
                },
                new
                {
                    Id = "system_PayrollValue",
                    SalaryComponentName = "Attendance",
                    ColumnName = "PayrollValue",
                    ComponentType = "System",
                    Source = "AttendanceProcessedData"
                },
                 new
                {
                    Id = "system_lateValue",
                    SalaryComponentName = "Late",
                    ColumnName = "PayrollValue",
                    ComponentType = "System",
                    Source = "AttendanceProcessedData"
                 }
                //},
                //new
                //{
                //    Id = "system_Loan",
                //    SalaryComponentName = "Loan",
                //    ColumnName = "Loan",
                //    ComponentType = "System",
                //    Source = "LoanInstallment"
                //}
            };
                        
            return systemComponents;
        }

        public async Task<(List<FinalSettlementSheetDTO> Data, int TotalRecords)> GetFinalSettlementSheetData(
            string companyId,
            string year = null,
            string month = null,
            string searchTerm = null,
            Dictionary<string, FilterDTO.FilterField> filters = null,
            int page = 1,
            int size = 10,
            CancellationToken cancellationToken = default)
        {
            Console.WriteLine($"Processing GetFinalSettlementSheetData for companyId: {companyId}, year: {year}, month: {month}, searchTerm: {searchTerm}, filters: {(filters != null ? string.Join(", ", filters.Keys) : "none")}, page: {page}, size: {size}");

            var baseQuery = _dbContext.Settlement_Process_Datas
                .Where(spd => spd.CompanyId == companyId && !spd.IsDelete);

            if (!string.IsNullOrEmpty(year))
            {
                baseQuery = baseQuery.Where(x => x.Year == year);
            }

            if (!string.IsNullOrEmpty(month))
            {
                baseQuery = baseQuery.Where(x => x.Month == month);
            }

            var latestRecordIds = baseQuery
                .GroupBy(spd => spd.EmpId)
                .Select(group => group
                    .OrderByDescending(spd => spd.DateAdded)
                    .Select(spd => spd.Id)
                    .FirstOrDefault());

            var query = from spd in _dbContext.Settlement_Process_Datas
                        join er in _dbContext.EmpReleases
                            on new { spd.EmpId, spd.CompanyId } equals new { er.EmpId, CompanyId = er.CompanyId }
                        join emp in _dbContext.Employees on spd.EmpId equals emp.Id
                        join company in _dbContext.Companys on spd.CompanyId equals company.Id
                        join des in _dbContext.Designations on emp.DesignationId equals des.Id into desGroup
                        from des in desGroup.DefaultIfEmpty()
                        join dept in _dbContext.Departments on emp.DepartmentId equals dept.Id into deptGroup
                        from dept in deptGroup.DefaultIfEmpty()
                        join line in _dbContext.Set<Line>() on emp.LineId equals line.Id into lineGroup
                        from line in lineGroup.DefaultIfEmpty()
                        join floor in _dbContext.Set<Floor>() on emp.FloorId equals floor.Id into floorGroup
                        from floor in floorGroup.DefaultIfEmpty()
                        join section in _dbContext.Set<Section>() on emp.SectionId equals section.Id into sectionGroup
                        from section in sectionGroup.DefaultIfEmpty()
                        join subsection in _dbContext.Set<SubSection>() on emp.SubSectionId equals subsection.Id into subsectionGroup
                        from subsection in subsectionGroup.DefaultIfEmpty()
                        where latestRecordIds.Contains(spd.Id) && !er.IsDelete
                        select new
                        {
                            id = spd.Id,
                            employeeId = spd.EmpId,
                            employeeCode = emp.EmployeeCode ?? "N/A",
                            employeeName = emp.FirstName + " " + (emp.LastName ?? ""),
                            companyName = company.CompanyName,
                            companyAddress = company.PrimaryAddress,
                            joiningDate = emp.JoiningDate,
                            departmentName = dept != null ? dept.DeptName : "N/A",
                            designationName = des != null ? des.DesigName : "N/A",
                            gender = emp.Gender ?? "N/A",
                            primaryEmail = emp.PrimaryEmail ?? "N/A",
                            primaryMobile = emp.PrimaryMNo ?? "N/A",
                            releaseDate = er.ReleaseDate,
                            lineName = line != null ? line.LineName : "N/A",
                            floorName = floor != null ? floor.FloorName : "N/A",
                            sectionName = section != null ? section.SecName : "N/A",
                            subSectionName = subsection != null ? subsection.SubSectionName : "N/A",
                            componentMappings = spd.ComponentMappings != null
                                ? JsonConvert.DeserializeObject<Dictionary<string, string>>(spd.ComponentMappings)
                                : new Dictionary<string, string>(),
                            componentDays = spd.ComponentDays != null
                                ? JsonConvert.DeserializeObject<Dictionary<string, double?>>(spd.ComponentDays)
                                : new Dictionary<string, double?>(),

                            add1 = spd.add1,
                            add2 = spd.add2,
                            add3 = spd.add3,
                            add4 = spd.add4,
                            add5 = spd.add5,
                            add6 = spd.add6,
                            add7 = spd.add7,
                            add8 = spd.add8,
                            add9 = spd.add9,
                            add10 = spd.add10,
                            add11 = spd.add11,
                            add12 = spd.add12,
                            add13 = spd.add13,
                            add14 = spd.add14,
                            add15 = spd.add15,
                            add16 = spd.add16,
                            add17 = spd.add17,
                            add18 = spd.add18,
                            add19 = spd.add19,
                            add20 = spd.add20,
                            add21 = spd.add21,
                            add22 = spd.add22,
                            add23 = spd.add23,
                            add24 = spd.add24,
                            add25 = spd.add25,
                            ded1 = spd.ded1,
                            ded2 = spd.ded2,
                            ded3 = spd.ded3,
                            ded4 = spd.ded4,
                            ded5 = spd.ded5,
                            ded6 = spd.ded6,
                            ded7 = spd.ded7,
                            ded8 = spd.ded8,
                            ded9 = spd.ded9,
                            ded10 = spd.ded10,
                            ded11 = spd.ded11,
                            ded12 = spd.ded12,
                            ded13 = spd.ded13,
                            ded14 = spd.ded14,
                            ded15 = spd.ded15,
                            ded16 = spd.ded16,
                            ded17 = spd.ded17,
                            ded18 = spd.ded18,
                            ded19 = spd.ded19,
                            ded20 = spd.ded20,
                            ded21 = spd.ded21,
                            ded22 = spd.ded22,
                            ded23 = spd.ded23,
                            ded24 = spd.ded24,
                            ded25 = spd.ded25,
                            AllowAdd1 = spd.AllowAdd1,
                            AllowAdd2 = spd.AllowAdd2,
                            AllowAdd3 = spd.AllowAdd3,
                            AllowAdd4 = spd.AllowAdd4,
                            AllowAdd5 = spd.AllowAdd5,
                            AllowAdd6 = spd.AllowAdd6,
                            AllowAdd7 = spd.AllowAdd7,
                            AllowAdd8 = spd.AllowAdd8,
                            AllowAdd9 = spd.AllowAdd9,
                            AllowAdd10 = spd.AllowAdd10,
                            AllowDed1 = spd.AllowDed1,
                            AllowDed2 = spd.AllowDed2,
                            AllowDed3 = spd.AllowDed3,
                            AllowDed4 = spd.AllowDed4,
                            AllowDed5 = spd.AllowDed5,
                            AllowDed6 = spd.AllowDed6,
                            AllowDed7 = spd.AllowDed7,
                            AllowDed8 = spd.AllowDed8,
                            AllowDed9 = spd.AllowDed9,
                            AllowDed10 = spd.AllowDed10,
                            attnAllowDetails = spd.AttnAllowDetails,
                            totalAdditionString = spd.TotalAddition,
                            totalDeductionString = spd.TotalDeduction,
                            netAmountString = spd.NetAmount,
                            installment = spd.Installment, // Matches the property name in the DTO
                            Year = spd.Year,
                            Month = spd.Month,
                            dateAdded = spd.DateAdded,
                            CompanyId = spd.CompanyId,
                            isPaid = spd.isPaid ?? false, // Convert nullable bool to bool with default false
                            isEdited = spd.isEdited ?? false
                        };

            var postJoinRecords = await query.ToListAsync(cancellationToken);
            Console.WriteLine($"Post-join records count: {postJoinRecords.Count}");
            foreach (var record in postJoinRecords)
            {
                Console.WriteLine($"Post-join record: EmployeeCode={record.employeeCode}, EmployeeName={record.employeeName}, CompanyId={record.CompanyId}");
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(x =>
                        (x.employeeCode != null && x.employeeCode.ToLower().Contains(lowerTerm)) ||
                        (x.employeeName != null && x.employeeName.ToLower().Contains(lowerTerm)) ||
                        (x.departmentName != null && x.departmentName.ToLower().Contains(lowerTerm)) ||
                        (x.designationName != null && x.designationName.ToLower().Contains(lowerTerm)) ||
                        (x.lineName != null && x.lineName.ToLower().Contains(lowerTerm)) ||
                        (x.floorName != null && x.floorName.ToLower().Contains(lowerTerm)) ||
                        (x.sectionName != null && x.sectionName.ToLower().Contains(lowerTerm)) ||
                        (x.subSectionName != null && x.subSectionName.ToLower().Contains(lowerTerm)));
                }
            }

            var records = await query.ToListAsync(cancellationToken);

            if (filters != null && filters.Any())
            {
                Console.WriteLine($"Applying filters: {string.Join(", ", filters.Keys)}");

                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    bool containsNAValue = values.Any(v => v == "N/A");

                    Console.WriteLine($"Applying filter: {field} with values: {string.Join(", ", values)}");

                    switch (field)
                    {
                        case "employeecode":
                        case "employeeCode":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x => x.employeeCode == null || nonNAValues.Any(v => x.employeeCode != null && x.employeeCode.ToLower() == v.ToLower())).ToList()
                                        : records.Where(x => x.employeeCode == null || nonNAValues.All(v => x.employeeCode != null && x.employeeCode.ToLower() == v.ToLower())).ToList();
                                }
                                else
                                {
                                    records = records.Where(x => x.employeeCode == null).ToList();
                                }
                            }
                            else
                            {
                                records = filter.Value.Operator == "Or"
                                    ? records.Where(x => x.employeeCode != null && values.Any(v => x.employeeCode.ToLower() == v.ToLower())).ToList()
                                    : records.Where(x => x.employeeCode != null && values.All(v => x.employeeCode.ToLower() == v.ToLower())).ToList();
                            }
                            Console.WriteLine($"Applied employeeCode filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;

                        case "employeenamedisplay":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x =>
                                            x.employeeName == null ||
                                            x.departmentName == "N/A" ||
                                            x.joiningDate == null ||
                                            nonNAValues.Any(v =>
                                            {
                                                var parts = v.Split('\n');
                                                var namePart = parts.Length > 0 ? parts[0].Trim().ToLower() : "";
                                                var datePart = parts.Length > 1 && parts[1].StartsWith("Joining: ") ? parts[1].Substring("Joining: ".Length).Trim() : "";
                                                var deptPart = parts.Length > 2 ? parts[2].Trim().ToLower() : "";

                                                bool nameMatch = !string.IsNullOrEmpty(namePart) && x.employeeName != null && x.employeeName.ToLower().Contains(namePart);
                                                bool deptMatch = !string.IsNullOrEmpty(deptPart) && x.departmentName != null && x.departmentName.ToLower().Contains(deptPart);
                                                bool dateMatch = !string.IsNullOrEmpty(datePart) && x.joiningDate != null && DateTime.TryParse(datePart, out var parsedDate) && x.joiningDate.Value.Date == parsedDate.Date;

                                                return nameMatch || deptMatch || dateMatch;
                                            })).ToList()
                                        : records.Where(x =>
                                            x.employeeName == null ||
                                            x.departmentName == "N/A" ||
                                            x.joiningDate == null ||
                                            nonNAValues.All(v =>
                                            {
                                                var parts = v.Split('\n');
                                                var namePart = parts.Length > 0 ? parts[0].Trim().ToLower() : "";
                                                var datePart = parts.Length > 1 && parts[1].StartsWith("Joining: ") ? parts[1].Substring("Joining: ".Length).Trim() : "";
                                                var deptPart = parts.Length > 2 ? parts[2].Trim().ToLower() : "";

                                                bool nameMatch = !string.IsNullOrEmpty(namePart) && x.employeeName != null && x.employeeName.ToLower().Contains(namePart);
                                                bool deptMatch = !string.IsNullOrEmpty(deptPart) && x.departmentName != null && x.departmentName.ToLower().Contains(deptPart);
                                                bool dateMatch = !string.IsNullOrEmpty(datePart) && x.joiningDate != null && DateTime.TryParse(datePart, out var parsedDate) && x.joiningDate.Value.Date == parsedDate.Date;

                                                return nameMatch && deptMatch && dateMatch;
                                            })).ToList();
                                }
                                else
                                {
                                    records = records.Where(x =>
                                        x.employeeName == null &&
                                        x.departmentName == "N/A" &&
                                        x.joiningDate == null).ToList();
                                }
                            }
                            else
                            {
                                records = filter.Value.Operator == "Or"
                                    ? records.Where(x =>
                                        values.Any(v =>
                                        {
                                            var parts = v.Split('\n');
                                            var namePart = parts.Length > 0 ? parts[0].Trim().ToLower() : "";
                                            var datePart = parts.Length > 1 && parts[1].StartsWith("Joining: ") ? parts[1].Substring("Joining: ".Length).Trim() : "";
                                            var deptPart = parts.Length > 2 ? parts[2].Trim().ToLower() : "";

                                            bool nameMatch = !string.IsNullOrEmpty(namePart) && x.employeeName != null && x.employeeName.ToLower().Contains(namePart);
                                            bool deptMatch = !string.IsNullOrEmpty(deptPart) && x.departmentName != null && x.departmentName.ToLower().Contains(deptPart);
                                            bool dateMatch = !string.IsNullOrEmpty(datePart) && x.joiningDate != null && DateTime.TryParse(datePart, out var parsedDate) && x.joiningDate.Value.Date == parsedDate.Date;

                                            return nameMatch || deptMatch || dateMatch;
                                        })).ToList()
                                    : records.Where(x =>
                                        values.All(v =>
                                        {
                                            var parts = v.Split('\n');
                                            var namePart = parts.Length > 0 ? parts[0].Trim().ToLower() : "";
                                            var datePart = parts.Length > 1 && parts[1].StartsWith("Joining: ") ? parts[1].Substring("Joining: ".Length).Trim() : "";
                                            var deptPart = parts.Length > 2 ? parts[2].Trim().ToLower() : "";

                                            bool nameMatch = !string.IsNullOrEmpty(namePart) && x.employeeName != null && x.employeeName.ToLower().Contains(namePart);
                                            bool deptMatch = !string.IsNullOrEmpty(deptPart) && x.departmentName != null && x.departmentName.ToLower().Contains(deptPart);
                                            bool dateMatch = !string.IsNullOrEmpty(datePart) && x.joiningDate != null && DateTime.TryParse(datePart, out var parsedDate) && x.joiningDate.Value.Date == parsedDate.Date;

                                            return nameMatch && deptMatch && dateMatch;
                                        })).ToList();
                            }
                            Console.WriteLine($"Applied employeeNameDisplay filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;

                        case "jobinfodisplay":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x =>
                                            x.designationName == "N/A" ||
                                            x.lineName == "N/A" ||
                                            x.floorName == "N/A" ||
                                            x.sectionName == "N/A" ||
                                            x.subSectionName == "N/A" ||
                                            nonNAValues.Any(v =>
                                                (x.designationName != null && x.designationName.ToLower().Contains(v.ToLower())) ||
                                                (x.lineName != null && x.lineName.ToLower().Contains(v.ToLower())) ||
                                                (x.floorName != null && x.floorName.ToLower().Contains(v.ToLower())) ||
                                                (x.sectionName != null && x.sectionName.ToLower().Contains(v.ToLower())) ||
                                                (x.subSectionName != null && x.subSectionName.ToLower().Contains(v.ToLower())))).ToList()
                                        : records.Where(x =>
                                            x.designationName == "N/A" ||
                                            x.lineName == "N/A" ||
                                            x.floorName == "N/A" ||
                                            x.sectionName == "N/A" ||
                                            x.subSectionName == "N/A" ||
                                            nonNAValues.All(v =>
                                                (x.designationName != null && x.designationName.ToLower().Contains(v.ToLower())) ||
                                                (x.lineName != null && x.lineName.ToLower().Contains(v.ToLower())) ||
                                                (x.floorName != null && x.floorName.ToLower().Contains(v.ToLower())) ||
                                                (x.sectionName != null && x.sectionName.ToLower().Contains(v.ToLower())) ||
                                                (x.subSectionName != null && x.subSectionName.ToLower().Contains(v.ToLower())))).ToList();
                                }
                                else
                                {
                                    records = records.Where(x =>
                                        x.designationName == "N/A" &&
                                        x.lineName == "N/A" &&
                                        x.floorName == "N/A" &&
                                        x.sectionName == "N/A" &&
                                        x.subSectionName == "N/A").ToList();
                                }
                            }
                            else
                            {
                                records = filter.Value.Operator == "Or"
                                    ? records.Where(x =>
                                        values.Any(v =>
                                            (x.designationName != null && x.designationName.ToLower().Contains(v.ToLower())) ||
                                            (x.lineName != null && x.lineName.ToLower().Contains(v.ToLower())) ||
                                            (x.floorName != null && x.floorName.ToLower().Contains(v.ToLower())) ||
                                            (x.sectionName != null && x.sectionName.ToLower().Contains(v.ToLower())) ||
                                            (x.subSectionName != null && x.subSectionName.ToLower().Contains(v.ToLower())))).ToList()
                                    : records.Where(x =>
                                        values.All(v =>
                                            (x.designationName != null && x.designationName.ToLower().Contains(v.ToLower())) ||
                                            (x.lineName != null && x.lineName.ToLower().Contains(v.ToLower())) ||
                                            (x.floorName != null && x.floorName.ToLower().Contains(v.ToLower())) ||
                                            (x.sectionName != null && x.sectionName.ToLower().Contains(v.ToLower())) ||
                                            (x.subSectionName != null && x.subSectionName.ToLower().Contains(v.ToLower())))).ToList();
                            }
                            Console.WriteLine($"Applied jobInfoDisplay filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;

                        case "totaladdition":
                        case "totalAddition":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").Select(v => double.TryParse(v, out var result) ? result : (double?)null).Where(v => v.HasValue).Select(v => v.Value).ToList();
                                if (nonNAValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x => x.totalAdditionString == null || nonNAValues.Any(v => double.TryParse(x.totalAdditionString, out var val) && val == v)).ToList()
                                        : records.Where(x => x.totalAdditionString == null || nonNAValues.All(v => double.TryParse(x.totalAdditionString, out var val) && val == v)).ToList();
                                }
                                else
                                {
                                    records = records.Where(x => x.totalAdditionString == null).ToList();
                                }
                            }
                            else
                            {
                                var parsedValues = values.Select(v => double.TryParse(v, out var result) ? result : (double?)null).Where(v => v.HasValue).Select(v => v.Value).ToList();
                                if (parsedValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x => x.totalAdditionString != null && parsedValues.Any(v => double.TryParse(x.totalAdditionString, out var val) && val == v)).ToList()
                                        : records.Where(x => x.totalAdditionString != null && parsedValues.All(v => double.TryParse(x.totalAdditionString, out var val) && val == v)).ToList();
                                }
                            }
                            Console.WriteLine($"Applied totalAddition filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;

                        case "totaldeduction":
                        case "totalDeduction":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").Select(v => double.TryParse(v, out var result) ? result : (double?)null).Where(v => v.HasValue).Select(v => v.Value).ToList();
                                if (nonNAValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x => x.totalDeductionString == null || nonNAValues.Any(v => double.TryParse(x.totalDeductionString, out var val) && val == v)).ToList()
                                        : records.Where(x => x.totalDeductionString == null || nonNAValues.All(v => double.TryParse(x.totalDeductionString, out var val) && val == v)).ToList();
                                }
                                else
                                {
                                    records = records.Where(x => x.totalDeductionString == null).ToList();
                                }
                            }
                            else
                            {
                                var parsedValues = values.Select(v => double.TryParse(v, out var result) ? result : (double?)null).Where(v => v.HasValue).Select(v => v.Value).ToList();
                                if (parsedValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x => x.totalDeductionString != null && parsedValues.Any(v => double.TryParse(x.totalDeductionString, out var val) && val == v)).ToList()
                                        : records.Where(x => x.totalDeductionString != null && parsedValues.All(v => double.TryParse(x.totalDeductionString, out var val) && val == v)).ToList();
                                }
                            }
                            Console.WriteLine($"Applied totalDeduction filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;

                        case "netamount":
                        case "netAmount":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").Select(v => double.TryParse(v, out var result) ? result : (double?)null).Where(v => v.HasValue).Select(v => v.Value).ToList();
                                if (nonNAValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x => x.netAmountString == null || nonNAValues.Any(v => double.TryParse(x.netAmountString, out var val) && val == v)).ToList()
                                        : records.Where(x => x.netAmountString == null || nonNAValues.All(v => double.TryParse(x.netAmountString, out var val) && val == v)).ToList();
                                }
                                else
                                {
                                    records = records.Where(x => x.netAmountString == null).ToList();
                                }
                            }
                            else
                            {
                                var parsedValues = values.Select(v => double.TryParse(v, out var result) ? result : (double?)null).Where(v => v.HasValue).Select(v => v.Value).ToList();
                                if (parsedValues.Any())
                                {
                                    records = filter.Value.Operator == "Or"
                                        ? records.Where(x => x.netAmountString != null && parsedValues.Any(v => double.TryParse(x.netAmountString, out var val) && val == v)).ToList()
                                        : records.Where(x => x.netAmountString != null && parsedValues.All(v => double.TryParse(x.netAmountString, out var val) && val == v)).ToList();
                                }
                            }
                            Console.WriteLine($"Applied netAmount filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;

                        default:
                            Console.WriteLine($"Unknown filter field: {field}");
                            break;

                        case "isPaid":
                            var boolPaidValues = values.Select(v => v.ToLower() == "true" ? true : v.ToLower() == "false" ? false : (bool?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (boolPaidValues.Any())
                            {
                                records = filter.Value.Operator == "Or"
                                    ? records.Where(x => boolPaidValues.Contains(x.isPaid)).ToList()
                                    : records.Where(x => boolPaidValues.All(v => x.isPaid == v)).ToList();
                            }
                            Console.WriteLine($"Applied isPaid filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;

                        case "isEdited":
                            var boolEditedValues = values.Select(v => v.ToLower() == "true" ? true : v.ToLower() == "false" ? false : (bool?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (boolEditedValues.Any())
                            {
                                records = filter.Value.Operator == "Or"
                                    ? records.Where(x => boolEditedValues.Contains(x.isEdited)).ToList()
                                    : records.Where(x => boolEditedValues.All(v => x.isEdited == v)).ToList();
                            }
                            Console.WriteLine($"Applied isEdited filter with operator: {filter.Value.Operator}, values: {string.Join(", ", values)}");
                            break;
                    }
                }

                Console.WriteLine($"Post-filter records count: {records.Count}");
                foreach (var record in records)
                {
                    Console.WriteLine($"Post-filter record: EmployeeCode={record.employeeCode}, EmployeeName={record.employeeName}, DepartmentName={record.departmentName}, DesignationName={record.designationName}, LineName={record.lineName}, FloorName={record.floorName}, SectionName={record.sectionName}, SubSectionName={record.subSectionName}, JoiningDate={record.joiningDate?.ToString("yyyy-MM-dd") ?? "null"}, TotalAdditionString={record.totalAdditionString}, TotalDeductionString={record.totalDeductionString}, NetAmountString={record.netAmountString}");
                }
            }

            var totalRecords = records.Count;
            var paginatedRecords = records.Skip((page - 1) * size).Take(size).ToList();

            Console.WriteLine($"Paginated records count: {paginatedRecords.Count}");

            var result = paginatedRecords.Select(item => new FinalSettlementSheetDTO
            {
                id = item.id,
                employeeId = item.employeeId,
                employeeCode = item.employeeCode,
                employeeName = item.employeeName,
                companyName = item.companyName,
                companyAddress = item.companyAddress,
                joiningDate = item.joiningDate,
                departmentName = item.departmentName,
                designationName = item.designationName,
                gender = item.gender,
                primaryEmail = item.primaryEmail,
                primaryMobile = item.primaryMobile,
                releaseDate = item.releaseDate,
                lineName = item.lineName,
                floorName = item.floorName,
                sectionName = item.sectionName,
                subSectionName = item.subSectionName,
                componentMappings = item.componentMappings,
                componentDays = item.componentDays,
                add1 = item.add1,
                add2 = item.add2,
                add3 = item.add3,
                add4 = item.add4,
                add5 = item.add5,
                add6 = item.add6,
                add7 = item.add7,
                add8 = item.add8,
                add9 = item.add9,
                add10 = item.add10,
                add11 = item.add11,
                add12 = item.add12,
                add13 = item.add13,
                add14 = item.add14,
                add15 = item.add15,
                add16 = item.add16,
                add17 = item.add17,
                add18 = item.add18,
                add19 = item.add19,
                add20 = item.add20,
                add21 = item.add21,
                add22 = item.add22,
                add23 = item.add23,
                add24 = item.add24,
                add25 = item.add25,
                ded1 = item.ded1,
                ded2 = item.ded2,
                ded3 = item.ded3,
                ded4 = item.ded4,
                ded5 = item.ded5,
                ded6 = item.ded6,
                ded7 = item.ded7,
                ded8 = item.ded8,
                ded9 = item.ded9,
                ded10 = item.ded10,
                ded11 = item.ded11,
                ded12 = item.ded12,
                ded13 = item.ded13,
                ded14 = item.ded14,
                ded15 = item.ded15,
                ded16 = item.ded16,
                ded17 = item.ded17,
                ded18 = item.ded18,
                ded19 = item.ded19,
                ded20 = item.ded20,
                ded21 = item.ded21,
                ded22 = item.ded22,
                ded23 = item.ded23,
                ded24 = item.ded24,
                ded25 = item.ded25,
                AllowAdd1 = item.AllowAdd1,
                AllowAdd2 = item.AllowAdd2,
                AllowAdd3 = item.AllowAdd3,
                AllowAdd4 = item.AllowAdd4,
                AllowAdd5 = item.AllowAdd5,
                AllowAdd6 = item.AllowAdd6,
                AllowAdd7 = item.AllowAdd7,
                AllowAdd8 = item.AllowAdd8,
                AllowAdd9 = item.AllowAdd9,
                AllowAdd10 = item.AllowAdd10,
                AllowDed1 = item.AllowDed1,
                AllowDed2 = item.AllowDed2,
                AllowDed3 = item.AllowDed3,
                AllowDed4 = item.AllowDed4,
                AllowDed5 = item.AllowDed5,
                AllowDed6 = item.AllowDed6,
                AllowDed7 = item.AllowDed7,
                AllowDed8 = item.AllowDed8,
                AllowDed9 = item.AllowDed9,
                AllowDed10 = item.AllowDed10,
                attnAllowDetails = item.attnAllowDetails,
                totalAddition = double.TryParse(item.totalAdditionString, out var totalAdd) ? totalAdd : (double?)null,
                totalDeduction = double.TryParse(item.totalDeductionString, out var totalDed) ? totalDed : (double?)null,
                netAmount = double.TryParse(item.netAmountString, out var netAmt) ? netAmt : (double?)null,
                installment = item.installment != null
                    ? JsonConvert.DeserializeObject<Dictionary<string, double>>(item.installment)
                    : null, // Corrected to use 'installment' instead of 'installmentJson'
                year = item.Year,
                month = item.Month,
                dateAdded = item.dateAdded,
                isPaid = item.isPaid, // Now safe, as item.isPaid is bool
                isEdited = item.isEdited // Now safe, as item.isEdited is bool
            }).ToList();

            //Console.WriteLine($"Fetched {result.Count} records, total records: {totalRecords}");
            return (result, totalRecords);
        }


        public async Task<List<YearMonthDTO>> GetAvailableYearsAndMonths(string companyId, CancellationToken cancellationToken = default)
        {
            var yearMonthQuery = await _dbContext.Settlement_Process_Datas
                .Where(spd => spd.CompanyId == companyId && !spd.IsDelete)
                .Select(spd => new YearMonthDTO { Year = spd.Year, Month = spd.Month })
                .Distinct()
                .ToListAsync(cancellationToken);

            return yearMonthQuery;
        }
        public decimal CalculatePerDaySalary(string processType, decimal baseOrNetPayable, DateTime releaseDate)
        {
            int daysInMonth = DateTime.DaysInMonth(releaseDate.Year, releaseDate.Month);
            return baseOrNetPayable / daysInMonth;
        }

        public async Task<List<FinalSettlementSheetDTO>> GetFinalSettlementSheetDataByEmployeeId(
            string employeeId,
            string companyId,
            CancellationToken cancellationToken = default)
        {
            // Step 1: Find the latest date for this employee's settlements
            var latestDate = await _dbContext.Settlement_Process_Datas
                .Where(spd => spd.EmpId == employeeId && spd.CompanyId == companyId && !spd.IsDelete)
                .MaxAsync(spd => (DateTime?)spd.DateAdded, cancellationToken);

            if (!latestDate.HasValue)
            {
                return new List<FinalSettlementSheetDTO>();
            }

            // Step 2: Define a time window to capture records
            var startDate = latestDate.Value.AddSeconds(-1);
            var endDate = latestDate.Value.AddSeconds(1);

            // Step 3: Query the data
            var query = from spd in _dbContext.Settlement_Process_Datas
                        join er in _dbContext.EmpReleases on new { spd.EmpId, spd.CompanyId } equals new { er.EmpId, CompanyId = er.CompanyId }
                        join emp in _dbContext.Employees on spd.EmpId equals emp.Id
                        join des in _dbContext.Designations on emp.DesignationId equals des.Id into desGroup
                        from des in desGroup.DefaultIfEmpty()
                        join dept in _dbContext.Departments on emp.DepartmentId equals dept.Id into deptGroup
                        from dept in deptGroup.DefaultIfEmpty()
                        join line in _dbContext.Set<Line>() on emp.LineId equals line.Id into lineGroup
                        from line in lineGroup.DefaultIfEmpty()
                        join floor in _dbContext.Set<Floor>() on emp.FloorId equals floor.Id into floorGroup
                        from floor in floorGroup.DefaultIfEmpty()
                        join section in _dbContext.Set<Section>() on emp.SectionId equals section.Id into sectionGroup
                        from section in sectionGroup.DefaultIfEmpty()
                        join subsection in _dbContext.Set<SubSection>() on emp.SubSectionId equals subsection.Id into subsectionGroup
                        from subsection in subsectionGroup.DefaultIfEmpty()
                        where spd.EmpId == employeeId && spd.CompanyId == companyId && !spd.IsDelete
                        && spd.DateAdded >= startDate && spd.DateAdded <= endDate
                        select new
                        {
                            employeeId = spd.EmpId,
                            employeeCode = emp.EmployeeCode ?? "N/A",
                            employeeName = emp.FirstName + " " + (emp.LastName ?? ""),
                            joiningDate = emp.JoiningDate,
                            departmentName = dept != null ? dept.DeptName : "N/A",
                            designationName = des != null ? des.DesigName : "N/A",
                            lineName = line != null ? line.LineName : "N/A",
                            floorName = floor != null ? floor.FloorName : "N/A",
                            sectionName = section != null ? section.SecName : "N/A",
                            subSectionName = subsection != null ? subsection.SubSectionName : "N/A",
                            componentMappingsJson = spd.ComponentMappings,
                            componentDaysJson = spd.ComponentDays,
                            installmentJson = spd.Installment,
                            add1 = spd.add1,
                            add2 = spd.add2,
                            add3 = spd.add3,
                            add4 = spd.add4,
                            add5 = spd.add5,
                            add6 = spd.add6,
                            add7 = spd.add7,
                            add8 = spd.add8,
                            add9 = spd.add9,
                            add10 = spd.add10,
                            add11 = spd.add11,
                            add12 = spd.add12,
                            add13 = spd.add13,
                            add14 = spd.add14,
                            add15 = spd.add15,
                            add16 = spd.add16,
                            add17 = spd.add17,
                            add18 = spd.add18,
                            add19 = spd.add19,
                            add20 = spd.add20,
                            add21 = spd.add21,
                            add22 = spd.add22,
                            add23 = spd.add23,
                            add24 = spd.add24,
                            add25 = spd.add25,
                            ded1 = spd.ded1,
                            ded2 = spd.ded2,
                            ded3 = spd.ded3,
                            ded4 = spd.ded4,
                            ded5 = spd.ded5,
                            ded6 = spd.ded6,
                            ded7 = spd.ded7,
                            ded8 = spd.ded8,
                            ded9 = spd.ded9,
                            ded10 = spd.ded10,
                            ded11 = spd.ded11,
                            ded12 = spd.ded12,
                            ded13 = spd.ded13,
                            ded14 = spd.ded14,
                            ded15 = spd.ded15,
                            ded16 = spd.ded16,
                            ded17 = spd.ded17,
                            ded18 = spd.ded18,
                            ded19 = spd.ded19,
                            ded20 = spd.ded20,
                            ded21 = spd.ded21,
                            ded22 = spd.ded22,
                            ded23 = spd.ded23,
                            ded24 = spd.ded24,
                            ded25 = spd.ded25,
                            AllowAdd1 = spd.AllowAdd1,
                            AllowAdd2 = spd.AllowAdd2,
                            AllowAdd3 = spd.AllowAdd3,
                            AllowAdd4 = spd.AllowAdd4,
                            AllowAdd5 = spd.AllowAdd5,
                            AllowAdd6 = spd.AllowAdd6,
                            AllowAdd7 = spd.AllowAdd7,
                            AllowAdd8 = spd.AllowAdd8,
                            AllowAdd9 = spd.AllowAdd9,
                            AllowAdd10 = spd.AllowAdd10,
                            AllowDed1 = spd.AllowDed1,
                            AllowDed2 = spd.AllowDed2,
                            AllowDed3 = spd.AllowDed3,
                            AllowDed4 = spd.AllowDed4,
                            AllowDed5 = spd.AllowDed5,
                            AllowDed6 = spd.AllowDed6,
                            AllowDed7 = spd.AllowDed7,
                            AllowDed8 = spd.AllowDed8,
                            AllowDed9 = spd.AllowDed9,
                            AllowDed10 = spd.AllowDed10,
                            attnAllowDetails = spd.AttnAllowDetails,
                            totalAdditionString = spd.TotalAddition,
                            totalDeductionString = spd.TotalDeduction,
                            netAmountString = spd.NetAmount,
                            year = spd.Year,
                            month = spd.Month
                        };

            var intermediateResults = await query.ToListAsync(cancellationToken);

            var result = intermediateResults.Select(item => new FinalSettlementSheetDTO
            {
                employeeId = item.employeeId,
                employeeCode = item.employeeCode,
                employeeName = item.employeeName,
                joiningDate = item.joiningDate,
                dateAdded = latestDate,
                departmentName = item.departmentName,
                designationName = item.designationName,
                lineName = item.lineName,
                floorName = item.floorName,
                sectionName = item.sectionName,
                subSectionName = item.subSectionName,
                componentMappings = ParseJsonToDictionary<string>(item.componentMappingsJson),
                componentLabels = ParseJsonToDictionary<string>(item.componentMappingsJson),
                componentDays = ParseJsonToDictionaryNullableDouble(item.componentDaysJson), // Use nullable version
                installment = ParseJsonToDictionary<double>(item.installmentJson),
                add1 = item.add1,
                add2 = item.add2,
                add3 = item.add3,
                add4 = item.add4,
                add5 = item.add5,
                add6 = item.add6,
                add7 = item.add7,
                add8 = item.add8,
                add9 = item.add9,
                add10 = item.add10,
                add11 = item.add11,
                add12 = item.add12,
                add13 = item.add13,
                add14 = item.add14,
                add15 = item.add15,
                add16 = item.add16,
                add17 = item.add17,
                add18 = item.add18,
                add19 = item.add19,
                add20 = item.add20,
                add21 = item.add21,
                add22 = item.add22,
                add23 = item.add23,
                add24 = item.add24,
                add25 = item.add25,
                ded1 = item.ded1,
                ded2 = item.ded2,
                ded3 = item.ded3,
                ded4 = item.ded4,
                ded5 = item.ded5,
                ded6 = item.ded6,
                ded7 = item.ded7,
                ded8 = item.ded8,
                ded9 = item.ded9,
                ded10 = item.ded10,
                ded11 = item.ded11,
                ded12 = item.ded12,
                ded13 = item.ded13,
                ded14 = item.ded14,
                ded15 = item.ded15,
                ded16 = item.ded16,
                ded17 = item.ded17,
                ded18 = item.ded18,
                ded19 = item.ded19,
                ded20 = item.ded20,
                ded21 = item.ded21,
                ded22 = item.ded22,
                ded23 = item.ded23,
                ded24 = item.ded24,
                ded25 = item.ded25,
                AllowAdd1 = item.AllowAdd1,
                AllowAdd2 = item.AllowAdd2,
                AllowAdd3 = item.AllowAdd3,
                AllowAdd4 = item.AllowAdd4,
                AllowAdd5 = item.AllowAdd5,
                AllowAdd6 = item.AllowAdd6,
                AllowAdd7 = item.AllowAdd7,
                AllowAdd8 = item.AllowAdd8,
                AllowAdd9 = item.AllowAdd9,
                AllowAdd10 = item.AllowAdd10,
                AllowDed1 = item.AllowDed1,
                AllowDed2 = item.AllowDed2,
                AllowDed3 = item.AllowDed3,
                AllowDed4 = item.AllowDed4,
                AllowDed5 = item.AllowDed5,
                AllowDed6 = item.AllowDed6,
                AllowDed7 = item.AllowDed7,
                AllowDed8 = item.AllowDed8,
                AllowDed9 = item.AllowDed9,
                AllowDed10 = item.AllowDed10,
                attnAllowDetails = item.attnAllowDetails,
                totalAddition = double.TryParse(item.totalAdditionString, out var totalAdd) ? totalAdd : (double?)null,
                totalDeduction = double.TryParse(item.totalDeductionString, out var totalDed) ? totalDed : (double?)null,
                netAmount = double.TryParse(item.netAmountString, out var netAmt) ? netAmt : (double?)null,
                year = item.year,
                month = item.month,
            }).ToList();

            return result;
        }

        // Helper methods
        private Dictionary<string, T> ParseJsonToDictionary<T>(string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString))
                return new Dictionary<string, T>();

            try
            {
                return JsonConvert.DeserializeObject<Dictionary<string, T>>(jsonString) ?? new Dictionary<string, T>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing JSON to Dictionary<string, {typeof(T).Name}>: {ex.Message}");
                return new Dictionary<string, T>();
            }
        }

        // NEW: Helper method for nullable double dictionaries
        private Dictionary<string, double?> ParseJsonToDictionaryNullableDouble(string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString))
                return new Dictionary<string, double?>();

            try
            {
                return JsonConvert.DeserializeObject<Dictionary<string, double?>>(jsonString) ?? new Dictionary<string, double?>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing JSON to Dictionary<string, double?>: {ex.Message}");
                return new Dictionary<string, double?>();
            }
        }

        public async Task<List<fixedcomponent>> GetFixedComponents(int? processType)
        {
            var query = _dbContext.Fixedcomponents.AsQueryable();

            if (processType.HasValue)
            {
                query = query.Where(fc => fc.settlementProcessType == processType.Value.ToString());
            }

            return await query
                .Select(fc => new fixedcomponent
                {
                    Id = fc.Id,
                    ComponentName = fc.ComponentName,
                    ComponentType = fc.ComponentType,
                    settlementProcessType = fc.settlementProcessType
                })
                .ToListAsync();
        }

        public async Task<List<string>> ValidateFixedComponentIds(List<string> fixedComponentIds)
        {
            return await _dbContext.Fixedcomponents
                .Select(fc => fc.Id)
                .ToListAsync();
        }

        public async Task AddSettlementSetupAsync(settlement_setup_TEST model, CancellationToken cancellationToken)
        {
            await _dbContext.Set<settlement_setup_TEST>().AddAsync(model, cancellationToken);
        }

        public async Task<settlement_setup_TEST> SingleOrDefaultSettlementSetupAsync(
    Expression<Func<settlement_setup_TEST, bool>> predicate,
    CancellationToken cancellationToken)
        {
            return await _dbContext.Set<settlement_setup_TEST>()
                .Where(predicate)
                .SingleOrDefaultAsync(cancellationToken);
        }

        public void UpdateSettlementSetup(settlement_setup_TEST model)
        {
            _dbContext.Set<settlement_setup_TEST>().Update(model);
        }

        public async Task AddFinalSettlementDetailsAsync(FinalSettlementDetails entity, CancellationToken cancellationToken)
        {
            await _dbContext.Set<FinalSettlementDetails>().AddAsync(entity, cancellationToken);
        }

        public async Task<FinalSettlementDetails> GetLatestFinalSettlementDetailsAsync(
    Expression<Func<FinalSettlementDetails, bool>> predicate,
    CancellationToken cancellationToken)
        {
            return await _dbContext.Set<FinalSettlementDetails>()
                .Where(predicate)
                .OrderByDescending(fs => fs.DateAdded)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<FinalSettlement> GetLatestFinalSettlementAsync(
    Expression<Func<FinalSettlement, bool>> predicate,
    CancellationToken cancellationToken)
        {
            return await _dbContext.Set<FinalSettlement>()
                .Where(predicate)
                .OrderByDescending(fs => fs.DateAdded)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<Leave>> GetLeavesByCompany(string companyId)
        {
            return await _dbContext.Leaves
                .Where(l => l.CompanyId == companyId)
                .Select(l => new Leave
                {
                    Id = l.Id,
                    LeaveName = l.LeaveName
                })
                .ToListAsync();
        }

        public async Task<List<string>> ValidateLeaveIds(List<string> leaveIds, string companyId)
        {
            return await _dbContext.Leaves
                .Where(l => leaveIds.Contains(l.Id) && l.CompanyId == companyId)
                .Select(l => l.Id)
                .ToListAsync();
        }
        public async Task<List<string>> GetAssignedEmployeeIdsByTemplate(string templateName, string companyId)
        {
            return await _dbContext.Settlement_Process_Datas
                .Where(spd => spd.FinalSettlement.TemplateName == templateName && spd.CompanyId == companyId && !spd.IsDelete)
                .Select(spd => spd.EmpId)
                .Distinct()
                .ToListAsync();
        }

        public async Task<decimal?> GetNoticePeriodValue()
        {
            try
            {
                if (_dbContext.VariableData == null) // Changed from _context to _dbContext
                {
                    return null;
                }

                var variableData = await _dbContext.VariableData // Changed from _context to _dbContext
                    .Where(vd => vd.Type == "Notice Period")
                    .Select(vd => vd.Value) // Select the string value
                    .FirstOrDefaultAsync();

                if (variableData == null)
                {
                    return null;
                }

                if (decimal.TryParse(variableData, out decimal result))
                {
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<(bool Success, string Message)> CreateDefaultTemplateAsync(string companyId)
        {
            try
            {
                var existingTemplates = await GetAllTemplatesByCompany(companyId);
                if (existingTemplates.Any())
                {
                    return (false, "Templates already exist. Default template creation skipped.");
                }

                // Fetch salary components for Addition (CType = 0) and Deduction (CType = 1)
                var salaryComponents = await _dbContext.SalaryComponents
                    .Where(sc => sc.CompanyId == companyId && sc.IsActive)
                    .ToListAsync();

                var additionComponent = salaryComponents.FirstOrDefault(sc => sc.CType == ComponentType.Addition);
                var deductionComponent = salaryComponents.FirstOrDefault(sc => sc.CType == ComponentType.Deduction);

                var leave = await _dbContext.Leaves
                    .Where(l => l.CompanyId == companyId)
                    .FirstOrDefaultAsync();

                if (additionComponent == null || deductionComponent == null)
                {
                    return (false, "No active salary components found for both addition and deduction.");
                }

                // Define default components
                var defaultComponents = new List<FinalSettlement>
        {
            // Addition Components
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = "5000", // Fixed amount component
                Formula = null,  // No formula when amount is specified
                Condition = null, // No condition when amount is specified
                FinalSettlementTemplateType = SettlementTemplateType.Addition,
                SettlementProcessType = SettlementProcessType.Base,
                SalaryComponentId = additionComponent.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            },
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = "2000", // Fixed amount component
                Formula = null,  // No formula when amount is specified
                Condition = null, // No condition when amount is specified
                FinalSettlementTemplateType = SettlementTemplateType.Addition,
                SettlementProcessType = SettlementProcessType.Base,
                LeaveID = leave?.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            },
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = null, // Formula-based component
                Formula = "ServiceLength * PerDaySalary * 15",
                Condition = null,
                FinalSettlementTemplateType = SettlementTemplateType.Addition,
                SettlementProcessType = SettlementProcessType.Base,
                SalaryComponentId = additionComponent.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            },
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = null, // Formula-based component with condition
                Formula = "NoticeDayServed * PerDaySalary",
                Condition = "{\"conditions\":[{\"variable\":\"NoticeDayServed\",\"operator\":\">=\",\"value\":30,\"result\":\"NoticeDayServed * PerDaySalary\"},{\"variable\":\"NoticeDayServed\",\"operator\":\"<\",\"value\":30,\"result\":\"0\"}],\"elseResult\":\"0\"}",
                FinalSettlementTemplateType = SettlementTemplateType.Addition,
                SettlementProcessType = SettlementProcessType.Base,
                SalaryComponentId = additionComponent.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            },
            // Deduction Components
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = "1000", // Fixed amount component
                Formula = null,  // No formula when amount is specified
                Condition = null, // No condition when amount is specified
                FinalSettlementTemplateType = SettlementTemplateType.Deduction,
                SettlementProcessType = SettlementProcessType.Base,
                SalaryComponentId = deductionComponent.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            },
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = "500", // Fixed amount component
                Formula = null, // No formula when amount is specified
                Condition = null, // No condition when amount is specified
                FinalSettlementTemplateType = SettlementTemplateType.Deduction,
                SettlementProcessType = SettlementProcessType.Base,
                SalaryComponentId = deductionComponent.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            },
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = null, // Formula-based component
                Formula = "Loan * 0.5",
                Condition = null,
                FinalSettlementTemplateType = SettlementTemplateType.Deduction,
                SettlementProcessType = SettlementProcessType.Base,
                SalaryComponentId = deductionComponent.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            },
            new FinalSettlement
            {
                Id = Guid.NewGuid().ToString(),
                TemplateName = "Default Template",
                Amount = null, // Formula-based component with condition
                Formula = "(60 - NoticeDayServed) * PerDaySalary",
                Condition = "{\"conditions\":[{\"variable\":\"NoticeDayServed\",\"operator\":\"<\",\"value\":60,\"result\":\"(60 - NoticeDayServed) * PerDaySalary\"},{\"variable\":\"NoticeDayServed\",\"operator\":\">=\",\"value\":60,\"result\":\"0\"}],\"elseResult\":\"0\"}",
                FinalSettlementTemplateType = SettlementTemplateType.Deduction,
                SettlementProcessType = SettlementProcessType.Base,
                SalaryComponentId = deductionComponent.Id,
                CompanyId = companyId,
                IsDelete = false,
                DateAdded = DateTime.UtcNow,
                IsCopy = false,
                Attachments = null
            }
        };

                // Add components to the database
                await _dbContext.FinalSettlements.AddRangeAsync(defaultComponents);
                await _dbContext.SaveChangesAsync();

                // Create FinalSettlementDetails record
                var defaultDetails = new FinalSettlementDetails
                {
                    Id = Guid.NewGuid().ToString(),
                    TemplateName = "Default Template",
                    CompanyId = companyId,
                    Purpose = "Default template for final settlement",
                    EffectiveDate = DateTime.UtcNow,
                    IsActive = true,
                    Remarks = "Automatically created default template",
                    Attachments = null,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow
                };

                await _dbContext.Set<FinalSettlementDetails>().AddAsync(defaultDetails);
                await _dbContext.SaveChangesAsync();

                return (true, "Default template created successfully with 4 addition and 4 deduction components.");
            }
            catch (Exception ex)
            {
                return (false, $"Error creating default template: {ex.Message}");
            }
        }

        public async Task UpdateAndRecalculateFinalSettlement(
     string employeeId,
     string companyId,
     string componentIds,
     Dictionary<string, double> componentValues,
     string installmentJson,
     Dictionary<string, double> componentDays = null,
     Dictionary<string, Dictionary<string, object>> allowanceDetails = null,
     CancellationToken cancellationToken = default)
        {
            try
            {
                Console.WriteLine($"Calling UpdateAndRecalculateFinalSettlement - employeeId: {employeeId}, companyId: {companyId}, componentIds: {componentIds}, componentValues: {JsonConvert.SerializeObject(componentValues)}, installmentJson: {installmentJson}, componentDays: {JsonConvert.SerializeObject(componentDays)}, allowanceDetails: {JsonConvert.SerializeObject(allowanceDetails)}");

                var componentValuesJson = JsonConvert.SerializeObject(componentValues);
                var componentDaysJson = componentDays != null ? JsonConvert.SerializeObject(componentDays) : "{}";
                var allowanceDetailsJson = allowanceDetails != null ? JsonConvert.SerializeObject(allowanceDetails) : "{}";
                var parameters = new[]
                {
            new NpgsqlParameter("p_employee_id", employeeId),
            new NpgsqlParameter("p_company_id", companyId),
            new NpgsqlParameter("p_component_ids", componentIds ?? string.Empty),
            new NpgsqlParameter("p_component_values", componentValuesJson) { NpgsqlDbType = NpgsqlDbType.Jsonb },
            new NpgsqlParameter("p_installment", installmentJson ?? "{}") { NpgsqlDbType = NpgsqlDbType.Jsonb },
            new NpgsqlParameter("p_componentdays", componentDaysJson) { NpgsqlDbType = NpgsqlDbType.Jsonb },
            new NpgsqlParameter("p_allowance_details", allowanceDetailsJson) { NpgsqlDbType = NpgsqlDbType.Jsonb }
        };

                using (var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken))
                {
                    await _dbContext.Database.ExecuteSqlRawAsync(
                        "CALL recalculate_settlement_data(@p_employee_id, @p_company_id, @p_component_ids, @p_component_values, @p_installment, @p_componentdays, @p_allowance_details)",
                        parameters,
                        cancellationToken
                    );
                    await transaction.CommitAsync(cancellationToken);
                }

                Console.WriteLine($"Successfully executed recalculate_settlement_data for employeeId: {employeeId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating and recalculating settlement for employeeId: {employeeId}: {ex.Message}");
                throw new Exception($"Error updating and recalculating settlement: {ex.Message}", ex);
            }
        }

        public async Task UpdateIsPaidAsync(List<string> ids, string companyId, bool isPaid, CancellationToken cancellationToken)
        {
            var recordsToUpdate = await _dbContext.Settlement_Process_Datas
                .Where(spd => ids.Contains(spd.Id) && spd.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            foreach (var record in recordsToUpdate)
            {
                record.isPaid = isPaid;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<AllowanceVariable>> GetAllowanceVariablesAsync(string companyId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<AllowanceVariable>()
                .Where(av => av.CompanyId == companyId && !av.IsDelete)
                .Select(av => new AllowanceVariable
                {
                    Id = av.Id, // Add Id to the response
                    Name = av.Name,
                    AType = av.AType
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ValidateAllowanceComponentId(string allowanceId, string companyId)
        {
            return await _dbContext.Set<AllowanceVariable>()
                .AnyAsync(av => av.Id == allowanceId && av.CompanyId == companyId && !av.IsDelete);
        }
    }


    public class EmployeeUpdateDTO
    {
        public string EmployeeId { get; set; }
        public List<ComponentUpdateDTO> Updates { get; set; }
    }

    public class ComponentUpdateDTO
    {
        public string UniqueKey { get; set; }
        public double? Value { get; set; }
        public double? Days { get; set; }
        public string DaysKey { get; set; }
    }

    public class SpResult
    {
        public int Success { get; set; }
        public string Message { get; set; }
    }
}