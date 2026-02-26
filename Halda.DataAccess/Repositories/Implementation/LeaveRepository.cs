using Halda.Core.DTO;
using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class LeaveRepository : BaseRepository<Leave, string>, ILeaveRepository
    {

        public LeaveRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<Leave>> GetLeaveListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            var query = _dbContext.Leaves.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.LeaveName.ToLower().Contains(searchTerm) ||
                                         x.Allowedfor.ToLower().Contains(searchTerm));
            }

            // Filter by Company ID
            query = query.Where(x => x.CompanyId == companyId && x.IsDelete == false);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var leaves = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return leaves;
        }

        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.Leaves.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.LeaveName.ToLower().Contains(searchTerm) ||
                                         x.Allowedfor.ToLower().Contains(searchTerm));
            }

            // Filter by Company ID
            return await query.CountAsync(token);
        }

        public async Task<List<SelectListdto>> GetAllLeaves(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.Leaves.AsQueryable();
            query = query.Where(x => x.CompanyId == companyId);
            // Check if searchTerm is null or empty, if so load the first 10 leaves
            if (string.IsNullOrEmpty(searchTerm))
            {
                query = query.Take(10);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();
                query = query.Where(l => l.DisplayName.ToLower().Contains(lowerCaseSearchTerm));
            }

            var result = await query.Select(l => new SelectListdto
            {
                Id = l.Id,
                Text = l.DisplayName // DisplayName for the search list
            }).ToListAsync(token);

            return result;
        }
        public async Task<Leave?> GetLeaveDetailsById(string leaveTypeId, string companyId, CancellationToken token)
        {
            // Query the Leave table for the specific leaveTypeId and CompanyId
            return await _dbContext.Leaves
                .Where(l => l.Id == leaveTypeId && l.CompanyId == companyId && l.IsActive == true)
                .FirstOrDefaultAsync(token);
        }
        public async Task<List<LeaveDto>> GetLeavesByEmployeeType(string emptype, string empst, string empId, string companyId, CancellationToken token)
        {
            var today = DateTime.UtcNow.Date;

            // Get employee data
            var employeeData = await _dbContext.Employees
                .Where(x => x.Id == empId && x.CompanyId == companyId)
                .FirstOrDefaultAsync(token);

            if (employeeData == null)
                return new List<LeaveDto>();

            var leaveBalances = await _dbContext.EmpLeaveBalances
                .Where(elb => elb.EmpId == empId && elb.CompanyId == companyId && elb.Year == today.Year)
                .ToListAsync(token);

            var remainingLeaves = leaveBalances.DistinctBy(elb => elb.LeaveTypeId).ToList().ToDictionary(
                lb => lb.LeaveTypeId,
                lb => (lb.Balance - lb.Used)
            );

            // Load all leaves for the company and filter in C#
            var leaves = await _dbContext.Leaves
                .Where(l => l.CompanyId == companyId && l.IsActive==true)
                .ToListAsync(token);

            // Filter leaves by EmployeeType and EmployeeStatus
            var filteredLeaves = leaves.Where(l =>
                IsMatch(l.EmployeeType, emptype.ToLower()) &&
                IsMatch(l.EmployeeStatus, empst.ToLower())
            ).ToList();


            //var filteredLeaves = leaves.Where(l =>
            //    IsMatch(l.EmployeeType, emptype.ToLower())

            //).ToList();

            // Final eligibility check
            var eligibleLeaves = filteredLeaves.Where(l =>
                (
                    (l.EligibleAfterConfirmation == true &&
                     employeeData.ConfirmationDate.HasValue &&
                     employeeData.ConfirmationDate.Value.Date <= today)
                    ||
                    (l.EligibleAfterConfirmation == false &&
                     l.DaysForEligibility.HasValue &&
                     employeeData.JoiningDate.HasValue &&
                     (today - employeeData.JoiningDate.Value.Date).TotalDays >= l.DaysForEligibility.Value)
                 ) && (l.IsLieuType || (remainingLeaves.Keys.Contains(l.Id) && remainingLeaves[l.Id] > 0))
            ).Select(l => new LeaveDto
            {
                Id = l.Id.ToString(),
                LeaveName = l.LeaveName,
                Gender = l.Gender,
                EligibleAfterConfirmation = l.EligibleAfterConfirmation,
                DaysForEligibility = l.EligibleAfterConfirmation ? null : l.DaysForEligibility,
                IsLieuType = l.IsLieuType,
                WithinDays = l.WithinDays,

            }).ToList();

            return eligibleLeaves;
        }

        // Helper function for CSV matching
        private bool IsMatch(string csv, string value)
        {
            if (string.IsNullOrEmpty(csv) || string.IsNullOrEmpty(value))
                return false;

            var list = csv.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim().ToLower());
            return list.Contains(value);
        }


        public async Task<Leave?> GetByDisplayNameAndCompanyIdAsync(string displayName, string companyId)
        {
            return await _dbContext.Leaves
                .FirstOrDefaultAsync(l => l.DisplayName == displayName && l.CompanyId == companyId);
        }
    }
}
