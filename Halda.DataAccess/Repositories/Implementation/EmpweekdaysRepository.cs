using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    internal class EmpweekdaysRepository : BaseRepository<Empweekdays, string>, IEmpweekdaysRepository
    {
        public EmpweekdaysRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
        // Method to get employee weekdays by Employee ID
        public async Task<List<Empweekdays>> GetEmpWeekdaysByEmpIdAsync(string empId, CancellationToken token)
        {
            return await _dbContext.Empweekdays
                .Where(x => x.EmpId == empId) // Strictly filter by Employee ID
                .ToListAsync(token);          // Fetch all matching records
        }
        // Method to get employee weekends by Employee ID
        public async Task<List<string>> GetEmpWeekendsByEmpIdAsync(string empId, CancellationToken token)
        {
            var empWeekdays = await _dbContext.Empweekdays
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EmpId == empId, token);

            if (empWeekdays == null)
                return new List<string>();

            var weekends = new List<string>();

            if (empWeekdays.Sat == DayStatus.Closed) weekends.Add("Saturday");
            if (empWeekdays.Sun == DayStatus.Closed) weekends.Add("Sunday");
            if (empWeekdays.Mon == DayStatus.Closed) weekends.Add("Monday");
            if (empWeekdays.Tue == DayStatus.Closed) weekends.Add("Tuesday");
            if (empWeekdays.Wed == DayStatus.Closed) weekends.Add("Wednesday");
            if (empWeekdays.Thu == DayStatus.Closed) weekends.Add("Thursday");
            if (empWeekdays.Fri == DayStatus.Closed) weekends.Add("Friday");

            return weekends;
        }

        public async Task<List<EmpListResponseWithWeekdaysDTO>> GetEmployeeListWithWeekdaysAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string isActive = "")
        {
            var query = _dbContext.Employees
                .GroupJoin(
                    _dbContext.Empweekdays,
                    emp => emp.Id,
                    ew => ew.EmpId,
                    (emp, ew) => new { emp, ew }
                ).SelectMany(
                    temp => temp.ew.DefaultIfEmpty(),
                    (temp, ew) => new { temp.emp, ew }
                )
                .AsQueryable();

            // Apply filters based on parameters
            if (!string.IsNullOrEmpty(isActive))
            {
                // Extract the "true", "false", "all", or "last30daysjoining" part before any `?` or `&`
                isActive = isActive.Split(new[] { '?', '&' }, StringSplitOptions.RemoveEmptyEntries)[0].Trim().ToLower();

                // Apply IsDelete filter (only show non-deleted employees)
                query = query.Where(x => !x.emp.IsDelete); // Filter out deleted employees

                if (isActive == "true")
                {
                    query = query.Where(x => x.emp.IsActive); // Show Active Employees
                }
                else if (isActive == "false")
                {
                    query = query.Where(x => !x.emp.IsActive); // Show Inactive Employees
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

                    query = query.Where(x => !x.emp.IsDelete && // Ensure not deleted
                                x.emp.JoiningDate.HasValue &&
                                x.emp.JoiningDate.Value.ToLocalTime().Year == currentYear &&
                                x.emp.JoiningDate.Value.ToLocalTime().Month == currentMonth);
                }
                else if (isActive == "releasedthhismonth")
                {
                    var nowUtc = DateTime.UtcNow; // Use UTC to avoid time zone issues
                    var currentYear = nowUtc.Year;
                    var currentMonth = nowUtc.Month;

                    query = query.Where(x => x.emp.ReleaseDate.HasValue &&
                                             x.emp.ReleaseDate.Value.Year == currentYear &&
                                             x.emp.ReleaseDate.Value.Month == currentMonth);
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
                            x.emp.FingerId == null ||
                            x.emp.FirstName == null ||
                            x.emp.LastName == null ||
                            x.emp.EmployeeType == null ||
                            x.emp.PrimaryEmail == null ||
                            x.emp.EmployeeCode == null ||
                            (x.emp.Line == null || x.emp.Line.LineName == null) ||
                            (x.emp.Floor == null || x.emp.Floor.FloorName == null) ||
                            (x.emp.Department == null || x.emp.Department.DeptName == null) ||
                            (x.emp.Section == null || x.emp.Section.SecName == null) ||
                            (x.emp.Designation == null || x.emp.Designation.DesigName == null) ||
                            (x.emp.Shift == null || x.emp.Shift.ShiftName == null) ||
                            x.emp.JoiningDate == null
                        );
                    }
                    else
                    {
                        query = query.Where(x =>
                            // Concatenated name search for partial matches
                            ((x.emp.FirstName != null && x.emp.LastName != null) &&
                                (x.emp.FirstName + " " + x.emp.LastName).ToLower().Contains(lowerTerm)) ||
                            // Individual name fields for partial matches
                            (x.emp.FirstName != null && x.emp.FirstName.ToLower().Contains(lowerTerm)) ||
                            (x.emp.LastName != null && x.emp.LastName.ToLower().Contains(lowerTerm)) ||
                            // Other fields
                            (x.emp.EmployeeType != null && x.emp.EmployeeType.ToLower().Contains(lowerTerm)) ||
                            (x.emp.PrimaryEmail != null && x.emp.PrimaryEmail.ToLower().Contains(lowerTerm)) ||
                            (x.emp.EmployeeCode != null && x.emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                            (x.emp.Line != null && x.emp.Line.LineName != null && x.emp.Line.LineName.ToLower().Contains(lowerTerm)) ||
                            (x.emp.Floor != null && x.emp.Floor.FloorName != null && x.emp.Floor.FloorName.ToLower().Contains(lowerTerm)) ||
                            (x.emp.FingerId != null && x.emp.FingerId.ToLower().Contains(lowerTerm)) ||
                            (x.emp.Department != null && x.emp.Department.DeptName != null && x.emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                            (x.emp.Section != null && x.emp.Section.SecName != null && x.emp.Section.SecName.ToLower().Contains(lowerTerm)) ||
                            (x.emp.Designation != null && x.emp.Designation.DesigName != null && x.emp.Designation.DesigName.ToLower().Contains(lowerTerm))
                        );
                    }
                }
            }

            // Apply company filter and exclude deleted employees
            query = query.Where(x => x.emp.CompanyId == companyId && x.emp.IsDelete == false);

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
                                    query = query.Where(x => x.emp.EmployeeCode == null ||
                                        nonNAValues.Any(v => x.emp.EmployeeCode != null && x.emp.EmployeeCode.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.EmployeeCode == null);
                                }
                            }
                            else
                            {
                                // Partial matching for employee code
                                query = query.Where(x => x.emp.EmployeeCode != null &&
                                    values.Any(v => x.emp.EmployeeCode.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "employeeInfo":
                            query = query.Where(x => values.Any(v =>
                                 ((x.emp.FirstName + " " + x.emp.LastName).ToLower().Contains(v.ToLower()) ||
                                  x.emp.FirstName.ToLower().Contains(v.ToLower()) ||
                                  x.emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;
                        case "deptname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Department == null || x.emp.Department.DeptName == null ||
                                        nonNAValues.Any(v => x.emp.Department != null && x.emp.Department.DeptName != null &&
                                        x.emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Department == null || x.emp.Department.DeptName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Department != null && x.emp.Department.DeptName != null &&
                                    values.Any(v => x.emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "designame":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Designation == null || x.emp.Designation.DesigName == null ||
                                        nonNAValues.Any(v => x.emp.Designation != null && x.emp.Designation.DesigName != null &&
                                        x.emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Designation == null || x.emp.Designation.DesigName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Designation != null && x.emp.Designation.DesigName != null &&
                                    values.Any(v => x.emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "secname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Section == null || x.emp.Section.SecName == null ||
                                        nonNAValues.Any(v => x.emp.Section != null && x.emp.Section.SecName != null &&
                                            x.emp.Section.SecName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Section == null || x.emp.Section.SecName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Section != null && x.emp.Section.SecName != null &&
                                    values.Any(v => x.emp.Section.SecName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "employeetype":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.EmployeeType == null ||
                                        nonNAValues.Any(v => x.emp.EmployeeType != null &&
                                            x.emp.EmployeeType.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.EmployeeType == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.EmployeeType != null &&
                                    values.Any(v => x.emp.EmployeeType.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "empstatus":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.EmpStatus == null ||
                                        nonNAValues.Any(v => x.emp.EmpStatus != null &&
                                            x.emp.EmpStatus.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.EmpStatus == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.EmpStatus != null &&
                                    values.Any(v => x.emp.EmpStatus.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "primaryemail":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.PrimaryEmail == null ||
                                        nonNAValues.Any(v => x.emp.PrimaryEmail != null &&
                                            x.emp.PrimaryEmail.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.PrimaryEmail == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.PrimaryEmail != null &&
                                    values.Any(v => x.emp.PrimaryEmail.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "linename":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Line == null || x.emp.Line.LineName == null ||
                                        nonNAValues.Any(v => x.emp.Line != null && x.emp.Line.LineName != null &&
                                            x.emp.Line.LineName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Line == null || x.emp.Line.LineName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Line != null && x.emp.Line.LineName != null &&
                                    values.Any(v => x.emp.Line.LineName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "floorname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Floor == null || x.emp.Floor.FloorName == null ||
                                        nonNAValues.Any(v => x.emp.Floor != null && x.emp.Floor.FloorName != null &&
                                            x.emp.Floor.FloorName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Floor == null || x.emp.Floor.FloorName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Floor != null && x.emp.Floor.FloorName != null &&
                                    values.Any(v => x.emp.Floor.FloorName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "shift":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Shift == null || x.emp.Shift.ShiftName == null ||
                                        nonNAValues.Any(v => x.emp.Shift != null && x.emp.Shift.ShiftName != null &&
                                            x.emp.Shift.ShiftName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Shift == null || x.emp.Shift.ShiftName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Shift != null && x.emp.Shift.ShiftName != null &&
                                    values.Any(v => x.emp.Shift.ShiftName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "fingerid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.FingerId == null ||
                                        nonNAValues.Any(v => x.emp.FingerId != null &&
                                            x.emp.FingerId.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.FingerId == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.FingerId != null &&
                                    values.Any(v => x.emp.FingerId.ToLower().Contains(v.ToLower())));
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
                                    query = query.Where(x => (!x.emp.JoiningDate.HasValue) ||
                                                            (x.emp.JoiningDate.HasValue &&
                                                             parsedDates.Contains(x.emp.JoiningDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.emp.JoiningDate.HasValue);
                            }
                            else if (parsedDates.Any())
                            {
                                query = query.Where(x => x.emp.JoiningDate.HasValue &&
                                    parsedDates.Contains(x.emp.JoiningDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "emergencycontact":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.EmergencyContact == null ||
                                        nonNAValues.Any(v => x.emp.EmergencyContact != null &&
                                            x.emp.EmergencyContact.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.EmergencyContact == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.EmergencyContact != null &&
                                    values.Any(v => x.emp.EmergencyContact.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "oldfingerid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.OldFingerId == null ||
                                        nonNAValues.Any(v => x.emp.OldFingerId != null &&
                                            x.emp.OldFingerId.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.OldFingerId == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.OldFingerId != null &&
                                    values.Any(v => x.emp.OldFingerId.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "jobtitle":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.JobTitle == null ||
                                        nonNAValues.Any(v => x.emp.JobTitle != null &&
                                            x.emp.JobTitle.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.JobTitle == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.JobTitle != null &&
                                    values.Any(v => x.emp.JobTitle.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "location":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Location == null ||
                                        nonNAValues.Any(v => x.emp.Location != null &&
                                            x.emp.Location.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Location == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Location != null &&
                                    values.Any(v => x.emp.Location.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "nid":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.NID == null ||
                                        nonNAValues.Any(v => x.emp.NID != null &&
                                            x.emp.NID.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.NID == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.NID != null &&
                                    values.Any(v => x.emp.NID.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "nationality":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Nationality == null ||
                                        nonNAValues.Any(v => x.emp.Nationality != null &&
                                            x.emp.Nationality.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Nationality == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Nationality != null &&
                                    values.Any(v => x.emp.Nationality.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "meritalstatus":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.MeritalStatus == null ||
                                        nonNAValues.Any(v => x.emp.MeritalStatus != null &&
                                            x.emp.MeritalStatus.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.MeritalStatus == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.MeritalStatus != null &&
                                    values.Any(v => x.emp.MeritalStatus.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "gender":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Gender == null ||
                                        nonNAValues.Any(v => x.emp.Gender != null && x.emp.Gender.ToLower() == v.ToLower()));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Gender == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Gender != null &&
                                    values.Any(v => x.emp.Gender.ToLower() == v.ToLower()));
                            }
                            break;

                        case "religion":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Religion == null ||
                                        nonNAValues.Any(v => x.emp.Religion != null &&
                                            x.emp.Religion.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Religion == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Religion != null &&
                                    values.Any(v => x.emp.Religion.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "fathername":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.FatherName == null ||
                                        nonNAValues.Any(v => x.emp.FatherName != null &&
                                            x.emp.FatherName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.FatherName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.FatherName != null &&
                                    values.Any(v => x.emp.FatherName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "mothername":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.MotherName == null ||
                                        nonNAValues.Any(v => x.emp.MotherName != null &&
                                            x.emp.MotherName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.MotherName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.MotherName != null &&
                                    values.Any(v => x.emp.MotherName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "cardno":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.CardNo == null ||
                                        nonNAValues.Any(v => x.emp.CardNo != null &&
                                            x.emp.CardNo.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.CardNo == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.CardNo != null &&
                                    values.Any(v => x.emp.CardNo.ToLower().Contains(v.ToLower())));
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
                                    query = query.Where(x => (!x.emp.ConfirmationDate.HasValue) ||
                                                            (x.emp.ConfirmationDate.HasValue &&
                                                             parsedConfirmationDates.Contains(x.emp.ConfirmationDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.emp.ConfirmationDate.HasValue);
                            }
                            else if (parsedConfirmationDates.Any())
                            {
                                query = query.Where(x => x.emp.ConfirmationDate.HasValue &&
                                    parsedConfirmationDates.Contains(x.emp.ConfirmationDate.Value.ToUniversalTime().Date));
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
                                    query = query.Where(x => (!x.emp.PromotionDate.HasValue) ||
                                                            (x.emp.PromotionDate.HasValue &&
                                                             parsedPromotionDates.Contains(x.emp.PromotionDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.emp.PromotionDate.HasValue);
                            }
                            else if (parsedPromotionDates.Any())
                            {
                                query = query.Where(x => x.emp.PromotionDate.HasValue &&
                                    parsedPromotionDates.Contains(x.emp.PromotionDate.Value.ToUniversalTime().Date));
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
                                    query = query.Where(x => (!x.emp.IncrementDate.HasValue) ||
                                                            (x.emp.IncrementDate.HasValue &&
                                                             parsedIncrementDates.Contains(x.emp.IncrementDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.emp.IncrementDate.HasValue);
                            }
                            else if (parsedIncrementDates.Any())
                            {
                                query = query.Where(x => x.emp.IncrementDate.HasValue &&
                                    parsedIncrementDates.Contains(x.emp.IncrementDate.Value.ToUniversalTime().Date));
                            }
                            break;

                        case "rate":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Rate == null ||
                                        nonNAValues.Any(v => x.emp.Rate != null &&
                                            x.emp.Rate.ToString().Contains(v)));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Rate == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Rate != null &&
                                    values.Any(v => x.emp.Rate.ToString().Contains(v)));
                            }
                            break;

                        case "unitname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.Unit == null || x.emp.Unit.UnitName == null ||
                                        nonNAValues.Any(v => x.emp.Unit != null && x.emp.Unit.UnitName != null &&
                                            x.emp.Unit.UnitName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.Unit == null || x.emp.Unit.UnitName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.Unit != null && x.emp.Unit.UnitName != null &&
                                    values.Any(v => x.emp.Unit.UnitName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "primarymno":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.PrimaryMNo == null ||
                                        nonNAValues.Any(v => x.emp.PrimaryMNo != null &&
                                            x.emp.PrimaryMNo.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.PrimaryMNo == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.PrimaryMNo != null &&
                                    values.Any(v => x.emp.PrimaryMNo.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "subsectionname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.SubSection == null || x.emp.SubSection.SubSectionName == null ||
                                        nonNAValues.Any(v => x.emp.SubSection != null && x.emp.SubSection.SubSectionName != null &&
                                            x.emp.SubSection.SubSectionName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.SubSection == null || x.emp.SubSection.SubSectionName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.SubSection != null && x.emp.SubSection.SubSectionName != null &&
                                    values.Any(v => x.emp.SubSection.SubSectionName.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "secmno":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.SecMNo == null ||
                                        nonNAValues.Any(v => x.emp.SecMNo != null &&
                                            x.emp.SecMNo.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.SecMNo == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.SecMNo != null &&
                                    values.Any(v => x.emp.SecMNo.ToLower().Contains(v.ToLower())));
                            }
                            break;

                        case "bloodgroup":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.BloodGroup == null ||
                                        nonNAValues.Any(v => x.emp.BloodGroup != null &&
                                            x.emp.BloodGroup.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.BloodGroup == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.BloodGroup != null &&
                                    values.Any(v => x.emp.BloodGroup.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "passportnumber":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.emp.PassportNumber == null ||
                                        nonNAValues.Any(v => x.emp.PassportNumber != null &&
                                            x.emp.PassportNumber.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.emp.PassportNumber == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.emp.PassportNumber != null &&
                                    values.Any(v => x.emp.PassportNumber.ToLower().Contains(v.ToLower())));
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
                                    query = query.Where(x => (!x.emp.PassportIssueDate.HasValue) ||
                                                            (x.emp.PassportIssueDate.HasValue &&
                                                             parsedPassportIssueDates.Contains(x.emp.PassportIssueDate.Value.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => !x.emp.PassportIssueDate.HasValue);
                            }
                            else if (parsedPassportIssueDates.Any())
                            {
                                query = query.Where(x => x.emp.PassportIssueDate.HasValue &&
                                    parsedPassportIssueDates.Contains(x.emp.PassportIssueDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "sat":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ew.Sat == null ||
                                        nonNAValues.Any(v => x.ew.Sat != null &&
                                            x.ew.Sat.ToString().ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ew.Sat == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ew.Sat != null &&
                                    values.Any(v => x.ew.Sat.ToString().ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "sun":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ew.Sun == null ||
                                        nonNAValues.Any(v => x.ew.Sun != null &&
                                            x.ew.Sun.ToString().ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ew.Sun == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ew.Sun != null &&
                                    values.Any(v => x.ew.Sun.ToString().ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "mon":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ew.Mon == null ||
                                        nonNAValues.Any(v => x.ew.Mon != null &&
                                            x.ew.Mon.ToString().ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ew.Mon == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ew.Mon != null &&
                                    values.Any(v => x.ew.Mon.ToString().ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "tue":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ew.Tue == null ||
                                        nonNAValues.Any(v => x.ew.Tue != null &&
                                            x.ew.Tue.ToString().ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ew.Tue == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ew.Tue != null &&
                                    values.Any(v => x.ew.Tue.ToString().ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "wed":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ew.Wed == null ||
                                        nonNAValues.Any(v => x.ew.Wed != null &&
                                            x.ew.Wed.ToString().ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ew.Wed == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ew.Wed != null &&
                                    values.Any(v => x.ew.Wed.ToString().ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "thu":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ew.Thu == null ||
                                        nonNAValues.Any(v => x.ew.Thu != null &&
                                            x.ew.Thu.ToString().ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ew.Thu == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ew.Thu != null &&
                                    values.Any(v => x.ew.Thu.ToString().ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "fri":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ew.Fri == null ||
                                        nonNAValues.Any(v => x.ew.Fri != null &&
                                            x.ew.Fri.ToString().ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ew.Fri == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ew.Fri != null &&
                                    values.Any(v => x.ew.Fri.ToString().ToLower().Contains(v.ToLower())));
                            }
                            break;
                    }
                }
            }

            query = query.OrderByDescending(x => x.emp.DateAdded)
                .Skip((page - 1) * size);

            if (size > 0)
            {
                query = query.Take(size);
            }

            // Left join with Empweekdays to get weekdays info
            var employees = await query
               .Select(x => new EmpListResponseWithWeekdaysDTO
               {
                   Id = x.emp.Id,
                   FirstName = x.emp.FirstName ?? "N/A",
                   LastName = x.emp.LastName ?? "N/A",
                   EmployeeCode = x.emp.EmployeeCode ?? "N/A",
                   EmployeeType = x.emp.EmployeeType ?? "N/A",
                   PrimaryEmail = x.emp.PrimaryEmail ?? "N/A",
                   FingerId = x.emp.FingerId ?? "N/A",
                   ShiftName = (x.emp.Shift == null ? "N/A" : x.emp.Shift.ShiftName ?? "N/A"),
                   LineName = (x.emp.Line == null ? "N/A" : x.emp.Line.LineName ?? "N/A"),
                   FloorName = (x.emp.Floor == null ? "N/A" : x.emp.Floor.FloorName ?? "N/A"),
                   DeptName = (x.emp.Department == null ? "N/A" : x.emp.Department.DeptName ?? "N/A"),
                   SecName = (x.emp.Section == null ? "N/A" : x.emp.Section.SecName ?? "N/A"),
                   DesigName = (x.emp.Designation == null ? "N/A" : x.emp.Designation.DesigName ?? "N/A"),
                   PhotoPath = x.emp.PhotoPath ?? "N/A",
                   UnitName = (x.emp.Unit == null ? "N/A" : x.emp.Unit.UnitName ?? "N/A"),
                   SubSectionName = (x.emp.SubSection == null ? "N/A" : x.emp.SubSection.SubSectionName ?? "N/A"),
                   JobTitle = x.emp.JobTitle ?? "N/A",
                   FatherName = x.emp.FatherName ?? "N/A",
                   MotherName = x.emp.MotherName ?? "N/A",
                   OldFingerId = x.emp.OldFingerId ?? "N/A",
                   Nationality = x.emp.Nationality ?? "N/A",
                   BloodGroup = x.emp.BloodGroup ?? "N/A",
                   Gender = x.emp.Gender ?? "N/A",
                   Religion = x.emp.Religion ?? "N/A",
                   MeritalStatus = x.emp.MeritalStatus ?? "N/A",
                   NID = x.emp.NID ?? "N/A",
                   EmpUserId = x.emp.EmpUserId ?? "N/A",
                   PassportNumber = x.emp.PassportNumber ?? "N/A",
                   PrimaryMNo = x.emp.PrimaryMNo ?? "N/A",
                   SecMNo = x.emp.SecMNo ?? "N/A",
                   EmergencyContact = x.emp.EmergencyContact ?? "N/A",
                   Location = x.emp.Location ?? "N/A",
                   EmpSkill = x.emp.EmpSkill ?? "N/A",
                   UnitId = x.emp.UnitId ?? "N/A",
                   DOB = x.emp.DOB.HasValue
                    ? (x.emp.DOB.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.emp.DOB.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   JoiningDate = x.emp.JoiningDate.HasValue
                    ? (x.emp.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.emp.JoiningDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   PassportIssueDate = x.emp.PassportIssueDate.HasValue
                    ? (x.emp.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.emp.PassportIssueDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   ConfirmationDate = x.emp.ConfirmationDate.HasValue
                    ? (x.emp.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.emp.ConfirmationDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   PromotionDate = x.emp.PromotionDate.HasValue
                    ? (x.emp.PromotionDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.emp.PromotionDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   ReleaseDate = x.emp.ReleaseDate.HasValue
                    ? (x.emp.ReleaseDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.emp.ReleaseDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   IncrementDate = x.emp.IncrementDate.HasValue
                    ? (x.emp.IncrementDate.Value.ToLocalTime().ToString("dd MMM yyyy") == "01 Jan 1900"
                        ? ""
                        : x.emp.IncrementDate.Value.ToLocalTime().ToString("dd MMM yyyy"))
                    : "",

                   CardNo = x.emp.CardNo ?? "N/A",
                   Rate = x.emp.Rate ?? "N/A",
                   EmpStatus = x.emp.EmpStatus ?? "N/A",
                    Sun = x.ew != null ? x.ew.Sun.ToString() : DayStatus.Fullday.ToString(),
                    Mon = x.ew != null ? x.ew.Mon.ToString() : DayStatus.Fullday.ToString(),
                    Tue = x.ew != null ? x.ew.Tue.ToString() : DayStatus.Fullday.ToString(),
                    Wed = x.ew != null ? x.ew.Wed.ToString() : DayStatus.Fullday.ToString(),
                    Thu = x.ew != null ? x.ew.Thu.ToString() : DayStatus.Fullday.ToString(),
                    Fri = x.ew != null ? x.ew.Fri.ToString() : DayStatus.Fullday.ToString(),
                    Sat = x.ew != null ? x.ew.Sat.ToString() : DayStatus.Fullday.ToString()
               })
                .ToListAsync(token);

            return employees;
        }


        public async Task SyncEmployeeWeekdaysFromCompanyAsync(string employeeId, string companyId)
        {
            if (string.IsNullOrEmpty(employeeId)) throw new ArgumentException("Employee ID is required", nameof(employeeId));
            if (string.IsNullOrEmpty(companyId)) throw new ArgumentException("Company ID is required", nameof(companyId));

            // 1. Get or CREATE DEFAULT Company weekdays
            var companyWeekdays = await _dbContext.Comweekdays
                .FirstOrDefaultAsync(c => c.CompanyId == companyId);

            if (companyWeekdays == null)
            {
                companyWeekdays = new Comweekdays
                {
                    CompanyId = companyId,
                    Sat = DayStatus.Fullday,
                    Sun = DayStatus.Fullday,
                    Mon = DayStatus.Fullday,
                    Tue = DayStatus.Fullday,
                    Wed = DayStatus.Fullday,
                    Thu = DayStatus.Fullday,
                    Fri = DayStatus.Closed,    // Only Friday is Closed
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow
                };

                _dbContext.Comweekdays.Add(companyWeekdays);
                await _dbContext.SaveChangesAsync(); // Save now so we have the record
            }

            // 2. Now get employee weekdays (or create if not exists)
            var empWeekdays = await _dbContext.Empweekdays
                .FirstOrDefaultAsync(e => e.EmpId == employeeId && e.CompanyId == companyId);

            if (empWeekdays == null)
            {
                // Create new employee weekdays by copying from company default
                empWeekdays = new Empweekdays
                {
                    EmpId = employeeId,
                    CompanyId = companyId,
                    Sat = companyWeekdays.Sat,
                    Sun = companyWeekdays.Sun,
                    Mon = companyWeekdays.Mon,
                    Tue = companyWeekdays.Tue,
                    Wed = companyWeekdays.Wed,
                    Thu = companyWeekdays.Thu,
                    Fri = companyWeekdays.Fri,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow
                };
                _dbContext.Empweekdays.Add(empWeekdays);
            }
            else
            {
                // Always sync from company default (recommended when company policy changes)
                // Or you can make this conditional later if you add a "IsCustom" flag
                empWeekdays.Sat = companyWeekdays.Sat;
                empWeekdays.Sun = companyWeekdays.Sun;
                empWeekdays.Mon = companyWeekdays.Mon;
                empWeekdays.Tue = companyWeekdays.Tue;
                empWeekdays.Wed = companyWeekdays.Wed;
                empWeekdays.Thu = companyWeekdays.Thu;
                empWeekdays.Fri = companyWeekdays.Fri;
                empWeekdays.DateUpdated = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
