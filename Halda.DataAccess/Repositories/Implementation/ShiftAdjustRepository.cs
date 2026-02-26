using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ShiftAdjustRepository : BaseRepository<ShiftAdjust, string>, IShiftAdjustRepository
    {
        public ShiftAdjustRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        // Method to add shift adjustments for multiple employees
        public async Task<List<string>> AddShiftAdjustmentsAsync(ShiftAdjustDto model, string companyId, string userId, CancellationToken token)
        {
            var alreadyAdjustedEmpNames = new List<string>();

            // Iterate through each employee ID in the model
            foreach (var empId in model.EmpIds)
            {
                // Check if an adjustment already exists for this employee within the same date range
                var existingAdjustment = await _dbContext.ShiftAdjusts
                    .Where(s => s.EmpId == empId && model.FromDate <= s.FromDate && s.FromDate <= model.ToDate 
                        && model.FromDate <= s.ToDate && s.ToDate <= model.ToDate
                        && s.IsDelete == false)
                    .FirstOrDefaultAsync(token);

                if (existingAdjustment != null)
                {
                    // Get employee's name or ID to display in the validation message
                    var employee = await _dbContext.Employees.FindAsync(empId);
                    alreadyAdjustedEmpNames.Add(employee?.FirstName ?? empId); // Add employee name (or ID if name is not available)
                }
                else
                {
                    // No duplicate found, proceed with saving the adjustment
                    var shiftAdjustment = new ShiftAdjust
                    {
                        EmpId = empId,
                        ShiftId = model.ShiftId,
                        FromDate = model.FromDate,
                        ToDate = model.ToDate,
                        CompanyId = companyId,
                        CreatedByUserId = userId
                    };

                    // Add the shift adjustment entry to the context
                    await _dbContext.ShiftAdjusts.AddAsync(shiftAdjustment, token);
                }
            }

            return alreadyAdjustedEmpNames;
        }

        // Method to find an existing shift adjustment for an employee within a specific date range
        public async Task<ShiftAdjust> FindExistingShiftAdjustAsync(string empId, DateTime fromDate, DateTime toDate, string shiftAdjustId, CancellationToken token)
        {
            return await _dbContext.ShiftAdjusts
                .Where(s => s.EmpId == empId
                            && fromDate <= s.FromDate
                            && s.FromDate <= toDate
                            && fromDate <= s.ToDate
                            && s.ToDate <= toDate
                            && (s.Id != shiftAdjustId) // Exclude the current shift adjustment if it's an update
                            && s.IsDelete == false) 
                .FirstOrDefaultAsync(token);
        }

        // Method to get a paginated list of shift adjustments with optional search and date filters
        public async Task<List<ShiftAdjustDTO>> GetShiftAdjustListAsync(string searchTerm, string startDate, string endDate, string companyId, CancellationToken token, int page = 1, int size = 10)
        {
            var query = _dbContext.ShiftAdjusts
                .Include(s => s.Emp)
                .ThenInclude(emp => emp.Department)
                .Include(e => e.Emp.Designation)
                .Include(e => e.Emp.Section)
                .Include(e => e.Emp.Floor)
                .Include(e => e.Emp.Shift)
                .Include(s => s.Shift)
                .Where(x => x.CompanyId == companyId && x.IsDelete == false)
                .AsQueryable();

            // Apply search filters
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Emp.FirstName.ToLower().Contains(searchTerm) ||
                                         x.Emp.LastName.ToLower().Contains(searchTerm) ||
                                         x.Emp.Section.SecName.ToLower().Contains(searchTerm) || x.Emp.Designation.DesigName.ToLower().Contains(searchTerm) || x.Emp.Floor.FloorName.ToLower().Contains(searchTerm) ||
                                         x.Emp.EmployeeCode.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
            {
                var start = DateTimeOffset.Parse(startDate).UtcDateTime; // Start of the day
                var end = DateTimeOffset.Parse(endDate).UtcDateTime.AddDays(1).AddTicks(-1); // End of the day

                // Use UTC dates in the query
                query = query.Where(x => (start <= x.FromDate && x.FromDate <= end) || (start <= x.ToDate && x.ToDate <= end)
                    || (x.FromDate <= start && start <= x.ToDate) || (x.FromDate <= end && end <= x.ToDate));
            }

            query = query.OrderByDescending(x => x.Id)
                .Skip((page - 1) * size);

            if (size > 0)
            {
                query = query.Take(size);
            }
            // Apply pagination
                var shiftAdjustList = await query
                .Select(x => new ShiftAdjustDTO
                {
                    Id = x.Id,
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    EmpId = x.Emp.Id,
                    EmployeeFirstName = x.Emp.FirstName,
                    EmployeeLastName = x.Emp.LastName,
                    EmployeeCode = x.Emp.EmployeeCode,
                    SectionName = x.Emp.Section.SecName,
                    DesignationName = x.Emp.Designation.DesigName,
                    FloorName = x.Emp.Floor.FloorName,
                    ShiftId = x.Shift.Id,
                    MainShift = x.Emp.Shift.ShiftName,
                    AssignedShift = x.Shift.ShiftName
                })
                .ToListAsync(token);

            return shiftAdjustList;
        }

        // Method to get the total record count of shift adjustments with optional search and date filters
        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string startDate, string endDate, string companyId, CancellationToken token)
        {
            var query = _dbContext.ShiftAdjusts
                .Where(x => x.CompanyId == companyId && x.IsDelete == false)
                .AsQueryable();

            // Apply search filters
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Emp.FirstName.ToLower().Contains(searchTerm) ||
                                         x.Emp.LastName.ToLower().Contains(searchTerm) ||
                                         x.Emp.Section.SecName.ToLower().Contains(searchTerm) || x.Emp.Designation.DesigName.ToLower().Contains(searchTerm) || x.Emp.Floor.FloorName.ToLower().Contains(searchTerm) ||
                                         x.Emp.EmployeeCode.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
            {
                var start = DateTimeOffset.Parse(startDate).UtcDateTime; // Start of the day
                var end = DateTimeOffset.Parse(endDate).UtcDateTime.AddDays(1).AddTicks(-1); // End of the day

                // Use UTC dates in the query
                query = query.Where(x => (start <= x.FromDate && x.FromDate <= end) || (start <= x.ToDate && x.ToDate <= end));
            }

            // Return total count of records
            return await query.CountAsync(token);
        }

        // Return a dictionary containing employee codes and their corresponding IDs
        public async Task<Dictionary<string, string>> GetEmployeeIdsByCodesAndCompany(List<string> list, string companyId, CancellationToken token)
        {
            var employeeList = await _dbContext.Employees
                .Where(e => e.EmployeeCode != null && e.EmployeeCode != "" && list.Contains(e.EmployeeCode) && e.CompanyId == companyId) // Ensure distinct employee codes
                .Select(e => new { e.EmployeeCode, e.Id })
                .ToListAsync(token);

            return employeeList.DistinctBy(e => e.EmployeeCode).ToList().ToDictionary(e => e.EmployeeCode, e => e.Id);
        }

        // Return a dictionary containing shift names and their corresponding IDs
        public async Task<Dictionary<string, string>> GetShiftIdsByShiftNamesAndCompany(List<string> list, string companyId, CancellationToken token)
        {
            var shiftList = await _dbContext.Shifts
                .Where(s => s.ShiftName != null && s.ShiftName != "" && 
                    (
                        // Check if the shift name is in the provided list
                        list.Contains(s.ShiftName.ToLower())
                    ) && 
                    s.CompanyId == companyId && s.isActive == true && s.IsDelete == false)
                .Select(s => new { s.ShiftName, s.Id })
                .ToListAsync(token);

            return shiftList.ToDictionary(s => s.ShiftName, s => s.Id);
        }

        // Method to remove a shift adjustment by setting IsDelete to true (soft delete)
        public async Task RemoveAsync(string shiftAdjustId)
        {
            // Soft delte the shift with the given ID
            var shiftAdjustments = await _dbContext.ShiftAdjusts
                .FindAsync(shiftAdjustId);

            if (shiftAdjustments != null)
            {
                shiftAdjustments.IsDelete = true; // Set IsDelete to true for soft delete
                _dbContext.ShiftAdjusts.Update(shiftAdjustments); // Update the entity in the context
                await _dbContext.SaveChangesAsync(); // Save changes to the database
            }
        }
    }
}
