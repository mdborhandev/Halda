using GTR.Halda.Models.Dto;
using Halda.Core.DTO;
using Halda.Core.DTO.Administration;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.MobileDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Report;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmployeeRepository : BaseRepository<Employee, string>, IEmployeeRepository
    {
        public EmployeeRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Employee?> GetEmployeeIdAndName(string userId, string comId, CancellationToken token)
        {
            return await _dbContext.Employees
                .Where(x => x.CompanyId == comId && x.EmpUserId == userId)
                .Select(x => new Employee { Id = x.Id, FirstName = x.FirstName })
                .SingleOrDefaultAsync(token);
        }

        public async Task<List<Employee>> GetEmployess(string searchterm, DateTime? Dob, CancellationToken token)
        {
            var query = _dbContext.Employees.AsQueryable();
            if (!string.IsNullOrEmpty(searchterm))
            {
                query = query.Where(x => x.FirstName == searchterm);
            }

            if (Dob is not null)
            {
                query = query.Where(x => x.DOB == Dob);
            }

            var result = await query.ToListAsync(token);

            return result;
        }

        public async Task<bool> SaveEmployeeAsync(Employee model)
        {
            try
            {
                model.DOB = model.DOB?.ToUniversalTime();
                model.PassportIssueDate = model.PassportIssueDate?.ToUniversalTime();

                await _dbContext.Employees.AddAsync(model);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<EmpListResponseDTO>> GetEmployeeListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string isActive = "")
        {
            var query = _dbContext.Employees
                .AsQueryable();

            // Apply filters based on parameters
            if (!string.IsNullOrEmpty(isActive))
            {
                // Extract the "true", "false", "all", or "last30daysjoining" part before any `?` or `&`
                isActive = isActive.Split(new[] { '?', '&' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToLower();

                // Apply IsDelete filter (only show non-deleted employees)
                query = query.Where(x => !x.IsDelete); // Filter out deleted employees

                if (isActive == "true")
                {
                    query = query.Where(x => x.IsActive); // Show Active Employees
                }
                else if (isActive == "false")
                {
                    query = query.Where(x => !x.IsActive); // Show Inactive Employees
                }
                else if (isActive == "all")
                {
                    // No additional filter applied for "all" - shows both active and inactive employees, with IsDelete = false
                }
                else if (isActive == "last30daysjoining")
                {
                    var nowLocal = DateTime.Now; // local time
                    var currentYear = nowLocal.Year;
                    var currentMonth = nowLocal.Month;

                    query = query.Where(x => !x.IsDelete && // Ensure not deleted
                                x.JoiningDate.HasValue &&
                                x.JoiningDate.Value.ToLocalTime().Year == currentYear &&
                                x.JoiningDate.Value.ToLocalTime().Month == currentMonth);
                }
                else if (isActive == "releasedthhismonth")
                {
                    var nowUtc = DateTime.UtcNow; // Use UTC to avoid time zone issues
                    var currentYear = nowUtc.Year;
                    var currentMonth = nowUtc.Month;

                    query = query.Where(x => x.ReleaseDate.HasValue &&
                                             x.ReleaseDate.Value.Year == currentYear &&
                                             x.ReleaseDate.Value.Month == currentMonth);
                }


            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                // Split search terms to allow for multiple keyword search
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();

                    if (lowerTerm == "n/a")
                    {
                        // Use separate queries for better clarity and to avoid complex logic issues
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
                            x.JoiningDate == null
                        );
                    }
                    else
                    {
                        query = query.Where(x =>
                            // Concatenated name search for partial matches
                            ((x.FirstName != null && x.LastName != null) &&
                                (x.FirstName + " " + x.LastName).ToLower().Contains(lowerTerm)) ||
                            // Individual name fields for partial matches
                            (x.FirstName != null && x.FirstName.ToLower().Contains(lowerTerm)) ||
                            (x.LastName != null && x.LastName.ToLower().Contains(lowerTerm)) ||
                            // Other fields
                            (x.EmployeeType != null && x.EmployeeType.ToLower().Contains(lowerTerm)) ||
                            (x.PrimaryEmail != null && x.PrimaryEmail.ToLower().Contains(lowerTerm)) ||
                            (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                            (x.Line != null && x.Line.LineName != null && x.Line.LineName.ToLower().Contains(lowerTerm)) ||
                            (x.Floor != null && x.Floor.FloorName != null && x.Floor.FloorName.ToLower().Contains(lowerTerm)) ||
                            (x.FingerId != null && x.FingerId.ToLower().Contains(lowerTerm)) ||
                            (x.Department != null && x.Department.DeptName != null && x.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                            (x.Section != null && x.Section.SecName != null && x.Section.SecName.ToLower().Contains(lowerTerm)) ||
                            (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            // Apply company filter and exclude deleted employees
            query = query.Where(x => x.CompanyId == companyId && x.IsDelete == false);

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    // Check if the filter contains "N/A" value
                    bool containsNAValue = values.Any(v => v == "N/A");

                    switch (field)
                    {
                        case "employeecode":
                            if (containsNAValue)
                            {
                                // Filter for null or partial matches
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                // Partial matching for employee code
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "employeeinfo":
                        case "employeeInfo":
                            query = query.Where(x => values.Any(v =>
                                 ((x.FirstName + " " + x.LastName).ToLower().Contains(v.ToLower()) ||
                                  x.FirstName.ToLower().Contains(v.ToLower()) ||
                                  x.LastName.ToLower().Contains(v.ToLower()))));
                            break;
                        case "deptname":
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

                        case "designame":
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
                        case "secname":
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
                            // Special handling for dates - we'll keep exact matching for dates
                            // since partial date matching doesn't make much sense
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

                        case "rate":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Rate == null ||
                                        nonNAValues.Any(v => x.Rate != null &&
                                            x.Rate.ToString().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x => x.Rate == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Rate != null &&
                                    values.Any(v => x.Rate.ToString().Contains(v)));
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
                    }
                }
            }

            query = query.OrderByDescending(x => x.DateAdded)
                .Skip((page - 1) * size);
            
            if(size > 0)
            {
                query = query.Take(size);
            }

            var employees = await query
               .Select(x => new EmpListResponseDTO
               {
                   Id = x.Id,
                   FirstName = x.FirstName ?? "N/A",
                   LastName = x.LastName ?? "N/A",
                   EmployeeCode = x.EmployeeCode ?? "N/A",
                   EmployeeType = x.EmployeeType ?? "N/A",
                   PrimaryEmail = x.PrimaryEmail ?? "N/A",
                   FingerId = x.FingerId ?? "N/A",
                   ShiftName = (x.Shift == null ? "N/A" : x.Shift.ShiftName ?? "N/A"),
                   LineName = (x.Line == null ? "N/A" : x.Line.LineName ?? "N/A"),
                   FloorName = (x.Floor == null ? "N/A" : x.Floor.FloorName ?? "N/A"),
                   DeptName = (x.Department == null ? "N/A" : x.Department.DeptName ?? "N/A"),
                   SecName = (x.Section == null ? "N/A" : x.Section.SecName ?? "N/A"),
                   DesigName = (x.Designation == null ? "N/A" : x.Designation.DesigName ?? "N/A"),
                   PhotoPath = x.PhotoPath ?? "N/A",
                   UnitName = (x.Unit == null ? "N/A" : x.Unit.UnitName ?? "N/A"),
                   SubSectionName = (x.SubSection == null ? "N/A" : x.SubSection.SubSectionName ?? "N/A"),
                   JobTitle = x.JobTitle ?? "N/A",
                   FatherName = x.FatherName ?? "N/A",
                   MotherName = x.MotherName ?? "N/A",
                   OldFingerId = x.OldFingerId ?? "N/A",
                   Nationality = x.Nationality ?? "N/A",
                   BloodGroup = x.BloodGroup ?? "N/A",
                   Gender = x.Gender ?? "N/A",
                   Religion = x.Religion ?? "N/A",
                   MeritalStatus = x.MeritalStatus ?? "N/A",
                   NID = x.NID ?? "N/A",
                   EmpUserId = x.EmpUserId ?? "N/A",
                   PassportNumber = x.PassportNumber ?? "N/A",
                   PrimaryMNo = x.PrimaryMNo ?? "N/A",
                   SecMNo = x.SecMNo ?? "N/A",
                   EmergencyContact = x.EmergencyContact ?? "N/A",
                   Location = x.Location ?? "N/A",
                   EmpSkill = x.EmpSkill ?? "N/A",
                   UnitId = x.UnitId ?? "N/A",
                   DOB = x.DOB.HasValue
                    ? (x.DOB.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.DOB.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   JoiningDate = x.JoiningDate.HasValue
                    ? (x.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   PassportIssueDate = x.PassportIssueDate.HasValue
                    ? (x.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   ConfirmationDate = x.ConfirmationDate.HasValue
                    ? (x.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   PromotionDate = x.PromotionDate.HasValue
                    ? (x.PromotionDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.PromotionDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   ReleaseDate = x.ReleaseDate.HasValue
                    ? (x.ReleaseDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.ReleaseDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   IncrementDate = x.IncrementDate.HasValue
                    ? (x.IncrementDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.IncrementDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   CardNo = x.CardNo ?? "N/A",
                   Rate = x.Rate ?? "N/A",
                   EmpStatus = x.EmpStatus ?? "N/A",
               })
                .ToListAsync(token);

            return employees;
        }


        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token, Dictionary<string, FilterDTO.FilterField> filters = null, string isActive = "")
        {
            var query = _dbContext.Employees
                .AsQueryable();

            // Apply filters based on parameters
            if (!string.IsNullOrEmpty(isActive))
            {
                // Extract the "true", "false", "all", or "last30daysjoining" part before any `?` or `&`
                isActive = isActive.Split(new[] { '?', '&' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToLower();

                // Apply IsDelete filter (only show non-deleted employees)
                query = query.Where(x => !x.IsDelete); // Filter out deleted employees

                if (isActive == "true")
                {
                    query = query.Where(x => x.IsActive); // Show Active Employees
                }
                else if (isActive == "false")
                {
                    query = query.Where(x => !x.IsActive); // Show Inactive Employees
                }
                else if (isActive == "all")
                {
                    // No additional filter applied for "all" - shows both active and inactive employees, with IsDelete = false
                }
                else if (isActive == "last30daysjoining")
                {
                    var nowUtc = DateTime.UtcNow; // Use UTC to avoid time zone issues
                    var currentYear = nowUtc.Year;
                    var currentMonth = nowUtc.Month;

                    query = query.Where(x => x.JoiningDate.HasValue &&
                                             x.JoiningDate.Value.Year == currentYear &&
                                             x.JoiningDate.Value.Month == currentMonth);
                }
                else if (isActive == "releasedthhismonth")
                {
                    var nowUtc = DateTime.UtcNow; // Use UTC to avoid time zone issues
                    var currentYear = nowUtc.Year;
                    var currentMonth = nowUtc.Month;

                    query = query.Where(x => x.ReleaseDate.HasValue &&
                                             x.ReleaseDate.Value.Year == currentYear &&
                                             x.ReleaseDate.Value.Month == currentMonth);
                }
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                // Split search terms to allow for multiple keyword search
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();

                    if (lowerTerm == "n/a")
                    {
                        // Use separate queries for better clarity and to avoid complex logic issues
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
                            x.JoiningDate == null
                        );
                    }
                    else
                    {
                        query = query.Where(x =>
                            // Concatenated name search for partial matches
                            ((x.FirstName != null && x.LastName != null) &&
                                (x.FirstName + " " + x.LastName).ToLower().Contains(lowerTerm)) ||
                            // Individual name fields for partial matches
                            (x.FirstName != null && x.FirstName.ToLower().Contains(lowerTerm)) ||
                            (x.LastName != null && x.LastName.ToLower().Contains(lowerTerm)) ||
                            // Other fields
                            (x.EmployeeType != null && x.EmployeeType.ToLower().Contains(lowerTerm)) ||
                            (x.PrimaryEmail != null && x.PrimaryEmail.ToLower().Contains(lowerTerm)) ||
                            (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                            (x.Line != null && x.Line.LineName != null && x.Line.LineName.ToLower().Contains(lowerTerm)) ||
                            (x.Floor != null && x.Floor.FloorName != null && x.Floor.FloorName.ToLower().Contains(lowerTerm)) ||
                            (x.FingerId != null && x.FingerId.ToLower().Contains(lowerTerm)) ||
                            (x.Department != null && x.Department.DeptName != null && x.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                            (x.Section != null && x.Section.SecName != null && x.Section.SecName.ToLower().Contains(lowerTerm)) ||
                            (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            // Apply company filter and exclude deleted employees
            query = query.Where(x => x.CompanyId == companyId && x.IsDelete == false);

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    // Check if the filter contains "N/A" value
                    bool containsNAValue = values.Any(v => v == "N/A");

                    switch (field)
                    {
                        case "employeecode":
                            if (containsNAValue)
                            {
                                // Filter for null or partial matches
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                // Partial matching for employee code
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "employeeinfo":
                            // AND logic for multiple values: Each value must match at least one field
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
                        case "deptname":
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

                        case "designame":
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
                        case "secname":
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
                            // Special handling for dates - we'll keep exact matching for dates
                            // since partial date matching doesn't make much sense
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

                        case "rate":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Rate == null ||
                                        nonNAValues.Any(v => x.Rate != null &&
                                            x.Rate.ToString().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x => x.Rate == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Rate != null &&
                                    values.Any(v => x.Rate.ToString().Contains(v)));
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
                    }
                }
            }

            return await query.CountAsync(token);
        }


        //Mobile
        public async Task<List<EmpListResponseDTO>> GetMEmployeeListAsync(string searchTerm, string department, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            var query = _dbContext.Employees
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.FirstName.ToLower().Contains(searchTerm) ||
                                         x.LastName.ToLower().Contains(searchTerm) ||
                                         x.PrimaryEmail.ToLower().Contains(searchTerm) ||
                                         x.EmployeeCode.ToLower().Contains(searchTerm) ||
                                         x.Line.LineName.ToLower().Contains(searchTerm) ||
                                         x.Floor.FloorName.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(x => x.Department.DeptName.ToLower().Contains(department.ToLower()));
            }

            query = query.Where(x => x.CompanyId == companyId && x.IsDelete == false);

            int totalRecordCount = await query.CountAsync(token);
            int pageCount = (int)Math.Ceiling((decimal)totalRecordCount / size);

            var employees = await query
                .OrderByDescending(x => x.DateAdded)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new EmpListResponseDTO
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    EmployeeCode = x.EmployeeCode,
                    EmployeeType = x.EmployeeType,
                    PrimaryEmail = x.PrimaryEmail,
                    PrimaryMNo = x.PrimaryMNo,
                    DOB = x.DOB != null ? x.DOB.Value.AddHours(6).ToString("yyyy-MM-dd") : null,
                    JoiningDate = x.JoiningDate.HasValue ? x.JoiningDate.Value.AddHours(6).ToString("yyyy-MM-dd") : null,
                    FingerId = x.FingerId,
                    LineName = x.Line.LineName,
                    FloorName = x.Floor.FloorName,
                    DeptName = x.Department.DeptName,
                    SecName = x.Section.SecName,
                    DesigName = x.Designation.DesigName,
                    DepartmentId = x.Department.Id,
                    DesignationId = x.Designation.Id,
                    ShiftId = x.Shift!.Id,
                    ShiftName = x.Shift.ShiftName,
                    PhotoPath = x.PhotoPath,
                    Gender = x.Gender,
                    IsActive = x.IsActive
                })
                .ToListAsync(token);

            return employees;
        }

        // Mobile

        public async Task<EmpListResponseDTO> GetEmployeeDataAsync(string employeeId, CancellationToken token)
        {
            // Fetch the employee data by employeeId
            var employeeData = await _dbContext.Employees
                .Where(x => x.Id == employeeId)
                .Select(x => new EmpListResponseDTO
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    EmpFullName = x.EmpFullName,
                    FatherName = x.FatherName,
                    MotherName = x.MotherName,
                    PhotoPath = x.PhotoPath,
                    EmployeeCode = x.EmployeeCode,
                    EpfNo = x.EpfNo,
                    EmployeeType = x.EmployeeType,
                    FingerId = x.FingerId,
                    OldFingerId = x.OldFingerId,
                    Gender = x.Gender,
                    Religion = x.Religion,
                    MeritalStatus = x.MeritalStatus,
                    Nationality = x.Nationality,
                    BloodGroup = x.BloodGroup,
                    PrimaryEmail = x.PrimaryEmail,
                    SecondaryEmail = x.SecondaryEmail,
                    NID = x.NID,
                    FullNameAsNid = x.FullNameAsNid,
                    Region = x.Region,
                    Title = x.Title,
                    EmpUserId = x.EmpUserId,
                    PassportNumber = x.PassportNumber,
                    JoiningDate = x.JoiningDate.HasValue
                        ? (x.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                            ? ""
                            : x.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                        : "",

                    DOB = x.DOB.HasValue
                        ? (x.DOB.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                            ? ""
                            : x.DOB.Value.ToLocalTime().ToString("dd MMM yyyy"))
                        : "",

                    PassportIssueDate = x.PassportIssueDate.HasValue
                        ? (x.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                            ? ""
                            : x.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                        : "",

                    IncrementDate = x.IncrementDate.HasValue
                    ? (x.IncrementDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.IncrementDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                    ConfirmationDate = x.ConfirmationDate.HasValue
                        ? (x.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                            ? ""
                            : x.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                        : "",

                    ProbationEndDate = x.ProbationEndDate.HasValue
                        ? (x.ProbationEndDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                            ? ""
                            : x.ProbationEndDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                        : "",

                    PromotionDate = x.PromotionDate.HasValue
                    ? (x.PromotionDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.PromotionDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                    ReleaseDate = x.ReleaseDate.HasValue
                    ? (x.ReleaseDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.ReleaseDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                    PrimaryMNo = x.PrimaryMNo ?? "",
                    SecMNo = x.SecMNo ?? "",
                    ShiftId = x.ShiftId,
                    ShiftName = x.Shift.ShiftName,
                    EmergencyContact = x.EmergencyContact ?? "",
                    DepartmentId = x.DepartmentId,
                    DesignationId = x.DesignationId,
                    DesigName = x.Designation.DesigName,
                    DeptName = x.Department.DeptName,
                    SecName = x.Section.SecName,
                    SectionId = x.SectionId,
                    LineId = x.LineId,
                    LineName = x.Line.LineName,
                    FloorId = x.FloorId,
                    FloorName = x.Floor.FloorName,
                    IsActive = x.IsActive,
                    Location = x.Location,
                    EmpSkill = x.EmpSkill,
                    UnitId = x.UnitId,
                    UnitName = x.Unit.UnitName,
                    SubSectionId = x.SubSectionId,
                    SubSectionName = x.SubSection.SubSectionName,
                    CardNo = x.CardNo,
                    Rate = x.Rate,
                    IsExpat = x.IsExpat,
                    Nickname = x.Nickname,
                    EmpStatus = x.EmpStatus,
                    ParentEmployeeId = x.ParentEmployeeId,
                    ParentEmployeeName = _dbContext.Employees
                .Where(p => p.Id == x.ParentEmployeeId)
                .Select(p => p.FirstName + " " + p.LastName)
                .FirstOrDefault()
                })
                .FirstOrDefaultAsync(token);

            return employeeData;
        }

        public async Task<bool> IsEmployeeCodeExistsAsync(string employeeCode, string excludedEmployeeId = null)
        {
            var query = _dbContext.Employees.AsQueryable();

            // If we're updating an employee, exclude that employee from the check
            if (!string.IsNullOrEmpty(excludedEmployeeId))
            {
                query = query.Where(e => e.Id != excludedEmployeeId);
            }

            return await query.AnyAsync(e => e.EmployeeCode == employeeCode);
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee, CancellationToken token)
        {
            try
            {
                // Fetch the existing employee
                var existingEmployee = await _dbContext.Employees.FindAsync(new object[] { employee.Id }, token);

                if (existingEmployee == null)
                {
                    return false;
                }

                // Update fields
                existingEmployee.FirstName = employee.FirstName;
                existingEmployee.LastName = employee.LastName;
                existingEmployee.FatherName = employee.FatherName;
                existingEmployee.MotherName = employee.MotherName;
                existingEmployee.DOB = employee.DOB?.ToUniversalTime();
                existingEmployee.Gender = employee.Gender;
                existingEmployee.Religion = employee.Religion;
                existingEmployee.MeritalStatus = employee.MeritalStatus;
                existingEmployee.Nationality = employee.Nationality;
                existingEmployee.NID = employee.NID;
                existingEmployee.PassportNumber = employee.PassportNumber;
                existingEmployee.PassportIssueDate = employee.PassportIssueDate?.ToUniversalTime();
                existingEmployee.PrimaryMNo = employee.PrimaryMNo;
                existingEmployee.SecMNo = employee.SecMNo;
                existingEmployee.EmergencyContact = employee.EmergencyContact;
                existingEmployee.PrimaryEmail = employee.PrimaryEmail;
                existingEmployee.SalaryProfileId = employee.SalaryProfileId;

                _dbContext.Employees.Update(existingEmployee);
                await _dbContext.SaveChangesAsync(token);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetEmployeeCountAsync(string companyId)
        {
            return await _dbContext.Employees
                .Where(x => x.CompanyId == companyId && !x.IsDelete) // Assuming IsDelete is a boolean
                .CountAsync();
        }

        public async Task<int> GetReleasedThisMonthCountAsync(string companyId)
        {
            var nowLocal = DateTime.Now; // local time
            var currentYear = nowLocal.Year;
            var currentMonth = nowLocal.Month;

            return await _dbContext.Employees
                .Where(e => e.CompanyId == companyId
                            && e.ReleaseDate.HasValue
                            && e.ReleaseDate.Value.ToLocalTime().Year == currentYear
                            && e.ReleaseDate.Value.ToLocalTime().Month == currentMonth)
                .CountAsync();
        }



        public async Task<int> GetActiveEmployeeCountAsync(string companyId)
        {
            return await _dbContext.Employees
                .Where(x => x.CompanyId == companyId && !x.IsDelete && x.IsActive)
                .CountAsync();
        }

        public async Task<int> GetReleaseEmployeeCountAsync(string companyId)
        {
            return await _dbContext.Employees
                .Where(x => x.CompanyId == companyId && !x.IsDelete && !x.IsActive)
                .CountAsync();
        }

        public async Task<int> GetNewJoiningsCurrentMonthCountAsync(string companyId)
        {
            var nowLocal = DateTime.Now; // local time
            var currentYear = nowLocal.Year;
            var currentMonth = nowLocal.Month;

            return await _dbContext.Employees
                .Where(x => x.CompanyId == companyId &&
                            !x.IsDelete && // Ensure not deleted
                            x.JoiningDate.HasValue &&
                            x.JoiningDate.Value.ToLocalTime().Year == currentYear &&
                            x.JoiningDate.Value.ToLocalTime().Month == currentMonth)
                .CountAsync();
        }




        public async Task<List<DesignationViewModel>> GetDesignationlistAsync(string departmentId, CancellationToken token)
        {
            var designationData = await _dbContext.Designations
                .Where(x => x.DepartmentId == departmentId)
                .Select(d => new DesignationViewModel
                {
                    Id = d.Id,
                    Name = d.DesigName
                })
                .ToListAsync(token);

            return designationData;
        }

        public async Task<List<SelectListdto>> GetAllEmployees(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.Employees.AsQueryable();
            query = query.Where(x => x.CompanyId == companyId && !x.IsDelete && x.IsActive);
            // Create a list to hold the results
            var resultList = new List<SelectListdto>();

            // Add the "Select All" option at the beginning
            //resultList.Add(new SelectListdto
            //{
            //    Id = "all", // or any appropriate identifier
            //    Text = "Select All" // Text for the "Select All" option
            //});

            // Check if searchTerm is null or empty, if so load the first 10 employees
            if (string.IsNullOrEmpty(searchTerm))
            {
                var firstTenEmployees = await query.Take(10).Select(e => new SelectListdto
                {
                    Id = e.Id,
                    Text = $"{e.FirstName} {e.LastName} -- [{e.EmployeeCode}]" // Concatenated name
                }).ToListAsync(token);

                // Add first ten employees to the result list after the "Select All" option
                resultList.AddRange(firstTenEmployees);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                var matchingEmployees = await query.Where(e =>
                    (e.FirstName + " " + e.LastName).ToLower().Contains(lowerCaseSearchTerm) ||
                    e.EmployeeCode.ToLower().Equals(lowerCaseSearchTerm))
                    .Select(e => new SelectListdto
                    {
                        Id = e.Id,
                        Text = $"{e.FirstName} {e.LastName} -- [{e.EmployeeCode}]" // Concatenated name
                    }).ToListAsync(token);

                // Add matching employees to the result list after the "Select All" option
                resultList.AddRange(matchingEmployees);
            }

            return resultList;
        }

        public async Task<List<SelectListdto>> GetAllEmployeeslist(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.Employees.AsQueryable();
            query = query.Where(x => x.CompanyId == companyId);
            // Create a list to hold the results
            var resultList = new List<SelectListdto>();

            // Check if searchTerm is null or empty, if so load the first 10 employees
            if (string.IsNullOrEmpty(searchTerm))
            {
                var firstTenEmployees = await query.Take(10).Select(e => new SelectListdto
                {
                    Id = e.Id,
                    Text = $"{e.EmployeeCode} {e.FirstName} {e.LastName}" // Concatenated name
                }).ToListAsync(token);

                // Add first ten employees to the result list
                resultList.AddRange(firstTenEmployees);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                var matchingEmployees = await query.Where(e =>
                    (e.FirstName + " " + e.LastName).ToLower().Contains(lowerCaseSearchTerm) ||
                    e.EmployeeCode.ToLower().Contains(lowerCaseSearchTerm))
                    .Select(e => new SelectListdto
                    {
                        Id = e.Id,
                        Text = $"{e.EmployeeCode} {e.FirstName} {e.LastName}" // Concatenated name
                    }).ToListAsync(token);

                // Add matching employees to the result list
                resultList.AddRange(matchingEmployees);
            }

            return resultList;
        }

        public async Task<List<SelectListdto>> GetAllEmployeesCodelist(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.Employees.Where(x => x.CompanyId == companyId && x.IsActive && !x.IsDelete);
            // Create a list to hold the results
            var resultList = new List<SelectListdto>();

            // Check if searchTerm is null or empty, if so load the first 10 employees
            if (string.IsNullOrEmpty(searchTerm))
            {
                var firstTenEmployeesCode = await query.Take(10).Select(e => new SelectListdto
                {
                    Id = e.Id,
                    Text = e.EmployeeCode // Concatenated name
                }).ToListAsync(token);

                // Add first ten employees to the result list
                resultList.AddRange(firstTenEmployeesCode);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                var matchingEmployees = await query.Where(e =>
                    (e.FirstName + " " + e.LastName).ToLower().Contains(lowerCaseSearchTerm) ||
                    e.EmployeeCode.ToLower().Contains(lowerCaseSearchTerm))
                    .Select(e => new SelectListdto
                    {
                        Id = e.Id,
                        Text = e.EmployeeCode // Concatenated name
                    }).ToListAsync(token);

                // Add matching employees to the result list
                resultList.AddRange(matchingEmployees);
            }

            return resultList;
        }

        //public async Task<List<Employee>> GetAllEmployeesByCompanyId(string companyId, CancellationToken token)
        //{
        //    return await _dbContext.Employees
        //        .Where(e => e.CompanyId == companyId)
        //        .ToListAsync(token);
        //}

        public async Task<EmployeeDto> GetEmployeeByIdAsync(string id, CancellationToken cancellationToken)
        {
            var employee = await _dbContext.Employees
                .AsNoTracking() // Optional: Disable tracking for performance
                .Include(e => e.Designation)
                .Include(e => e.Department)// Include the Designation navigation property
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            if (employee == null)
            {
                return null; // Return null if employee not found
            }

            // Map Employee to EmployeeDto
            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                EmployeeCode = employee.EmployeeCode,
                EmployeeType = employee.EmployeeType,
                FatherName = employee.FatherName,
                MotherName = employee.MotherName,
                IsActive = employee.IsActive,
                DOB = employee.DOB,
                PhotoPath = employee.PhotoPath,
                Gender = employee.Gender,
                Religion = employee.Religion,
                MeritalStatus = employee.MeritalStatus,
                Nationality = employee.Nationality,
                NID = employee.NID,
                PassportNumber = employee.PassportNumber,
                PassportIssueDate = employee.PassportIssueDate,
                DOBText = employee.DOB.HasValue
                    ? employee.DOB.Value.ToLocalTime().ToString("dd MMM yyyy")
                    : string.Empty,

                PassportIssueDateText = employee.PassportIssueDate.HasValue
                    ? employee.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy")
                    : string.Empty,
                PrimaryMNo = employee.PrimaryMNo,
                SecMNo = employee.SecMNo,
                EmergencyContact = employee.EmergencyContact,
                PrimaryEmail = employee.PrimaryEmail,
                BloodGroup = employee.BloodGroup,
                Designation = employee.Designation?.DesigName, // Map the Designation name
                DesignationId = employee.DesignationId,
                Department = employee.Department?.DeptName,
                DepartmentId = employee.DepartmentId,
                EmpSkill = employee.EmpSkill,
            };
        }


        public async Task<EmployeeDto> GetEmployeeByCodeAsync(string employeeCode, string companyid, CancellationToken cancellationToken)
        {
            var employee = await _dbContext.Employees
                .AsNoTracking() // Optional: Disable tracking for performance
                .Include(e => e.Designation)
                .Include(e => e.Department)// Include the Designation navigation property
                .FirstOrDefaultAsync(e => e.EmployeeCode == employeeCode && e.CompanyId == companyid, cancellationToken);

            if (employee == null)
            {
                return null; // Return null if employee not found
            }

            // Map Employee to EmployeeDto
            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                EmployeeCode = employee.EmployeeCode,
                FatherName = employee.FatherName,
                MotherName = employee.MotherName,
                IsActive = employee.IsActive,
                DOB = employee.DOB,
                PhotoPath = employee.PhotoPath,
                Gender = employee.Gender,
                Religion = employee.Religion,
                MeritalStatus = employee.MeritalStatus,
                Nationality = employee.Nationality,
                NID = employee.NID,
                PassportNumber = employee.PassportNumber,
                PassportIssueDate = employee.PassportIssueDate,
                PrimaryMNo = employee.PrimaryMNo,
                SecMNo = employee.SecMNo,
                EmergencyContact = employee.EmergencyContact,
                PrimaryEmail = employee.PrimaryEmail,
                BloodGroup = employee.BloodGroup,
                Designation = employee.Designation?.DesigName, // Map the Designation name
                DesignationId = employee.DesignationId,
                Department = employee.Department?.DeptName,
                DepartmentId = employee.DepartmentId,
                EmpSkill = employee.EmpSkill,
            };
        }

        public async Task UpdateEmployeeAsync(EmployeeDto employeeDto, CancellationToken cancellationToken)
        {
            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e => e.Id == employeeDto.Id, cancellationToken);

            if (employee == null)
            {
                throw new Exception("Employee not found.");
            }

            // Map EmployeeDto to Employee entity
            employee.FirstName = employeeDto.FirstName;
            employee.LastName = employeeDto.LastName;
            employee.FatherName = employeeDto.FatherName;
            employee.MotherName = employeeDto.MotherName;
            employee.DOB = employeeDto.DOB;
            employee.Gender = employeeDto.Gender;
            employee.Religion = employeeDto.Religion;
            employee.MeritalStatus = employeeDto.MeritalStatus;
            employee.Nationality = employeeDto.Nationality;
            employee.NID = employeeDto.NID;
            employee.PassportNumber = employeeDto.PassportNumber;
            employee.PassportIssueDate = employeeDto.PassportIssueDate;
            employee.PrimaryMNo = employeeDto.PrimaryMNo;
            employee.SecMNo = employeeDto.SecMNo;
            employee.EmergencyContact = employeeDto.EmergencyContact;
            employee.PrimaryEmail = employeeDto.PrimaryEmail;
            employee.BloodGroup = employeeDto.BloodGroup;

            // Save changes
            _dbContext.Employees.Update(employee);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<string?> GetEmployeeId(string userId, string comId, CancellationToken token)
        {
            return await _dbContext.Employees
                .Where(x => x.CompanyId == comId && x.EmpUserId == userId && !x.IsDelete && x.IsActive)
                .Select(x => x.Id)
                .SingleOrDefaultAsync(token);
        }

        public IQueryable<Employee> Query()
        {
            return _dbContext.Set<Employee>().AsQueryable();
        }

        public async Task<PaginatedEmployeeResultDTO> GetFilteredEmployees(string dropdownSearch, string empId, int pageNo, int pageSize, string comId, CancellationToken token)
        {
            // If dropdownSearch is null or empty, we don't need to apply any filtering
            var lowercaseSearch = string.IsNullOrEmpty(dropdownSearch) ? null : dropdownSearch.ToLower();

            // Start the query by filtering the employees based on CompanyId and IsActive
            var employeesQuery = _dbContext.Employees
                .Include(x => x.Department)
                .Include(x => x.Designation)
                .Where(x => x.IsActive && x.CompanyId == comId);

            // Exclude the employee with the specified empId if it's not null or empty
            if (!string.IsNullOrEmpty(empId))
            {
                employeesQuery = employeesQuery.Where(x => x.Id != empId);
            }

            // Apply dropdown search filtering if it's not empty
            if (!string.IsNullOrEmpty(dropdownSearch))
            {
                employeesQuery = employeesQuery.Where(x =>
                    (x.FirstName != null && x.FirstName.ToLower().Contains(lowercaseSearch)) ||
                    (x.LastName != null && x.LastName.ToLower().Contains(lowercaseSearch)) ||
                    (x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(lowercaseSearch)) ||
                    (x.Department != null && x.Department.DeptName != null && x.Department.DeptName.ToLower().Contains(lowercaseSearch)) ||
                    (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowercaseSearch))
                );
            }

            // Get the total record count for pagination
            var totalRecordCount = await employeesQuery.CountAsync();

            // Calculate the total page count
            var pageCount = (int)Math.Ceiling((double)totalRecordCount / pageSize);

            // Pagination: skip and take based on the page number and size
            var paginatedEmployees = await employeesQuery
                .OrderByDescending(x => x.Id)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeType = e.EmployeeType,
                    Name = e.FirstName + " " + e.LastName + " (" + e.EmployeeCode + ")" +
                           "\n" + (e.Designation != null ? e.Designation.DesigName : "No Designation"),
                    Department = e.Department != null ? e.Department.DeptName : "No Department",
                    Designation = e.Designation != null ? e.Designation.DesigName : "No Designation",
                    Gender = e.Gender != null ? e.Gender : "No Gender", // for leave
                    EmployeeStatus = e.EmpStatus != null ? e.EmpStatus : "No Status",
                })
                .ToListAsync(token);

            // Return the result using the DTO for paginated data
            return new PaginatedEmployeeResultDTO
            {
                Employees = paginatedEmployees,
                TotalRecordCount = totalRecordCount,
                PageCount = pageCount
            };
        }

        public Task<List<SelectListdto>> GetEmployeeName(string searchTerm, string companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public async Task<List<AttendanceProcessedDataVM>> Test()
        {
            return await _dbContext.attendanceprocesseddata.ToListAsync();
        }

        public async Task<EmpJobCardInfoDto?> GetEmpJobCardInfoAsync(string employeeId, string companyId, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(employeeId) || string.IsNullOrWhiteSpace(companyId))
            {
                throw new ArgumentException("EmployeeId and CompanyId cannot be null or empty.");
            }

            // Fetch the employee data by employeeId and companyId
            var employeeData = await _dbContext.Employees
                .Where(e => e.Id == employeeId && e.CompanyId == companyId)
                .Select(e => new EmpJobCardInfoDto
                {
                    EmployeeId = e.Id,
                    EmployeeCode = e.EmployeeCode ?? string.Empty,
                    EmployeeType = e.EmployeeType ?? string.Empty,
                    EmployeeStatus = e.EmpStatus ?? string.Empty,
                    Gender = e.Gender ?? string.Empty,
                    BloodGroup = e.BloodGroup ?? string.Empty,
                    FirstName = e.FirstName ?? string.Empty,
                    LastName = e.LastName ?? string.Empty,
                    Designation = e.Designation != null ? e.Designation.DesigName : string.Empty, // Handle null Designation
                    Department = e.Department != null ? e.Department.DeptName : string.Empty,   // Handle null Department
                    Section = e.Section != null ? e.Section.SecName : string.Empty,   // Handle null Section
                    Grade = e.Designation.Grade != null ? e.Designation.Grade.GradeName : string.Empty,   // Handle null Section
                    Floor = e.Floor != null ? e.Floor.FloorName : string.Empty,   // Handle null Section
                    Line = e.Line != null ? e.Line.LineName : string.Empty,   // Handle null Section
                    Nationality = e.Nationality ?? string.Empty, // Assuming BloodGroup is mapped to Nationality
                    OfficeLocation = e.Location ?? string.Empty,
                    Phone = e.PrimaryMNo ?? string.Empty,
                    Email = e.PrimaryEmail ?? string.Empty,
                    JoiningDate = e.JoiningDate, // Will be null if database value is null
                    ReleaseDate = e.PromotionDate // Assuming this is correct; will be null if database value is null
                })
                .FirstOrDefaultAsync(token);

            return employeeData;
        }

        // Mobile Employee Implement
        public async Task<List<MemberDto>> GetPagedEmployeesAsync(int pageNo, int pageSize)
        {
            return await _dbContext.Employees
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new MemberDto
                {
                    Id = e.Id,
                    Name = e.FirstName!,
                    ImageUrl = e.PhotoPath!,
                    Image64 = null,
                    Designation = e.Designation!.DesigName,
                    Department = e.Department!.DeptName,
                    Email = e.PrimaryEmail!,
                    Phone = e.PrimaryMNo!,
                    //IsFollowing = e.IsFollowing
                })
                .ToListAsync();
        }

        public async Task<(string? DesignationId, string? DepartmentId)> GetDesignationAndDepartmentByEmployeeIdAsync(string employeeId)
        {
            var employee = await _dbContext.Set<Employee>()
                .Where(e => e.Id == employeeId) // Assuming `Id` is the primary key for `Employee`
                .Select(e => new { e.DesignationId, e.DepartmentId })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            return (employee.DesignationId, employee.DepartmentId);
        }

        public async Task<(List<Employee> Added, List<Employee> Updated)> AddOrUpdateEmployeesAsync(List<EmpListUploadDto> employeeDtos, string userId, string companyId, CancellationToken token)
        {
            var employeesToAdd = new List<Employee>();
            var employeesToUpdate = new List<Employee>();

            // Fetch all existing employees by their codes
            var employeeCodes = employeeDtos.Select(dto => dto.EmployeeCode).ToList();
            var existingEmployees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && employeeCodes.Contains(e.EmployeeCode))
                .ToDictionaryAsync(e => e.EmployeeCode, e => e, token);

            foreach (var dto in employeeDtos)
            {
                // Check if employee already exists
                if (existingEmployees.TryGetValue(dto.EmployeeCode, out var existingEmployee))
                {
                    // Update only provided fields, preserving existing data for empty or "N/A" fields
                    if (!string.IsNullOrWhiteSpace(dto.FirstName) && dto.FirstName != "No Name")
                        existingEmployee.FirstName = dto.FirstName;
                    if (!string.IsNullOrWhiteSpace(dto.LastName) && dto.LastName != "")
                        existingEmployee.LastName = dto.LastName;
                    if (!string.IsNullOrWhiteSpace(dto.FatherName) && dto.FatherName != "N/A")
                        existingEmployee.FatherName = dto.FatherName;
                    if (!string.IsNullOrWhiteSpace(dto.MotherName) && dto.MotherName != "N/A")
                        existingEmployee.MotherName = dto.MotherName;
                    if (!string.IsNullOrWhiteSpace(dto.EmpFullName) && dto.EmpFullName != "")
                        existingEmployee.EmpFullName = dto.EmpFullName;
                    if (!string.IsNullOrWhiteSpace(dto.Title) && dto.Title != "")
                        existingEmployee.Title = dto.Title;
                    if (!string.IsNullOrWhiteSpace(dto.EpfNo) && dto.EpfNo != "")
                        existingEmployee.EpfNo = dto.EpfNo;
                    if (!string.IsNullOrWhiteSpace(dto.EmployeeType) && dto.EmployeeType != "N/A")
                        existingEmployee.EmployeeType = dto.EmployeeType;
                    if (!string.IsNullOrWhiteSpace(dto.FingerId) && dto.FingerId != "")
                        existingEmployee.FingerId = dto.FingerId;
                    if (!string.IsNullOrWhiteSpace(dto.OldFingerId) && dto.OldFingerId != "")
                        existingEmployee.OldFingerId = dto.OldFingerId;
                    if (!string.IsNullOrWhiteSpace(dto.Gender) && dto.Gender != "")
                        existingEmployee.Gender = dto.Gender;
                    if (!string.IsNullOrWhiteSpace(dto.Religion) && dto.Religion != "")
                        existingEmployee.Religion = dto.Religion;
                    if (!string.IsNullOrWhiteSpace(dto.MeritalStatus) && dto.MeritalStatus != "")
                        existingEmployee.MeritalStatus = dto.MeritalStatus;
                    if (!string.IsNullOrWhiteSpace(dto.Nationality) && dto.Nationality != "")
                        existingEmployee.Nationality = dto.Nationality;
                    if (!string.IsNullOrWhiteSpace(dto.NID) && dto.NID != "")
                        existingEmployee.NID = dto.NID;
                    if (!string.IsNullOrWhiteSpace(dto.FullNameAsNid) && dto.FullNameAsNid != "")
                        existingEmployee.FullNameAsNid = dto.FullNameAsNid;
                    if (!string.IsNullOrWhiteSpace(dto.Region) && dto.Region != "")
                        existingEmployee.Region = dto.Region;
                    if (!string.IsNullOrWhiteSpace(dto.PassportNumber) && dto.PassportNumber != "")
                        existingEmployee.PassportNumber = dto.PassportNumber;
                    if (!string.IsNullOrWhiteSpace(dto.PrimaryMNo) && dto.PrimaryMNo != "")
                        existingEmployee.PrimaryMNo = dto.PrimaryMNo;
                    if (!string.IsNullOrWhiteSpace(dto.SecMNo) && dto.SecMNo != "")
                        existingEmployee.SecMNo = dto.SecMNo;
                    if (!string.IsNullOrWhiteSpace(dto.EmergencyContact) && dto.EmergencyContact != "")
                        existingEmployee.EmergencyContact = dto.EmergencyContact;
                    if (!string.IsNullOrWhiteSpace(dto.PrimaryEmail) && dto.PrimaryEmail != "")
                        existingEmployee.PrimaryEmail = dto.PrimaryEmail;
                    if (!string.IsNullOrWhiteSpace(dto.SecondaryEmail) && dto.SecondaryEmail != "")
                        existingEmployee.SecondaryEmail = dto.SecondaryEmail;
                    if (!string.IsNullOrWhiteSpace(dto.BloodGroup) && dto.BloodGroup != "")
                        existingEmployee.BloodGroup = dto.BloodGroup;
                    if (!string.IsNullOrWhiteSpace(dto.JobTitle) && dto.JobTitle != "")
                        existingEmployee.JobTitle = dto.JobTitle;
                    if (!string.IsNullOrWhiteSpace(dto.Location) && dto.Location != "")
                        existingEmployee.Location = dto.Location;
                    if (!string.IsNullOrWhiteSpace(dto.EmpSkill) && dto.EmpSkill != "")
                        existingEmployee.EmpSkill = dto.EmpSkill;
                    if (!string.IsNullOrWhiteSpace(dto.CardNo) && dto.CardNo != "")
                        existingEmployee.CardNo = dto.CardNo;
                    if (!string.IsNullOrWhiteSpace(dto.Rate) && dto.Rate != "")
                        existingEmployee.Rate = dto.Rate;
                    if (!string.IsNullOrWhiteSpace(dto.Nickname) && dto.Nickname != "")
                        existingEmployee.Nickname = dto.Nickname;
                    if (!string.IsNullOrWhiteSpace(dto.EmpStatus) && dto.EmpStatus != "Probation")
                        existingEmployee.EmpStatus = dto.EmpStatus;

                    // Update DateTime fields only if provided
                    if (dto.JoiningDate.HasValue)
                        existingEmployee.JoiningDate = dto.JoiningDate;
                    if (dto.DOB.HasValue)
                        existingEmployee.DOB = dto.DOB;
                    if (dto.PassportIssueDate.HasValue)
                        existingEmployee.PassportIssueDate = dto.PassportIssueDate;
                    if (dto.IncrementDate.HasValue)
                        existingEmployee.IncrementDate = dto.IncrementDate;
                    if (dto.ConfirmationDate.HasValue)
                        existingEmployee.ConfirmationDate = dto.ConfirmationDate;
                    if (dto.PromotionDate.HasValue)
                        existingEmployee.PromotionDate = dto.PromotionDate;
                    if (dto.ProbationEndDate.HasValue)
                        existingEmployee.ProbationEndDate = dto.ProbationEndDate;
                    if (dto.ReleaseDate.HasValue && !existingEmployee.ReleaseDate.HasValue)
                        existingEmployee.ReleaseDate = dto.ReleaseDate;

                    // Update IDs only if provided
                    if (dto.SalaryProfileId.HasValue)
                        existingEmployee.SalaryProfileId = dto.SalaryProfileId;
                    if (!string.IsNullOrEmpty(dto.DepartmentId))
                        existingEmployee.DepartmentId = dto.DepartmentId;
                    if (!string.IsNullOrEmpty(dto.DesignationId))
                        existingEmployee.DesignationId = dto.DesignationId;
                    if (!string.IsNullOrEmpty(dto.SectionId))
                        existingEmployee.SectionId = dto.SectionId;
                    if (!string.IsNullOrEmpty(dto.SubSectionId))
                        existingEmployee.SubSectionId = dto.SubSectionId;
                    if (!string.IsNullOrEmpty(dto.LineId))
                        existingEmployee.LineId = dto.LineId;
                    if (!string.IsNullOrEmpty(dto.FloorId))
                        existingEmployee.FloorId = dto.FloorId;
                    if (!string.IsNullOrEmpty(dto.UnitId))
                        existingEmployee.UnitId = dto.UnitId;
                    if (!string.IsNullOrEmpty(dto.ShiftId))
                        existingEmployee.ShiftId = dto.ShiftId;
                    if (!string.IsNullOrEmpty(dto.ParentEmployeeName))
                        existingEmployee.ParentEmployeeId = dto.ParentEmployeeName;

                    // Update boolean fields only if provided
                    if (dto.IsActive.HasValue)
                        existingEmployee.IsActive = dto.IsActive.Value;
                    if (dto.IsExpat.HasValue)
                        existingEmployee.IsExpat = dto.IsExpat.Value;

                    existingEmployee.CompanyId = companyId;
                    existingEmployee.CreatedByUserId = userId;

                    employeesToUpdate.Add(existingEmployee);
                }
                else
                {
                    // Create new employee with defaults for null fields
                    var employee = new Employee
                    {
                        FirstName = dto.FirstName,
                        LastName = dto.LastName,
                        FatherName = string.IsNullOrEmpty(dto.FatherName) ? "" : dto.FatherName,
                        MotherName = string.IsNullOrEmpty(dto.MotherName) ? "" : dto.MotherName,
                        EmpFullName = string.IsNullOrEmpty(dto.EmpFullName) ? "" : dto.EmpFullName,
                        Title = string.IsNullOrEmpty(dto.Title) ? "" : dto.Title,
                        EmployeeCode = dto.EmployeeCode,
                        EpfNo = dto.EpfNo,
                        EmployeeType = dto.EmployeeType,
                        FingerId = string.IsNullOrEmpty(dto.FingerId) ? "" : dto.FingerId,
                        OldFingerId = string.IsNullOrEmpty(dto.OldFingerId) ? "" : dto.OldFingerId,
                        Gender = string.IsNullOrEmpty(dto.Gender) ? "" : dto.Gender,
                        Religion = string.IsNullOrEmpty(dto.Religion) ? "" : dto.Religion,
                        MeritalStatus = string.IsNullOrEmpty(dto.MeritalStatus) ? "" : dto.MeritalStatus,
                        Nationality = string.IsNullOrEmpty(dto.Nationality) ? "" : dto.Nationality,
                        NID = string.IsNullOrEmpty(dto.NID) ? "" : dto.NID,
                        FullNameAsNid = string.IsNullOrEmpty(dto.FullNameAsNid) ? "" : dto.FullNameAsNid,
                        Region = string.IsNullOrEmpty(dto.Region) ? "" : dto.Region,
                        PassportNumber = string.IsNullOrEmpty(dto.PassportNumber) ? "" : dto.PassportNumber,
                        PrimaryMNo = string.IsNullOrEmpty(dto.PrimaryMNo) ? "" : dto.PrimaryMNo,
                        SecMNo = string.IsNullOrEmpty(dto.SecMNo) ? "" : dto.SecMNo,
                        EmergencyContact = string.IsNullOrEmpty(dto.EmergencyContact) ? "" : dto.EmergencyContact,
                        PrimaryEmail = string.IsNullOrEmpty(dto.PrimaryEmail) ? "" : dto.PrimaryEmail,
                        SecondaryEmail = string.IsNullOrEmpty(dto.SecondaryEmail) ? "" : dto.SecondaryEmail,
                        BloodGroup = string.IsNullOrEmpty(dto.BloodGroup) ? "" : dto.BloodGroup,
                        JoiningDate = dto.JoiningDate,
                        DOB = dto.DOB,
                        PassportIssueDate = dto.PassportIssueDate ?? DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                        IncrementDate = dto.IncrementDate ?? DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                        ConfirmationDate = dto.ConfirmationDate ?? DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                        PromotionDate = dto.PromotionDate ?? DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                        ProbationEndDate = dto.ProbationEndDate ?? DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc),
                        SalaryProfileId = dto.SalaryProfileId,
                        DepartmentId = dto.DepartmentId,
                        DesignationId = dto.DesignationId,
                        SectionId = dto.SectionId,
                        LineId = dto.LineId,
                        FloorId = dto.FloorId,
                        UnitId = dto.UnitId,
                        ShiftId = dto.ShiftId,
                        ParentEmployeeId = dto.ParentEmployeeName,
                        SubSectionId = dto.SubSectionId,
                        JobTitle = string.IsNullOrEmpty(dto.JobTitle) ? "" : dto.JobTitle,
                        Location = string.IsNullOrEmpty(dto.Location) ? "" : dto.Location,
                        EmpSkill = string.IsNullOrEmpty(dto.EmpSkill) ? "" : dto.EmpSkill,
                        CardNo = string.IsNullOrEmpty(dto.CardNo) ? "" : dto.CardNo,
                        Rate = string.IsNullOrEmpty(dto.Rate) ? "" : dto.Rate,
                        Nickname = string.IsNullOrEmpty(dto.Nickname) ? "" : dto.Nickname,
                        EmpStatus = string.IsNullOrEmpty(dto.EmpStatus) ? "Probation" : dto.EmpStatus,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        IsActive = dto.IsActive ?? true,
                        IsExpat = dto.IsExpat ?? false,
                    };
                    employeesToAdd.Add(employee);
                }

                // Check for cancellation
                token.ThrowIfCancellationRequested();
            }

            // Update existing employees
            if (employeesToUpdate.Any())
            {
                _dbContext.Employees.UpdateRange(employeesToUpdate);
            }

            // Add new employees
            if (employeesToAdd.Any())
            {
                await _dbContext.Employees.AddRangeAsync(employeesToAdd, token);
            }

            // Return the lists so the controller knows which was added/updated
            return (employeesToAdd, employeesToUpdate);
        }
        public async Task<Dictionary<string, Employee>> GetEmployeesByCodesAsync(
            List<string> employeeCodes, string companyId, CancellationToken token)
        {
            // Filter out null/empty codes before querying
            var validCodes = employeeCodes
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .ToList();

            if (!validCodes.Any())
                return new Dictionary<string, Employee>(StringComparer.OrdinalIgnoreCase);

            return await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && validCodes.Contains(e.EmployeeCode))
                .Where(e => !string.IsNullOrEmpty(e.EmployeeCode)) // ensure no nulls from DB
                .ToDictionaryAsync(e => e.EmployeeCode, e => e, StringComparer.OrdinalIgnoreCase, token);
        }


        public async Task<bool> IsEmployeeCodeExistsUnderCompanyAsync(string employeeCode, string companyId)
        {
            var query = _dbContext.Employees.AsQueryable();

            // Filter by companyId
            query = query.Where(e => e.CompanyId == companyId);

            // Check if the employee code exists under the companyId
            return await query.AnyAsync(e => e.EmployeeCode == employeeCode);
        }

        public async Task<bool> IsEmployeeCodeExistsForOtherEmployeeAsync(string employeeCode, string companyId, string id)
        {
            var query = _dbContext.Employees.AsQueryable();

            // Filter by companyId and exclude the employee with the given id
            query = query.Where(e => e.CompanyId == companyId && e.Id != id);

            // Check if the employee code exists under the companyId, excluding the provided id
            return await query.AnyAsync(e => e.EmployeeCode == employeeCode);
        }
        public async Task<bool> IsUserAssignedAlready(string empuserid, string comid)
        {
            var query = _dbContext.Employees.AsQueryable();
            query = query.Where(e => e.EmpUserId == empuserid && e.CompanyId == comid);
            if (query != null)
            {
                return true;
            }
            return false;
        }
        public async Task<List<string>> GetAllUsers(string comid)
        {
            var userIds = await _dbContext.Employees
                .Where(e => e.CompanyId == comid)
                .Select(e => e.EmpUserId)
                .ToListAsync();

            return userIds;
        }



        public async Task<IEnumerable<DepartmentStatisticsDTO>> GetDepartmentStatisticsAsync(string companyId, DateTime checkDate, float timezoneOffset, string searchQuery, CancellationToken token)
        {
            try
            {
                // Query for all departments
                var allDepartments = await _dbContext.Departments
                    .Where(d => d.CompanyId == companyId && d.DeptName.ToLower().Contains(searchQuery.ToLower()))
                    .Select(d => new
                    {
                        DepartmentId = d.Id,
                        DepartmentName = d.DeptName
                    })
                    .ToListAsync(token);

                // Add an empty department to represent outlier employees
                allDepartments.Add(new
                {
                    DepartmentId = "N/A",
                    DepartmentName = "Other"
                });

                // Query for employees
                var departmentEmployees = await _dbContext.Employees
                    .Where(e => e.CompanyId == companyId && e.DepartmentId != null)
                    .Select(e => new
                    {
                        DepartmentId = e.DepartmentId,
                        EmployeeId = e.Id,
                        Gender = e.Gender
                    })
                    .ToListAsync(token);

                // Query for attendance data
                var attendanceData = await _dbContext.attendanceprocesseddata
                    .Where(a => a.CompanyId == companyId && a.PunchDate.HasValue && a.PunchDate.Value.Date == checkDate.ToUniversalTime().Date)
                    .Select(a => new
                    {
                        DepartmentId = string.IsNullOrEmpty(a.DepartmentId) ? "N/A" : a.DepartmentId,
                        Status = a.Status,
                        DefaultStatus = a.DefaultStatus,
                        EmployeeId = a.EmployeeId,
                        PunchDate = a.PunchDate.HasValue ? a.PunchDate.Value.AddHours(timezoneOffset) : (DateTime?)null
                    })
                    .ToListAsync(token);

                // Join data from deptEmployees and attendanceData
                var combinedDeptData = attendanceData.GroupJoin(departmentEmployees,
                    ad => ad.EmployeeId,
                    de => de.EmployeeId,
                    (ad, deGroup) => new { ad, deGroup })
                    .SelectMany(
                        x => x.deGroup.DefaultIfEmpty(),
                        (x, de) => new
                    {
                        DepartmentId = allDepartments.Select(dept => dept.DepartmentId).ToList().Contains(x.ad.DepartmentId) ? x.ad.DepartmentId : "N/A",
                        EmployeeId = x.ad.EmployeeId,
                        Gender = de?.Gender,
                        Status = x.ad.Status,
                        DefaultStatus = x.ad.DefaultStatus,
                        PunchDate = x.ad.PunchDate
                    }).ToList();

                // Pre-fetch leave statuses for comparison
                var leaveStatuses = await _dbContext.Leaves
                    .Where(l => l.CompanyId == companyId)
                    .Select(l => l.DisplayName)
                    .ToListAsync(token);

                // Combine and calculate statistics
                var statistics = allDepartments
                    .Select(dept =>
                    {
                        // var deptEmployees = departmentEmployees.Where(e => e.DepartmentId == dept.DepartmentId);
                        // var deptAttendance = attendanceData.Where(a => a.DepartmentId == dept.DepartmentId);
                        var currentDept = combinedDeptData.Where(cdd => cdd.DepartmentId == dept.DepartmentId);
                        
                        return new DepartmentStatisticsDTO
                        {
                            DepartmentId = dept.DepartmentId,
                            DepartmentName = dept.DepartmentName,
                            TotalEmployees = currentDept.Count(),
                            MaleCount = currentDept.Count(e => string.Equals(e.Gender, "male", StringComparison.OrdinalIgnoreCase) ||
                                                                 string.Equals(e.Gender, "m", StringComparison.OrdinalIgnoreCase)),
                            FemaleCount = currentDept.Count(e => string.Equals(e.Gender, "female", StringComparison.OrdinalIgnoreCase) ||
                                                                   string.Equals(e.Gender, "f", StringComparison.OrdinalIgnoreCase)),
                            OtherGenderCount = currentDept.Count(e => !string.Equals(e.Gender, "male", StringComparison.OrdinalIgnoreCase) &&
                                                                   !string.Equals(e.Gender, "m", StringComparison.OrdinalIgnoreCase) &&
                                                                   !string.Equals(e.Gender, "female", StringComparison.OrdinalIgnoreCase) &&
                                                                   !string.Equals(e.Gender, "f", StringComparison.OrdinalIgnoreCase)),
                            PresentCount = currentDept.Count(a => a.DefaultStatus == "P" || a.Status == "P."),
                            AbsentCount = currentDept.Count(a => a.DefaultStatus == "A"),
                            LateCount = currentDept.Count(a => a.DefaultStatus == "L"),
                            LeaveCount = currentDept.Count(a => leaveStatuses.Contains(a.DefaultStatus)),
                            OffDayCount = currentDept.Count(a => a.DefaultStatus == "W")
                        };
                    })
                    .ToList();

                // Calculate total department count
                int departmentCount = statistics.Count;

                // Add summary row
                var summaryRow = new DepartmentStatisticsDTO
                {
                    DepartmentId = "Total",
                    DepartmentName = $"Total Departments: {departmentCount}",
                    TotalEmployees = statistics.Sum(s => s.TotalEmployees),
                    MaleCount = statistics.Sum(s => s.MaleCount),
                    FemaleCount = statistics.Sum(s => s.FemaleCount),
                    OtherGenderCount = statistics.Sum(s => s.OtherGenderCount),
                    PresentCount = statistics.Sum(s => s.PresentCount),
                    AbsentCount = statistics.Sum(s => s.AbsentCount),
                    LateCount = statistics.Sum(s => s.LateCount),
                    LeaveCount = statistics.Sum(s => s.LeaveCount),
                    OffDayCount = statistics.Sum(s => s.OffDayCount),
                    PresentPercentage = string.Empty,
                    OffDayPercentage = string.Empty,
                    LatePercentage = string.Empty,
                    LeavePercentage = string.Empty,
                    AbsentPercentage = string.Empty,
                };

                statistics.Add(summaryRow);

                return statistics;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PaginatedList<DailyAttendanceDTO>> GetDailyAttendanceList(string companyId, DateTime? from, DateTime to, int pageNumber, int pageSize, string searchTerm, float timezoneOffset, CancellationToken token)
        {
            try
            {
                var query = _dbContext.Employees
                               .Where(e => e.CompanyId == companyId)
                               .Select(e => new
                               {
                                   EmployeeId = e.Id,
                                   EmployeeName = e.FirstName + " " + e.LastName,
                                   PhotoPath = e.PhotoPath,
                                   EmpCode = e.EmployeeCode != null ? e.EmployeeCode : "N/A",
                                   DesignationName = e.Designation != null ? e.Designation.DesigName : "N/A",
                                   DepartmentName = e.Department != null ? e.Department.DeptName : "N/A",
                               })
                               .Join(_dbContext.attendanceprocesseddata
                                   .Where(a => a.CompanyId == companyId &&
                                               a.PunchDate.HasValue &&
                                               (from == null
                                                   ? a.PunchDate.Value.Date == to.ToUniversalTime().Date//TimeZoneInfo.ConvertTimeToUtc(to, timeZone).Date
                                                   : a.PunchDate.Value.Date >=
                                                   from.Value.ToUniversalTime().Date && a.PunchDate.Value.Date <= to.ToUniversalTime().Date)),
                                   //TimeZoneInfo.ConvertTimeToUtc(from.Value, timeZone).Date && a.PunchDate.Value.Date <= TimeZoneInfo.ConvertTimeToUtc(to, timeZone).Date)),
                                   e => e.EmployeeId,
                                   a => a.EmployeeId,
                                   (e, a) => new DailyAttendanceDTO
                                   {
                                       EmployeeId = e.EmployeeId,
                                       EmployeeName = e.EmployeeName,
                                       PhotoPath = e.PhotoPath,
                                       DesignationName = e.DesignationName,
                                       DepartmentName = e.DepartmentName,
                                       EmpCode = e.EmpCode,
                                       Status = a.Status,
                                       //PunchDate = a.PunchDate.Value.Date,
                                       TimeIn = a.InPunchTime.HasValue ? a.InPunchTime.Value.AddHours(timezoneOffset).ToString("hh:mm tt") : "N/A",
                                       TimeOut = a.OutPunchTime.HasValue ? a.OutPunchTime.Value.AddHours(timezoneOffset).ToString("hh:mm tt") : "N/A",
                                       // add time zone offset with punchdate
                                       PunchDate = a.PunchDate.HasValue ? a.PunchDate.Value.AddHours(timezoneOffset).Date.ToString() : "N/A",
                                       ShiftName = string.IsNullOrEmpty(a.ShiftName) ? "N/A" : a.ShiftName,
                                       WorkTime = (a.WorkedTime ?? TimeSpan.Zero + a.Overtime ?? TimeSpan.Zero).ToString(@"hh\:mm"),
                                       Remarks = string.IsNullOrEmpty(a.Remarks) ? "N/A" : a.Remarks
                                   })
                               .Where(e =>
                                    (string.IsNullOrEmpty(e.EmpCode) ? true : e.EmpCode.ToLower().Contains(searchTerm.ToLower())) ||
                                    (string.IsNullOrEmpty(e.EmployeeName) ? true : e.EmployeeName.ToLower().Contains(searchTerm.ToLower())) ||
                                    (string.IsNullOrEmpty(e.ShiftName) ? true : e.ShiftName.ToLower().Contains(searchTerm.ToLower())) ||
                                    (string.IsNullOrEmpty(e.Status) ? true : e.Status.ToLower().Contains(searchTerm.ToLower()))
                                );
                int totalRecords = await query.CountAsync(token);
                // Count the total number of pages
                var lastPage = pageSize == 0? 1 : (int)Math.Ceiling(totalRecords / (double)pageSize);
                // Order the result by department name, employee code and then punch date. Also, skip some record if required
                query = query.OrderBy(x => x.DepartmentName)
                                .ThenBy(x => x.EmpCode)
                                .ThenBy(x => x.PunchDate)
                                .Skip((pageNumber - 1) * pageSize);
                // Check if all of the records have been requested
                if (pageSize > 0)
                {
                    query = query.Take(pageSize);
                }
                var dailyAttendanceList = await query.ToListAsync(token);

                // Get the number of total records by performingn a count on the table attendanceprocesseddata
                // int totalRecords = await _dbContext.attendanceprocesseddata
                //     .Where(a => a.CompanyId == companyId &&
                //                 a.PunchDate.HasValue &&
                //                 (from == null
                //                     ? a.PunchDate.Value.Date == to.ToUniversalTime().Date
                //                     //: a.PunchDate.Value.Date >= from.Value.ToUniversalTime().AddHours(timeZoneOffset).Date && a.PunchDate.Value.Date <= to.ToUniversalTime().AddHours(timeZoneOffset).Date))
                //                     : a.PunchDate.Value.Date >= from.Value.ToUniversalTime().Date && a.PunchDate.Value.Date <= to.ToUniversalTime().Date))
                //     .CountAsync(token);

                // Create and return the paginated result
                return new PaginatedList<DailyAttendanceDTO>(
                    dailyAttendanceList.ToList(),
                    totalRecords,
                    pageNumber,
                    pageSize,
                    lastPage);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Done by Fida
        public async Task<List<AttendanceDto>> GetDailyAttendanceListByFida(
        string companyId,
        DateTime checkDate,
        CancellationToken token)
        {
            try
            {
                // Query for employees with search functionality (case-insensitive)
                var employeesQuery = _dbContext.Employees
                    .Where(e => e.CompanyId == companyId);

                //if (!string.IsNullOrEmpty(searchTerm))
                //{
                //    string lowerSearchTerm = searchTerm.ToLower();
                //    employeesQuery = employeesQuery.Where(e =>
                //        (e.FirstName + " " + e.LastName).ToLower().Contains(lowerSearchTerm));
                //}

                var employees = await employeesQuery
                    .Select(e => new
                    {
                        EmployeeId = e.Id,
                        EmployeeName = e.FirstName + " " + e.LastName,
                        Designation = e.Designation != null ? e.Designation.DesigName : "N/A",
                        Department = e.Department != null ? e.Department.DeptName : "N/A",
                        EmpCode = e.EmployeeCode
                    })
                    .ToListAsync(token);

                // Query for attendance data
                var attendanceData = await _dbContext.attendanceprocesseddata
                    .Where(a => a.CompanyId == companyId &&
                                a.PunchDate.HasValue &&
                                a.PunchDate.Value.Date == checkDate.Date)
                    .Select(a => new
                    {
                        EmployeeId = a.EmployeeId,
                        Status = a.Status,
                        PunchDate = a.PunchDate,
                        CompanyId = a.CompanyId,
                        TimeIn = a.InPunchTime,
                        TimeOut = a.OutPunchTime,
                        ShiftId = string.IsNullOrEmpty(a.ShiftId) ? "N/A" : a.ShiftId,
                        WorkedTime = a.WorkedTime,
                        OverTime = a.Overtime,
                        Remarks = string.IsNullOrEmpty(a.Remarks) ? "N/A" : a.Remarks,
                        Section = string.IsNullOrEmpty(a.SectionName) ? "N/A" : a.SectionName,
                        Line = string.IsNullOrEmpty(a.LineId) ? "N/A" : a.LineId,
                        Floor = string.IsNullOrEmpty(a.FloorId) ? "N/A" : a.FloorId,


                    })
                    .ToListAsync(token);

                // Join attendance data with employee data
                var dailyAttendanceList = from emp in employees
                                          join att in attendanceData
                                          on emp.EmployeeId equals att.EmployeeId into attendanceGroup
                                          from att in attendanceGroup.DefaultIfEmpty()
                                          select new AttendanceDto
                                          {
                                              Emp_Id = emp.EmployeeId,
                                              Employee_Name = emp.EmployeeName,
                                              Designation = emp.Designation,
                                              EmployeeCode = emp.EmpCode,
                                              Status = att?.Status ?? "N/A",
                                              Punch_Date = att?.PunchDate,
                                              In_Time = att?.TimeIn.HasValue == true ? att.TimeIn.Value.TimeOfDay : (TimeSpan?)null,
                                              Out_Time = att?.TimeOut.HasValue == true ? att.TimeOut.Value.TimeOfDay : (TimeSpan?)null,
                                              OverTime = att?.OverTime,
                                              Shift_Id = att?.ShiftId ?? "N/A",
                                              Remark = att?.Remarks ?? "N/A",
                                              Section = att?.Section ?? "N/A",
                                              Line = att?.Line ?? "N/A",
                                              Floor = att?.Floor ?? "N/A",

                                          };

                // Return the full list (without pagination)
                return dailyAttendanceList.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<PaginatedList<MAttendanceResponseModel>> GetMDailyAttendanceList(
            string companyId,
            DateTime fromDate,
            DateTime toDate,
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? department,
            CancellationToken token)
        {
            try
            {
                // Step 1: Get Employee List (with search and department filtering)
                var employeesQuery = _dbContext.Employees
                    .Where(e => e.CompanyId == companyId && e.IsDelete == false);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    string lowerSearchTerm = searchTerm.ToLower();
                    employeesQuery = employeesQuery.Where(e =>
                        (e.FirstName + " " + e.LastName).ToLower().Contains(lowerSearchTerm));
                }

                if (!string.IsNullOrEmpty(department))
                {
                    employeesQuery = employeesQuery.Where(e => e.Department != null && e.Department.DeptName == department);
                }

                var employees = await employeesQuery
                    .Select(e => new
                    {
                        EmployeeId = e.Id,
                        FirstName = e.FirstName,
                        LastName = e.LastName,
                        PhotoPath = e.PhotoPath,
                        Designation = e.Designation != null ? e.Designation.DesigName : "N/A",
                        Department = e.Department != null ? e.Department.DeptName : "N/A",
                        EmpCode = e.EmployeeCode
                    })
                    .ToListAsync(token);
                //var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Asia Standard Time");
                //var fromDateUtc = TimeZoneInfo.ConvertTimeToUtc(fromDate, timeZone);
                //var toDateUtc = TimeZoneInfo.ConvertTimeToUtc(toDate, timeZone);

                fromDate = fromDate.AddHours(-6);
                toDate = toDate.AddHours(-6);
                // Step 2: Get Attendance Data within the Date Range
                var attendanceData = await _dbContext.attendanceprocesseddata
                    .Where(a => a.CompanyId == companyId &&
                                a.PunchDate.HasValue &&
                                a.PunchDate.Value.Date >= fromDate.Date &&
                                a.PunchDate.Value.Date <= toDate.Date)
                    .Select(a => new
                    {
                        EmployeeId = a.EmployeeId,
                        PunchDate = a.PunchDate.Value,
                        Status = a.Status,
                        TimeIn = a.InPunchTime,
                        TimeOut = a.OutPunchTime,
                        ShiftId = string.IsNullOrEmpty(a.ShiftId) ? "N/A" : a.ShiftId,
                        WorkedTime = a.WorkedTime,
                        OverTime = a.Overtime,
                        Remarks = string.IsNullOrEmpty(a.Remarks) ? "N/A" : a.Remarks,
                    })
                    .ToListAsync(token);

                // Step 3: Generate Date Range List
                var dateList = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                         .Select(offset => fromDate.AddDays(offset))
                                         .ToList();

                // Step 4: Construct Attendance Response with Missing Data Handling
                var dailyAttendanceList = new List<MAttendanceResponseModel>();

                foreach (var emp in employees)
                {
                    foreach (var date in dateList)
                    {
                        var att = attendanceData.FirstOrDefault(a => a.EmployeeId == emp.EmployeeId && a.PunchDate.Date == date.Date);

                        dailyAttendanceList.Add(new MAttendanceResponseModel
                        {
                            PunchDate = date, // Each date is included
                            Member = new MMemberModel
                            {
                                Id = emp.EmployeeId,
                                FirstName = emp.FirstName,
                                LastName = emp.LastName,
                                PhotoPath = emp.PhotoPath,
                                Image64 = null,
                                Designation = emp.Designation,
                                Department = emp.Department
                            },
                            CheckIn = att?.TimeIn?.AddHours(6).ToString("hh:mm tt"),
                            CheckOut = att?.TimeOut?.AddHours(6).ToString("hh:mm tt"),
                            OverTime = att?.OverTime.ToString(),
                            Status = new DateStatusModel
                            {
                                Statustext = att?.Status ?? null // If no attendance, status is null
                            }
                        });
                    }
                }

                // Step 5: Apply Pagination
                var totalRecords = dailyAttendanceList.Count();
                var paginatedResult = dailyAttendanceList
                    .OrderByDescending(a => a.PunchDate) // Optional: Sort by latest date
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new PaginatedList<MAttendanceResponseModel>(
                    paginatedResult,
                    totalRecords,
                    pageNumber,
                    pageSize,
                    null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Mobile

        public async Task<IEnumerable<Employee>> GetBirthdayEmployeesAsync(DateTime date, string comId)
        {
            return await _dbContext.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Where(e => e.CompanyId == comId &&
                           e.IsActive &&
                           e.DOB != null && // Explicit null check
                           e.DOB.Value.Month == date.Month &&
                           e.DOB.Value.Day == date.Day)
                .ToListAsync();
        }


        public async Task<IEnumerable<Employee>> GetJoiningAnniversaryEmployeesAsync(DateTime date, string comId)
        {
            return await _dbContext.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Where(e => e.CompanyId == comId &&
                           e.IsActive &&
                           e.JoiningDate.HasValue &&
                           e.JoiningDate.Value.Month == date.Month &&
                           e.JoiningDate.Value.Day == date.Day)
                .ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync2(string employeeId, CancellationToken cancellationToken)
        {
            return await _dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
        }


        public async Task<List<Employee>> GetEmployeesByCourseIdAsync(string courseId)
        {
            // Get all employee courses that match the courseId
            var employeeCourses = await _dbContext.EmployeeCourse
                .Where(ec => ec.Course_id == courseId)
                .ToListAsync(); // Use ToListAsync to get all matching records

            // If there are employee courses, find the associated employees
            if (employeeCourses.Any())
            {
                // Get all employees associated with the found employee courses
                var employeeIds = employeeCourses.Select(ec => ec.Employee_id).Distinct().ToList();
                var employees = await _dbContext.Employees
                    .Where(e => employeeIds.Contains(e.Id))
                    .ToListAsync(); // Get the list of employees by their IDs

                return employees;
            }

            // Return an empty list if no employees found
            return new List<Employee>();
        }

        private TimeZoneInfo GetTimeZoneWithMapping(string timeZoneName)
        {
            try
            {
                // Try IANA time zone first
                return TimeZoneInfo.FindSystemTimeZoneById(timeZoneName);
            }
            catch (TimeZoneNotFoundException)
            {
                // Try Windows mapping
                if (TimeZoneMapper.IanaToWindowsMap.TryGetValue(timeZoneName, out var windowsId))
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(windowsId);
                }

                // If no mapping found, log and use default
                Console.WriteLine($"No time zone mapping found for {timeZoneName}. Using UTC.");
                return TimeZoneInfo.Utc;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex}: Error getting time zone for {timeZoneName}");
                return TimeZoneInfo.Utc;
            }
        }




        //****************************Report reposiotry for employee *************************

        // Repository method for report
        public async Task<List<EmployeeReportDTO>> GetEmployeeReportAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string empstatus = "", string fromDate = "", string toDate = "")
        {
            var query = _dbContext.Employees.AsQueryable();

            // Apply date range filter if provided
            if (!string.IsNullOrEmpty(fromDate) || !string.IsNullOrEmpty(toDate))
            {
                DateTime? startDate = null;
                DateTime? endDate = null;

                // Parse fromDate
                if (!string.IsNullOrEmpty(fromDate))
                {
                    string cleanFromDate = fromDate.Split('?')[0].Trim(); // Remove query params and extra spaces
                    string[] formats = { "d MMM yyyy", "dd MMM yyyy", "d MMMM yyyy", "dd MMMM yyyy", "yyyy-MM-dd" };

                    if (DateTime.TryParseExact(cleanFromDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedStartDate))
                    {
                        startDate = DateTime.SpecifyKind(parsedStartDate.Date, DateTimeKind.Utc); // Set to UTC
                    }
                    else if (DateTime.TryParse(cleanFromDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedStartDate))
                    {
                        startDate = DateTime.SpecifyKind(parsedStartDate.Date, DateTimeKind.Utc); // Set to UTC
                    }
                    else
                    {
                        throw new ArgumentException($"Invalid fromDate format: '{fromDate}'. Expected formats: '1 Apr 2025', '01 Apr 2025', '1 April 2025', '01 April 2025', or '2025-04-01'");
                    }
                }

                // Parse toDate
                if (!string.IsNullOrEmpty(toDate))
                {
                    string cleanToDate = toDate.Split('?')[0].Trim(); // Remove query params and extra spaces
                    string[] formats = { "d MMM yyyy", "dd MMM yyyy", "d MMMM yyyy", "dd MMMM yyyy", "yyyy-MM-dd" };

                    if (DateTime.TryParseExact(cleanToDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedEndDate))
                    {
                        // Set to UTC and adjust to end of day
                        endDate = DateTime.SpecifyKind(parsedEndDate.Date, DateTimeKind.Utc).AddDays(1).AddSeconds(-1);
                    }
                    else if (DateTime.TryParse(cleanToDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedEndDate))
                    {
                        // Set to UTC and adjust to end of day
                        endDate = DateTime.SpecifyKind(parsedEndDate.Date, DateTimeKind.Utc).AddDays(1).AddSeconds(-1);
                    }
                    else
                    {
                        throw new ArgumentException($"Invalid toDate format: '{toDate}'. Expected formats: '1 Apr 2025', '01 Apr 2025', '1 April 2025', '01 April 2025', or '2025-04-01'");
                    }
                }

                // Validate date range
                if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
                {
                    throw new ArgumentException("fromDate cannot be later than toDate");
                }

                // Apply date range filters
                if (startDate.HasValue && endDate.HasValue)
                {
                    query = query.Where(x => x.JoiningDate.HasValue &&
                                            x.JoiningDate.Value >= startDate.Value &&
                                            x.JoiningDate.Value <= endDate.Value);
                }
                else if (startDate.HasValue)
                {
                    query = query.Where(x => x.JoiningDate.HasValue && x.JoiningDate.Value >= startDate.Value);
                }
                else if (endDate.HasValue)
                {
                    query = query.Where(x => x.JoiningDate.HasValue && x.JoiningDate.Value <= endDate.Value);
                }
            }

            if (!string.IsNullOrEmpty(empstatus))
            {
                empstatus = empstatus.Split(new[] { '?', '&' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToLower();

                switch (empstatus)
                {
                    case "active":
                        query = query.Where(x => !x.IsDelete && x.IsActive);
                        break;
                    case "inactive":
                        query = query.Where(x => !x.IsDelete && !x.IsActive);
                        break;
                    case "released":
                        query = query.Where(x => x.IsDelete);
                        break;
                    case "empdata":
                        query = query.Where(x => x.CompanyId == companyId);
                        break;
                    case "new":
                        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
                        var today = DateTime.UtcNow;
                        query = query.Where(x => !x.IsDelete &&
                                              x.JoiningDate.HasValue &&
                                              x.JoiningDate.Value.ToUniversalTime() >= thirtyDaysAgo &&
                                              x.JoiningDate.Value.ToUniversalTime() <= today);
                        break;
                }
            }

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
                            x.JoiningDate == null
                        );
                    }
                    else
                    {
                        query = query.Where(x =>
                            ((x.FirstName != null && x.LastName != null) && (x.FirstName + " " + x.LastName).ToLower().Contains(lowerTerm)) ||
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
                            (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            query = query.Where(x => x.CompanyId == companyId);

            // Apply additional filters (similar to original implementation)
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    // Check if the filter contains "N/A" value
                    bool containsNAValue = values.Any(v => v == "N/A");

                    switch (field)
                    {
                        case "employeecode":
                            if (containsNAValue)
                            {
                                // Filter for null or partial matches
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                // Partial matching for employee code
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "employeeinfo":
                            // AND logic for multiple values: Each value must match at least one field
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
                        case "deptname":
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

                        case "designame":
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
                        case "secname":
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
                            // Special handling for dates - we'll keep exact matching for dates
                            // since partial date matching doesn't make much sense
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

                        case "rate":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Rate == null ||
                                        nonNAValues.Any(v => x.Rate != null &&
                                            x.Rate.ToString().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x => x.Rate == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Rate != null &&
                                    values.Any(v => x.Rate.ToString().Contains(v)));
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
                    }
                }
            }

            var employees = await query
                .OrderByDescending(x => x.DateAdded)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new EmployeeReportDTO
                {
                    Id = x.Id,
                    FirstName = $"{(x.FirstName ?? "")} {(x.LastName ?? "")}",
                    //FirstName = x.FirstName ?? "N/A",
                    //LastName = x.LastName ?? "N/A",
                    EmployeeCode = x.EmployeeCode ?? "N/A",
                    EmployeeType = x.EmployeeType ?? "N/A",
                    PrimaryEmail = x.PrimaryEmail ?? "N/A",
                    DOB = x.DOB.HasValue ? x.DOB.Value.ToString("yyyy-MMM-dd") : "N/A",
                    JoiningDate = x.JoiningDate.HasValue ? x.JoiningDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    FingerId = x.FingerId ?? "N/A",
                    ShiftName = (x.Shift == null ? "N/A" : x.Shift.ShiftName ?? "N/A"),
                    LineName = (x.Line == null ? "N/A" : x.Line.LineName ?? "N/A"),
                    FloorName = (x.Floor == null ? "N/A" : x.Floor.FloorName ?? "N/A"),
                    DeptName = (x.Department == null ? "N/A" : x.Department.DeptName ?? "N/A"),
                    SecName = (x.Section == null ? "N/A" : x.Section.SecName ?? "N/A"),
                    DesigName = (x.Designation == null ? "N/A" : x.Designation.DesigName ?? "N/A"),
                    PhotoPath = x.PhotoPath ?? "N/A",
                    UnitName = (x.Unit == null ? "N/A" : x.Unit.UnitName ?? "N/A"),
                    SubSectionName = (x.SubSection == null ? "N/A" : x.SubSection.SubSectionName ?? "N/A"),
                    JobTitle = x.JobTitle ?? "N/A",
                    FatherName = x.FatherName ?? "N/A",
                    MotherName = x.MotherName ?? "N/A",
                    OldFingerId = x.OldFingerId ?? "N/A",
                    Nationality = x.Nationality ?? "N/A",
                    BloodGroup = x.BloodGroup ?? "N/A",
                    Gender = x.Gender ?? "N/A",
                    Religion = x.Religion ?? "N/A",
                    MeritalStatus = x.MeritalStatus ?? "N/A",
                    NID = x.NID ?? "N/A",
                    EmpUserId = x.EmpUserId ?? "N/A",
                    PassportNumber = x.PassportNumber ?? "N/A",
                    PassportIssueDate = x.PassportIssueDate.HasValue ? x.PassportIssueDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    PrimaryMNo = x.PrimaryMNo ?? "N/A",
                    SecMNo = x.SecMNo ?? "N/A",
                    EmergencyContact = x.EmergencyContact ?? "N/A",
                    Location = x.Location ?? "N/A",
                    EmpSkill = x.EmpSkill ?? "N/A",
                    UnitId = x.UnitId ?? "N/A",
                    IncrementDate = x.IncrementDate.HasValue ? x.IncrementDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    ConfirmationDate = x.ConfirmationDate.HasValue ? x.ConfirmationDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    PromotionDate = x.PromotionDate.HasValue ? x.PromotionDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    CardNo = x.CardNo ?? "N/A",
                    Rate = x.Rate ?? "N/A"
                })
                .ToListAsync(token);

            return employees;
        }

        // Report total count method
        public async Task<int> GetReportTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token, Dictionary<string, FilterDTO.FilterField> filters = null, string empstatus = "", string fromDate = "", string toDate = "")
        {
            var query = _dbContext.Employees.AsQueryable();

            // Apply date range filter if provided
            if (!string.IsNullOrEmpty(fromDate) || !string.IsNullOrEmpty(toDate))
            {
                DateTime? startDate = null;
                DateTime? endDate = null;

                // Parse fromDate
                if (!string.IsNullOrEmpty(fromDate))
                {
                    string cleanFromDate = fromDate.Split('?')[0].Trim(); // Remove query params and extra spaces
                    string[] formats = { "d MMM yyyy", "dd MMM yyyy", "d MMMM yyyy", "dd MMMM yyyy", "yyyy-MM-dd" };

                    if (DateTime.TryParseExact(cleanFromDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedStartDate))
                    {
                        startDate = DateTime.SpecifyKind(parsedStartDate.Date, DateTimeKind.Utc); // Set to UTC
                    }
                    else if (DateTime.TryParse(cleanFromDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedStartDate))
                    {
                        startDate = DateTime.SpecifyKind(parsedStartDate.Date, DateTimeKind.Utc); // Set to UTC
                    }
                    else
                    {
                        throw new ArgumentException($"Invalid fromDate format: '{fromDate}'. Expected formats: '1 Apr 2025', '01 Apr 2025', '1 April 2025', '01 April 2025', or '2025-04-01'");
                    }
                }

                // Parse toDate
                if (!string.IsNullOrEmpty(toDate))
                {
                    string cleanToDate = toDate.Split('?')[0].Trim(); // Remove query params and extra spaces
                    string[] formats = { "d MMM yyyy", "dd MMM yyyy", "d MMMM yyyy", "dd MMMM yyyy", "yyyy-MM-dd" };

                    if (DateTime.TryParseExact(cleanToDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedEndDate))
                    {
                        // Set to UTC and adjust to end of day
                        endDate = DateTime.SpecifyKind(parsedEndDate.Date, DateTimeKind.Utc).AddDays(1).AddSeconds(-1);
                    }
                    else if (DateTime.TryParse(cleanToDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedEndDate))
                    {
                        // Set to UTC and adjust to end of day
                        endDate = DateTime.SpecifyKind(parsedEndDate.Date, DateTimeKind.Utc).AddDays(1).AddSeconds(-1);
                    }
                    else
                    {
                        throw new ArgumentException($"Invalid toDate format: '{toDate}'. Expected formats: '1 Apr 2025', '01 Apr 2025', '1 April 2025', '01 April 2025', or '2025-04-01'");
                    }
                }

                // Validate date range
                if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
                {
                    throw new ArgumentException("fromDate cannot be later than toDate");
                }

                // Apply date range filters
                if (startDate.HasValue && endDate.HasValue)
                {
                    query = query.Where(x => x.JoiningDate.HasValue &&
                                            x.JoiningDate.Value >= startDate.Value &&
                                            x.JoiningDate.Value <= endDate.Value);
                }
                else if (startDate.HasValue)
                {
                    query = query.Where(x => x.JoiningDate.HasValue && x.JoiningDate.Value >= startDate.Value);
                }
                else if (endDate.HasValue)
                {
                    query = query.Where(x => x.JoiningDate.HasValue && x.JoiningDate.Value <= endDate.Value);
                }
            }

            if (!string.IsNullOrEmpty(empstatus))
            {
                empstatus = empstatus.Split(new[] { '?', '&' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToLower();

                switch (empstatus)
                {
                    case "active":
                        query = query.Where(x => !x.IsDelete && x.IsActive);
                        break;
                    case "inactive":
                        query = query.Where(x => !x.IsDelete && !x.IsActive);
                        break;
                    case "released":
                        query = query.Where(x => x.IsDelete);
                        break;
                    case "empdata":
                        query = query.Where(x => x.CompanyId == companyId);
                        break;
                    case "new":
                        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
                        var today = DateTime.UtcNow;
                        query = query.Where(x => !x.IsDelete &&
                                              x.JoiningDate.HasValue &&
                                              x.JoiningDate.Value.ToUniversalTime() >= thirtyDaysAgo &&
                                              x.JoiningDate.Value.ToUniversalTime() <= today);
                        break;
                }
            }

            // Apply search and company filters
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
                            x.JoiningDate == null
                        );
                    }
                    else
                    {
                        query = query.Where(x =>
                            ((x.FirstName != null && x.LastName != null) && (x.FirstName + " " + x.LastName).ToLower().Contains(lowerTerm)) ||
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
                            (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            query = query.Where(x => x.CompanyId == companyId);

            // Apply additional filters (similar to original implementation)
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;
                    if (values == null || !values.Any()) continue;

                    bool containsNAValue = values.Any(v => v == "N/A");
                    // Implement filter logic similar to original GetEmployeeListAsync
                    // Add cases for report-specific fields if needed
                    switch (field)
                    {
                        case "employeecode":
                            if (containsNAValue)
                            {
                                // Filter for null or partial matches
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                // Partial matching for employee code
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "employeeinfo":
                            // AND logic for multiple values: Each value must match at least one field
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
                        case "firstname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.FirstName == null ||
                                        nonNAValues.Any(v => x.FirstName != null && x.FirstName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.FirstName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.FirstName != null &&
                                    values.Any(v => x.FirstName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "lastname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.LastName == null ||
                                        nonNAValues.Any(v => x.LastName != null && x.LastName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.LastName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.LastName != null &&
                                    values.Any(v => x.LastName.ToLower().Contains(v.ToLower())));
                            }
                            break;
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

                    }
                }
            }

            return await query.CountAsync(token);
        }

        public async Task<EmployeeDetailsDTO> GetEmployeeDetailsById(string id, CancellationToken token)
        {
            try
            {
                // Start with a queryable from the Employees DbSet
                var query = _dbContext.Employees.AsQueryable();

                // Apply filter for the specific employee ID
                query = query.Where(e => e.Id == id);

                // Project the result into EmployeeDetailsDTO
                var employeeDetails = await query
                        .Include(e => e.Department)
                        .Include(e => e.Designation)
                        .Include(e => e.Section)
                        .Include(e => e.Company) // 👈 Join with Company
                    .Select(e => new EmployeeDetailsDTO
                    {
                        Id = e.Id,
                        FirstName = $"{(e.FirstName ?? string.Empty)} {(e.LastName ?? string.Empty)}".Trim(),
                        //FirstName = e.FirstName ?? string.Empty,
                        //LastName = e.LastName ?? string.Empty,
                        EmployeeName = (e.FirstName ?? "") + " " + (e.LastName ?? ""),
                        FatherName = e.FatherName ?? string.Empty,
                        MotherName = e.MotherName ?? string.Empty,
                        PhotoPath = e.PhotoPath ?? string.Empty,
                        EmployeeCode = e.EmployeeCode ?? string.Empty,
                        EmployeeType = e.EmployeeType ?? string.Empty,
                        FingerId = e.FingerId ?? string.Empty,
                        OldFingerId = e.OldFingerId ?? string.Empty,
                        JoiningDate = e.JoiningDate.HasValue ? e.JoiningDate.Value.ToString("dd-MMM-yyyy") : string.Empty,
                        Nationality = e.Nationality ?? string.Empty,
                        BloodGroup = e.BloodGroup ?? string.Empty,
                        Gender = e.Gender ?? string.Empty,
                        Religion = e.Religion ?? string.Empty,
                        MeritalStatus = e.MeritalStatus ?? string.Empty,
                        PrimaryEmail = e.PrimaryEmail ?? string.Empty,
                        DOB = e.DOB.HasValue ? e.DOB.Value.ToString("yyyy-MM-dd") : string.Empty,
                        NID = e.NID ?? string.Empty,
                        EmpUserId = string.Empty,
                        PassportNumber = e.PassportNumber ?? string.Empty,
                        PassportIssueDate = e.PassportIssueDate.HasValue ? e.PassportIssueDate.Value.ToString("yyyy-MM-dd") : string.Empty,
                        PrimaryMNo = e.PrimaryMNo ?? string.Empty,
                        SecMNo = e.SecMNo ?? string.Empty,
                        EmergencyContact = e.EmergencyContact ?? string.Empty,
                        DesigName = e.Designation != null ? e.Designation.DesigName : string.Empty,
                        DeptName = e.Department != null ? e.Department.DeptName : string.Empty,
                        SecName = e.Section != null ? e.Section.SecName : string.Empty,
                        ComName = e.Company != null ? e.Company.CompanyName : string.Empty,
                        ComAdd = e.Company != null ? e.Company.PrimaryAddress : string.Empty,
                        //DesigName = e.Designation != null ? e.DesigName : string.Empty,
                        //DeptName = e.Department != null ? e.Department.Name : string.Empty,
                        //SecName = e.Section != null ? e.Section.Name : string.Empty,
                        //DesigName = string.Empty, 
                        //DeptName = string.Empty, 
                        //SecName = string.Empty,
                        DepartmentId = e.DepartmentId ?? string.Empty,
                        DesignationId = string.Empty,
                        SectionId = string.Empty,
                        LineId = string.Empty,
                        LineName = string.Empty,
                        FloorId = string.Empty,
                        FloorName = string.Empty,
                        IsActive = true, // Default; adjust if status field exists
                        Location = string.Empty,
                        EmpSkill = string.Empty,
                        UnitId = string.Empty,
                        UnitName = string.Empty,
                        IncrementDate = string.Empty,
                        ConfirmationDate = string.Empty,
                        PromotionDate = string.Empty,
                        ShiftId = string.Empty,
                        ShiftName = string.Empty,
                        SubSectionId = string.Empty,
                        SubSectionName = string.Empty,
                        CardNo = string.Empty,
                        Rate = string.Empty,
                        JobTitle = string.Empty,
                        IsExpat = false // Default; adjust if field exists


                    })
                    .FirstOrDefaultAsync(token);

                return employeeDetails ?? throw new InvalidOperationException("Employee not found.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving employee details: {ex.Message}", ex);
            }
        }


        public async Task<List<SelectListdto>> GetAllEmployeesbyDepartment(string searchTerm, string companyId, string departmentId, CancellationToken token)
        {
            var query = _dbContext.Employees.AsQueryable();
            query = query.Where(x => x.CompanyId == companyId);

            // Filter by departmentId if provided
            if (!string.IsNullOrEmpty(departmentId))
            {
                query = query.Where(x => x.DepartmentId == departmentId);
            }

            // Create a list to hold the results
            var resultList = new List<SelectListdto>();

            // Check if searchTerm is null or empty, if so load the first 10 employees
            if (string.IsNullOrEmpty(searchTerm))
            {
                var firstTenEmployees = await query
                    .Take(10)
                    .Select(e => new SelectListdto
                    {
                        Id = e.Id,
                        Text = $"[{e.EmployeeCode}] [{e.FirstName} {e.LastName}]"
                    })
                    .ToListAsync(token);

                // Add first ten employees to the result list
                resultList.AddRange(firstTenEmployees);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                var matchingEmployees = await query
                    .Where(e =>
                        (e.FirstName + " " + e.LastName).ToLower().Contains(lowerCaseSearchTerm) ||
                        e.EmployeeCode.ToLower().Contains(lowerCaseSearchTerm))
                    .Select(e => new SelectListdto
                    {
                        Id = e.Id,
                        Text = $"{e.EmployeeCode} {e.FirstName} {e.LastName}"
                    })
                    .ToListAsync(token);

                // Add matching employees to the result list
                resultList.AddRange(matchingEmployees);
            }

            return resultList;
        }




        public async Task<List<EmpListResponseDTO>> GetActiveEmployeeListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            var query = _dbContext.Employees
                .AsQueryable()
                .Where(x => x.IsActive && !x.IsDelete); // Only active and non-deleted employees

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
                            x.JoiningDate == null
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
                            (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            // Apply company filter
            query = query.Where(x => x.CompanyId == companyId);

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
                        case "employeecode":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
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
                        case "deptname":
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
                        case "designame":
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
                        case "secname":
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
                        case "rate":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Rate == null ||
                                        nonNAValues.Any(v => x.Rate != null &&
                                            x.Rate.ToString().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x => x.Rate == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Rate != null &&
                                    values.Any(v => x.Rate.ToString().Contains(v)));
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
                    }
                }
            }

            var employees = await query
                .OrderByDescending(x => x.DateAdded)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new EmpListResponseDTO
                {
                    Id = x.Id,
                    FirstName = x.FirstName ?? "N/A",
                    LastName = x.LastName ?? "N/A",
                    EmployeeCode = x.EmployeeCode ?? "N/A",
                    EmployeeType = x.EmployeeType ?? "N/A",
                    PrimaryEmail = x.PrimaryEmail ?? "N/A",
                    DOB = x.DOB.HasValue ? x.DOB.Value.ToString("yyyy-MMM-dd") : "N/A",
                    JoiningDate = x.JoiningDate.HasValue ? x.JoiningDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    FingerId = x.FingerId ?? "N/A",
                    ShiftName = (x.Shift == null ? "N/A" : x.Shift.ShiftName ?? "N/A"),
                    LineName = (x.Line == null ? "N/A" : x.Line.LineName ?? "N/A"),
                    FloorName = (x.Floor == null ? "N/A" : x.Floor.FloorName ?? "N/A"),
                    DeptName = (x.Department == null ? "N/A" : x.Department.DeptName ?? "N/A"),
                    SecName = (x.Section == null ? "N/A" : x.Section.SecName ?? "N/A"),
                    DesigName = (x.Designation == null ? "N/A" : x.Designation.DesigName ?? "N/A"),
                    PhotoPath = x.PhotoPath ?? "N/A",
                    UnitName = (x.Unit == null ? "N/A" : x.Unit.UnitName ?? "N/A"),
                    SubSectionName = (x.SubSection == null ? "N/A" : x.SubSection.SubSectionName ?? "N/A"),
                    JobTitle = x.JobTitle ?? "N/A",
                    FatherName = x.FatherName ?? "N/A",
                    MotherName = x.MotherName ?? "N/A",
                    OldFingerId = x.OldFingerId ?? "N/A",
                    Nationality = x.Nationality ?? "N/A",
                    BloodGroup = x.BloodGroup ?? "N/A",
                    Gender = x.Gender ?? "N/A",
                    Religion = x.Religion ?? "N/A",
                    MeritalStatus = x.MeritalStatus ?? "N/A",
                    NID = x.NID ?? "N/A",
                    EmpUserId = x.EmpUserId ?? "N/A",
                    PassportNumber = x.PassportNumber ?? "N/A",
                    PassportIssueDate = x.PassportIssueDate.HasValue ? x.PassportIssueDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    PrimaryMNo = x.PrimaryMNo ?? "N/A",
                    SecMNo = x.SecMNo ?? "N/A",
                    EmergencyContact = x.EmergencyContact ?? "N/A",
                    Location = x.Location ?? "N/A",
                    EmpSkill = x.EmpSkill ?? "N/A",
                    UnitId = x.UnitId ?? "N/A",
                    IncrementDate = x.IncrementDate.HasValue ? x.IncrementDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    ConfirmationDate = x.ConfirmationDate.HasValue ? x.ConfirmationDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    PromotionDate = x.PromotionDate.HasValue ? x.PromotionDate.Value.ToString("yyyy-MMM-dd") : "N/A",
                    CardNo = x.CardNo ?? "N/A",
                    Rate = x.Rate ?? "N/A"
                })
                .ToListAsync(token);

            return employees;
        }

        public async Task<int> GetActiveTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            var query = _dbContext.Employees
                .AsQueryable()
                .Where(x => x.IsActive && !x.IsDelete); // Only active and non-deleted employees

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
                            x.JoiningDate == null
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
                            (x.Designation != null && x.Designation.DesigName != null && x.Designation.DesigName.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            // Apply company filter
            query = query.Where(x => x.CompanyId == companyId);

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
                        case "employeecode":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.EmployeeCode != null && x.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.EmployeeCode != null &&
                                    values.Any(v => x.EmployeeCode.ToLower().Contains(v.ToLower())));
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
                        case "deptname":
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
                        case "designame":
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
                        case "secname":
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
                        case "rate":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Rate == null ||
                                        nonNAValues.Any(v => x.Rate != null &&
                                            x.Rate.ToString().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x => x.Rate == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Rate != null &&
                                    values.Any(v => x.Rate.ToString().Contains(v)));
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
                    }
                }
            }

            return await query.CountAsync(token);
        }

        public async Task<string?> GetEmployeeIdByCodeAsync(string employeeCode, string companyId, CancellationToken token)
        {
            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e =>
                    e.EmployeeCode == employeeCode &&
                    e.CompanyId == companyId,
                    token);

            return employee?.Id;
        }

        public async Task<List<EmpUserListDTO>> GetEmpListForUserAsync(string searchTerm, string companyId, string userFilter, CancellationToken token, int page = 1, int size = 5)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Employees.Where(x => x.CompanyId == companyId).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(x => EF.Functions.Like(x.FirstName, $"%{searchTerm}%") ||
                                         EF.Functions.Like(x.PrimaryEmail, $"%{searchTerm}%"));
            }

            // Apply user filter
            if (userFilter == "users")
            {
                query = query.Where(x => !string.IsNullOrEmpty(x.EmpUserId));
            }
            else if (userFilter == "nonusers")
            {
                query = query.Where(x => string.IsNullOrEmpty(x.EmpUserId) && x.PrimaryEmail.Contains("@") && x.PrimaryEmail.Contains("."));
            }
            // For "all", no additional filter

            // Paginate and project to DTO
            var empList = await query
    .Include(x => x.Department)
    .Include(x => x.Section)
    .Include(x => x.SubSection)
    .Include(x => x.Designation)
    .Include(x => x.Line)
    .Include(x => x.Floor)
    .OrderBy(x => x.FirstName) // You can change to x.EmployeeCode or x.Id if needed
    .Skip((page - 1) * size)
    .Take(size)
    .Select(x => new EmpUserListDTO
    {
        Id = x.Id,
        EmployeeCode = x.EmployeeCode,
        FirstName = x.FirstName,
        LastName = x.LastName,
        Email = x.PrimaryEmail,
        Phone = x.PrimaryMNo,
        EmpFullName = x.EmpFullName,
        EmpStatus = x.EmpStatus,
        EmployeeType = x.EmployeeType,
        DepartmentName = x.Department != null ? x.Department.DeptName : string.Empty,
        SectionName = x.Section != null ? x.Section.SecName : string.Empty,
        SubSectionName = x.SubSection != null ? x.SubSection.SubSectionName : string.Empty,
        DesignationName = x.Designation != null ? x.Designation.DesigName : string.Empty,
        LineName = x.Line != null ? x.Line.LineName : string.Empty,
        FloorName = x.Floor != null ? x.Floor.FloorName : string.Empty,
        UserStatus = string.IsNullOrEmpty(x.EmpUserId) ? "Not a user, invite it" : "Already a user"
    })
    .ToListAsync(token);

            return empList;
        }

        public async Task<int> GetTotalEmpCountForUserAsync(string searchTerm, string companyId, string userFilter, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.Employees.Where(x => x.CompanyId == companyId).AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(x => EF.Functions.Like(x.FirstName, $"%{searchTerm}%") ||
                                         EF.Functions.Like(x.PrimaryEmail, $"%{searchTerm}%"));
            }

            // Apply user filter
            if (userFilter == "users")
            {
                query = query.Where(x => !string.IsNullOrEmpty(x.EmpUserId));
            }
            else if (userFilter == "nonusers")
            {
                query = query.Where(x => string.IsNullOrEmpty(x.EmpUserId) && x.PrimaryEmail.Contains("@") && x.PrimaryEmail.Contains("."));
            }
            // For "all", no additional filter

            return await query.CountAsync(token);
        }
        public async Task UpdateEmployeeUserId(List<UserCreateDto> sucessList, string companyid)
        {
            var empids = sucessList.Select(x => x.Id);
            var empolyess = await _dbContext.Employees.Where(x => x.CompanyId == companyid && empids.Contains(x.Id)).ToListAsync();
            foreach (var item in empolyess)
            {
                item.EmpUserId = sucessList.SingleOrDefault(x => x.Id == item.Id).UserId;
            }
            await _dbContext.SaveChangesAsync();

        }

        public async Task<IEnumerable<Employee>> GetEmployeesWithBirthdayOrAnniversary(
        string companyId,
        int month,
        int day,
        CancellationToken token)
        {
            return await _dbContext.Employees
                .Where(e =>
                    (
                        (e.DOB.HasValue &&
                         e.DOB.Value.Month == month &&
                         e.DOB.Value.Day == day)
                        ||
                        (e.JoiningDate.HasValue &&
                         e.JoiningDate.Value.Month == month &&
                         e.JoiningDate.Value.Day == day)
                    )
                    && e.CompanyId != null
                    && e.CompanyId == companyId
                    && e.IsActive == true
                    && e.IsDelete != true
                )
                .Select(e => new Employee
                {
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    PrimaryEmail = e.PrimaryEmail,
                    DOB = e.DOB,
                    JoiningDate = e.JoiningDate
                })
                .ToListAsync(token);
        }


        // Modified GetEmployeesByCriteriaAsync to handle "All"
        // Employee repository method
        public async Task<List<string>> GetEmployeesByCriteriaAsync(string criteriaType, string criteriaId, CancellationToken token)
        {
            IQueryable<Halda.Core.Models.Onboarding.Employee> query = _dbContext.Set<Halda.Core.Models.Onboarding.Employee>();

            switch (criteriaType)
            {
                case "Employee":
                    query = query.Where(e => e.Id == criteriaId && !e.IsDelete);
                    break;
                case "Department":
                    query = query.Where(e => e.DepartmentId == criteriaId && !e.IsDelete);
                    break;
                case "Line":
                    query = query.Where(e => e.LineId == criteriaId && !e.IsDelete);
                    break;
                case "Designation":
                    query = query.Where(e => e.DesignationId == criteriaId && !e.IsDelete);
                    break;
                case "Section":
                    query = query.Where(e => e.SectionId == criteriaId && !e.IsDelete);
                    break;
                case "Floor":
                    query = query.Where(e => e.FloorId == criteriaId && !e.IsDelete);
                    break;
                case "Unit":
                    query = query.Where(e => e.UnitId == criteriaId && !e.IsDelete);
                    break;
                case "All":
                    query = query.Where(e => e.CompanyId == criteriaId && !e.IsDelete);
                    break;
                default:
                    return new List<string>();
            }

            return await query.Select(e => e.Id).ToListAsync(token);
        }
    }
}