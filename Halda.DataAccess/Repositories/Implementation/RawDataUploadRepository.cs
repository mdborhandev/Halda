using GTR.Halda.Models.Dto;
using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class RawDataUploadRepository : BaseRepository2nd<RawDataUpload, string>, IRawDataUploadRepository
    {
        public RawDataUploadRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
        // Method to get raw data main with pagination and filtering
        public async Task<(List<RawDataMainDTO> Data, int TotalCount)> GetRawDataMain(DateTime? from, DateTime to, string companyId, int pageNumber, int pageSize, CancellationToken token)
        {
            try
            {
                var query = _dbContext.rawdatamain
                    .Where(x => x.CompanyId == companyId
                                && (from == null
                                    ? x.PunchDate == to.ToUniversalTime().Date
                                    : x.PunchDate >= from.Value.ToUniversalTime() && x.PunchDate <= to.ToUniversalTime())
                                && x.EmployeeId != null);

                // Count the total records for pagination
                var totalCount = await query.CountAsync(token);

                // Apply pagination and projection
                var rawData = await query
                    .OrderBy(x => x.PunchDate) // Adjust ordering as needed
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new RawDataMainDTO
                    {
                        Id = x.Id,
                        PunchDate = x.PunchDate.HasValue ? x.PunchDate.Value.ToString("dd-MMM-yyyy") : null,
                        CompanyId = x.CompanyId,
                        CompanyName = x.Company != null ? x.Company.CompanyName : "N/A",
                        CardNo = x.CardNo,
                        DeviceNo = x.DeviceNo,
                        EmployeeId = x.EmployeeId,
                        PunchTime = x.PunchTime.HasValue
                        ? x.PunchTime.Value.ToString("hh:mm tt")
                        : null,
                        MobileNo = x.Employee != null && x.Employee.EmergencyContact != null ? x.Employee.EmergencyContact : "N/A",
                        JoinDate = x.Employee != null && x.Employee.JoiningDate.HasValue
                        ? x.Employee.JoiningDate.Value.ToString("dd-MMM-yyyy")
                        : null,
                        EmployeeCode = x.Employee != null ? x.Employee.EmployeeCode : "N/A",
                        EmployeeName = x.Employee != null ? x.Employee.FirstName + " " + x.Employee.LastName : "N/A",
                        DesignationName = x.Employee != null && x.Employee.Designation != null ? x.Employee.Designation.DesigName : "N/A",
                        DesignationId = x.Employee != null && x.Employee.Designation != null ? x.Employee.Designation.Id : "N/A",
                        DepartmentName = x.Employee != null && x.Employee.Department != null ? x.Employee.Department.DeptName : "N/A",
                        DepartmentId = x.Employee != null && x.Employee.Department != null ? x.Employee.Department.Id : "N/A",
                        SectionName = x.Employee != null && x.Employee.Section != null ? x.Employee.Section.SecName : "N/A",
                        SectionId = x.Employee != null && x.Employee.Section != null ? x.Employee.Section.Id : "N/A",
                        LineName = x.Employee != null && x.Employee.Line != null ? x.Employee.Line.LineName : "N/A",
                        LineId = x.Employee != null && x.Employee.Line != null ? x.Employee.Line.Id : "N/A",
                        FloorName = x.Employee != null && x.Employee.Floor != null ? x.Employee.Floor.FloorName : "N/A",
                        FloorId = x.Employee != null && x.Employee.Floor != null ? x.Employee.Floor.Id : "N/A"
                    })
                    .ToListAsync(token);

                return (rawData, totalCount);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        // Method to get raw data uploads with pagination and filtering
        public async Task<(List<RawDataUploadsDTO> Data, int TotalCount)> GetRawDataUploads(DateTime? from, DateTime to, string searchQuery, float timezoneOffset, string companyId, int pageNumber, int pageSize, CancellationToken token)
        {
            try
            {
                var query = _dbContext.RawDataUploads
                    .Where(x => x.CompanyId == companyId
                                && (from == null
                                    ? x.PunchDate.Date == to.ToUniversalTime().AddHours(timezoneOffset).Date
                                    : x.PunchDate.Date >= from.Value.ToUniversalTime().AddHours(timezoneOffset).Date && x.PunchDate.Date <= to.ToUniversalTime().AddHours(timezoneOffset).Date)
                                && x.EmployeeId != null);

                // Count the total records for pagination
                var totalCount = await query.CountAsync(token);

                // Apply pagination and projection
                var rawData = await query
                    .OrderBy(x => x.PunchDate) // Adjust ordering as needed
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize == 0 ? totalCount : pageSize) // If pageSize is 0, take all records
                    .Select(x => new RawDataUploadsDTO
                    {
                        Id = x.Id,
                        PunchDate = x.PunchDate.ToString("dd-MMM-yyyy"),
                        CompanyId = x.CompanyId,
                        CompanyName = x.Company != null ? x.Company.CompanyName : "N/A",
                        CardNo = x.CardNo,
                        DeviceNo = x.DeviceNo,
                        EmployeeId = x.EmployeeId,
                        PunchTime = x.PunchTime.ToString("hh:mm tt"),
                        MobileNo = x.Employee != null && x.Employee.EmergencyContact != null ? x.Employee.EmergencyContact : "N/A",
                        JoinDate = x.Employee != null && x.Employee.JoiningDate.HasValue
                        ? x.Employee.JoiningDate.Value.ToString("dd-MMM-yyyy")
                        : null,
                        EmployeeCode = x.Employee != null ? x.Employee.EmployeeCode : "N/A",
                        EmployeeName = x.Employee != null ? x.Employee.FirstName + " " + x.Employee.LastName : "N/A",
                        DesignationName = x.Employee != null && x.Employee.Designation != null ? x.Employee.Designation.DesigName : "N/A",
                        DesignationId = x.Employee != null && x.Employee.Designation != null ? x.Employee.Designation.Id : "N/A",
                        DepartmentName = x.Employee != null && x.Employee.Department != null ? x.Employee.Department.DeptName : "N/A",
                        DepartmentId = x.Employee != null && x.Employee.Department != null ? x.Employee.Department.Id : "N/A",
                        SectionName = x.Employee != null && x.Employee.Section != null ? x.Employee.Section.SecName : "N/A",
                        SectionId = x.Employee != null && x.Employee.Section != null ? x.Employee.Section.Id : "N/A",
                        LineName = x.Employee != null && x.Employee.Line != null ? x.Employee.Line.LineName : "N/A",
                        LineId = x.Employee != null && x.Employee.Line != null ? x.Employee.Line.Id : "N/A",
                        FloorName = x.Employee != null && x.Employee.Floor != null ? x.Employee.Floor.FloorName : "N/A",
                        FloorId = x.Employee != null && x.Employee.Floor != null ? x.Employee.Floor.Id : "N/A"
                    })
                    .Where(
                        x =>
                            (string.IsNullOrEmpty(x.EmployeeCode) ? true : x.EmployeeCode.ToLower().Contains(searchQuery.ToLower())) ||
                            (string.IsNullOrEmpty(x.EmployeeName) ? true : x.EmployeeName.ToLower().Contains(searchQuery.ToLower())) ||
                            (string.IsNullOrEmpty(x.DesignationName) ? true : x.DesignationName.ToLower().Contains(searchQuery.ToLower())) ||
                            (string.IsNullOrEmpty(x.DepartmentName) ? true : x.DepartmentName.ToLower().Contains(searchQuery.ToLower())) ||
                            (string.IsNullOrEmpty(x.SectionName) ? true : x.SectionName.ToLower().Contains(searchQuery.ToLower()))
                    )
                    .ToListAsync(token);

                return (rawData, totalCount);
            }
            catch (Exception)
            {
                throw;
            }
        }
        // Method to get attendance data for a specific date
        public async Task<Dictionary<string, IEnumerable<object>>> GetAttendanceDataAsync(DateTime date,string comId)
        {
            var result = new Dictionary<string, IEnumerable<object>>();

            // Get machine attendance data
            var machineData = await _dbContext.RawDataUploads
            .Where(r => r.PunchDate.Date == date.Date && r.CompanyId == comId && r.CardNo != null) // Filter by date, company ID, and non-null CardNo
            .Join(
                _dbContext.Employees, // Join with the Employee table
                raw => raw.CardNo,    // Join key from RawDataUploads
                emp => emp.CardNo,    // Join key from Employee
                (raw, emp) => new MachineAttendanceData
                {
                    EmployeeId = emp.Id.ToString(), // Use Employee.Id
                    EmployeeCode = emp.EmployeeCode,
                    EmployeeName = $"{emp.FirstName} {emp.LastName}",
                    CardNo = raw.CardNo, // Use CardNo from RawDataUploads
                    PunchDate = raw.PunchDate,
                    PunchTime = raw.PunchTime,
                    DeviceNo = raw.DeviceNo,
                    DeviceType = raw.DeviceType,
                    Source = "Machine"
                })
            .ToListAsync();


            // Get app attendance data
            var appData = await _dbContext.RawDataUploadApp
            .Include(r => r.Employee)
            .Where(r => r.PunchDate.Date == date.Date && r.CompanyId == comId)
            .Select(r => new AppAttendanceData
            {
                EmployeeId = r.EmployeeId.ToString(),
                EmployeeCode = r.Employee.EmployeeCode,
                EmployeeName = r.Employee.FirstName + " " + r.Employee.LastName,
                PunchDate = r.PunchDate,
                PunchTime = r.PunchTime,
                LocationName = r.LocationName,
                Latitude = r.Latitude,
                Longitude = r.Longitude,
                IsCheckIn = r.IsCheckIn,
                Source = "App"
            })
            .ToListAsync();

            result.Add("MachineAttendance", machineData);
            result.Add("AppAttendance", appData);

            return result;
        }

        // Method to get attendance data for the last 7 days for a specific employee
        public async Task<Dictionary<string, IEnumerable<object>>> GetLast7DaysAttendanceData(DateTime startDate, DateTime endDate, string comId, string employeeId)
        {
            var result = new Dictionary<string, IEnumerable<object>>();

            // Get machine attendance data
            var machineData = await _dbContext.RawDataUploads
                .Where(r => r.PunchDate.Date >= startDate.Date && 
                            r.PunchDate.Date <= endDate.Date && 
                            r.CompanyId == comId &&  r.EmployeeId == employeeId &&
                            r.CardNo != null)
                .Join(
                    _dbContext.Employees,
                    raw => raw.CardNo,
                    emp => emp.CardNo,
                    (raw, emp) => new MachineAttendanceData
                    {
                        EmployeeId = emp.Id.ToString(),
                        EmployeeCode = emp.EmployeeCode,
                        EmployeeName = $"{emp.FirstName} {emp.LastName}",
                        CardNo = raw.CardNo,
                        PunchDate = raw.PunchDate,
                        PunchTime = raw.PunchTime,
                        DeviceNo = raw.DeviceNo,
                        DeviceType = raw.DeviceType,
                        Source = "Machine"
                    })
                .ToListAsync();

            // Get app attendance data
            var appData = await _dbContext.RawDataUploadApp
                .Include(r => r.Employee)
                .Where(r => r.PunchDate.Date >= startDate.Date && 
                            r.PunchDate.Date <= endDate.Date && r.EmployeeId == employeeId &&
                            r.CompanyId == comId)
                .Select(r => new AppAttendanceData
                {
                    EmployeeId = r.EmployeeId.ToString(),
                    EmployeeCode = r.Employee.EmployeeCode,
                    EmployeeName = r.Employee.FirstName + " " + r.Employee.LastName,
                    PunchDate = r.PunchDate,
                    PunchTime = r.PunchTime,
                    LocationName = r.LocationName,
                    Latitude = r.Latitude,
                    Longitude = r.Longitude,
                    IsCheckIn = r.IsCheckIn,
                    Source = "App"
                })
                .ToListAsync();

            result.Add("MachineAttendance", machineData);
            result.Add("AppAttendance", appData);

            return result;
        }
        // Method to get the raw data range for a specific company
        public async Task<RawDataRangeDto> GetRawDataRangeAsync(string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.VariableData.AsQueryable();

            // Get the raw data range using the company ID
            RawDataRangeDto? rawDataRange = await query
                .Where(x => x.CompanyId == companyId && x.Type == "Raw Data Range")
                .Select(x => new RawDataRangeDto
                {
                    RawDataRangeType = x.Value,
                    RawDataRangeValue = x.Value1
                })
                .FirstOrDefaultAsync(token);

            if (rawDataRange == null)
                throw new InvalidOperationException("No data found for the given company ID.");

            return rawDataRange;
        }

        // Return a dictionary containing employee codes and their corresponding IDs
        public async Task<Dictionary<string, string>> GetEmployeeIdsByFingerIdsAndCompany(List<string> list, string companyId, CancellationToken token)
        {
            var employeeList = await _dbContext.Employees
                .Where(e => e.FingerId != null && e.FingerId != "" && list.Contains(e.FingerId) && e.CompanyId == companyId && e.IsDelete == false)
                .Select(e => new { e.FingerId, e.Id })
                .ToListAsync(token);

            return employeeList.ToDictionary(e => e.FingerId, e => e.Id);
        }
    }
}