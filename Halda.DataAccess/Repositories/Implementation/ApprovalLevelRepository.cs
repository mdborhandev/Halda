using Halda.Core.DTO;
using Halda.Core.Enums;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ApprovalLevelRepository : BaseRepository<ApprovalLevel, string>, IApprovalLevelRepository
    {
        public ApprovalLevelRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<ApprovalLevelDto>> GetApprovalLevelsByTypeAndCompanyId(string approvalType, string companyId, CancellationToken token)
        {
            return await _dbContext.approvalLevels
                .Where(al => al.ApprovalType == approvalType && al.CompanyId == companyId)
                .Select(al => new ApprovalLevelDto
                {
                    ApprovalType = al.ApprovalType,
                    ApproverId = al.ApproverId,
                    AssociatedType = al.AssociatedType,
                    AssociatedId = al.AssociatedId,
                    LevelOrder = al.LevelOrder,
                })
                .ToListAsync(token);
        }

        public async Task<List<GETApprovalLevelDTO>> GetApprovalLevelListAsync(
     string searchTerm,
     string companyId,
     string associatedType,
     CancellationToken token,
     int page = 1,
     int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.approvalLevels.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Description.ToLower().Contains(searchTerm) ||
                    x.ApprovalType.ToLower().Contains(searchTerm) ||
                    x.AssociatedId.ToLower().Contains(searchTerm) ||
                    x.AssociatedName.ToLower().Contains(searchTerm) ||
                    x.AssociatedType.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(associatedType))
            {
                query = query.Where(x => x.ApprovalType == associatedType);
            }

            query = query.Where(x => x.CompanyId == companyId);

            // Fetch the approval levels with pagination
            var approvalLevels = await query
                .OrderBy(x => x.LevelOrder)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new
                {
                    x.Id,
                    x.LevelOrder,
                    x.Description,
                    ApproverName = x.Approver != null ? x.Approver.FirstName + " " + x.Approver.LastName : null,
                    x.ApprovalType,
                    x.AssociatedId,
                    x.AssociatedType,
                    x.AssociatedName,
                    x.ApprovalStepName
                })
                .ToListAsync(token);

            // Fetch the maximum LevelOrder for each ApprovalType, AssociatedType, and AssociatedId combination
            var maxLevelOrders = await query
                .GroupBy(x => new { x.ApprovalType, x.AssociatedType, x.AssociatedId })
                .Select(g => new
                {
                    g.Key.ApprovalType,
                    g.Key.AssociatedType,
                    g.Key.AssociatedId,
                    MaxLevelOrder = g.Max(x => x.LevelOrder)
                })
                .ToListAsync(token);

            // Map to DTO and assign LevelOrderText
            var approvalLevelList = approvalLevels.Select(x =>
            {
                var maxLevel = maxLevelOrders
                    .FirstOrDefault(m =>
                        m.ApprovalType == x.ApprovalType &&
                        m.AssociatedType == x.AssociatedType &&
                        m.AssociatedId == x.AssociatedId)?.MaxLevelOrder;

                string levelOrderText;
                if (x.LevelOrder == maxLevel)
                {
                    levelOrderText = "Final Approval Level";
                }
                else
                {
                    levelOrderText = x.LevelOrder switch
                    {
                        1 => "First Level",
                        2 => "Second Level",
                        3 => "Third Level",
                        4 => "Fourth Level",
                        5 => "Fifth Level",
                        _ => $"{x.LevelOrder}th Level" // Fallback for higher numbers
                    };
                }

                return new GETApprovalLevelDTO
                {
                    Id = x.Id,
                    LevelOrder = x.LevelOrder,
                    LevelOrderText = levelOrderText,
                    Description = x.Description,
                    ApproverName = x.ApproverName,
                    ApprovalType = x.ApprovalType,
                    AssociatedId = x.AssociatedId,
                    AssociatedType = x.AssociatedType,
                    AssociatedName = x.AssociatedName,
                    ApprovalStepName = x.ApprovalStepName
                };
            }).ToList();

            return approvalLevelList;
        }
        public async Task<int> GetTotalApprovalLevelCountAsync(
            string searchTerm,
            string companyId,
            string associatedType,
            CancellationToken token)
        {

            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.approvalLevels.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.Description.ToLower().Contains(searchTerm) ||
                    x.ApprovalType.ToLower().Contains(searchTerm) ||
                    x.AssociatedId.ToLower().Contains(searchTerm) ||
                    x.AssociatedType.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(associatedType))
            {
                query = query.Where(x => x.ApprovalType == associatedType);
            }

            query = query.Where(x => x.CompanyId == companyId);

            return await query.CountAsync(token);
        }


        public async Task<bool> IsApproverInApprovalLevelAsync(string approverId, string approvalType, CancellationToken token)
        {
            if (string.IsNullOrEmpty(approverId) || string.IsNullOrEmpty(approvalType))
            {
                return false;
            }

            return await _dbContext.Set<ApprovalLevel>()
                .AnyAsync(al => al.ApproverId == approverId && al.ApprovalType == approvalType, token);
        }

        public async Task<int?> GetApprovalLevelOrderAsync(string approverId, string approvalType, string associatedId, CancellationToken token)
        {
            return await _dbContext.Set<ApprovalLevel>()
                .Where(al => al.ApproverId == approverId
                             && al.ApprovalType == approvalType
                             && (string.IsNullOrEmpty(associatedId) || al.AssociatedId == associatedId))
                .Select(al => (int?)al.LevelOrder)
                .FirstOrDefaultAsync(token);
        }

        public async Task<bool> IsPreviousLevelCompletedAsync(
            string tblValueId,
            int currentLevelOrder,
            string approvalType,
            string approverId,
            string companyId,
            string? associatedId,
            CancellationToken token)
        {
            // Validate input parameters
            if (string.IsNullOrWhiteSpace(tblValueId) ||
                string.IsNullOrWhiteSpace(approvalType) ||
                string.IsNullOrWhiteSpace(companyId))
            {
                throw new ArgumentException("Input parameters (tblValueId, approvalType, companyId) cannot be null or empty.");
            }

            // If current level is the first one, no need to check previous levels
            if (currentLevelOrder <= 1)
            {
                return true;
            }

            // Step 1: Get previous approval levels for this approvalType, company, and optional associatedId
            var query = _dbContext.Set<ApprovalLevel>()
                .Where(al => al.ApprovalType == approvalType &&
                             al.CompanyId == companyId &&
                             !al.IsDelete &&
                             al.LevelOrder < currentLevelOrder);

            // Apply associatedId filter if provided
            if (!string.IsNullOrWhiteSpace(associatedId))
            {
                query = query.Where(al => al.AssociatedId == associatedId);
            }

            var previousLevels = await query
                .OrderBy(al => al.LevelOrder)
                .Select(al => al.ApproverId)
                .ToListAsync(token);

            // If no previous levels exist, consider it completed
            if (!previousLevels.Any())
            {
                return true;
            }

            // Step 2: Get approval data for this tblValueId, approvalType, company, and previous approvers
            var approvalDatas = await _dbContext.Set<ApprovalData>()
                .Where(ad => ad.tblvalueid == tblValueId &&
                             ad.ApprovalType == approvalType &&
                             ad.CompanyId == companyId &&
                             !ad.IsDelete &&
                             previousLevels.Contains(ad.ApprovaerID))
                .ToListAsync(token);

            // Step 3: Check that each previous level has been completed
            foreach (var previousApproverId in previousLevels)
            {
                token.ThrowIfCancellationRequested();

                var approverApproval = approvalDatas.FirstOrDefault(ad =>
                    string.Equals(ad.ApprovaerID, previousApproverId, StringComparison.OrdinalIgnoreCase));

                // If no approval data found or status is not completed, return false
                if (approverApproval == null || approverApproval.Status != Status.Completed)
                {
                    return false;
                }
            }

            return true; // All previous levels have been completed
        }



        public async Task<ApprovalLevel?> GetNextApproverDataAsync(string approverid, string type)
        {
            var current = await _dbContext.approvalLevels
                .Where(a => a.ApprovalType == type
                            && a.ApproverId == approverid)
                .Select(a => new { a.AssociatedId, a.LevelOrder, a.AssociatedType })
                .FirstOrDefaultAsync();

            if (current == null)
                return null;

            return await _dbContext.approvalLevels
                .Where(a => a.ApprovalType == type
                            && a.AssociatedId == current.AssociatedId
                            && a.LevelOrder == current.LevelOrder + 1 && a.AssociatedType == current.AssociatedType)
                .FirstOrDefaultAsync();
        }


        //public async Task<ApprovalLevel?> GetFirstApproverDataAsync(string type,  string companyId)
        //{
        //    var nextApprover = await _dbContext.approvalLevels
        //        .Where(a => a.ApprovalType == type && a.CompanyId == companyId && a.LevelOrder==1)
        //        .FirstOrDefaultAsync();

        //    return nextApprover;
        //}

        public async Task<ApprovalLevel?> GetFirstApproverDataAsync(string type, string companyId, string requestedEmployeeid)
        {
            var nextApprovers = await _dbContext.approvalLevels
            .Where(a => a.ApprovalType == type && a.CompanyId == companyId && a.LevelOrder == 1)
            .ToListAsync();

            var requestedEmployee = await _dbContext.Employees
          .FirstOrDefaultAsync(e => e.Id == requestedEmployeeid);

            foreach (var approver in nextApprovers)
            {
                var assciationtype = approver.AssociatedType;
                if (assciationtype == "All")
                {
                    return approver;
                }
                else if (assciationtype == "Department")
                {
                    if (requestedEmployee.DepartmentId == approver.AssociatedId)
                    {
                        return approver;
                    }
                }
                else if (assciationtype == "Section")
                {
                    if (requestedEmployee.SectionId == approver.AssociatedId)
                    {
                        return approver;
                    }
                }
                else if (assciationtype == "Designation")
                {
                    if (requestedEmployee.DesignationId == approver.AssociatedId)
                    {
                        return approver;
                    }
                }
                else if (assciationtype == "Line")
                {
                    if (requestedEmployee.LineId == approver.AssociatedId)
                    {
                        return approver;
                    }
                }
                else if (assciationtype == "Unit")
                {
                    if (requestedEmployee.UnitId == approver.AssociatedId)
                    {
                        return approver;
                    }
                }
                else if (assciationtype == "Floor")
                {
                    if (requestedEmployee.FloorId == approver.AssociatedId)
                    {
                        return approver;
                    }
                }
                else
                {
                    continue;
                }

            }

            return await _dbContext.approvalLevels
     .Where(a => a.ApprovalType == type && a.CompanyId == companyId && a.LevelOrder == 1)
     .FirstOrDefaultAsync();

        }

        public async Task<List<SelectListdto>> GetAllApprovalTypes(string searchTerm, string approverId, CancellationToken token)
        {
            var query = _dbContext.approvalDatas.AsQueryable();

            // Filter by ApproverId
            query = query.Where(x => x.ApprovaerID == approverId);

            // Ensure ApprovalType is not null
            query = query.Where(x => x.ApprovalType != null);

            // ✅ Only take records with Status = 5
            query = query.Where(x => x.Status == Status.Pending); // if Status is an enum
                                                                  // query = query.Where(x => (int)x.Status == 5);    // if Status is stored as int

            // Check if searchTerm is null or empty, if so load all distinct ApprovalTypes
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.ApprovalType.ToLower().Contains(lowerCaseSearchTerm));
            }

            // Group by ApprovalType to get distinct values and select the first Id for each
            var result = await query
                .GroupBy(d => d.ApprovalType)
                .Select(g => new SelectListdto
                {
                    Id = g.First().Id, // Use the Id from the first record in the group
                    Text = g.Key       // ApprovalType as the key
                })
                .OrderBy(d => d.Text)
                .ToListAsync(token);

            return result;
        }


        public async Task<List<SelectListdto>> GetAllAssociatedTypesByApprovalType(string searchTerm, string approverId, string approvalType, CancellationToken token)
        {
            var query = _dbContext.approvalLevels.AsQueryable();

            // Filter by ApproverId and ApprovalType
            query = query.Where(x => x.ApproverId == approverId && x.ApprovalType == approvalType);

            // Handle null AssociatedType values
            query = query.Where(x => x.AssociatedType != null && x.Id != null);

            // Check if searchTerm is null or empty, if so load the first 10 distinct AssociatedTypes
            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.AssociatedType.ToLower().Contains(lowerCaseSearchTerm));
            }

            // Group by AssociatedType to get distinct values and select the first AssociatedId for each
            var result = await query
                .GroupBy(d => d.AssociatedType)
                .Select(g => new SelectListdto
                {
                    Id = g.First().Id, // Use AssociatedId as the Id
                    Text = g.Key // AssociatedType as the key
                })
                .OrderBy(d => d.Text)
                .ToListAsync(token);

            return result;
        }

        public async Task<List<SelectListdto>> GetAllAssociatedNamesByApprovalAndAssociatedType(string searchTerm, string approverId, string approvalType, string associatedType, CancellationToken token)
        {
            var query = _dbContext.approvalLevels.AsQueryable();

            // Filter by ApproverId, ApprovalType, and AssociatedType
            query = query.Where(x => x.ApproverId == approverId && x.ApprovalType == approvalType && x.AssociatedType == associatedType);

            // Handle null AssociatedName and AssociatedId values
            query = query.Where(x => x.AssociatedName != null && x.AssociatedId != null);

            // Check if searchTerm is null or empty, if so load the first 10 distinct AssociatedNames
            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(d => d.AssociatedName.ToLower().Contains(lowerCaseSearchTerm));
            }

            // Group by AssociatedName to get distinct values and select the first AssociatedId for each
            var result = await query
                .GroupBy(d => d.AssociatedName)
                .Select(g => new SelectListdto
                {
                    Id = g.First().AssociatedId, // Use AssociatedId as the Id
                    Text = g.Key // AssociatedName as the key
                })
                .OrderBy(d => d.Text)
                .ToListAsync(token);

            return result;
        }

        public async Task<bool> ExistsAsync(Expression<Func<ApprovalLevel, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<ApprovalLevel>().AnyAsync(predicate, cancellationToken);
        }

        public async Task<int> ProcessPendingRecruitmentApprovals(string companyId, string userId, CancellationToken token)
        {
            // Get all recruitment approval levels for the company
            var approvalLevels = await _dbContext.approvalLevels
                .Where(al => al.CompanyId == companyId &&
                           al.ApprovalType == "Recruitment" &&
                           !al.IsDelete)
                .ToListAsync(token);

            if (!approvalLevels.Any())
                return 0;

            // Get all pending recruitment approvals (applicants who accepted offer letters before approval levels were set up)
            var pendingApprovals = await _dbContext.approvalDatas
                .Where(ad => ad.CompanyId == companyId &&
                           ad.ApprovalType == "Recruitment" &&
                           ad.Status == Status.Pending &&
                           ad.ApprovaerID == "PENDING")
                .ToListAsync(token);

            var processedCount = 0;

            foreach (var pending in pendingApprovals)
            {
                // Get the job application to determine department/designation
                var jobApplication = await _dbContext.JobApplications
                    .Include(ja => ja.JobPost)
                    .ThenInclude(jp => jp.Designation)
                    .ThenInclude(d => d.Department)
                    .FirstOrDefaultAsync(ja => ja.Id == pending.tblvalueid, token);

                if (jobApplication == null)
                    continue;

                // Create approval records for all matching levels
                List<ApprovalData> approvalDataList = new();

                foreach (var level in approvalLevels)
                {
                    var associatedType = level.AssociatedType ?? string.Empty;
                    bool isMatching = false;

                    switch (associatedType)
                    {
                        case "All":
                            isMatching = true;
                            break;
                        case "Designation":
                            isMatching = level.AssociatedId == jobApplication.JobPost.DesignationId;
                            break;
                        case "Department":
                            isMatching = level.AssociatedId == jobApplication.JobPost.Designation?.DepartmentId;
                            break;
                        default:
                            isMatching = false;
                            break;
                    }

                    if (isMatching)
                    {
                        approvalDataList.Add(new ApprovalData
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = level.ApprovalType,
                            ApprovaerID = level.ApproverId,
                            Status = Status.Pending,
                            tblvalueid = jobApplication.Id,
                            CompanyId = companyId,
                            LevelOrder = level.LevelOrder,
                            DateAdded = DateTime.UtcNow,
                            CreatedByUserId = userId
                        });
                    }
                }

                // Add the approval data list and remove the pending record
                if (approvalDataList.Any())
                {
                    await _dbContext.approvalDatas.AddRangeAsync(approvalDataList);
                    processedCount++;
                }

                // Remove the pending approval record
                _dbContext.approvalDatas.Remove(pending);
            }

            await _dbContext.SaveChangesAsync(token);

            // Return the count of processed approvals for potential UI feedback
            return processedCount;
        }



        public async Task GenerateSubApprovalLevelsAsync(string employeeId, string companyId, string? specificApprovalType = null)
        {
            // Supported approval types
            var supportedApprovalTypes = new[]
            {
        "Leave Request",
        "Resign Request",
        "Loan Halt Request",
        "Employee Course",
        "CareerPath Task Request",
        "Loan Request"
    };

            var approvalTypesToProcess = specificApprovalType != null
                ? supportedApprovalTypes.Where(t => t.Equals(specificApprovalType, StringComparison.OrdinalIgnoreCase)).ToList()
                : supportedApprovalTypes.ToList();

            if (!approvalTypesToProcess.Any())
                throw new ArgumentException($"Invalid or unsupported approval type: {specificApprovalType}");

            // -------------------------------------------------
            // 1. Validate Employee
            // -------------------------------------------------
            var employee = await _dbContext.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Include(e => e.Line)
                .Include(e => e.Floor)
                .Include(e => e.Unit)
                .FirstOrDefaultAsync(e => e.Id == employeeId && e.CompanyId == companyId);

            if (employee == null)
                throw new Exception("Employee not found or does not belong to the company.");

            // -------------------------------------------------
            // 2. Priority order + Associated IDs
            // -------------------------------------------------
            var priorityOrder = new List<string>
    {
        "Unit", "Floor", "Line", "Designation", "Department", "All"
    };

            var associatedIds = new Dictionary<string, string?>
    {
        { "Unit", employee.UnitId },
        { "Floor", employee.FloorId },
        { "Line", employee.LineId },
        { "Designation", employee.DesignationId },
        { "Department", employee.DepartmentId },
        { "All", null }
    };

            // -------------------------------------------------
            // 3. Load all relevant ApprovalLevels for the company and types
            // -------------------------------------------------
            var approvalLevels = await _dbContext.approvalLevels
                .Include(a => a.Approver)
                .Where(a => approvalTypesToProcess.Contains(a.ApprovalType)
                         && a.CompanyId == companyId)
                .ToListAsync();

            // -------------------------------------------------
            // 4. Track which types need regeneration
            // -------------------------------------------------
            var typesToRegenerate = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var approvalType in approvalTypesToProcess)
            {
                // Check if there's ANY rule for this type with AssociatedType == "Employee" for this employee
                bool hasEmployeeSpecificRule = approvalLevels.Any(a =>
                    a.ApprovalType == approvalType &&
                    a.AssociatedType == "Employee" &&
                    a.AssociatedId == employeeId);

                if (!hasEmployeeSpecificRule)
                {
                    typesToRegenerate.Add(approvalType);
                }
                // else: do NOT regenerate — individual assignment takes precedence
            }

            if (!typesToRegenerate.Any())
                return; // All types are individually assigned → nothing to generate

            // -------------------------------------------------
            // 5. Remove old SubApprovalLevel rows ONLY for types that need regeneration
            // -------------------------------------------------
            var existingSubsToRemove = await _dbContext.subApprovalLevels
                .Where(s => s.EmployeeId == employeeId
                         && s.CompanyId == companyId
                         && typesToRegenerate.Contains(s.ApprovalType))
                .ToListAsync();

            if (existingSubsToRemove.Any())
            {
                _dbContext.subApprovalLevels.RemoveRange(existingSubsToRemove);
            }

            // -------------------------------------------------
            // 6. Generate new SubApprovalLevel for types that need it
            // -------------------------------------------------
            var newSubLevels = new List<SubApprovalLevel>();

            foreach (var approvalType in typesToRegenerate)
            {
                var matchedApprovals = new List<ApprovalLevel>();

                // Find first matching group in priority order
                foreach (var type in priorityOrder)
                {
                    var id = associatedIds[type];

                    var matches = approvalLevels
                        .Where(a => a.ApprovalType == approvalType
                                 && a.AssociatedType == type
                                 && (type == "All" || a.AssociatedId == id))
                        .OrderBy(a => a.LevelOrder)
                        .ToList();

                    if (matches.Any())
                    {
                        matchedApprovals.AddRange(matches);
                        break; // highest priority found
                    }
                }

                if (!matchedApprovals.Any())
                    continue; // no flow defined for this type

                // Create SubApprovalLevel entries
                var subLevelsForType = matchedApprovals.Select((approval, idx) => new SubApprovalLevel
                {
                    ApprovalType = approvalType,
                    ApproverId = approval.ApproverId,
                    EmployeeId = employeeId,
                    LevelOrder = idx + 1,
                    AssociatedType = approval.AssociatedType,
                    ApprovalStepName = approval.ApprovalStepName,
                    AssociatedId = approval.AssociatedId,
                    CompanyId = companyId,
                    DateAdded = DateTime.UtcNow // optional: track when generated
                });

                newSubLevels.AddRange(subLevelsForType);
            }

            if (newSubLevels.Any())
            {
                _dbContext.subApprovalLevels.AddRange(newSubLevels);
                await _dbContext.SaveChangesAsync();
            }
        }
    }

}