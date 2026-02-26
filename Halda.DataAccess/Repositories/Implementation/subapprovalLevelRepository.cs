using Halda.Core.DTO.FilterDTO;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class subapprovalLevelRepository : BaseRepository<SubApprovalLevel, string>, IsubapprovalLevelRepository
    {
        public subapprovalLevelRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        // New repository method (assume added to SubApprovalLevelRepository)
        public async Task<List<SubApprovalLevel>> GetByEmployeesAndApprovalTypeAsync(List<string> employeeIds, string approvalType, string companyId, CancellationToken token)
        {
            return await _dbContext.Set<SubApprovalLevel>()
                .Where(s => s.ApprovalType == approvalType && s.CompanyId == companyId && employeeIds.Contains(s.EmployeeId))
                .ToListAsync(token);
        }

        public async Task<IEnumerable<SubApprovalLevelDto>> GetSubApprovalLevelsByTypeAndEmployeeId(
    string approvalType,
    string employeeId,
    string companyId,
    CancellationToken cancellationToken)
        {
            var query = _dbContext.subApprovalLevels
                .Where(sal => sal.ApprovalType == approvalType
                           && sal.EmployeeId == employeeId
                           && sal.CompanyId == companyId
                           && !sal.IsDelete)
                .OrderBy(sal => sal.LevelOrder);

            var subApprovalLevels = await query
                .Select(sal => new SubApprovalLevelDto
                {
                    ApprovalType = sal.ApprovalType,
                    ApproverId = sal.ApproverId,
                    EmployeeId = sal.EmployeeId,
                    LevelOrder = sal.LevelOrder,
                    ApprovalStepName = sal.ApprovalStepName,
                    CompanyId = sal.CompanyId
                })
                .ToListAsync(cancellationToken);

            return subApprovalLevels;
        }

        public class MaxLevelOrderDto
        {
            public string ApprovalType { get; set; }
            public string AssociatedType { get; set; }
            public string AssociatedId { get; set; }
            public string EmployeeId { get; set; }
            public int MaxLevelOrder { get; set; }
        }

        // New class to represent the query result
        public class ApprovalQueryResult
        {
            public SubApprovalLevel SubApproval { get; set; }
            public Employee Employee { get; set; }
            public Department EmployeeDepartment { get; set; }
            public Designation EmployeeDesignation { get; set; }
            public Employee Approver { get; set; }
            public Department ApproverDepartment { get; set; }
            public Designation ApproverDesignation { get; set; }
        }

        public async Task<List<SubApprovalLevelViewDto>> GetSubApprovalLevelListAsync(
            string searchTerm,
            string companyId,
            string approvalType,
            string associatedType,
            CancellationToken token,
            int page = 1,
            int size = 5,
            Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Input validation
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));
            if (page < 1)
                throw new ArgumentException("Page number must be greater than or equal to 1.", nameof(page));
            if (size < 1)
                throw new ArgumentException("Page size must be greater than or equal to 1.", nameof(size));

            // Build base query and compute maxLevelOrders if needed
            var (baseQuery, maxLevelOrders) = await BuildBaseQueryAsync(companyId, approvalType, associatedType, searchTerm, filters, token);

            // Apply paging and projection
            var result = await baseQuery
                .OrderByDescending(x => x.SubApproval.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new
                {
                    x.SubApproval.Id,
                    x.SubApproval.ApprovalType,
                    x.SubApproval.AssociatedType,
                    x.SubApproval.AssociatedId,
                    x.SubApproval.EmployeeId,
                    x.SubApproval.ApproverId,
                    x.SubApproval.CompanyId,
                    x.SubApproval.ApprovalStepName,
                    x.SubApproval.IsDelete,
                    x.SubApproval.LevelOrder,
                    EmployeeCode = x.Employee != null ? x.Employee.EmployeeCode : null,
                    FirstName = x.Employee != null ? x.Employee.FirstName : null,
                    LastName = x.Employee != null ? x.Employee.LastName : null,
                    EmployeeDepartment = x.EmployeeDepartment != null ? x.EmployeeDepartment.DeptName : null,
                    EmployeeDesignation = x.EmployeeDesignation != null ? x.EmployeeDesignation.DesigName : null,
                    EmployeePhotoPath = x.Employee != null ? x.Employee.PhotoPath : null,
                    ApproverEmployeeCode = x.Approver != null ? x.Approver.EmployeeCode : null,
                    ApproverFirstName = x.Approver != null ? x.Approver.FirstName : null,
                    ApproverLastName = x.Approver != null ? x.Approver.LastName : null,
                    ApproverDepartment = x.ApproverDepartment != null ? x.ApproverDepartment.DeptName : null,
                    ApproverDesignation = x.ApproverDesignation != null ? x.ApproverDesignation.DesigName : null,
                    ApproverPhotoPath = x.Approver != null ? x.Approver.PhotoPath : null
                })
                .ToListAsync(token);

            // Map to DTOs with LevelOrderText
            var approvalLevelList = result.Select(x =>
            {
                string levelOrderText = x.LevelOrder > 0 ? x.LevelOrder switch
                {
                    1 => "First Level",
                    2 => "Second Level",
                    3 => "Third Level",
                    4 => "Fourth Level",
                    5 => "Fifth Level",
                    _ => $"{x.LevelOrder}th Level"
                } : "Invalid Level";

                if (maxLevelOrders != null)
                {
                    var maxLevel = maxLevelOrders
                        .FirstOrDefault(m =>
                            (m.ApprovalType ?? "") == (x.ApprovalType ?? "") &&
                            (m.AssociatedType ?? "") == (x.AssociatedType ?? "") &&
                            (m.AssociatedId ?? "") == (x.AssociatedId ?? "") &&
                            (m.EmployeeId ?? "") == (x.EmployeeId ?? ""))?.MaxLevelOrder;

                    if (maxLevel != null && x.LevelOrder == maxLevel)
                    {
                        levelOrderText = "Final Approval Level";
                    }
                }

                return new SubApprovalLevelViewDto
                {
                    Id = x.Id,
                    ApprovalType = x.ApprovalType ?? "",
                    AssociatedType = x.AssociatedType ?? "",
                    AssociatedId = x.AssociatedId ?? "",
                    EmployeeId = x.EmployeeId ?? "",
                    ApproverId = x.ApproverId ?? "",
                    CompanyId = x.CompanyId ?? "",
                    ApprovalStepName = x.ApprovalStepName ?? "",
                    IsDelete = x.IsDelete,
                    LevelOrder = x.LevelOrder,
                    LevelOrderText = levelOrderText ?? "",
                    EmployeeCode = x.EmployeeCode ?? "",
                    FirstName = x.FirstName ?? "",
                    LastName = x.LastName ?? "",
                    EmployeeDepartment = x.EmployeeDepartment ?? "",
                    EmployeeDesignation = x.EmployeeDesignation ?? "",
                    EmployeePhotoPath = x.EmployeePhotoPath ?? "",
                    ApproverEmployeeCode = x.ApproverEmployeeCode ?? "",
                    ApproverFirstName = x.ApproverFirstName ?? "",
                    ApproverLastName = x.ApproverLastName ?? "",
                    ApproverDepartment = x.ApproverDepartment ?? "",
                    ApproverDesignation = x.ApproverDesignation ?? "",
                    ApproverPhotoPath = x.ApproverPhotoPath ?? ""
                };
            }).ToList();

            return approvalLevelList;
        }

        public async Task<int> GetTotalRecordCountAsync(
            string searchTerm,
            string companyId,
            string approvalType,
            string associatedType,
            CancellationToken token,
            Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Input validation
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            // Build base query and compute maxLevelOrders if needed
            var (baseQuery, _) = await BuildBaseQueryAsync(companyId, approvalType, associatedType, searchTerm, filters, token);

            return await baseQuery.CountAsync(token);
        }

        private async Task<(IQueryable<ApprovalQueryResult> baseQuery, List<MaxLevelOrderDto> maxLevelOrders)> BuildBaseQueryAsync(
            string companyId,
            string approvalType,
            string associatedType,
            string searchTerm,
            Dictionary<string, FilterDTO.FilterField> filters,
            CancellationToken token)
        {
            // Base query with joins
            var baseQuery = from sub in _dbContext.subApprovalLevels
                            where sub.CompanyId == companyId && !sub.IsDelete
                            && (string.IsNullOrEmpty(approvalType) || sub.ApprovalType == approvalType)
                            && (string.IsNullOrEmpty(associatedType) || sub.AssociatedType == associatedType)
                            join emp in _dbContext.Employees on sub.EmployeeId equals emp.Id into empGroup
                            from employee in empGroup.DefaultIfEmpty()
                            join empDept in _dbContext.Departments on employee.DepartmentId equals empDept.Id into empDeptGroup
                            from employeeDepartment in empDeptGroup.DefaultIfEmpty()
                            join empDesig in _dbContext.Designations on employee.DesignationId equals empDesig.Id into empDesigGroup
                            from employeeDesignation in empDesigGroup.DefaultIfEmpty()
                            join appr in _dbContext.Employees on sub.ApproverId equals appr.Id into apprGroup
                            from approver in apprGroup.DefaultIfEmpty()
                            join apprDept in _dbContext.Departments on approver.DepartmentId equals apprDept.Id into apprDeptGroup
                            from approverDepartment in apprDeptGroup.DefaultIfEmpty()
                            join apprDesig in _dbContext.Designations on approver.DesignationId equals apprDesig.Id into apprDesigGroup
                            from approverDesignation in apprDesigGroup.DefaultIfEmpty()
                            select new ApprovalQueryResult
                            {
                                SubApproval = sub,
                                Employee = employee,
                                EmployeeDepartment = employeeDepartment,
                                EmployeeDesignation = employeeDesignation,
                                Approver = approver,
                                ApproverDepartment = approverDepartment,
                                ApproverDesignation = approverDesignation
                            };

            // Search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                baseQuery = baseQuery.Where(x =>
                    (x.Employee != null &&
                     ((x.Employee.FirstName ?? "").ToLower().Contains(searchTerm) ||
                      (x.Employee.LastName ?? "").ToLower().Contains(searchTerm) ||
                      ((x.Employee.FirstName + " " + x.Employee.LastName).ToLower().Contains(searchTerm)))) ||
                    (x.Approver != null &&
                     ((x.Approver.FirstName ?? "").ToLower().Contains(searchTerm) ||
                      (x.Approver.LastName ?? "").ToLower().Contains(searchTerm) ||
                      ((x.Approver.FirstName + " " + x.Approver.LastName).ToLower().Contains(searchTerm))))
                );
            }

            // Always compute maxLevelOrders to ensure availability for mapping and filtering
            var maxLevelOrders = await baseQuery
                .GroupBy(x => new
                {
                    ApprovalType = x.SubApproval.ApprovalType ?? "",
                    AssociatedType = x.SubApproval.AssociatedType ?? "",
                    AssociatedId = x.SubApproval.AssociatedId ?? "",
                    EmployeeId = x.SubApproval.EmployeeId ?? ""
                })
                .Select(g => new MaxLevelOrderDto
                {
                    ApprovalType = g.Key.ApprovalType,
                    AssociatedType = g.Key.AssociatedType,
                    AssociatedId = g.Key.AssociatedId,
                    EmployeeId = g.Key.EmployeeId,
                    MaxLevelOrder = g.Max(x => x.SubApproval.LevelOrder)
                })
                .ToListAsync(token);

            // Level text mapping
            var levelTextMap = new Dictionary<string, int>
    {
        { "first level", 1 },
        { "second level", 2 },
        { "third level", 3 },
        { "fourth level", 4 },
        { "fifth level", 5 }
    };

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    bool containsNAValue = values.Any(v => v == "N/A");

                    switch (field)
                    {
                        case "approvaltype":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.SubApproval.ApprovalType == null ||
                                        nonNAValues.Any(v => x.SubApproval.ApprovalType != null &&
                                            x.SubApproval.ApprovalType.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.SubApproval.ApprovalType == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.SubApproval.ApprovalType != null &&
                                    values.Any(v => x.SubApproval.ApprovalType.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "associatedtype":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.SubApproval.AssociatedType == null ||
                                        nonNAValues.Any(v => x.SubApproval.AssociatedType != null &&
                                            x.SubApproval.AssociatedType.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.SubApproval.AssociatedType == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.SubApproval.AssociatedType != null &&
                                    values.Any(v => x.SubApproval.AssociatedType.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "associatedid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.SubApproval.AssociatedId == null ||
                                        nonNAValues.Any(v => x.SubApproval.AssociatedId != null &&
                                            x.SubApproval.AssociatedId.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.SubApproval.AssociatedId == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.SubApproval.AssociatedId != null &&
                                    values.Any(v => x.SubApproval.AssociatedId.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "employeecode":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.Employee == null || x.Employee.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.Employee.EmployeeCode != null &&
                                            x.Employee.EmployeeCode.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.Employee == null || x.Employee.EmployeeCode == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.Employee != null && x.Employee.EmployeeCode != null &&
                                    values.Any(v => x.Employee.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "approveremployeecode":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.Approver == null || x.Approver.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.Approver.EmployeeCode != null &&
                                            x.Approver.EmployeeCode.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.Approver == null || x.Approver.EmployeeCode == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.Approver != null && x.Approver.EmployeeCode != null &&
                                    values.Any(v => x.Approver.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "employeeinfo":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => (x.Employee == null ||
                                        x.Employee.FirstName == null || x.Employee.LastName == null) ||
                                        nonNAValues.Any(v => (x.Employee.FirstName + " " + x.Employee.LastName).ToLower().Contains(v.ToLower()) ||
                                            x.Employee.FirstName.ToLower().Contains(v.ToLower()) ||
                                            x.Employee.LastName.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.Employee == null ||
                                        x.Employee.FirstName == null || x.Employee.LastName == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.Employee != null &&
                                    values.Any(v => (x.Employee.FirstName + " " + x.Employee.LastName).ToLower().Contains(v.ToLower()) ||
                                        x.Employee.FirstName.ToLower().Contains(v.ToLower()) ||
                                        x.Employee.LastName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "approverinfo":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => (x.Approver == null ||
                                        x.Approver.FirstName == null || x.Approver.LastName == null) ||
                                        nonNAValues.Any(v => (x.Approver.FirstName + " " + x.Approver.LastName).ToLower().Contains(v.ToLower()) ||
                                            x.Approver.FirstName.ToLower().Contains(v.ToLower()) ||
                                            x.Approver.LastName.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.Approver == null ||
                                        x.Approver.FirstName == null || x.Approver.LastName == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.Approver != null &&
                                    values.Any(v => (x.Approver.FirstName + " " + x.Approver.LastName).ToLower().Contains(v.ToLower()) ||
                                        x.Approver.FirstName.ToLower().Contains(v.ToLower()) ||
                                        x.Approver.LastName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "employeedepartment":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.EmployeeDepartment == null || x.EmployeeDepartment.DeptName == null ||
                                        nonNAValues.Any(v => x.EmployeeDepartment != null && x.EmployeeDepartment.DeptName != null &&
                                            x.EmployeeDepartment.DeptName.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.EmployeeDepartment == null || x.EmployeeDepartment.DeptName == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.EmployeeDepartment != null && x.EmployeeDepartment.DeptName != null &&
                                    values.Any(v => x.EmployeeDepartment.DeptName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "employeedesignation":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.EmployeeDesignation == null || x.EmployeeDesignation.DesigName == null ||
                                        nonNAValues.Any(v => x.EmployeeDesignation != null && x.EmployeeDesignation.DesigName != null &&
                                            x.EmployeeDesignation.DesigName.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.EmployeeDesignation == null || x.EmployeeDesignation.DesigName == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.EmployeeDesignation != null && x.EmployeeDesignation.DesigName != null &&
                                    values.Any(v => x.EmployeeDesignation.DesigName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "approverdepartment":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.ApproverDepartment == null || x.ApproverDepartment.DeptName == null ||
                                        nonNAValues.Any(v => x.ApproverDepartment != null && x.ApproverDepartment.DeptName != null &&
                                            x.ApproverDepartment.DeptName.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.ApproverDepartment == null || x.ApproverDepartment.DeptName == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.ApproverDepartment != null && x.ApproverDepartment.DeptName != null &&
                                    values.Any(v => x.ApproverDepartment.DeptName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "approverdesignation":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.ApproverDesignation == null || x.ApproverDesignation.DesigName == null ||
                                        nonNAValues.Any(v => x.ApproverDesignation != null && x.ApproverDesignation.DesigName != null &&
                                            x.ApproverDesignation.DesigName.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.ApproverDesignation == null || x.ApproverDesignation.DesigName == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.ApproverDesignation != null && x.ApproverDesignation.DesigName != null &&
                                    values.Any(v => x.ApproverDesignation.DesigName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "approvalstepname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                baseQuery = nonNAValues.Any()
                                    ? baseQuery.Where(x => x.SubApproval.ApprovalStepName == null ||
                                        nonNAValues.Any(v => x.SubApproval.ApprovalStepName != null &&
                                            x.SubApproval.ApprovalStepName.ToLower().Contains(v.ToLower())))
                                    : baseQuery.Where(x => x.SubApproval.ApprovalStepName == null);
                            }
                            else
                            {
                                baseQuery = baseQuery.Where(x => x.SubApproval.ApprovalStepName != null &&
                                    values.Any(v => x.SubApproval.ApprovalStepName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "levelorder":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A" && int.TryParse(v, out _)).Select(v => int.Parse(v)).ToList();
                                if (nonNAValues.Any())
                                {
                                    baseQuery = baseQuery.Where(x => nonNAValues.Contains(x.SubApproval.LevelOrder));
                                }
                            }
                            else
                            {
                                var parsedValues = values.Where(v => int.TryParse(v, out _)).Select(v => int.Parse(v)).ToList();
                                if (parsedValues.Any())
                                {
                                    baseQuery = baseQuery.Where(x => parsedValues.Contains(x.SubApproval.LevelOrder));
                                }
                            }
                            break;

                        case "levelordertext":
                            var levelOrders = new List<int>();
                            bool includeFinalApproval = values.Any(v => v.ToLower().Trim().Contains("final approval level"));
                            bool includeNullValues = values.Any(v => v == "N/A");

                            foreach (var v in values.Where(v => v != "N/A" && !v.ToLower().Trim().Contains("final approval level")))
                            {
                                var val = v.ToLower().Trim();
                                if (levelTextMap.TryGetValue(val, out int level))
                                {
                                    levelOrders.Add(level);
                                }
                                else if (val.EndsWith("th level") && int.TryParse(val.Replace("th level", "").Trim(), out level))
                                {
                                    levelOrders.Add(level);
                                }
                            }

                            if (levelOrders.Any() || includeFinalApproval || includeNullValues)
                            {
                                if (includeFinalApproval)
                                {
                                    // Create a subquery to find records that match the final approval level condition
                                    var finalApprovalSubquery = from sub in _dbContext.subApprovalLevels
                                                                where sub.CompanyId == companyId && !sub.IsDelete
                                                                group sub by new
                                                                {
                                                                    ApprovalType = sub.ApprovalType ?? "",
                                                                    AssociatedType = sub.AssociatedType ?? "",
                                                                    AssociatedId = sub.AssociatedId ?? "",
                                                                    EmployeeId = sub.EmployeeId ?? ""
                                                                } into g
                                                                select new
                                                                {
                                                                    g.Key.ApprovalType,
                                                                    g.Key.AssociatedType,
                                                                    g.Key.AssociatedId,
                                                                    g.Key.EmployeeId,
                                                                    MaxLevel = g.Max(x => x.LevelOrder)
                                                                };

                                    baseQuery = baseQuery.Where(x =>
                                        (levelOrders.Any() && levelOrders.Contains(x.SubApproval.LevelOrder)) ||
                                        (finalApprovalSubquery.Any(f =>
                                            (f.ApprovalType ?? "") == (x.SubApproval.ApprovalType ?? "") &&
                                            (f.AssociatedType ?? "") == (x.SubApproval.AssociatedType ?? "") &&
                                            (f.AssociatedId ?? "") == (x.SubApproval.AssociatedId ?? "") &&
                                            (f.EmployeeId ?? "") == (x.SubApproval.EmployeeId ?? "") &&
                                            f.MaxLevel == x.SubApproval.LevelOrder)) ||
                                        (includeNullValues && x.SubApproval.LevelOrder == 0));
                                }
                                else
                                {
                                    baseQuery = baseQuery.Where(x =>
                                        (levelOrders.Any() && levelOrders.Contains(x.SubApproval.LevelOrder)) ||
                                        (includeNullValues && x.SubApproval.LevelOrder == 0));
                                }
                            }
                            break;
                    }
                }
            }

            return (baseQuery, maxLevelOrders);
        }

        public async Task<List<SubApprovalLevel>> GetByApprovalTypeAsync(string approvalType, string companyId, CancellationToken token)
        {
            return await _dbContext.subApprovalLevels
                .Where(x => x.ApprovalType == approvalType && x.CompanyId == companyId)
                .ToListAsync(token);
        }

        public async Task<List<SubApprovalLevel>> GetByApprovalTypeAndAssociationAsync(
    string approvalType,
    string associatedType,
    string associatedId,
    string companyId,
    CancellationToken token)
        {
            return await _dbContext.subApprovalLevels
                .Where(s => s.ApprovalType == approvalType
                         && s.AssociatedType == associatedType
                         && s.AssociatedId == associatedId
                         && s.CompanyId == companyId)
                .ToListAsync(token);
        }


        public async Task<EmployeeSubApprovalLevelResponseDto> GetSubApprovalLevelsWithEmployeeInfoAsync(
        string employeeId,
        string approvalType,
        string associatedType,
        string associatedId,
        CancellationToken token)
        {
            // Fetch SubApprovalLevels for the employee
            var subLevelsQuery = _dbContext.subApprovalLevels
                .Where(s => s.ApprovalType == approvalType &&
                            s.AssociatedType == associatedType &&
                            s.EmployeeId == employeeId);

            if (!string.IsNullOrEmpty(associatedId))
                subLevelsQuery = subLevelsQuery.Where(s => s.AssociatedId == associatedId);

            var subLevels = await subLevelsQuery.OrderBy(s => s.LevelOrder).ToListAsync(token);

            // Fetch employee info
            var employee = await _dbContext.Set<Employee>()
                .Where(e => e.Id == employeeId)
                .Select(e => new { e.FirstName, e.LastName })
                .FirstOrDefaultAsync(token);

            var dto = new EmployeeSubApprovalLevelResponseDto
            {
                EmployeeId = employeeId,
                EmployeeFullName = employee != null ? employee.FirstName + " " + employee.LastName : "",
                ApprovalType = approvalType,
                AssociatedType = associatedType,
                AssociatedId = associatedId,
                Approvers = new List<EmployeeSubApprovalLevelApproverDto>()
            };

            // Fetch approvers info
            foreach (var s in subLevels)
            {
                var approver = await _dbContext.Set<Employee>()
                    .Where(e => e.Id == s.ApproverId)
                    .Select(e => new { e.FirstName, e.LastName })
                    .FirstOrDefaultAsync(token);

                dto.Approvers.Add(new EmployeeSubApprovalLevelApproverDto
                {
                    ApproverId = s.ApproverId ?? "",
                    LevelOrder = s.LevelOrder,
                    ApprovalStepName = s.ApprovalStepName ?? "",
                    ApproverFullName = approver != null ? approver.FirstName + " " + approver.LastName : ""
                });
            }

            return dto;
        }


        public async Task<IEnumerable<SubApprovalLevel>> GetByEmployeeAndApprovalTypeAsync(
    string employeeId,
    string approvalType,
    string companyId,
    CancellationToken token)
        {
            return await _dbContext.subApprovalLevels
                .Where(s => s.EmployeeId == employeeId &&
                            s.ApprovalType == approvalType &&
                            s.CompanyId == companyId)
                .ToListAsync(token);
        }



        public async Task AddOrUpdateApprovalLevelsAsync(
             List<SubApprovalLevelList> approvalLevelDtos,
             string userId,
             string companyId,
             CancellationToken token)
        {
            if (approvalLevelDtos == null || !approvalLevelDtos.Any())
            {
                throw new ArgumentException("Approval level list cannot be null or empty.");
            }

            // Fetch all employees in one query
            var allCodes = approvalLevelDtos
                .SelectMany(dto => new[] { dto.EmployeeCode, dto.ApproverEmployeeCode })
                .Distinct()
                .ToList();

            var employees = await _dbContext.Set<Employee>()
                .Where(e => allCodes.Contains(e.EmployeeCode) && e.CompanyId == companyId)
                .ToDictionaryAsync(e => e.EmployeeCode, e => e, StringComparer.OrdinalIgnoreCase, token);

            // Group DTOs by EmployeeCode + ApprovalType
            var groupedDtos = approvalLevelDtos
                .GroupBy(dto => new { dto.EmployeeCode, dto.ApprovalType })
                .ToList();

            foreach (var group in groupedDtos)
            {
                var employeeCode = group.Key.EmployeeCode;
                var approvalType = group.Key.ApprovalType;

                if (!employees.TryGetValue(employeeCode, out var employee))
                {
                    throw new InvalidOperationException($"Employee with code {employeeCode} not found.");
                }
                var employeeId = employee.Id;

                // Existing DB approvals for this employee + type
                var existingApprovals = await _dbContext.Set<SubApprovalLevel>()
                    .Where(a => a.EmployeeId == employeeId
                             && a.ApprovalType == approvalType
                             && a.CompanyId == companyId
                             && a.AssociatedType == "Employee")
                    .ToListAsync(token);

                var dbLevelOrders = existingApprovals.Select(a => a.LevelOrder).ToHashSet();
                var sheetLevelOrders = group.Select(dto => dto.LevelOrder).ToHashSet();

                // ✅ Validate sequential levels
                var combinedLevels = dbLevelOrders.Union(sheetLevelOrders).ToList();
                combinedLevels.Sort();

                for (int i = 0; i < combinedLevels.Count; i++)
                {
                    if (combinedLevels[i] != i + 1) // must start from 1 and no gaps
                    {
                        throw new InvalidOperationException(
                            $"Invalid level sequence for Employee {employeeCode}, ApprovalType {approvalType}. " +
                            $"Missing level {i + 1} before level {combinedLevels[i]}.");
                    }
                }

                // Process saving/updating
                foreach (var dto in group)
                {
                    if (!employees.TryGetValue(dto.ApproverEmployeeCode, out var approver))
                    {
                        throw new InvalidOperationException($"Approver with code {dto.ApproverEmployeeCode} not found.");
                    }
                    var approverId = approver.Id;

                    var existingRecord = existingApprovals
                        .FirstOrDefault(a => a.LevelOrder == dto.LevelOrder);

                    var approvalLevel = new SubApprovalLevel
                    {
                        Id = existingRecord?.Id ?? Guid.NewGuid().ToString(),
                        ApprovalType = dto.ApprovalType,
                        ApproverId = approverId,
                        EmployeeId = employeeId,
                        LevelOrder = dto.LevelOrder,
                        AssociatedType = dto.AssociatedType ?? "Employee",
                        ApprovalStepName = dto.ApprovalStepName ?? $"Step {dto.LevelOrder}",
                        AssociatedId = employeeId,
                        CompanyId = companyId,
                    };

                    if (existingRecord != null)
                    {
                        await EditAsync(approvalLevel);
                    }
                    else
                    {
                        await AddAsync(approvalLevel);
                    }
                }
            }

            // Commit changes
            await SaveAsync();
        }


    }
}
