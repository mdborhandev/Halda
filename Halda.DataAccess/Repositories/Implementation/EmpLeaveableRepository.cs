using Halda.Core.Enums;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpLeaveableRepository : BaseRepository<EmpLeaveAvail, string>, IEmpLeaveableRepository
    {
        public EmpLeaveableRepository(HaldaDbContext context) : base(context)
        {

        }
        public async Task<bool> ExistsInDateRangeAsync(string employeeId, DateTime fromDate, DateTime toDate, string? excludeId = null)
        {
            return await _dbContext.Set<EmpLeaveAvail>()
                .AnyAsync(x => x.EmployeeId == employeeId &&
                               (excludeId == null || x.Id != excludeId) &&
                               x.LeaveStatus != Status.Rejected && // Filter out rejected leaves
                               (
                                   (fromDate >= x.FromDate && fromDate <= x.ToDate) ||
                                   (toDate >= x.FromDate && toDate <= x.ToDate) ||
                                   (x.FromDate >= fromDate && x.FromDate <= toDate) ||
                                   (x.ToDate >= fromDate && x.ToDate <= toDate)
                               ));
        }

        public async Task<List<EmpLeaveAvailDto>> GetLeaveAdjustListAsync(
            bool pending,
            string searchTerm,
            string startDate,
            string endDate,
            string companyId,
            CancellationToken token,
            int page = 1,
            int size = 10)
        {
            var query = _dbContext.EmpLeaveAvails
                .Where(e => e.IsDelete != true)
                .Include(e => e.Employee)
                .ThenInclude(employee => employee.Department)
                .Include(e => e.Employee.Designation)
                .Include(e => e.LeaveType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LeaveTypeId.ToLower().Contains(searchTerm) ||
                    x.Employee.FirstName.ToLower().Contains(searchTerm) ||
                    x.Employee.EmployeeCode.ToLower().Contains(searchTerm) ||
                    x.Employee.LastName.ToLower().Contains(searchTerm) ||
                    x.LeaveType.DisplayName.ToLower().Contains(searchTerm) ||
                    x.LeaveType.LeaveName.ToLower().Contains(searchTerm) ||
                    x.FromDate.ToString().Contains(searchTerm) ||
                    x.ToDate.ToString().Contains(searchTerm) || 
                    x.TotalDays.ToString().Contains(searchTerm)||
                    x.Option.ToLower().Contains(searchTerm)
                );
            }

            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate) &&
                DateTime.TryParse(startDate, out var start) && DateTime.TryParse(endDate, out var end))
            {
                query = query.Where(x => x.InputDate >= start && x.InputDate <= end);
            }

            if (!string.IsNullOrEmpty(companyId))
            {
                query = query.Where(x => x.CompanyId == companyId);
            }

            query = query.Where(u =>
                (pending && u.LeaveStatus == Core.Enums.Status.Request) ||
                (!pending &&
                    (u.LeaveStatus == Core.Enums.Status.Approved || u.LeaveStatus == Core.Enums.Status.Rejected)))
                .OrderByDescending(x => x.Id);

            if (size > 0)
            {
                query = query
                    .Skip((page - 1) * size)
                    .Take(size);
            }

            var result = await query
                .Select(x => new EmpLeaveAvailDto
                {
                    Id = x.Id,
                    TotalDays = x.TotalDays,
                    EmployeeName =
                        (x.Employee.FirstName != null ? x.Employee.FirstName : "") +
                        " " +
                        (x.Employee.LastName != null ? x.Employee.LastName : ""),
                    PhotoPath = (x.Employee.PhotoPath),
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    ReplaceDate = x.ReplaceDate,
                    Remarks = x.Remarks ?? "",
                    OptionId = _dbContext.VariableData
                                        .Where(a => a.Id == x.Option)
                                        .Select(a => a.Value)
                                        .FirstOrDefault() ?? "",
                    Option = x.Option ?? "",
                    UpdateByUserId = x.UpdateByUserId,
                    DesignationName = x.Employee.Designation != null ? x.Employee.Designation.DesigName : "",
                    LeaveStatus = x.LeaveStatus,
                    AttachDocument = x.AttachDocument ?? "",
                    EmployeeCode = x.Employee.EmployeeCode ?? "",
                    EmployeeId = x.EmployeeId,
                    ApprovedBy = x.UpdateByUserId != null && x.UpdateByUserId != string.Empty
                        ? _dbContext.Employees
                            .Where(u => u.EmpUserId == x.UpdateByUserId)
                            .Select(y =>
                                (y.FirstName != null ? y.FirstName : "") +
                                " " +
                                (y.LastName != null ? y.LastName : ""))
                            .SingleOrDefault() ?? ""
                        : "", // Return an empty string if UpdateByUserId is null or empty
                    LeaveTypeId = x.LeaveTypeId ?? "",
                    LeaveName = x.LeaveType != null ? x.LeaveType.LeaveName : "",
                    DisplayName = _dbContext.Leaves.Where(l => l.LeaveName == x.LeaveType.LeaveName).Select(l => l.DisplayName).FirstOrDefault() ?? "",
                }).ToListAsync(token);

            return result;
        }

        public async Task<int> GetTotalRecordCountAsync(bool pending, string searchTerm, string startDate, string endDate, string companyId, CancellationToken token)
        {
            var query = _dbContext.EmpLeaveAvails.AsQueryable();

            query = query.Where(x => x.IsDelete != true && pending? x.LeaveStatus == Status.Request : (x.LeaveStatus == Status.Approved || x.LeaveStatus == Status.Rejected));

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.LeaveTypeId.ToLower().Contains(searchTerm) ||
                                        x.Employee.FirstName.ToLower().Contains(searchTerm) ||
                                        x.Employee.LastName.ToLower().Contains(searchTerm));
            }

            // Apply date range filter
            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
            {
                if (DateTime.TryParse(startDate, out var start) && DateTime.TryParse(endDate, out var end))
                {
                    query = query.Where(x => x.InputDate >= start && x.InputDate <= end);
                }
            }

            // Apply company filter
            query = query.Where(x => x.CompanyId == companyId);

            int recordCount = await query.CountAsync(token);

            return recordCount;
        }      

        public async Task<List<EmpLeaveAvailDto>> GetEmployeeLeaveAvailListAsync(
    string employeeId,
    string searchTerm,
    string startDate,
    string endDate,
    string companyId,
    CancellationToken token,
    int page = 1,
    int size = 10)
        {
            var query = _dbContext.EmpLeaveAvails
                .Include(e => e.Employee)
                .ThenInclude(employee => employee.Department)
                .Include(e => e.Employee.Designation)
                .Include(e => e.LeaveType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(employeeId))
            {
                query = query.Where(x => x.EmployeeId == employeeId);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.LeaveTypeId.ToLower().Contains(searchTerm) ||
                    x.Employee.FirstName.ToLower().Contains(searchTerm) ||
                    x.Employee.EmployeeCode.ToLower().Contains(searchTerm) ||
                    x.Employee.LastName.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate) &&
                DateTime.TryParse(startDate, out var start) && DateTime.TryParse(endDate, out var end))
            {
                query = query.Where(x => x.InputDate >= start && x.InputDate <= end);
            }

            if (!string.IsNullOrEmpty(companyId))
            {
                query = query.Where(x => x.CompanyId == companyId);
            }

            query = query.OrderByDescending(x => x.Id)
                .Skip((page - 1) * size);

            if (size > 0)
            {
                query = query.Take(size);
            }

            var result = await query
                .Select(x => new EmpLeaveAvailDto
                {
                    Id = x.Id,
                    TotalDays = x.TotalDays,
                    EmployeeName =
                        (x.Employee.FirstName != null ? x.Employee.FirstName : "") +
                        " " +
                        (x.Employee.LastName != null ? x.Employee.LastName : ""),
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    Remarks = x.Remarks ?? "",
                    Option = _dbContext.VariableData
                                        .Where(a => a.Id == x.Option)
                                        .Select(a => a.Value)
                                        .FirstOrDefault() ?? "",
                    OptionId = x.Option ?? "",
                    InputDate = x.InputDate,
                    UpdateByUserId = x.UpdateByUserId,
                    DesignationName = x.Employee.Designation != null ? x.Employee.Designation.DesigName : "",
                    LeaveStatus = x.LeaveStatus,
                    AttachDocument = x.AttachDocument ?? "",
                    EmployeeCode = x.Employee.EmployeeCode ?? "",
                    EmployeeId = x.EmployeeId,
                    ApprovedBy = x.UpdateByUserId != null && x.UpdateByUserId != string.Empty
                        ? _dbContext.Employees
                            .Where(u => u.EmpUserId == x.UpdateByUserId)
                            .Select(y =>
                                (y.FirstName != null ? y.FirstName : "") +
                                " " +
                                (y.LastName != null ? y.LastName : ""))
                            .SingleOrDefault() ?? ""
                        : "", // Return an empty string if UpdateByUserId is null or empty
                    LeaveTypeId = x.LeaveTypeId ?? "",
                    LeaveName = x.LeaveType != null ? x.LeaveType.LeaveName : ""
                })
                .ToListAsync(token);

            return result;
        }

        public async Task<int> GetTotalRecordCountForEmployeeAsync(
    string employeeId,
    string searchTerm,
    string startDate,
    string endDate,
    string companyId,
    CancellationToken token)
        {
            var query = _dbContext.EmpLeaveAvails.AsQueryable();

            if (!string.IsNullOrEmpty(employeeId))
            {
                query = query.Where(x => x.EmployeeId == employeeId);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.LeaveTypeId.ToLower().Contains(searchTerm) ||
                                         x.Employee.FirstName.ToLower().Contains(searchTerm) ||
                                         x.Employee.LastName.ToLower().Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate) &&
                DateTime.TryParse(startDate, out var start) && DateTime.TryParse(endDate, out var end))
            {
                query = query.Where(x => x.InputDate >= start && x.InputDate <= end);
            }

            if (!string.IsNullOrEmpty(companyId))
            {
                query = query.Where(x => x.CompanyId == companyId);
            }

            return await query.CountAsync(token);
        }


        public async Task<EmpLeaveAvailDto?> GetEmployeeLeaveAvailByIdAsync(string id, CancellationToken token)
        {
            var query = _dbContext.EmpLeaveAvails
                .Include(e => e.Employee)
                    .ThenInclude(emp => emp.Department)
                .Include(e => e.Employee.Designation)
                .Include(e => e.Employee.Unit)
                .Include(e => e.Employee.Floor)
                .Include(e => e.Employee.Line)
                .Include(e => e.LeaveType)
                .AsQueryable();

            var result = await query
                .Where(x => x.Id == id)
                .Select(x => new EmpLeaveAvailDto
                {
                    Id = x.Id,
                    TotalDays = x.TotalDays,
                    EmployeeName = (x.Employee.FirstName ?? "") + " " + (x.Employee.LastName ?? ""),
                    FromDate = x.FromDate,
                    ToDate = x.ToDate,
                    Remarks = x.Remarks ?? "",
                    Option = _dbContext.VariableData
                                        .Where(a => a.Id == x.Option)
                                        .Select(a => a.Value)
                                        .FirstOrDefault() ?? "",
                    OptionId = x.Option ?? "",
                    UpdateByUserId = x.UpdateByUserId,
                    DepartmentName = x.Employee.Department != null ? x.Employee.Department.DeptName : "",
                    DepartmentId = x.Employee.DepartmentId ?? "",
                    DesignationName = x.Employee.Designation != null ? x.Employee.Designation.DesigName : "",
                    DesignationId = x.Employee.DesignationId ?? "",
                    LeaveStatus = x.LeaveStatus,
                    AttachDocument = x.AttachDocument ?? "",
                    EmployeeCode = x.Employee.EmployeeCode ?? "",
                    EmployeeId = x.EmployeeId,
                    ApprovedBy = !string.IsNullOrEmpty(x.UpdateByUserId)
                        ? _dbContext.Employees
                            .Where(u => u.EmpUserId == x.UpdateByUserId)
                            .Select(y => (y.FirstName ?? "") + " " + (y.LastName ?? ""))
                            .SingleOrDefault() ?? ""
                        : "",
                    LeaveTypeId = x.LeaveTypeId ?? "",
                    LeaveName = x.LeaveType != null ? x.LeaveType.LeaveName : "",

                    UnitId = x.Employee.UnitId,
                    UnitName = x.Employee.Unit != null ? x.Employee.Unit.UnitName : "",

                    FloorId = x.Employee.FloorId,
                    FloorName = x.Employee.Floor != null ? x.Employee.Floor.FloorName : "",

                    LineId = x.Employee.LineId,
                    LineName = x.Employee.Line != null ? x.Employee.Line.LineName : ""
                })
                .FirstOrDefaultAsync(token);

            return result;
        }


        public async Task<EmpLeaveAvail> GetByTableValueIdAsync(string tableValueId, CancellationToken token)
        {
            return await _dbContext.EmpLeaveAvails.FirstOrDefaultAsync(m => m.Id == tableValueId, token);
        }

        public async Task<List<string>> GetOverlappingEmployeeIdsAsync(DateTime fromDate, DateTime toDate, string cmpId)
        {
            fromDate = DateTime.SpecifyKind(fromDate, DateTimeKind.Utc);
            toDate = DateTime.SpecifyKind(toDate, DateTimeKind.Utc);
            var overlappingEmployeeIds = await _dbContext.EmpLeaveAvails
                .Where(l => l.Employee != null
                            && l.Employee.CompanyId == cmpId
                            && l.FromDate <= toDate
                            && l.ToDate >= fromDate)
                .Select(l => l.EmployeeId)
                .Distinct()
                .ToListAsync();

            return overlappingEmployeeIds;
        }


        public async Task<EmpLeaveAvailDto?> GetLeaveableByIdAsync(string leaveableId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(leaveableId))
                return null;

            var result = await _dbContext.EmpLeaveAvails
                .Include(l => l.Employee)
                    .ThenInclude(e => e.Department)
                .Include(l => l.Employee)
                    .ThenInclude(e => e.Designation)
                .Include(l => l.Employee)
                    .ThenInclude(e => e.Unit)
                .Include(l => l.Employee)
                    .ThenInclude(e => e.Floor)
                .Include(l => l.Employee)
                    .ThenInclude(e => e.Line)
                .Include(l => l.LeaveType)
                .Where(l => l.Id == leaveableId && !l.IsDelete)
                .Select(l => new EmpLeaveAvailDto
                {
                    Id = l.Id,
                    EmployeeId = l.EmployeeId,
                    EmployeeCode = l.Employee.EmployeeCode,
                    EmployeeName = l.Employee.EmpFullName ?? (l.Employee.FirstName + " " + l.Employee.LastName),
                    PhotoPath = l.Employee.PhotoPath,
                    DesignationId = l.Employee.DesignationId,
                    DesignationName = l.Employee.Designation != null ? l.Employee.Designation.DesigName : null,
                    DepartmentId = l.Employee.DepartmentId,
                    DepartmentName = l.Employee.Department != null ? l.Employee.Department.DeptName : null,
                    UnitId = l.Employee.UnitId,
                    UnitName = l.Employee.Unit != null ? l.Employee.Unit.UnitName : null,
                    FloorId = l.Employee.FloorId,
                    FloorName = l.Employee.Floor != null ? l.Employee.Floor.FloorName : null,
                    LineId = l.Employee.LineId,
                    LineName = l.Employee.Line != null ? l.Employee.Line.LineName : null,

                    LeaveTypeId = l.LeaveTypeId,
                    LeaveName = l.LeaveType != null ? l.LeaveType.LeaveName : null,

                    InputDate = l.InputDate,
                    TotalDays = l.TotalDays,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    FormattedFromDate = l.FromDate.ToString("yyyy-MM-dd"),
                    FormattedToDate = l.ToDate.ToString("yyyy-MM-dd"),
                    Remarks = l.Remarks,
                    Option = l.Option,
                    LeaveStatus = l.LeaveStatus,
                    AttachDocument = l.AttachDocument,
                    DeskLookByEmployeeId = l.DeskLookByEmployeeId,
                    ReplaceDate = l.ReplaceDate,
                    CompanyId = l.CompanyId,
                    isDelete = l.IsDelete,
                })
                .FirstOrDefaultAsync(token);

            return result;
        }

    }
}
