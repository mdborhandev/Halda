using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;

using Microsoft.EntityFrameworkCore;

using System.Linq;

namespace Halda.DataAccess.Repositories.Implementation.PerformanceRepository
{
    public class AppraisalCycleEmployeeRepository : BaseRepository<AppraisalCycleEmployee, string>, IAppraisalCycleEmployeeRepository
    {
        public AppraisalCycleEmployeeRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<AppraisalEmployeeListDTO>> GetEmployeesByCycleAsync(
            string appraisalCycleId,
            string searchTerm,
            string companyId,
            CancellationToken token,
            int page = 1,
            int size = 5,
            Dictionary<string, FilterDTO.FilterField> filters = null,
            string statusFilter = null)
        {
            var query = from ace in _dbContext.appraisalCycleEmployees
                        join e in _dbContext.Employees
                            .Include(e => e.Department)
                            .Include(e => e.Designation)
                            .Include(e => e.Section)
                            .Include(e => e.Shift)
                            .Include(e => e.Line)
                            .Include(e => e.Floor)
                            .Include(e => e.Unit)
                            .Include(e => e.SubSection)
                        on ace.EmpId equals e.Id
                        where ace.AppraisalCycleId == appraisalCycleId && !ace.IsDelete && !e.IsDelete && e.CompanyId == companyId
                        select new { e, ace };

            if (!string.IsNullOrEmpty(statusFilter))
            {
                if (statusFilter == "submitted")
                {
                    var submittedStatuses = new[] { AppraisalStatus.Completed, AppraisalStatus.UnderReview, AppraisalStatus.Reviewed };
                    query = query.Where(x => x.ace.Status.HasValue && submittedStatuses.Contains(x.ace.Status.Value));
                }
                else if (statusFilter == "finalized")
                {
                    query = query.Where(x => x.ace.Status == AppraisalStatus.Finalized);
                }
                else if (statusFilter == "not-submitted")
                {
                    var submittedOrFinalized = new[] { AppraisalStatus.Completed, AppraisalStatus.UnderReview, AppraisalStatus.Reviewed, AppraisalStatus.Finalized };
                    query = query.Where(x => !x.ace.Status.HasValue || !submittedOrFinalized.Contains(x.ace.Status.Value));
                }
            }

            var employeeQuery = query.Select(x => x.e);


            // Handle suggestion requests (size=10000, no filterData)
            if (size == 10000 && filters == null && string.IsNullOrEmpty(searchTerm))
            {
                var uniqueValues = await employeeQuery
                    .Select(x => new AppraisalEmployeeListDTO
                    {
                        EmployeeCode = x.EmployeeCode ?? "N/A",
                        FirstName = x.FirstName ?? "N/A",
                        LastName = x.LastName ?? "N/A",
                        Department = x.Department != null ? x.Department.DeptName ?? "N/A" : "N/A",
                        Designation = x.Designation != null ? x.Designation.DesigName ?? "N/A" : "N/A",
                        EmployeeType = x.EmployeeType ?? "N/A",
                        Section = x.Section != null ? x.Section.SecName ?? "N/A" : "N/A",
                        Shift = x.Shift != null ? x.Shift.ShiftName ?? "N/A" : "N/A",
                        PrimaryEmail = x.PrimaryEmail ?? "N/A",
                        FingerId = x.FingerId ?? "N/A",
                        JoiningDate = x.JoiningDate.HasValue ? x.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                        UnitName = x.Unit != null ? x.Unit.UnitName ?? "N/A" : "N/A",
                        LineName = x.Line != null ? x.Line.LineName ?? "N/A" : "N/A",
                        FloorName = x.Floor != null ? x.Floor.FloorName ?? "N/A" : "N/A",
                        SubSectionName = x.SubSection != null ? x.SubSection.SubSectionName ?? "N/A" : "N/A",
                        // Add other fields as needed for suggestions
                        Gender = x.Gender ?? "N/A",
                        Religion = x.Religion ?? "N/A",
                        MeritalStatus = x.MeritalStatus ?? "N/A",
                        Nationality = x.Nationality ?? "N/A",
                        BloodGroup = x.BloodGroup ?? "N/A",
                        JobTitle = x.JobTitle ?? "N/A",
                        Location = x.Location ?? "N/A"
                    })
                    .Take(10000)
                    .ToListAsync(token);

                return uniqueValues;
            }

            // Apply filters and search
            employeeQuery = ApplyFilters(employeeQuery, searchTerm, filters);

            var employees = await employeeQuery
                .OrderByDescending(x => x.DateAdded)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new AppraisalEmployeeListDTO
                {
                    Id = _dbContext.appraisalCycleEmployees
                        .Where(ace => ace.EmpId == x.Id && !ace.IsDelete && ace.AppraisalCycleId == appraisalCycleId)
                        .Select(ace => ace.Id.ToString())
                        .FirstOrDefault(),
                    EmpId = x.Id,
                    FirstName = x.FirstName ?? "N/A",
                    LastName = x.LastName ?? "N/A",
                    FullName = (x.FirstName + " " + (x.LastName ?? "")).Trim() ?? "N/A",
                    EmployeeCode = x.EmployeeCode ?? "N/A",
                    Department = x.Department != null ? x.Department.DeptName ?? "N/A" : "N/A",
                    Designation = x.Designation != null ? x.Designation.DesigName ?? "N/A" : "N/A",
                    PrimaryEmail = x.PrimaryEmail ?? "N/A",
                    PrimaryPhoneNumber = x.PrimaryMNo ?? "N/A",
                    Section = x.Section != null ? x.Section.SecName ?? "N/A" : "N/A",
                    Shift = x.Shift != null ? x.Shift.ShiftName ?? "N/A" : "N/A",
                    EmployeeType = x.EmployeeType ?? "N/A",
                    FingerId = x.FingerId ?? "N/A",
                    JoiningDate = x.JoiningDate.HasValue ? x.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    IsActive = x.IsActive,
                    DOB = x.DOB.HasValue ? x.DOB.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    PhotoPath = x.PhotoPath ?? "N/A",
                    FatherName = x.FatherName ?? "N/A",
                    MotherName = x.MotherName ?? "N/A",
                    EpfNo = x.EpfNo ?? "N/A",
                    OldFingerId = x.OldFingerId ?? "N/A",
                    Gender = x.Gender ?? "N/A",
                    Religion = x.Religion ?? "N/A",
                    MeritalStatus = x.MeritalStatus ?? "N/A",
                    Nationality = x.Nationality ?? "N/A",
                    NID = x.NID ?? "N/A",
                    PassportNumber = x.PassportNumber ?? "N/A",
                    PassportIssueDate = x.PassportIssueDate.HasValue ? x.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    SecMNo = x.SecMNo ?? "N/A",
                    EmergencyContact = x.EmergencyContact ?? "N/A",
                    SecondaryEmail = x.SecondaryEmail ?? "N/A",
                    BloodGroup = x.BloodGroup ?? "N/A",
                    JobTitle = x.JobTitle ?? "N/A",
                    Location = x.Location ?? "N/A",
                    EmpSkill = x.EmpSkill ?? "N/A",
                    UnitName = x.Unit != null ? x.Unit.UnitName ?? "N/A" : "N/A",
                    IncrementDate = x.IncrementDate.HasValue ? x.IncrementDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    ConfirmationDate = x.ConfirmationDate.HasValue ? x.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    PromotionDate = x.PromotionDate.HasValue ? x.PromotionDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    SubSectionName = x.SubSection != null ? x.SubSection.SubSectionName ?? "N/A" : "N/A",
                    IsExpat = x.IsExpat,
                    EmpUserId = x.EmpUserId ?? "N/A",
                    Nickname = x.Nickname ?? "N/A",
                    EmpStatus = x.EmpStatus ?? "N/A",
                    ParentEmployeeId = x.ParentEmployeeId ?? "N/A",
                    ProbationEndDate = x.ProbationEndDate.HasValue ? x.ProbationEndDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    Title = x.Title ?? "N/A",
                    Region = x.Region ?? "N/A",
                    FullNameAsNid = x.FullNameAsNid ?? "N/A",
                    ReleaseDate = x.ReleaseDate.HasValue ? x.ReleaseDate.Value.ToLocalTime().ToString("dd MMM yyyy") : "N/A",
                    LineName = x.Line != null ? x.Line.LineName ?? "N/A" : "N/A",
                    FloorName = x.Floor != null ? x.Floor.FloorName ?? "N/A" : "N/A",
                    Status = _dbContext.appraisalCycleEmployees
            .Where(ace => ace.EmpId == x.Id && !ace.IsDelete && ace.AppraisalCycleId == appraisalCycleId)
            .Select(ace => ace.Status)
            .FirstOrDefault()
                })
                .ToListAsync(token);

            return employees;
        }

        public async Task<int> GetEmployeesByCycleTotalCountAsync(
            string appraisalCycleId,
            string searchTerm,
            string companyId,
            CancellationToken token,
            Dictionary<string, FilterDTO.FilterField> filters = null,
            string statusFilter = null)
        {
            var query = from ace in _dbContext.appraisalCycleEmployees
                        join e in _dbContext.Employees
                            .Include(e => e.Department)
                            .Include(e => e.Designation)
                            .Include(e => e.Section)
                            .Include(e => e.Shift)
                            .Include(e => e.Line)
                            .Include(e => e.Floor)
                            .Include(e => e.Unit)
                            .Include(e => e.SubSection)
                        on ace.EmpId equals e.Id
                        where ace.AppraisalCycleId == appraisalCycleId
                            && !ace.IsDelete
                            && !e.IsDelete
                            && e.CompanyId == companyId
                        select new { e, ace };

            if (!string.IsNullOrEmpty(statusFilter))
            {
                if (statusFilter == "submitted")
                {
                    var submittedStatuses = new[] { AppraisalStatus.Completed, AppraisalStatus.UnderReview, AppraisalStatus.Reviewed };
                    query = query.Where(x => x.ace.Status.HasValue && submittedStatuses.Contains(x.ace.Status.Value));
                }
                else if (statusFilter == "finalized")
                {
                    query = query.Where(x => x.ace.Status == AppraisalStatus.Finalized);
                }
                else if (statusFilter == "not-submitted")
                {
                    var submittedOrFinalized = new[] { AppraisalStatus.Completed, AppraisalStatus.UnderReview, AppraisalStatus.Reviewed, AppraisalStatus.Finalized };
                    query = query.Where(x => !x.ace.Status.HasValue || !submittedOrFinalized.Contains(x.ace.Status.Value));
                }
            }

            var employeeQuery = query.Select(x => x.e);
            employeeQuery = ApplyFilters(employeeQuery, searchTerm, filters);

            return await employeeQuery.CountAsync(token);
        }

        private IQueryable<Employee> ApplyFilters(IQueryable<Employee> query, string searchTerm, Dictionary<string, FilterDTO.FilterField> filters)
        {
            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();

                    if (lowerTerm == "n/a")
                    {
                        query = query.Where(x =>
                            x.FingerId == null ||
                            x.FirstName == null ||
                            x.LastName == null ||
                            x.EmployeeType == null ||
                            x.PrimaryEmail == null ||
                            x.EmployeeCode == null ||
                            (x.Line == null || x.Line.LineName == null) ||
                            (x.Floor == null || x.Floor.FloorName == null) ||
                            (x.Department == null || x.Department.DeptName == null) ||
                            (x.Section == null || x.Section.SecName == null) ||
                            (x.Designation == null || x.Designation.DesigName == null) ||
                            (x.Shift == null || x.Shift.ShiftName == null) ||
                            x.JoiningDate == null ||
                            x.FatherName == null ||
                            x.MotherName == null ||
                            x.EpfNo == null ||
                            x.OldFingerId == null ||
                            x.Gender == null ||
                            x.Religion == null ||
                            x.MeritalStatus == null ||
                            x.Nationality == null ||
                            x.NID == null ||
                            x.PassportNumber == null ||
                            x.SecMNo == null ||
                            x.EmergencyContact == null ||
                            x.SecondaryEmail == null ||
                            x.BloodGroup == null ||
                            x.JobTitle == null ||
                            x.Location == null ||
                            x.EmpSkill == null ||
                            (x.Unit == null || x.Unit.UnitName == null) ||
                            x.CardNo == null ||
                            x.Rate == null ||
                            x.IncrementDate == null ||
                            x.ConfirmationDate == null ||
                            x.PromotionDate == null ||
                            (x.SubSection == null || x.SubSection.SubSectionName == null) ||
                            x.EmpUserId == null ||
                            x.Nickname == null ||
                            x.EmpStatus == null ||
                            x.ParentEmployeeId == null ||
                            x.ProbationEndDate == null ||
                            x.Title == null ||
                            x.Region == null ||
                            x.FullNameAsNid == null ||
                            x.ReleaseDate == null
                        );
                    }
                    else
                    {
                        query = query.Where(x =>
                            ((x.FirstName != null && x.LastName != null) &&
                                (x.FirstName + " " + x.LastName).ToLower().Contains(lowerTerm)) ||
                            (x.FirstName != null && x.FirstName.ToLower().Contains(lowerTerm)) ||
                            (x.LastName != null && x.LastName.ToLower().Contains(lowerTerm)) ||
                            (x.EmployeeType != null && x.EmployeeType.ToLower().Contains(lowerTerm)) ||
                            (x.PrimaryEmail != null && x.PrimaryEmail.ToLower().Contains(lowerTerm)) ||
                            (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                            (x.Line != null && x.Line.LineName != null && x.Line.LineName.ToLower().Contains(lowerTerm)) ||
                            (x.Floor != null && x.Floor.FloorName != null && x.Floor.FloorName.ToLower().Contains(lowerTerm)) ||
                            (x.FingerId != null && x.FingerId.ToLower().Contains(lowerTerm)) ||
                            (x.Department != null && x.Department.DeptName != null && x.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                            (x.Section != null && x.Section.SecName != null && x.Section.SecName.ToLower().Contains(lowerTerm)) ||
                            (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                            (x.Shift != null && x.Shift.ShiftName != null && x.Shift.ShiftName.ToLower().Contains(lowerTerm)) ||
                            (x.Unit != null && x.Unit.UnitName != null && x.Unit.UnitName.ToLower().Contains(lowerTerm)) ||
                            (x.SubSection != null && x.SubSection.SubSectionName != null && x.SubSection.SubSectionName.ToLower().Contains(lowerTerm)) ||
                            (x.FatherName != null && x.FatherName.ToLower().Contains(lowerTerm)) ||
                            (x.MotherName != null && x.MotherName.ToLower().Contains(lowerTerm)) ||
                            (x.EpfNo != null && x.EpfNo.ToLower().Contains(lowerTerm)) ||
                            (x.OldFingerId != null && x.OldFingerId.ToLower().Contains(lowerTerm)) ||
                            (x.Gender != null && x.Gender.ToLower().Contains(lowerTerm)) ||
                            (x.Religion != null && x.Religion.ToLower().Contains(lowerTerm)) ||
                            (x.MeritalStatus != null && x.MeritalStatus.ToLower().Contains(lowerTerm)) ||
                            (x.Nationality != null && x.Nationality.ToLower().Contains(lowerTerm)) ||
                            (x.NID != null && x.NID.ToLower().Contains(lowerTerm)) ||
                            (x.PassportNumber != null && x.PassportNumber.ToLower().Contains(lowerTerm)) ||
                            (x.SecMNo != null && x.SecMNo.ToLower().Contains(lowerTerm)) ||
                            (x.EmergencyContact != null && x.EmergencyContact.ToLower().Contains(lowerTerm)) ||
                            (x.SecondaryEmail != null && x.SecondaryEmail.ToLower().Contains(lowerTerm)) ||
                            (x.BloodGroup != null && x.BloodGroup.ToLower().Contains(lowerTerm)) ||
                            (x.JobTitle != null && x.JobTitle.ToLower().Contains(lowerTerm)) ||
                            (x.Location != null && x.Location.ToLower().Contains(lowerTerm)) ||
                            (x.EmpSkill != null && x.EmpSkill.ToLower().Contains(lowerTerm)) ||
                            (x.EmpUserId != null && x.EmpUserId.ToLower().Contains(lowerTerm)) ||
                            (x.Nickname != null && x.Nickname.ToLower().Contains(lowerTerm)) ||
                            (x.EmpStatus != null && x.EmpStatus.ToLower().Contains(lowerTerm)) ||
                            (x.ParentEmployeeId != null && x.ParentEmployeeId.ToLower().Contains(lowerTerm)) ||
                            (x.Title != null && x.Title.ToLower().Contains(lowerTerm)) ||
                            (x.Region != null && x.Region.ToLower().Contains(lowerTerm)) ||
                            (x.FullNameAsNid != null && x.FullNameAsNid.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            // Apply advanced filters
            if (filters != null && filters.Any())
            {
                // Map employeeCode to employeecode for compatibility
                if (filters.ContainsKey("employeeCode"))
                {
                    var employeeCodeFilter = filters["employeeCode"];
                    filters.Remove("employeeCode");
                    filters["employeecode"] = employeeCodeFilter;
                }

                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    bool containsNAValue = values.Any(v => v == "N/A");

                    switch (field)
                    {
                        case "firstname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.FirstName == null ||
                                        nonNAValues.Any(v => x.FirstName != null && x.FirstName.ToLower() == v.ToLower()));
                                }
                                else
                                {
                                    query = query.Where(x => x.FirstName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.FirstName != null &&
                                    values.Any(v => x.FirstName.ToLower() == v.ToLower()));
                            }
                            break;

                        case "lastname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.LastName == null ||
                                        nonNAValues.Any(v => x.LastName != null && x.LastName.ToLower() == v.ToLower()));
                                }
                                else
                                {
                                    query = query.Where(x => x.LastName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.LastName != null &&
                                    values.Any(v => x.LastName.ToLower() == v.ToLower()));
                            }
                            break;
                        case "employeecode":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.EmployeeCode != null && x.EmployeeCode.ToLower() == v.ToLower()));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower() == v.ToLower()));
                            }
                            break;
                        case "employeeinfo":
                            foreach (var value in values)
                            {
                                if (value == "N/A")
                                {
                                    query = query.Where(x =>
                                        x.FirstName == null || x.LastName == null ||
                                        x.Department == null || x.Department.DeptName == null ||
                                        x.Designation == null || x.Designation.DesigName == null);
                                }
                                else
                                {
                                    var lowerValue = value.ToLower();
                                    query = query.Where(x =>
                                        ((x.FirstName != null && x.LastName != null) &&
                                            (x.FirstName + " " + x.LastName).ToLower().Contains(lowerValue)) ||
                                        (x.Department != null && x.Department.DeptName != null &&
                                            x.Department.DeptName.ToLower().Contains(lowerValue)) ||
                                        (x.Designation != null && x.Designation.DesigName != null &&
                                            x.Designation.DesigName.ToLower().Contains(lowerValue))
                                    );
                                }
                            }
                            break;
                        case "department":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Department == null || x.Department.DeptName == null ||
                                        nonNAValues.Any(v => x.Department != null && x.Department.DeptName != null &&
                                        x.Department.DeptName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Department == null || x.Department.DeptName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Department != null && x.Department.DeptName != null &&
                                    values.Any(v => x.Department.DeptName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "designation":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Designation == null || x.Designation.DesigName == null ||
                                        nonNAValues.Any(v => x.Designation != null && x.Designation.DesigName != null &&
                                        x.Designation.DesigName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Designation == null || x.Designation.DesigName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Designation != null && x.Designation.DesigName != null &&
                                    values.Any(v => x.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "section":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Section == null || x.Section.SecName == null ||
                                        nonNAValues.Any(v => x.Section != null && x.Section.SecName != null &&
                                        x.Section.SecName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Section == null || x.Section.SecName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Section != null && x.Section.SecName != null &&
                                    values.Any(v => x.Section.SecName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "employeeType":
                        case "employeetype":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeType == null ||
                                        nonNAValues.Any(v => x.EmployeeType != null &&
                                        x.EmployeeType.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeType == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.EmployeeType != null &&
                                    values.Any(v => x.EmployeeType.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "primaryemail":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.PrimaryEmail == null ||
                                        nonNAValues.Any(v => x.PrimaryEmail != null &&
                                        x.PrimaryEmail.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.PrimaryEmail == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.PrimaryEmail != null &&
                                    values.Any(v => x.PrimaryEmail.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "linename":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Line == null || x.Line.LineName == null ||
                                        nonNAValues.Any(v => x.Line != null && x.Line.LineName != null &&
                                        x.Line.LineName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Line == null || x.Line.LineName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Line != null && x.Line.LineName != null &&
                                    values.Any(v => x.Line.LineName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "floorname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Floor == null || x.Floor.FloorName == null ||
                                        nonNAValues.Any(v => x.Floor != null && x.Floor.FloorName != null &&
                                        x.Floor.FloorName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Floor == null || x.Floor.FloorName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Floor != null && x.Floor.FloorName != null &&
                                    values.Any(v => x.Floor.FloorName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "shift":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Shift == null || x.Shift.ShiftName == null ||
                                        nonNAValues.Any(v => x.Shift != null && x.Shift.ShiftName != null &&
                                        x.Shift.ShiftName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Shift == null || x.Shift.ShiftName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Shift != null && x.Shift.ShiftName != null &&
                                    values.Any(v => x.Shift.ShiftName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "fingerid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.FingerId == null ||
                                        nonNAValues.Any(v => x.FingerId != null &&
                                        x.FingerId.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.FingerId == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.FingerId != null &&
                                    values.Any(v => x.FingerId.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "joiningdate":
                            List<DateTime> parsedDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedDates.Any())
                                    query = query.Where(x => (!x.JoiningDate.HasValue) ||
                                                           (x.JoiningDate.HasValue &&
                                                            parsedDates.Contains(x.JoiningDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.JoiningDate.HasValue);
                            }
                            else if (parsedDates.Any())
                            {
                                query = query.Where(x => x.JoiningDate.HasValue &&
                                    parsedDates.Contains(x.JoiningDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "emergencycontact":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmergencyContact == null ||
                                        nonNAValues.Any(v => x.EmergencyContact != null &&
                                        x.EmergencyContact.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmergencyContact == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.EmergencyContact != null &&
                                    values.Any(v => x.EmergencyContact.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "oldfingerid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.OldFingerId == null ||
                                        nonNAValues.Any(v => x.OldFingerId != null &&
                                        x.OldFingerId.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.OldFingerId == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.OldFingerId != null &&
                                    values.Any(v => x.OldFingerId.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "jobtitle":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.JobTitle == null ||
                                        nonNAValues.Any(v => x.JobTitle != null &&
                                        x.JobTitle.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.JobTitle == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.JobTitle != null &&
                                    values.Any(v => x.JobTitle.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "location":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Location == null ||
                                        nonNAValues.Any(v => x.Location != null &&
                                        x.Location.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Location == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Location != null &&
                                    values.Any(v => x.Location.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "nid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.NID == null ||
                                        nonNAValues.Any(v => x.NID != null &&
                                        x.NID.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.NID == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.NID != null &&
                                    values.Any(v => x.NID.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "nationality":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Nationality == null ||
                                        nonNAValues.Any(v => x.Nationality != null &&
                                        x.Nationality.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Nationality == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Nationality != null &&
                                    values.Any(v => x.Nationality.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "meritalstatus":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.MeritalStatus == null ||
                                        nonNAValues.Any(v => x.MeritalStatus != null &&
                                        x.MeritalStatus.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.MeritalStatus == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.MeritalStatus != null &&
                                    values.Any(v => x.MeritalStatus.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "gender":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Gender == null ||
                                        nonNAValues.Any(v => x.Gender != null && x.Gender.ToLower() == v.ToLower()));
                                }
                                else
                                {
                                    query = query.Where(x => x.Gender == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Gender != null &&
                                    values.Any(v => x.Gender.ToLower() == v.ToLower()));
                            }
                            break;
                        case "religion":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Religion == null ||
                                        nonNAValues.Any(v => x.Religion != null &&
                                        x.Religion.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Religion == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Religion != null &&
                                    values.Any(v => x.Religion.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "fathername":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.FatherName == null ||
                                        nonNAValues.Any(v => x.FatherName != null &&
                                        x.FatherName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.FatherName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.FatherName != null &&
                                    values.Any(v => x.FatherName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "mothername":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.MotherName == null ||
                                        nonNAValues.Any(v => x.MotherName != null &&
                                        x.MotherName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.MotherName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.MotherName != null &&
                                    values.Any(v => x.MotherName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "cardno":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.CardNo == null ||
                                        nonNAValues.Any(v => x.CardNo != null &&
                                        x.CardNo.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.CardNo == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.CardNo != null &&
                                    values.Any(v => x.CardNo.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "confirmationdate":
                            List<DateTime> parsedConfirmationDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedConfirmationDates.Any())
                                    query = query.Where(x => (!x.ConfirmationDate.HasValue) ||
                                                           (x.ConfirmationDate.HasValue &&
                                                            parsedConfirmationDates.Contains(x.ConfirmationDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.ConfirmationDate.HasValue);
                            }
                            else if (parsedConfirmationDates.Any())
                            {
                                query = query.Where(x => x.ConfirmationDate.HasValue &&
                                    parsedConfirmationDates.Contains(x.ConfirmationDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "promotiondate":
                            List<DateTime> parsedPromotionDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedPromotionDates.Any())
                                    query = query.Where(x => (!x.PromotionDate.HasValue) ||
                                                           (x.PromotionDate.HasValue &&
                                                            parsedPromotionDates.Contains(x.PromotionDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.PromotionDate.HasValue);
                            }
                            else if (parsedPromotionDates.Any())
                            {
                                query = query.Where(x => x.PromotionDate.HasValue &&
                                    parsedPromotionDates.Contains(x.PromotionDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "incrementdate":
                            List<DateTime> parsedIncrementDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedIncrementDates.Any())
                                    query = query.Where(x => (!x.IncrementDate.HasValue) ||
                                                           (x.IncrementDate.HasValue &&
                                                            parsedIncrementDates.Contains(x.IncrementDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.IncrementDate.HasValue);
                            }
                            else if (parsedIncrementDates.Any())
                            {
                                query = query.Where(x => x.IncrementDate.HasValue &&
                                    parsedIncrementDates.Contains(x.IncrementDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "unitname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Unit == null || x.Unit.UnitName == null ||
                                        nonNAValues.Any(v => x.Unit != null && x.Unit.UnitName != null &&
                                        x.Unit.UnitName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Unit == null || x.Unit.UnitName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Unit != null && x.Unit.UnitName != null &&
                                    values.Any(v => x.Unit.UnitName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "primarymno":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.PrimaryMNo == null ||
                                        nonNAValues.Any(v => x.PrimaryMNo != null &&
                                        x.PrimaryMNo.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.PrimaryMNo == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.PrimaryMNo != null &&
                                    values.Any(v => x.PrimaryMNo.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "subsectionname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.SubSection == null || x.SubSection.SubSectionName == null ||
                                        nonNAValues.Any(v => x.SubSection != null && x.SubSection.SubSectionName != null &&
                                        x.SubSection.SubSectionName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.SubSection == null || x.SubSection.SubSectionName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.SubSection != null && x.SubSection.SubSectionName != null &&
                                    values.Any(v => x.SubSection.SubSectionName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "secmno":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.SecMNo == null ||
                                        nonNAValues.Any(v => x.SecMNo != null &&
                                        x.SecMNo.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.SecMNo == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.SecMNo != null &&
                                    values.Any(v => x.SecMNo.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "bloodgroup":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.BloodGroup == null ||
                                        nonNAValues.Any(v => x.BloodGroup != null &&
                                        x.BloodGroup.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.BloodGroup == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.BloodGroup != null &&
                                    values.Any(v => x.BloodGroup.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "passportnumber":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.PassportNumber == null ||
                                        nonNAValues.Any(v => x.PassportNumber != null &&
                                        x.PassportNumber.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.PassportNumber == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.PassportNumber != null &&
                                    values.Any(v => x.PassportNumber.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "passportissuedate":
                            List<DateTime> parsedPassportIssueDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedPassportIssueDates.Any())
                                    query = query.Where(x => (!x.PassportIssueDate.HasValue) ||
                                                           (x.PassportIssueDate.HasValue &&
                                                            parsedPassportIssueDates.Contains(x.PassportIssueDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.PassportIssueDate.HasValue);
                            }
                            else if (parsedPassportIssueDates.Any())
                            {
                                query = query.Where(x => x.PassportIssueDate.HasValue &&
                                    parsedPassportIssueDates.Contains(x.PassportIssueDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "secondaryemail":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.SecondaryEmail == null ||
                                        nonNAValues.Any(v => x.SecondaryEmail != null &&
                                        x.SecondaryEmail.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.SecondaryEmail == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.SecondaryEmail != null &&
                                    values.Any(v => x.SecondaryEmail.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "epfno":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EpfNo == null ||
                                        nonNAValues.Any(v => x.EpfNo != null &&
                                        x.EpfNo.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EpfNo == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.EpfNo != null &&
                                    values.Any(v => x.EpfNo.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "nickname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Nickname == null ||
                                        nonNAValues.Any(v => x.Nickname != null &&
                                        x.Nickname.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Nickname == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Nickname != null &&
                                    values.Any(v => x.Nickname.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "empstatus":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmpStatus == null ||
                                        nonNAValues.Any(v => x.EmpStatus != null &&
                                        x.EmpStatus.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmpStatus == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.EmpStatus != null &&
                                    values.Any(v => x.EmpStatus.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "parentemployeeid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ParentEmployeeId == null ||
                                        nonNAValues.Any(v => x.ParentEmployeeId != null &&
                                        x.ParentEmployeeId.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ParentEmployeeId == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ParentEmployeeId != null &&
                                    values.Any(v => x.ParentEmployeeId.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "title":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Title == null ||
                                        nonNAValues.Any(v => x.Title != null &&
                                        x.Title.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Title == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Title != null &&
                                    values.Any(v => x.Title.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "region":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Region == null ||
                                        nonNAValues.Any(v => x.Region != null &&
                                        x.Region.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Region == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Region != null &&
                                    values.Any(v => x.Region.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "fullnameasnid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.FullNameAsNid == null ||
                                        nonNAValues.Any(v => x.FullNameAsNid != null &&
                                        x.FullNameAsNid.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.FullNameAsNid == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.FullNameAsNid != null &&
                                    values.Any(v => x.FullNameAsNid.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "probationenddate":
                            List<DateTime> parsedProbationEndDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedProbationEndDates.Any())
                                    query = query.Where(x => (!x.ProbationEndDate.HasValue) ||
                                                           (x.ProbationEndDate.HasValue &&
                                                            parsedProbationEndDates.Contains(x.ProbationEndDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.ProbationEndDate.HasValue);
                            }
                            else if (parsedProbationEndDates.Any())
                            {
                                query = query.Where(x => x.ProbationEndDate.HasValue &&
                                    parsedProbationEndDates.Contains(x.ProbationEndDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "releasedate":
                            List<DateTime> parsedReleaseDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedReleaseDates.Any())
                                    query = query.Where(x => (!x.ReleaseDate.HasValue) ||
                                                           (x.ReleaseDate.HasValue &&
                                                            parsedReleaseDates.Contains(x.ReleaseDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.ReleaseDate.HasValue);
                            }
                            else if (parsedReleaseDates.Any())
                            {
                                query = query.Where(x => x.ReleaseDate.HasValue &&
                                    parsedReleaseDates.Contains(x.ReleaseDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "isexpat":
                            if (containsNAValue)
                            {
                                // For boolean, N/A might mean no filter or special handling
                            }
                            else
                            {
                                bool? isExpatValue = values.Select(v => v.ToLower()).Contains("true") ? true :
                                                   values.Select(v => v.ToLower()).Contains("false") ? (bool?)false : null;

                                if (isExpatValue.HasValue)
                                {
                                    query = query.Where(x => x.IsExpat == isExpatValue.Value);
                                }
                            }
                            break;
                    }
                }
            }

            return query;
        }

        public async Task<List<AppraisalCyclesDto>> GetAppraisalCyclesByEmployeeIdAsync(
            string employeeId,
            string companyId,
            CancellationToken token,
            int page = 1,
            int size = 4,
            int? status = null,
            string searchquery = null)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));

            var query = _dbContext.appraisalCycles
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .Where(x => x.Employees.Any(e => e.EmpId == employeeId && !e.IsDelete));

            // Apply status filter based on int?
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == (AppraisalStatus)status.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchquery))
            {
                var lowerCaseSearchQuery = searchquery.ToLower();
                query = query.Where(x => x.CycleName.ToLower().Contains(lowerCaseSearchQuery) || x.CycleCode.ToLower().Contains(lowerCaseSearchQuery));
            }
            // If status is null, no specific status filter is applied for the main list

            var appraisalCyclesDtos = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new AppraisalCyclesDto
                {
                    Id = x.Id,
                    CycleName = x.CycleName,
                    CycleCode = x.CycleCode,
                    Description = x.Description,
                    StartPeriod = x.StartPeriod,
                    StartPeriodFormatted = x.StartPeriod.HasValue ?
                        x.StartPeriod.Value.ToString("d MMM yyyy") : null,
                    EndPeriod = x.EndPeriod,
                    EndPeriodFormatted = x.EndPeriod.HasValue ?
                        x.EndPeriod.Value.ToString("d MMM yyyy") : null,
                    ReviewStartDate = x.ReviewStartDate,
                    ReviewStartDateFormatted = x.ReviewStartDate.HasValue ?
                        x.ReviewStartDate.Value.ToString("d MMM yyyy") : null,
                    ReviewEndDate = x.ReviewEndDate,
                    ReviewEndDateFormatted = x.ReviewEndDate.HasValue ?
                        x.ReviewEndDate.Value.ToString("d MMM yyyy") : null,
                    NoticeDate = x.NoticeDate,
                    NoticeDateFormatted = x.NoticeDate.HasValue ?
                        x.NoticeDate.Value.ToString("d MMM yyyy") : null,
                    IsHitSalary = x.IsHitSalary,
                    HitType = x.HitType,
                    HitAmount = x.HitAmount,
                    Status = x.Status,
                    EmployeeStatus = x.Employees
                        .Where(e => e.EmpId == employeeId && !e.IsDelete) // ← Also safe here
                        .Select(e => e.Status)
                        .FirstOrDefault(),
                    ModuleNames = x.ModuleConfigs
                        .Where(mc => mc.IsInclude == true && !mc.IsDelete)
                        .Select(mc => mc.DisplayName!)
                        .ToList(),
                    DaysUntilEnd = x.StartPeriod.HasValue && x.EndPeriod.HasValue
                        ? (x.StartPeriod.Value > DateOnly.FromDateTime(DateTime.Today)
                            ? ""  // Not started yet → hide countdown
                            : x.EndPeriod.Value < DateOnly.FromDateTime(DateTime.Today)
                                ? ""  // Already ended → hide
                                : x.EndPeriod.Value == DateOnly.FromDateTime(DateTime.Today)
                                    ? "Today"
                                    : $"{x.EndPeriod.Value.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber} days left")
                        : null,
                })
                .ToListAsync(token);

            return appraisalCyclesDtos;
        }

        public async Task<int> GetTotalRecordCountByEmployeeIdAsync(
            string employeeId,
            string companyId,
            CancellationToken token,
            int? status = null,
            string searchquery = null)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));
            if (string.IsNullOrEmpty(employeeId))
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));

            var query = _dbContext.appraisalCycles
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .Where(x => x.Employees.Any(e => e.EmpId == employeeId && !e.IsDelete)); // ← Added !e.IsDelete

            // Apply status filter
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == (AppraisalStatus)status.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchquery))
            {
                var lowerCaseSearchQuery = searchquery.ToLower();
                query = query.Where(x => x.CycleName.ToLower().Contains(lowerCaseSearchQuery) || x.CycleCode.ToLower().Contains(lowerCaseSearchQuery));
            }

            return await query.CountAsync(token);
        }


    }
}
