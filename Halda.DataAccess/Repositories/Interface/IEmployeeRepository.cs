using Halda.Core.DTO;
using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.MobileDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Report;
using Halda.Core.Models.Onboarding;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeRepository : IRepository<Employee, string>
    {
        Task<IEnumerable<Employee>> GetBirthdayEmployeesAsync(DateTime date, string comId);
        Task<IEnumerable<Employee>> GetJoiningAnniversaryEmployeesAsync(DateTime date, string comId);
        Task<Employee?> GetEmployeeIdAndName(string userId, string comId, CancellationToken token);
        Task<bool> UpdateEmployeeAsync(Employee employee, CancellationToken token);
        Task<bool> SaveEmployeeAsync(Employee model);
        Task<List<Employee>> GetEmployess(string searchterm, DateTime? Dob, CancellationToken token);

        //Added filter query
        Task<List<EmpListResponseDTO>> GetEmployeeListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string isActive = "");
        //Mobile
        Task<List<EmpListResponseDTO>> GetMEmployeeListAsync(string searchterm, string department, string companyId, CancellationToken token, int page = 1, int size = 5);
        //Mobile
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token, Dictionary<string, FilterDTO.FilterField> filters = null, string isActive = "");
        Task<EmpListResponseDTO> GetEmployeeDataAsync(string employeeId, CancellationToken token);
        Task<bool> IsUserAssignedAlready(string empuserid, string comid);
        Task<List<string>> GetAllUsers(string comid);
        Task<bool> IsEmployeeCodeExistsAsync(string employeeCode, string excludedEmployeeId = null);
        Task<List<SelectListdto>> GetAllEmployees(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllEmployeeslist(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllEmployeesCodelist(string searchTerm, string companyId, CancellationToken token);
        Task<EmployeeDto> GetEmployeeByIdAsync(string id, CancellationToken cancellationToken);
        Task<EmployeeDto> GetEmployeeByCodeAsync(string employeeCode, string companyId, CancellationToken cancellationToken);
        Task UpdateEmployeeAsync(EmployeeDto employeeDto, CancellationToken cancellationToken);
        Task<string> GetEmployeeId(string userId, string comId, CancellationToken token);
        Task<List<DesignationViewModel>> GetDesignationlistAsync(string departmentId, CancellationToken token);
        Task<int> GetEmployeeCountAsync(string companyId);
        Task<int> GetActiveEmployeeCountAsync(string companyId);
        Task<int> GetReleasedThisMonthCountAsync(string companyId);
        Task<int> GetReleaseEmployeeCountAsync(string companyId);
        Task<int> GetNewJoiningsCurrentMonthCountAsync(string companyId);
        IQueryable<Employee> Query();

        Task<PaginatedEmployeeResultDTO> GetFilteredEmployees(string dropdownSearch, string empId, int pageNo, int pageSize, string comId, CancellationToken token);
        Task<List<MemberDto>> GetPagedEmployeesAsync(int pageNo, int pageSize);

        Task<List<SelectListdto>> GetEmployeeName(string searchTerm, string companyId, CancellationToken token);

        Task<EmpJobCardInfoDto?> GetEmpJobCardInfoAsync(string employeeId, string companyId, CancellationToken token);
        Task<(string? DesignationId, string? DepartmentId)> GetDesignationAndDepartmentByEmployeeIdAsync(string employeeId);

        Task<(List<Employee> Added, List<Employee> Updated)> AddOrUpdateEmployeesAsync(List<EmpListUploadDto> employeeDtos, string userId, string companyId, CancellationToken token);
        Task<Dictionary<string, Employee>> GetEmployeesByCodesAsync(List<string> employeeCodes, string companyId, CancellationToken token);
        Task<bool> IsEmployeeCodeExistsUnderCompanyAsync(string employeeCode, string companyId);
        Task<bool> IsEmployeeCodeExistsForOtherEmployeeAsync(string employeeCode, string companyId, string id);

        Task<IEnumerable<DepartmentStatisticsDTO>> GetDepartmentStatisticsAsync(string companyId, DateTime checkDate, float timezoneOffset, string searchQuery, CancellationToken token);
        Task<PaginatedList<DailyAttendanceDTO>> GetDailyAttendanceList(string companyId, DateTime? from, DateTime to, int pageNumber, int pageSize, string searchTerm, float timezoneOffset, CancellationToken token);

        //Done By fida
        public Task<List<AttendanceDto>> GetDailyAttendanceListByFida(string companyId, DateTime checkDate, CancellationToken token);

        //Mobile
        Task<PaginatedList<MAttendanceResponseModel>> GetMDailyAttendanceList(string companyId, DateTime fromDate, DateTime toDate, int pageNumber, int pageSize, string? searchTerm, string? department, CancellationToken token);

        //Mobile
        Task<Employee?> GetEmployeeByIdAsync2(string employeeId, CancellationToken cancellationToken);
        Task<List<Employee>> GetEmployeesByCourseIdAsync(string courseId);

        // ***************  Employee report reposiotyr interface ***************
        //Task<List<EmployeeReportDTO>> GetEmployeeReportAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string empstatus = "", string fromDate = "", string toDate = "", List<string> employeeIds = null);
        Task<List<EmployeeReportDTO>> GetEmployeeReportAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string empstatus = "", string fromDate = "", string toDate = "");
        Task<int> GetReportTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token, Dictionary<string, FilterDTO.FilterField> filters = null, string empstatus = "", string fromDate = "", string toDate = "");
        Task<EmployeeDetailsDTO> GetEmployeeDetailsById(string id, CancellationToken token);

        Task<List<SelectListdto>> GetAllEmployeesbyDepartment(string searchTerm, string companyId, string departmentId, CancellationToken token);
        Task<List<EmpListResponseDTO>> GetActiveEmployeeListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<int> GetActiveTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<string?> GetEmployeeIdByCodeAsync(string employeeCode, string companyId, CancellationToken token);
        Task UpdateEmployeeUserId(List<UserCreateDto> sucessList, string companyid);

        Task<IEnumerable<Employee>> GetEmployeesWithBirthdayOrAnniversary(
        string companyId,
        int month,
        int day,
        CancellationToken token);

        Task<List<string>> GetEmployeesByCriteriaAsync(string criteriaType, string criteriaId, CancellationToken token);

        Task<List<EmpUserListDTO>> GetEmpListForUserAsync(string searchTerm, string companyId, string userFilter, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalEmpCountForUserAsync(string searchTerm, string companyId, string userFilter, CancellationToken token);
    }
}