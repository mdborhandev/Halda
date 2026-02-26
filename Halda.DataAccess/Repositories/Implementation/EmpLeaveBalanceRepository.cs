using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpLeaveBalanceRepository : BaseRepository<EmpLeaveBalance, string>, IEmpLeaveBalanceRepository
    {
        public EmpLeaveBalanceRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<Leave>> GetLeavesByCompanyIdAsync(string companyId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                // Return an empty list if no CompanyId is provided
                return new List<Leave>();
            }

            // Retrieve leaves filtered by CompanyId
            var leaves = await _dbContext.Leaves
                .Where(x => x.CompanyId == companyId && x.IsActive==true)
                .ToListAsync(token);

            // If no leaves found, return an empty list
            return leaves ?? new List<Leave>();
        }
        public async Task<EmpBalanceListResponse> GetLeaveBalanceListAsync(EmpBalanceRequest request, CancellationToken token)
        {

            var employeeQuery = _dbContext.Employees.Where(x => x.CompanyId == request.CompanyId && x.IsActive && !x.IsDelete);

            
            if (!string.IsNullOrEmpty(request.SearchQuery))
            {
                var search = $"%{request.SearchQuery.Trim().ToLower()}%";
                employeeQuery = employeeQuery.Where(x =>
                    EF.Functions.Like(x.EmployeeCode.ToLower(), search) ||
                    EF.Functions.Like(x.FirstName.ToLower(), search)|| 
                    EF.Functions.Like(x.EmpStatus.ToLower(), search)|| 
                    EF.Functions.Like(x.EmployeeType.ToLower(), search)
                    
                    );
            }

            
            if (!string.IsNullOrEmpty(request.EmpId))
                employeeQuery = employeeQuery.Where(x => x.Id == request.EmpId);
            if (!string.IsNullOrEmpty(request.DepartmentId))
                employeeQuery = employeeQuery.Where(x => x.DepartmentId == request.DepartmentId);
            if (!string.IsNullOrEmpty(request.DesignationId))
                employeeQuery = employeeQuery.Where(x => x.DesignationId == request.DesignationId);
            if (!string.IsNullOrEmpty(request.SectionId))
                employeeQuery = employeeQuery.Where(x => x.SectionId == request.SectionId);
            if (!string.IsNullOrEmpty(request.LineId))
                employeeQuery = employeeQuery.Where(x => x.LineId == request.LineId);
            if (!string.IsNullOrEmpty(request.FloorId))
                employeeQuery = employeeQuery.Where(x => x.FloorId == request.FloorId);

           
            var total = await employeeQuery.CountAsync(token);

            if (request.pageSize != -1)
            {
                employeeQuery = employeeQuery
                    .Skip((request.pageNumber - 1) * request.pageSize)
                    .Take(request.pageSize);
            }

           
            var result = await employeeQuery
                .Select(emp => new EmpLeaveBalanceDTO
                {
                    ConfirmationDate = emp.ConfirmationDate.Value.ToLocalTime().ToString("dd-MMM-yyyy"),
                    JoiningDate = emp.JoiningDate.Value.ToLocalTime().ToString("dd-MMM-yyyy"),
                    Department = emp.Department != null ? emp.Department.DeptName : "",
                    Designation = emp.Designation != null ? emp.Designation.DesigName : "",
                    EmpId = emp.Id,
                    EmpName = emp.FirstName + " " + emp.LastName,
                    EmployeeCode = emp.EmployeeCode,
                    EmpStatus = emp.EmpStatus,
                    Emptype = emp.EmployeeType,
                    Floor = emp.Floor != null ? emp.Floor.FloorName : "",
                    Line = emp.Line != null ? emp.Line.LineName : "",
                    Section = emp.Section != null ? emp.Section.SecName : "",

                 
                    LeaveBalances = _dbContext.Leaves
                        .Where(lt => lt.CompanyId == request.CompanyId && lt.IsActive && !lt.IsDelete)
                        .Select(lt => new EmpBalanceList
                        {
                            EmpId = emp.Id,
                            LeaveId = lt.Id,
                            LeaveName = lt.LeaveName,
                            Balance = _dbContext.EmpLeaveBalances
                                .Where(b => b.EmpId == emp.Id
                                         && b.LeaveTypeId == lt.Id
                                         && b.Year == request.Year
                                         && b.CompanyId == request.CompanyId)
                                .Select(b => b.Balance)
                                .FirstOrDefault(),

                            Available = _dbContext.EmpLeaveBalances
                                .Where(b => b.EmpId == emp.Id
                                         && b.LeaveTypeId == lt.Id
                                         && b.Year == request.Year
                                         && b.CompanyId == request.CompanyId)
                                .Select(b => b.Available)
                                .FirstOrDefault(),

                            Used = _dbContext.EmpLeaveBalances
                                .Where(b => b.EmpId == emp.Id
                                         && b.LeaveTypeId == lt.Id
                                         && b.Year == request.Year
                                         && b.CompanyId == request.CompanyId)
                                .Select(b => b.Used)
                                .FirstOrDefault()
                        })
                        .Select(x => new EmpBalanceList
                        {
                            EmpId = x.EmpId,
                            LeaveId = x.LeaveId,
                            LeaveName = x.LeaveName,
                            Balance = x.Balance,     
                            Available = x.Available, 
                            Used = x.Used            
                        })
                        .ToList()
                })
                .ToListAsync(token);


            return new EmpBalanceListResponse { Count= total, Data = result };  




            //// Base query for employees
            //var query = _dbContext.Employees
            //    .Where(e => e.CompanyId == companyId && e.IsDelete != true && e.IsActive == true)
            //    .Include(e => e.Department)
            //    .Include(e => e.Designation)
            //    .Include(e => e.Line)
            //    .Include(e => e.Floor)
            //    .Include(e => e.Section)
            //    .OrderBy(e => e.FirstName)
            //    .AsQueryable();

            //// Apply criteria-based search filter if provided
            //if (!string.IsNullOrEmpty(filterType))
            //{
            //    string lowerFilterData = filterData.ToLower(); // Convert the search query to lowercase

            //    switch (filterType) {
            //        case "EmployeeBalance":// Check employee code
            //            query = query.Where(e =>
            //                (e.EmployeeCode != null && e.EmployeeCode.Trim().ToLower() == lowerFilterData)
            //            );
            //            break;
            //        case "EmployeeDesignation":
            //            query = query.Where(e =>
            //                (e.Designation != null && e.Designation.DesigName.Trim().ToLower() == lowerFilterData)
            //            );
            //            break;
            //        case "EmployeeDepartment":
            //            query = query.Where(e =>
            //                (e.Department != null && e.Department.DeptName.Trim().ToLower() == lowerFilterData)
            //            );
            //            break;
            //        case "EmployeeSection":
            //            query = query.Where(e =>
            //                (e.Section != null && e.Section.SecName.Trim().ToLower() == lowerFilterData)
            //            );
            //            break;
            //        case "EmployeeLine":
            //            query = query.Where(e =>
            //                (e.Line != null && e.Line.LineName.Trim().ToLower() == lowerFilterData)
            //            );
            //            break;
            //        case "EmployeeFloor":
            //            query = query.Where(e =>
            //                (e.Floor != null && e.Floor.FloorName.Trim().ToLower() == lowerFilterData)
            //            );
            //            break;
            //    }
            //}

            //// Apply search filter if provided
            //if (!string.IsNullOrEmpty(searchQuery))
            //{
            //    string lowerSearchQuery = searchQuery.ToLower(); // Convert the search query to lowercase

            //    query = query.Where(e =>
            //        (e.Id != null && e.Id.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.EmployeeCode != null && e.EmployeeCode.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.FirstName != null && e.FirstName.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.LastName != null && e.LastName.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.Department != null && e.Department.DeptName.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.Designation != null && e.Designation.DesigName.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.Line != null && e.Line.LineName.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.Section != null && e.Section.SecName.ToLower().Contains(lowerSearchQuery)) ||
            //        (e.Floor != null && e.Floor.FloorName.ToLower().Contains(lowerSearchQuery))
            //    );
            //}

            //// Get total count before pagination
            //var totalCount = await query.CountAsync(cancellationToken);

            //// Apply pagination if pageSize is greater than 0
            //IQueryable<Employee> paginatedQuery;
            //if (pageSize > 0)
            //{
            //    paginatedQuery = query
            //        .Skip((pageNumber - 1) * pageSize)
            //        .Take(pageSize);
            //}
            //else
            //{
            //    paginatedQuery = query;  // No pagination, return all records
            //}

            //// Fetch paginated employees with their leave balances
            //var employees = await paginatedQuery
            //    .Select(emp => new EmpLeaveBalanceDTO
            //    {
            //        Emp = emp,
            //        EmpId = emp.Id,
            //        LeaveBalances = _dbContext.EmpLeaveBalances
            //            .Where(lb => lb.EmpId == emp.Id
            //                        && lb.Year == year )
            //            .ToList()
            //    })
            //    .OrderBy(e => e.Emp.FirstName)
            //    .ToListAsync(cancellationToken);

            //return (employees, totalCount);
        }


        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.EmpLeaveBalances
                .Include(e => e.Emp)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.Emp.EmployeeCode.ToLower().Contains(searchTerm) ||
                                       x.Emp.FirstName.ToLower().Contains(searchTerm));
            }

            query = query.Where(x => x.CompanyId == companyId);
            return await query.CountAsync(token);
        }

        public async Task<int> GetTotalEmployeeCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            var query = _dbContext.EmpLeaveBalances
                .Include(e => e.Emp)
                .Where(x => x.Emp.CompanyId == companyId)
                .Select(x => x.EmpId)
                .Distinct()
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.ToLower().Contains(searchTerm));
            }

            return await query.CountAsync(token);
        }

        public async Task<List<EmpLeaveBalance>> GetLeaveBalanceByYearAsync(string empId,string comid, int year, CancellationToken token)
        {
            var query = _dbContext.EmpLeaveBalances
                .Include(e => e.Emp)
                .Include(l => l.LeaveType)
                .Where(x => x.EmpId == empId && x.CompanyId==comid && x.Year == year && x.LeaveType.IsActive==true);            

            return await query.ToListAsync(token);
        }

        public async Task<string> UpdateLeaveBalancesAsync(int year, List<LeaveBalanceUpdate> leaveBalanceUpdates, string comId, string userId)
        {
            try
            {
                Console.WriteLine($"Starting UpdateLeaveBalancesAsync for year: {year}, updates count: {leaveBalanceUpdates?.Count}");

                if (leaveBalanceUpdates == null || !leaveBalanceUpdates.Any())
                {
                    Console.WriteLine("No leave balance updates provided");
                    return "No updates to process";
                }

                foreach (var employeeUpdate in leaveBalanceUpdates)
                {
                    Console.WriteLine($"Processing employee: {employeeUpdate.EmpId}");

                    // Extract employee information
                    var employeeDetails = await _dbContext.Employees
                        .Where(e => e.Id == employeeUpdate.EmpId)
                        .Select(e => new
                        {
                            e.Id,
                            e.JoiningDate,
                            e.EmployeeType,
                            e.EmpStatus,
                            e.Gender,
                            e.ConfirmationDate
                        })
                        .FirstOrDefaultAsync();

                    if (employeeDetails == null)
                    {
                        Console.WriteLine($"Employee not found: {employeeUpdate.EmpId}");
                        continue; // Skip if employee not found
                    }

                    Console.WriteLine($"Employee details: Type={employeeDetails.EmployeeType}, Status={employeeDetails.EmpStatus}, Gender={employeeDetails.Gender}, JoiningDate={employeeDetails.JoiningDate}");

                    foreach (var leaveBalance in employeeUpdate.LeaveBalances)
                    {
                        var leaveTypeId = leaveBalance.Key;
                        var availableValue = leaveBalance.Value.Value;
                        double availableAsDouble = (double)availableValue;

                        Console.WriteLine($"Processing leave type: {leaveTypeId}, available: {availableAsDouble}");

                        // Retrieve leave type details
                        var leaveTypeDetails = await _dbContext.Leaves
                            .Where(l => l.Id == leaveTypeId )
                            .Select(l => new
                            {
                                l.Id,
                                l.LeaveName,
                                l.PercentageLeaveCarriedForward,
                                l.LeavePerPeriod,
                                l.Proportionately,
                                l.EmployeeType,
                                l.EmployeeStatus,
                                l.Gender,
                                l.EligibleAfterConfirmation,
                                l.DaysForEligibility
                            })
                            .FirstOrDefaultAsync();

                        if (leaveTypeDetails == null)
                        {
                            Console.WriteLine($"Leave type not found: {leaveTypeId}");
                            continue;
                        }

                        Console.WriteLine($"Leave type details: {leaveTypeDetails.LeaveName}, EmpType={leaveTypeDetails.EmployeeType}, EmpStatus={leaveTypeDetails.EmployeeStatus}, Gender={leaveTypeDetails.Gender}");

                        // Check employee eligibility
                        //bool isEligible = IsEmployeeEligibleForLeave(employeeDetails, leaveTypeDetails);
                        //Console.WriteLine($"Employee eligibility for leave {leaveTypeDetails.LeaveName}: {isEligible}");

                        //if (!isEligible)
                        //{
                        //    Console.WriteLine($"Employee {employeeUpdate.EmpId} not eligible for leave type {leaveTypeId}");
                        //    continue; // Skip this leave type for this employee
                        //}

                        // Check if the record exists for the current year
                        var existingBalance = await _dbContext.EmpLeaveBalances
                            .FirstOrDefaultAsync(elb => elb.EmpId == employeeUpdate.EmpId &&
                                                        elb.LeaveTypeId == leaveTypeId &&
                                                        elb.Year == year);

                        // Use the user-provided value directly for both Available and Balance
                        double totalBalanceToUpdate = availableAsDouble;

                        Console.WriteLine($"Final values - Available: {availableAsDouble}, Balance: {totalBalanceToUpdate}");

                        if (existingBalance == null)
                        {
                            Console.WriteLine("Creating new leave balance record");

                            var newBalance = new EmpLeaveBalance
                            {
                                EmpId = employeeUpdate.EmpId,
                                LeaveTypeId = leaveTypeId,
                                Year = year,
                                Month = 0, // Set default month
                                Balance = totalBalanceToUpdate,
                                Available = availableAsDouble,
                                Used = 0, // Initialize with 0
                                CompanyId = comId,
                                CreatedByUserId = userId,
                                IsDelete = false,
                                IsManualEntry = true // Set to true for manual entries
                            };

                            await _dbContext.EmpLeaveBalances.AddAsync(newBalance);
                            Console.WriteLine($"Added new balance record for employee {employeeUpdate.EmpId}, leave type {leaveTypeId}");
                        }
                        else
                        {
                            Console.WriteLine("Updating existing leave balance record");

                            // Update existing record with user-provided values
                            existingBalance.Balance = totalBalanceToUpdate;
                            //existingBalance.Available = availableAsDouble;
                            existingBalance.CompanyId = comId;
                            existingBalance.CreatedByUserId = userId;
                            existingBalance.IsManualEntry = true; // Set to true for manual entries
                            _dbContext.EmpLeaveBalances.Update(existingBalance);
                            Console.WriteLine($"Updated balance record for employee {employeeUpdate.EmpId}, leave type {leaveTypeId}");
                        }
                    }
                }

                // Save all changes to database
                var changesSaved = await _dbContext.SaveChangesAsync();
                Console.WriteLine($"Changes saved to database: {changesSaved} records affected");

                return "Success";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateLeaveBalancesAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw; // Re-throw to maintain error handling upstream
            }
        }

        private bool IsEmployeeEligibleForLeave(dynamic employeeDetails, dynamic leaveTypeDetails)
        {
            try
            {
                Console.WriteLine($"Checking eligibility for employee type: {employeeDetails.EmployeeType}, status: {employeeDetails.EmpStatus}, gender: {employeeDetails.Gender}");

                // Check Employee Type matching
                if (!string.IsNullOrEmpty((string)leaveTypeDetails.EmployeeType))
                {
                    string[] allowedEmployeeTypes = ((string)leaveTypeDetails.EmployeeType).Split(',');
                    for (int i = 0; i < allowedEmployeeTypes.Length; i++)
                    {
                        allowedEmployeeTypes[i] = allowedEmployeeTypes[i].Trim();
                    }

                    Console.WriteLine($"Allowed employee types: {string.Join(", ", allowedEmployeeTypes)}");

                    bool employeeTypeMatches = false;
                    string empType = (string)employeeDetails.EmployeeType;
                    foreach (string allowedType in allowedEmployeeTypes)
                    {
                        if (string.Equals(allowedType, empType, StringComparison.OrdinalIgnoreCase))
                        {
                            employeeTypeMatches = true;
                            break;
                        }
                    }

                    if (!employeeTypeMatches)
                    {
                        Console.WriteLine($"Employee type mismatch: {empType} not in allowed types");
                        return false; // Employee type doesn't match
                    }
                }

                // Check Employee Status matching
                if (!string.IsNullOrEmpty((string)leaveTypeDetails.EmployeeStatus))
                {
                    string[] allowedEmployeeStatuses = ((string)leaveTypeDetails.EmployeeStatus).Split(',');
                    for (int i = 0; i < allowedEmployeeStatuses.Length; i++)
                    {
                        allowedEmployeeStatuses[i] = allowedEmployeeStatuses[i].Trim();
                    }

                    Console.WriteLine($"Allowed employee statuses: {string.Join(", ", allowedEmployeeStatuses)}");

                    bool employeeStatusMatches = false;
                    string empStatus = (string)employeeDetails.EmpStatus;
                    foreach (string allowedStatus in allowedEmployeeStatuses)
                    {
                        if (string.Equals(allowedStatus, empStatus, StringComparison.OrdinalIgnoreCase))
                        {
                            employeeStatusMatches = true;
                            break;
                        }
                    }

                    if (!employeeStatusMatches)
                    {
                        Console.WriteLine($"Employee status mismatch: {empStatus} not in allowed statuses");
                        return false; // Employee status doesn't match
                    }
                }

                // Check Gender matching
                if (!string.IsNullOrEmpty((string)leaveTypeDetails.Gender))
                {
                    string[] allowedGenders = ((string)leaveTypeDetails.Gender).Split(',');
                    for (int i = 0; i < allowedGenders.Length; i++)
                    {
                        allowedGenders[i] = allowedGenders[i].Trim();
                    }

                    Console.WriteLine($"Allowed genders: {string.Join(", ", allowedGenders)}");

                    bool genderMatches = false;
                    string empGender = (string)employeeDetails.Gender;
                    foreach (string allowedGender in allowedGenders)
                    {
                        if (string.Equals(allowedGender, empGender, StringComparison.OrdinalIgnoreCase))
                        {
                            genderMatches = true;
                            break;
                        }
                    }

                    if (!genderMatches)
                    {
                        Console.WriteLine($"Gender mismatch: {empGender} not in allowed genders");
                        return false; // Gender doesn't match
                    }
                }

                // Check eligibility after confirmation
                if (leaveTypeDetails.EligibleAfterConfirmation)
                {
                    Console.WriteLine("Checking confirmation date eligibility");
                    // If EligibleAfterConfirmation is true, check confirmation date
                    if (employeeDetails.ConfirmationDate != null && employeeDetails.ConfirmationDate > DateTime.UtcNow)
                    {
                        Console.WriteLine($"Employee not confirmed yet. Confirmation date: {employeeDetails.ConfirmationDate}");
                        return false; // Employee not confirmed yet or confirmation date is in the future
                    }

                }
                else
                {
                    Console.WriteLine("Checking days for eligibility from joining date");
                    // If EligibleAfterConfirmation is false, check days for eligibility from joining date
                    if (employeeDetails.JoiningDate != null && leaveTypeDetails.DaysForEligibility != null)
                    {
                        var eligibilityDate = employeeDetails.JoiningDate.AddDays(leaveTypeDetails.DaysForEligibility);
                        Console.WriteLine($"Eligibility date: {eligibilityDate}, Current date: {DateTime.Now}");
                        if (DateTime.Now < eligibilityDate)
                        {
                            Console.WriteLine("Employee hasn't completed required days after joining");
                            return false; // Employee hasn't completed required days after joining
                        }
                    }
                }

                Console.WriteLine("Employee is eligible for this leave type");
                return true; // Employee is eligible for this leave type
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in IsEmployeeEligibleForLeave: {ex.Message}");
                return false; // Return false on error to be safe
            }
        }

    }
}