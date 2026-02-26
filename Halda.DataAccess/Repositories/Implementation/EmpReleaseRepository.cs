using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpReleaseRepository : BaseRepository<EmpRelease, string>, IEmpReleaseRepository
    {
        public EmpReleaseRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<EmpRelease>> GetAllWithEmployeeDetailsAsync()
        {
            return await _dbContext.EmpReleases
                .Include(er => er.Emp)
                .ThenInclude(e => e.Designation)
                .ToListAsync();
        }

        public async Task<List<Employee>> GetEmployeesAsync(string companyId)
        {
            return await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && e.IsActive)
                .Select(e => new Employee
                {
                    Id = e.Id,
                    Designation = e.Designation,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    IsActive = e.IsActive
                })
                .OrderBy(e => e.FirstName)
                .ToListAsync();
        }

        public async Task<List<Employee>> GetAllEmployeesAsync(string companyId)
        {
            return await _dbContext.Employees
                .Where(e => e.CompanyId == companyId)
                .Select(e => new Employee
                {
                    Id = e.Id,
                    Designation = e.Designation,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                })
                .OrderBy(e => e.FirstName)
                .ToListAsync();
        }

        public async Task<IEnumerable<EmpReleaseDto>> GetAllReleases(string companyId, string searchTerm, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            var query = _dbContext.EmpReleases
                .Where(er => er.CompanyId == companyId && er.IsDelete != true)
                .Include(er => er.Emp)
                    .ThenInclude(e => e.Department)
                .Include(er => er.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(er => er.Company)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                if (searchTerm == "n/a")
                {
                    query = query.Where(er =>
                        er.Emp.EmployeeCode == null ||
                        er.Emp.FirstName == null ||
                        er.Emp.LastName == null ||
                        er.Emp.Department.DeptName == null ||
                        er.Emp.Designation.DesigName == null ||
                        er.Emp.JobTitle == null ||
                        er.Remarks == null
                    );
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
                            er.Emp.Designation.DesigName.ToLower().Contains(searchTerm)) ||
                        (er.Emp.JobTitle != null && er.Emp.JobTitle.ToLower().Contains(searchTerm)) ||
                        (er.Remarks != null && er.Remarks.ToLower().Contains(searchTerm))
                    );
                }
            }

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
                        case "employeename":
                            query = query.Where(x => values.Any(v =>
                                ((x.Emp.FirstName + " " + x.Emp.LastName).ToLower().Contains(v.ToLower()) ||
                                 x.Emp.FirstName.ToLower().Contains(v.ToLower()) ||
                                 x.Emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;
                        case "designationname":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Emp.Designation == null || x.Emp.Designation.DesigName == null ||
                                        nonNAValues.Any(v => x.Emp.Designation != null && x.Emp.Designation.DesigName != null &&
                                            x.Emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Emp.Designation == null || x.Emp.Designation.DesigName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Emp.Designation != null && x.Emp.Designation.DesigName != null &&
                                    values.Any(v => x.Emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "department":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Emp.Department == null || x.Emp.Department.DeptName == null ||
                                        nonNAValues.Any(v => x.Emp.Department != null && x.Emp.Department.DeptName != null &&
                                            x.Emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Emp.Department == null || x.Emp.Department.DeptName == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Emp.Department != null && x.Emp.Department.DeptName != null &&
                                    values.Any(v => x.Emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "releasedate":
                            List<DateTime> parsedReleaseDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? parsedDate.ToUniversalTime() : default(DateTime))
                                .Where(d => d != default(DateTime))
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedReleaseDates.Any())
                                    query = query.Where(x => (x.ReleaseDate == default(DateTime)) ||
                                                            (x.ReleaseDate != default(DateTime) &&
                                                             parsedReleaseDates.Contains(x.ReleaseDate.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => x.ReleaseDate == default(DateTime));
                            }
                            else if (parsedReleaseDates.Any())
                            {
                                query = query.Where(x => x.ReleaseDate != default(DateTime) &&
                                    parsedReleaseDates.Contains(x.ReleaseDate.ToUniversalTime().Date));
                            }
                            break;
                        case "lastpresentdate":
                            List<DateTime> parsedLastPresentDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? parsedDate.ToUniversalTime() : default(DateTime))
                                .Where(d => d != default(DateTime))
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedLastPresentDates.Any())
                                    query = query.Where(x => (x.LastPresentDate == default(DateTime)) ||
                                                            (x.LastPresentDate != default(DateTime) &&
                                                             parsedLastPresentDates.Contains(x.LastPresentDate.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => x.LastPresentDate == default(DateTime));
                            }
                            else if (parsedLastPresentDates.Any())
                            {
                                query = query.Where(x => x.LastPresentDate != default(DateTime) &&
                                    parsedLastPresentDates.Contains(x.LastPresentDate.ToUniversalTime().Date));
                            }
                            break;
                        case "submitdate":
                            List<DateTime> parsedSubmitDates = values
                                .Where(v => v != "N/A")
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? parsedDate.ToUniversalTime() : default(DateTime))
                                .Where(d => d != default(DateTime))
                                .ToList();

                            if (containsNAValue)
                            {
                                if (parsedSubmitDates.Any())
                                    query = query.Where(x => (x.SubmitDate == default(DateTime)) ||
                                                            (x.SubmitDate != default(DateTime) &&
                                                             parsedSubmitDates.Contains(x.SubmitDate.ToUniversalTime().Date)));
                                else
                                    query = query.Where(x => x.SubmitDate == default(DateTime));
                            }
                            else if (parsedSubmitDates.Any())
                            {
                                query = query.Where(x => x.SubmitDate != default(DateTime) &&
                                    parsedSubmitDates.Contains(x.SubmitDate.ToUniversalTime().Date));
                            }
                            break;
                        case "remarks":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.Remarks == null ||
                                        nonNAValues.Any(v => x.Remarks != null && x.Remarks.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.Remarks == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.Remarks != null &&
                                    values.Any(v => x.Remarks.ToLower().Contains(v.ToLower())));
                            }
                            break;
                        case "releasetype":
                            if (containsNAValue)
                            {
                                var nonNAValues = values.Where(v => v != "N/A").ToList();
                                if (nonNAValues.Any())
                                {
                                    query = query.Where(x => x.ReleaseType == null ||
                                        nonNAValues.Any(v => x.ReleaseType != null && x.ReleaseType.ToLower().Contains(v.ToLower())));
                                }
                                else
                                {
                                    query = query.Where(x => x.ReleaseType == null);
                                }
                            }
                            else
                            {
                                query = query.Where(x => x.ReleaseType != null &&
                                    values.Any(v => x.ReleaseType.ToLower().Contains(v.ToLower())));
                            }
                            break;
                    }
                }
            }

            var rawResults = await query.ToListAsync();

            var result = rawResults
                .Select(er => new EmpReleaseDto
                {
                    Id = er.Id,
                    EmployeeId = er.Emp.Id,
                    EmployeeCode = er.Emp.EmployeeCode,
                    EmployeeName = $"{er.Emp.FirstName} {er.Emp.LastName}".Trim(),
                    DesignationName = er.Emp.Designation != null ? er.Emp.Designation.DesigName : string.Empty,
                    Department = er.Emp.Department != null ? er.Emp.Department.DeptName : string.Empty,
                    Position = er.Emp.JobTitle ?? string.Empty,
                    PhotoPath = string.IsNullOrEmpty(er.Emp.PhotoPath) ? null : er.Emp.PhotoPath,
                    ReleaseDate = er.ReleaseDate,
                    LastPresentDate = er.LastPresentDate,
                    SubmitDate = er.SubmitDate,
                    Remarks = er.Remarks,
                    ReleaseType = er.ReleaseType,
                    ResignLetter = er.ResignLetter,
                    SupportingDocuments = er.SupportingDocuments,
                    CompanyName = er.Company != null ? er.Company.CompanyName : "Unknown",
                    PrimaryAddress = er.Company != null ? er.Company.PrimaryAddress : "Unknown"
                })
                .ToList();

            return result;
        }

        public async Task<EmpRelease> GetReleaseByIdAsync(string id)
        {
            return await _dbContext.EmpReleases
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public void AddRelease(EmpRelease release)
        {
            _dbContext.EmpReleases.Add(release);
        }

        public void UpdateRelease(EmpRelease release)
        {
            _dbContext.EmpReleases.Update(release);
        }

        public async Task<string> CalculateServiceLength(string empId, DateTime submitDate, string companyId)
        {
            if (string.IsNullOrEmpty(empId) || string.IsNullOrEmpty(companyId))
            {
                return null;
            }

            var employee = await _dbContext.Employees
                .Where(e => e.Id == empId && e.CompanyId == companyId)
                .Select(e => new { e.JoiningDate })
                .FirstOrDefaultAsync();

            if (employee == null || employee.JoiningDate == null)
            {
                return null;
            }

            TimeSpan serviceDuration = submitDate - employee.JoiningDate.Value;
            double totalYears = serviceDuration.TotalDays / 365.25;

            return Math.Round(totalYears, 1).ToString("0.0");
        }

        public async Task AddReleaseAsync(EmpRelease release)
        {
            if (!string.IsNullOrEmpty(release.EmpId))
            {
                release.ServiceLength = await CalculateServiceLength(release.EmpId, release.LastPresentDate, release.CompanyId);
                release.NoticeDayServed = await CalculateNoticeDayServed(release.LastPresentDate, release.ReleaseDate, release.CompanyId);
            }

            _dbContext.EmpReleases.Add(release);

            if (!string.IsNullOrEmpty(release.EmpId))
            {
                var employee = await _dbContext.Employees
                    .FirstOrDefaultAsync(e => e.Id == release.EmpId && e.CompanyId == release.CompanyId);

                if (employee != null)
                {
                    employee.ReleaseDate = release.LastPresentDate;
                    employee.IsActive = false;
                }
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateReleaseAsync(EmpRelease release)
        {
            var existingRelease = await _dbContext.EmpReleases.FindAsync(release.Id);
            if (existingRelease == null) return;

            existingRelease.LastPresentDate = release.LastPresentDate;
            existingRelease.SubmitDate = release.SubmitDate;
            existingRelease.ReleaseDate = release.ReleaseDate;
            existingRelease.ReleaseType = release.ReleaseType;
            existingRelease.Remarks = release.Remarks;

            if (existingRelease.LastPresentDate != release.LastPresentDate &&
                !string.IsNullOrEmpty(release.EmpId))
            {
                var employee = await _dbContext.Employees
                    .FirstOrDefaultAsync(e => e.Id == release.EmpId && e.CompanyId == release.CompanyId);

                if (employee != null)
                {
                    employee.ReleaseDate = release.LastPresentDate;
                }
            }

            if (existingRelease.LastPresentDate != release.LastPresentDate &&
                !string.IsNullOrEmpty(release.EmpId))
            {
                existingRelease.ServiceLength = await CalculateServiceLength(
                    release.EmpId,
                    release.LastPresentDate,
                    release.CompanyId
                );
            }

            if (existingRelease.LastPresentDate != release.LastPresentDate ||
                existingRelease.ReleaseDate != release.ReleaseDate)
            {
                existingRelease.NoticeDayServed = await CalculateNoticeDayServed(
                    release.LastPresentDate,
                    release.ReleaseDate,
                    release.CompanyId
                );
            }

            await _dbContext.SaveChangesAsync();
        }

        // ✅ NEW METHOD: Update release from resign request (avoids tracking conflicts)
        public async Task UpdateReleaseFromResignRequestAsync(
            string releaseId,
            string empId,
            DateTime releaseDate,
            string releaseType,
            DateTime lastPresentDate,
            DateTime submitDate,
            string remarks,
            string resignLetter,
            string documentPath,
            string companyId,
            string userId,
            string serviceLength,
            string noticeDayServed)
        {
            // Find the existing release (this will be tracked)
            var existingRelease = await _dbContext.EmpReleases
                .FirstOrDefaultAsync(er => er.Id == releaseId);

            if (existingRelease == null)
            {
                throw new InvalidOperationException($"EmpRelease with ID {releaseId} not found");
            }

            // Update the existing tracked entity's properties
            existingRelease.EmpId = empId;
            existingRelease.ReleaseDate = releaseDate;
            existingRelease.ReleaseType = releaseType;
            existingRelease.LastPresentDate = lastPresentDate;
            existingRelease.SubmitDate = submitDate;
            existingRelease.Remarks = remarks;
            existingRelease.ResignLetter = resignLetter ?? string.Empty;
            existingRelease.SupportingDocuments = documentPath ?? string.Empty;
            existingRelease.CompanyId = companyId;
            existingRelease.DateUpdated = DateTime.UtcNow;
            existingRelease.UpdateByUserId = userId;
            existingRelease.IsDelete = false;
            existingRelease.ServiceLength = serviceLength;
            existingRelease.NoticeDayServed = noticeDayServed;

            // Update employee status
            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e => e.Id == empId && e.CompanyId == companyId);

            if (employee != null)
            {
                employee.ReleaseDate = lastPresentDate;
                employee.IsActive = false;
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> DeleteReleaseAsync(string id)
        {
            var release = await _dbContext.EmpReleases.FindAsync(id);
            if (release == null)
            {
                return false;
            }

            release.IsDelete = true;

            if (!string.IsNullOrEmpty(release.EmpId))
            {
                var employee = await _dbContext.Employees.FindAsync(release.EmpId);
                if (employee != null)
                {
                    employee.IsActive = true;
                }
            }

            await _dbContext.SaveChangesAsync();
            return true;
        }

        // ✅ FIXED: Added AsNoTracking to prevent tracking conflicts
        public async Task<(bool exists, string releaseId, bool isDeleted)> CheckEmployeeReleaseExistsAsync(string empId)
        {
            if (string.IsNullOrEmpty(empId))
            {
                return (false, null, false);
            }

            var existingRelease = await _dbContext.EmpReleases
                .AsNoTracking()  // ✅ This prevents tracking conflicts
                .Where(er => er.EmpId == empId)
                .Select(er => new { er.Id, er.IsDelete })
                .FirstOrDefaultAsync();

            if (existingRelease != null)
            {
                return (true, existingRelease.Id, existingRelease.IsDelete);
            }

            return (false, null, false);
        }

        public async Task SetEmployeeInactiveAsync(string empId, string companyId)
        {
            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e => e.Id == empId && e.CompanyId == companyId);

            if (employee != null)
            {
                employee.IsActive = false;
                _dbContext.Employees.Update(employee);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<string> GetEmployeeIdByCodeAndCompany(
            string employeeCode,
            string companyId,
            CancellationToken cancellationToken)
        {
            try
            {
                return await _dbContext.Employees
                    .Where(e =>
                        e.EmployeeCode == employeeCode &&
                        e.CompanyId == companyId)
                    .Select(e => e.Id)
                    .SingleOrDefaultAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex} : Error retrieving employee ID for code {employeeCode}");
                return null;
            }
        }

        public async Task<bool> CheckResignRequestWithStatusAsync(string empId, Status status)
        {
            if (string.IsNullOrEmpty(empId))
            {
                return false;
            }

            return await _dbContext.ResignRequests
                .AnyAsync(rr => rr.EmpId == empId && rr.Status == status);
        }

        public async Task<string> CalculateNoticeDayServed(DateTime submitDate, DateTime releaseDate, string companyId)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                return null;
            }

            await Task.CompletedTask;
            TimeSpan noticeDuration = releaseDate - submitDate;
            double totalDays = noticeDuration.TotalDays;

            return Math.Round(totalDays, 1).ToString("0.0");
        }
    }
}