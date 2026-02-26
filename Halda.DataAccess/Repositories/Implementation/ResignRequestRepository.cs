using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories
{
    public class ResignRequestRepository : BaseRepository<ResignRequest, string>, IResignRequestRepository
    {

        public ResignRequestRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<string> GetEmployeeIdByCodeAndCompany(
        string employeeCode,
        string companyId,
        CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"Searching for employee with code {employeeCode} in company {companyId}");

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

        // Admin View - Get all resign requests with details
        public async Task<IEnumerable<ResignRequestDetailsDTO>> GetResignRequestsWithDetailsAsync(string comId, string searchTerm, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            var query = _dbContext.ResignRequests
            .Where(r => r.Emp.CompanyId == comId && !r.IsDelete) // Add !r.IsDelete
            .Include(r => r.Emp)
            .ThenInclude(e => e.Department)
            .Include(r => r.Emp)
            .ThenInclude(e => e.Designation)
            .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(r =>
                        (r.Emp.EmployeeCode != null && r.Emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (r.Emp.FirstName != null && r.Emp.FirstName.ToLower().Contains(lowerTerm)) ||
                        (r.Emp.LastName != null && r.Emp.LastName.ToLower().Contains(lowerTerm)) ||
                        (r.Emp.Department != null && r.Emp.Department.DeptName != null &&
                            r.Emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                        (r.Emp.Designation != null && r.Emp.Designation.DesigName != null &&
                            r.Emp.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                        (r.Emp.JobTitle != null && r.Emp.JobTitle.ToLower().Contains(lowerTerm)) ||
                        (r.ResignationReason != null && r.ResignationReason.ToLower().Contains(lowerTerm)) ||
                        (r.Emp.PrimaryEmail != null && r.Emp.PrimaryEmail.ToLower().Contains(lowerTerm))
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

                    switch (field)
                    {
                        case "employeecode":
                            query = query.Where(r => values.Contains(r.Emp.EmployeeCode));
                            break;
                        case "employeename":
                            query = query.Where(x => values.Any(v =>
                                ((x.Emp.FirstName + " " + x.Emp.LastName).ToLower().Contains(v.ToLower()) ||
                                 x.Emp.FirstName.ToLower().Contains(v.ToLower()) ||
                                 x.Emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;

                        case "resigndate":
                        case "lastworkday":
                            // Convert string date filters into DateTime (UTC) outside the LINQ query
                            List<DateTime> parsedDates = values
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? (DateTime?)parsedDate.ToUniversalTime() : null)
                                .Where(d => d.HasValue)
                                .Select(d => d.Value)
                                .ToList();

                            if (parsedDates.Any())
                            {
                                if (field == "resigndate")
                                    query = query.Where(r => parsedDates.Contains(r.ResignDate.ToUniversalTime().Date));
                                else
                                    query = query.Where(r => parsedDates.Contains(r.LastWorkDay.ToUniversalTime().Date));
                            }
                            break;

                        case "resignationreason":
                            query = query.Where(r => values.Any(v =>
                                r.ResignationReason != null && r.ResignationReason.ToLower().Contains(v.ToLower())));
                            break;
                        case "email":
                            query = query.Where(r => values.Contains(r.Emp.PrimaryEmail));
                            break;

                            // Add other filter cases as needed
                    }
                }
            }

            // Execute query and map results
            var result = await query
                .Select(r => new
                {
                    Id = r.Id,
                    employeeCode = r.Emp.EmployeeCode,
                    EmployeeName = (r.Emp.FirstName + " " + r.Emp.LastName).Trim(),
                    Department = r.Emp.Department != null ? r.Emp.Department.DeptName : string.Empty,
                    Designation = r.Emp.Designation != null ? r.Emp.Designation.DesigName : string.Empty,
                    Position = r.Emp.JobTitle ?? string.Empty,
                    PhotoPath = string.IsNullOrEmpty(r.Emp.PhotoPath) ? null : r.Emp.PhotoPath,
                    ResignDate = r.ResignDate,
                    LastWorkDay = r.LastWorkDay,
                    ResignationReason = r.ResignationReason ?? string.Empty,
                    Email = r.Emp.PrimaryEmail ?? string.Empty,
                    ResignLetter = r.ResignLetter,
                    DocumentPath = r.DocumentPath,
                    SubmitDate = r.SubmitDate,
                    Status = r.Status.ToString(),
                    Remarks = r.Remarks ?? ""
                })
                .ToListAsync();

            // Map to DTO
            var mappedResult = result.Select(r => new ResignRequestDetailsDTO
            {
                Id = r.Id,
                EmployeeCode = r.employeeCode,
                EmployeeName = r.EmployeeName,
                Department = r.Department,
                Designation = r.Designation,
                Position = r.Position,
                PhotoPath = r.PhotoPath,
                ResignDate = r.ResignDate,
                LastWorkDay = r.LastWorkDay,
                ResignationReason = r.ResignationReason,
                Email = r.Email,
                ResignLetters = !string.IsNullOrEmpty(r.ResignLetter)
                    ? r.ResignLetter.Split(new[] { ';' }, StringSplitOptions.None).ToList()
                    : new List<string>(),
                SupportingDocuments = !string.IsNullOrEmpty(r.DocumentPath)
                    ? r.DocumentPath.Split(new[] { ';' }, StringSplitOptions.None).ToList()
                    : new List<string>(),
                Status = r.Status,
                SubmitDate = r.SubmitDate,
                Remarks = r.Remarks
            }).ToList();

            return mappedResult;
        }

        public async Task<IEnumerable<ResignRequestDetailsDTO>> GetResignRequestsDetailsEmployee(string resignRequestId, string comId)
        {
            try
            {
                Console.WriteLine($"[Repository] Searching for ResignRequest ID: {resignRequestId}, Company ID: {comId}");

                // Fetch data from the database
                var query = await _dbContext.ResignRequests
                    .Where(r => r.Id == resignRequestId)
                    .Include(r => r.Emp)
                        .ThenInclude(e => e.Department)
                    .Include(r => r.Emp)
                        .ThenInclude(e => e.Designation)
                    .Where(r => r.Emp.CompanyId == comId)
                    .Select(r => new
                    {
                        Id = r.Id,
                        EmpId = r.Emp.Id,
                        EmployeeCode = r.Emp.EmployeeCode,
                        EmployeeName = $"{r.Emp.FirstName} {r.Emp.LastName}".Trim(),
                        Department = r.Emp.Department != null ? r.Emp.Department.DeptName : string.Empty,
                        Designation = r.Emp.Designation != null ? r.Emp.Designation.DesigName : string.Empty,
                        DesignationId = r.Emp.DesignationId,
                        Position = r.Emp.JobTitle ?? string.Empty,
                        PhotoPath = string.IsNullOrEmpty(r.Emp.PhotoPath) ? null : r.Emp.PhotoPath,
                        ResignDate = r.ResignDate,
                        LastWorkDay = r.LastWorkDay,
                        ResignationReason = r.ResignationReason ?? string.Empty,
                        Email = r.Emp.PrimaryEmail ?? string.Empty,
                        PrimaryMNo = r.Emp.PrimaryMNo ?? string.Empty,
                        ResignLetter = r.ResignLetter,
                        DocumentPath = r.DocumentPath,
                        SubmitDate = r.SubmitDate,
                        Remarks = r.Remarks ?? "", // Add this line
                        Status = r.Status.ToString()
                    })
                    .ToListAsync();

                Console.WriteLine($"[Repository] Found {query.Count()} records for resign request {resignRequestId}");

                // Map data to ResignRequestDetailsDTO
                var result = query.Select(r => new ResignRequestDetailsDTO
                {
                    Id = r.Id,
                    EmpId = r.EmpId,
                    EmployeeCode = r.EmployeeCode,
                    EmployeeName = r.EmployeeName,
                    Department = r.Department,
                    Designation = r.Designation,
                    DesignationId = r.DesignationId,
                    Position = r.Position,
                    PhotoPath = r.PhotoPath,
                    ResignDate = r.ResignDate,
                    LastWorkDay = r.LastWorkDay,
                    ResignationReason = r.ResignationReason,
                    Email = r.Email,
                    PrimaryMNo = r.PrimaryMNo,
                    ResignLetters = !string.IsNullOrEmpty(r.ResignLetter) ? r.ResignLetter.Split(new[] { ';' }, StringSplitOptions.None).ToList() : new List<string>(),
                    SupportingDocuments = !string.IsNullOrEmpty(r.DocumentPath) ? r.DocumentPath.Split(new[] { ';' }, StringSplitOptions.None).ToList() : new List<string>(),
                    SubmitDate = r.SubmitDate,
                    Remarks = r.Remarks ?? "", // Add this line
                    Status = r.Status
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Repository] Error retrieving resign request details - Exception: {ex.Message}");
                throw;
            }
        }

        public async Task<ResignRequest> GetResignRequestByEmployeeIdAsync(string employeeId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.ResignRequests
                .FirstOrDefaultAsync(r => r.EmpId == employeeId && r.CompanyId == companyId, cancellationToken);
        }
        public async Task<(bool success, string message)> UpsertResignRequestAsync(
            ResignRequest request,
            List<string> removedResignLetters = null,
            List<string> removedSupportingDocs = null)
        {
            try
            {
                if (string.IsNullOrEmpty(request.EmpId) || string.IsNullOrEmpty(request.CompanyId))
                    return (false, "Employee ID and Company ID are required");

                var employeeExists = await _dbContext.Employees
                    .AnyAsync(e => e.Id == request.EmpId && e.CompanyId == request.CompanyId);
                if (!employeeExists)
                    return (false, "Employee not found");

                var existingRequest = await _dbContext.ResignRequests
                    .FirstOrDefaultAsync(r => r.EmpId == request.EmpId && (r.Status == Status.Pending || r.Status == Status.Rejected));

                using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    if (existingRequest != null)
                    {
                        // Update existing request
                        existingRequest.ResignDate = request.ResignDate;
                        existingRequest.LastWorkDay = request.LastWorkDay;
                        existingRequest.ResignationReason = request.ResignationReason;
                        existingRequest.Status = Status.Pending;

                        // Handle removed files
                        if (removedResignLetters != null && removedResignLetters.Any())
                        {
                            var existingLetters = string.IsNullOrEmpty(existingRequest.ResignLetter)
                                ? new List<string>()
                                : existingRequest.ResignLetter.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();

                            foreach (var fileToRemove in removedResignLetters)
                            {
                                existingLetters.Remove(fileToRemove);
                                if (System.IO.File.Exists(fileToRemove))
                                    System.IO.File.Delete(fileToRemove);
                            }

                            existingRequest.ResignLetter = existingLetters.Any() ? string.Join(";", existingLetters) : "";
                        }

                        if (removedSupportingDocs != null && removedSupportingDocs.Any())
                        {
                            var existingDocs = string.IsNullOrEmpty(existingRequest.DocumentPath)
                                ? new List<string>()
                                : existingRequest.DocumentPath.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();

                            foreach (var fileToRemove in removedSupportingDocs)
                            {
                                existingDocs.Remove(fileToRemove);
                                if (System.IO.File.Exists(fileToRemove))
                                    System.IO.File.Delete(fileToRemove);
                            }

                            existingRequest.DocumentPath = existingDocs.Any() ? string.Join(";", existingDocs) : "";
                        }

                        if (request.ResignLetter == "")
                            existingRequest.ResignLetter = "";
                        else if (!string.IsNullOrEmpty(request.ResignLetter))
                            existingRequest.ResignLetter = request.ResignLetter;

                        if (request.DocumentPath == "")
                            existingRequest.DocumentPath = "";
                        else if (!string.IsNullOrEmpty(request.DocumentPath))
                            existingRequest.DocumentPath = request.DocumentPath;

                        _dbContext.ResignRequests.Update(existingRequest);
                    }
                    else
                    {
                        // Create new request
                        request.ResignLetter = request.ResignLetter ?? "";
                        request.DocumentPath = request.DocumentPath ?? "";
                        await _dbContext.ResignRequests.AddAsync(request);
                    }

                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return (true, "Request processed successfully");
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error processing request: {ex.Message}");
            }
        }

        public async Task<bool> UpdateResignRequestStatusAsync(string id, Status status, string remarks)
        {
            try
            {
                var resignRequest = await _dbContext.ResignRequests
                    .Include(r => r.Emp)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (resignRequest == null)
                    return false;

                // Update status and remarks
                resignRequest.Status = status;
                resignRequest.Remarks = remarks;
                resignRequest.DateUpdated = DateTime.UtcNow;

                // Handle employee status based on approval status
                if (status == Status.Approved)
                {
                    if (resignRequest.Emp != null)
                    {
                        resignRequest.Emp.IsActive = false;
                        resignRequest.Emp.ReleaseDate = resignRequest.LastWorkDay;
                    }
                }
                else if (status == Status.Rejected)
                {
                    if (resignRequest.Emp != null)
                    {
                        resignRequest.Emp.IsActive = true;
                    }
                }

                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating resign request status: {ex.Message}");
                return false;
            }
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(string id, string comId, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"Searching for employee with ID: {id} and Company ID: {comId}");
                var employee = await _dbContext.Employees
                   .AsNoTracking()
                   .Include(e => e.Department)    // Add this line
                   .Include(e => e.Designation)   // Add this line
                   .Where(e => e.Id == id && e.CompanyId == comId)
                   .Select(e => new EmployeeDto
                   {
                       Id = e.Id,
                       FirstName = e.FirstName ?? string.Empty,
                       LastName = e.LastName ?? string.Empty,
                       IsActive = e.IsActive,
                       PhotoPath = e.PhotoPath ?? string.Empty,
                       PrimaryMNo = e.PrimaryMNo ?? string.Empty,
                       PrimaryEmail = e.PrimaryEmail ?? string.Empty,
                       Department = e.Department != null ? e.Department.DeptName : string.Empty, // Populate Designation
                       DepartmentId = e.DepartmentId, // Populate DesignationId
                       Designation = e.Designation != null ? e.Designation.DesigName : string.Empty, // Populate Designation
                       DesignationId = e.DesignationId,// Populate DesignationId
                       EmployeeCode = e.EmployeeCode ?? string.Empty
                   })
                    .FirstOrDefaultAsync(cancellationToken);

                if (employee == null)
                {
                    Console.WriteLine($"No employee found with ID: {id} and Company ID: {comId}");
                }

                return employee;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving employee: {ex.Message}");
                throw;
            }
        }

        public async Task<string?> GetEmployeeId(string userId, string comId, CancellationToken token)
        {
            return await _dbContext.Employees
                .Where(x => x.CompanyId == comId && x.EmpUserId == userId)
                .Select(x => x.Id)
                .SingleOrDefaultAsync(token);
        }

        //public async Task<bool> UpdateResignRequestStatusAsync(string id, Status status, string remarks)
        //{
        //    try
        //    {
        //        var resignRequest = await _dbContext.ResignRequests
        //            .Include(r => r.Emp)
        //            .FirstOrDefaultAsync(r => r.Id == id);

        //        if (resignRequest == null)
        //        {
        //            return false;
        //        }

        //        // Get company ID from the resign request (assuming it has a CompanyId property)
        //        var companyId = resignRequest.CompanyId;
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            Console.WriteLine($"Company ID not found for resign request {id}");
        //            return false;
        //        }

        //        // Check if approval levels exist for the company
        //        var approvalLevels = await _dbContext.approvalLevels
        //            .Where(al => al.ApprovalType == "Resign Request" && al.CompanyId == companyId)
        //            .ToListAsync();

        //        bool noApprovalLevels = !approvalLevels.Any();

        //        // Check if all approvals are completed (if approval levels exist)
        //        bool allApprovalsCompleted = noApprovalLevels || await CheckAllApprovalsCompleted(id);

        //        // Determine the new status
        //        if (status == Status.Rejected)
        //        {
        //            resignRequest.Status = Status.Rejected;
        //            if (resignRequest.Emp != null)
        //            {
        //                resignRequest.Emp.IsActive = true; // Ensure employee remains active on rejection
        //            }
        //        }
        //        else if (status == Status.Approved && (noApprovalLevels || allApprovalsCompleted))
        //        {
        //            resignRequest.Status = Status.Approved;
        //            if (resignRequest.Emp != null)
        //            {
        //                resignRequest.Emp.IsActive = false; // Deactivate employee on approval
        //                resignRequest.Emp.ReleaseDate = resignRequest.LastWorkDay;
        //            }

        //            // Create or update EmpRelease record for direct approval
        //            if (noApprovalLevels)
        //            {
        //                try
        //                {
        //                    // Check if an EmpRelease record already exists for the employee
        //                    var empReleaseRecord = await _dbContext.EmpReleases
        //                        .FirstOrDefaultAsync(er => er.EmpId == resignRequest.EmpId && er.CompanyId == companyId);

        //                    bool exists = empReleaseRecord != null;
        //                    string releaseId = empReleaseRecord?.Id ?? Guid.NewGuid().ToString();
        //                    bool isDeleted = empReleaseRecord?.IsDelete ?? false;

        //                    var empRelease = new EmpRelease
        //                    {
        //                        Id = exists && !isDeleted ? releaseId : Guid.NewGuid().ToString(),
        //                        EmpId = resignRequest.EmpId,
        //                        ReleaseDate = resignRequest.ResignDate,
        //                        ReleaseType = resignRequest.ResignationReason ?? "Resignation",
        //                        LastPresentDate = resignRequest.LastWorkDay,
        //                        SubmitDate = resignRequest.SubmitDate,
        //                        Remarks = remarks ?? string.Empty,
        //                        ResignLetter = resignRequest.ResignLetter != null
        //                            ? (resignRequest.ResignLetter is string ? resignRequest.ResignLetter : string.Join(",", resignRequest.ResignLetter))
        //                            : string.Empty,
        //                        SupportingDocuments = resignRequest.DocumentPath != null
        //                            ? (resignRequest.DocumentPath is string ? resignRequest.DocumentPath : string.Join(",", resignRequest.DocumentPath))
        //                            : string.Empty,
        //                        CompanyId = companyId,
        //                        DateAdded = exists && !isDeleted ? empReleaseRecord.DateAdded : DateTime.UtcNow,
        //                        DateUpdated = DateTime.UtcNow,
        //                        IsDelete = false
        //                    };

        //                    if (exists && !isDeleted)
        //                    {
        //                        // Update existing record
        //                        _dbContext.EmpReleases.Update(empRelease);
        //                    }
        //                    else
        //                    {
        //                        // Create new record
        //                        await _dbContext.EmpReleases.AddAsync(empRelease);
        //                    }

        //                    // Ensure employee is marked inactive
        //                    var employee = await _dbContext.Employees
        //                        .FirstOrDefaultAsync(e => e.Id == resignRequest.EmpId && e.CompanyId == companyId);
        //                    if (employee != null)
        //                    {
        //                        employee.IsActive = false;
        //                        _dbContext.Employees.Update(employee);
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    // Log the error but continue, as the status update should not fail
        //                    Console.WriteLine($"Error saving EmpRelease record: {ex.Message}");
        //                }
        //            }
        //        }
        //        else
        //        {
        //            resignRequest.Status = Status.InApproval; // Set to InApproval if approvals are pending
        //        }

        //        resignRequest.Remarks = remarks;
        //        resignRequest.DateUpdated = DateTime.UtcNow;

        //        await _dbContext.SaveChangesAsync();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error updating resign request status: {ex.Message}");
        //        return false;
        //    }
        //}
        // Helper method to check if all approvals are completed
        private async Task<bool> CheckAllApprovalsCompleted(string resignRequestId)
        {
            // Query the ApprovalDatas table, filtering by tblvalueid and ApprovalType
            var approvalRecords = await _dbContext.approvalDatas
                .Where(a => a.tblvalueid == resignRequestId && a.ApprovalType == "Resign Request")
                .ToListAsync();

            // If no approval records exist, return false
            if (!approvalRecords.Any())
            {
                return false; // No approvals exist, so not completed
            }

            // Return true only if all records have Status == Completed
            return approvalRecords.All(a => a.Status == Status.Completed); // All must be completed
        }

        //Linq queris for upload douments and save based on employee ID: id = resignRequest.EmpId,
        public async Task<bool> SaveEmployeeDocumentAsync(OffboardingDocumentUploadDTO document, string companyId)
        {
            try
            {
                // Validate employee exists
                var employeeExists = await _dbContext.Employees
                    .AnyAsync(e => e.Id == document.EmployeeId && e.CompanyId == companyId);

                if (!employeeExists)
                    throw new InvalidOperationException("Employee not found");

                var OffboardemployeeDocument = new OffboardDoc
                {
                    Id = Guid.NewGuid().ToString(),
                    EmpId = document.EmployeeId,
                    DocType = document.DocumentType,
                    DocPath = document.FilePath,
                    PayDate = document.PayDate.Kind == DateTimeKind.Utc
                 ? document.PayDate
                 : document.PayDate.ToUniversalTime(), // Convert to UTC if not already
                    CompanyId = companyId
                };

                await _dbContext.OffboardDocs.AddAsync(OffboardemployeeDocument);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving employee document: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SaveEmployeeDocumentsAsync(List<OffboardingDocumentUploadDTO> documents, string companyId)
        {
            try
            {
                var documentEntities = documents.Select(doc => new OffboardDoc
                {
                    Id = Guid.NewGuid().ToString(),
                    EmpId = doc.EmployeeId,
                    DocType = doc.DocumentType,
                    DocPath = doc.FilePath,
                    PayDate = doc.PayDate.Kind == DateTimeKind.Utc
                 ? doc.PayDate
                 : doc.PayDate.ToUniversalTime(), // Convert to UTC if not already
                    CompanyId = companyId,
                }).ToList();

                await _dbContext.OffboardDocs.AddRangeAsync(documentEntities);
                var result = await _dbContext.SaveChangesAsync();
                return result == documents.Count;
            }
            catch (Exception ex)
            {
                // Log the exception
                return false;
            }
        }

        public async Task<List<OffboardingEmployeeDocumentDTO>> GetEmployeeDocumentsAsync(string employeeId, string companyId)
        {
            return await _dbContext.OffboardDocs
               .Where(d => d.EmpId == employeeId && d.Emp.CompanyId == companyId)
               .Select(d => new OffboardingEmployeeDocumentDTO
               {
                   Id = d.Id,
                   EmployeeId = d.EmpId,
                   DocumentType = d.DocType,
                   FilePath = d.DocPath,
                   PayDate = d.PayDate.Kind == DateTimeKind.Utc ? d.PayDate : d.PayDate.ToUniversalTime() // Convert to UTC if not already

               })
               .ToListAsync();
        }

        public async Task<List<OffboardingEmployeeDocumentDTO>> GetResignationFilesByEmployeeIdAsync(string employeeId, string companyId)
        {
            // Use LINQ to query the OffboardDoc table
            var files = await _dbContext.OffboardDocs
               .Where(d => d.EmpId == employeeId && d.Emp.CompanyId == companyId)
               .Select(d => new OffboardingEmployeeDocumentDTO
               {
                   Id = d.Id,
                   EmployeeId = d.EmpId,
                   DocumentType = d.DocType,
                   FilePath = d.DocPath,
                   PayDate = d.PayDate.Kind == DateTimeKind.Utc ? d.PayDate : d.PayDate.ToUniversalTime(), // Convert to UTC if not already
               })
               .ToListAsync();

            return files;
        }

        public async Task<bool> UpdateResignRequestOnReleaseDeleteAsync(string empId)
        {
            if (string.IsNullOrEmpty(empId))
                return false;

            var resignRequests = await _dbContext.ResignRequests
                .Where(rr => rr.EmpId == empId)
                .ToListAsync();

            if (!resignRequests.Any())
                return false;

            foreach (var resignRequest in resignRequests)
            {
                resignRequest.IsDelete = false;
                resignRequest.Status = Status.Pending; // Use enum for type safety
            }

            // SaveChangesAsync is handled by UnitOfWork
            return true;
        }

        public async Task<bool> SaveApprovalDataForResignationAsync(string resignRequestId, string companyId, string userId, CancellationToken cancellationToken)
        {
            try
            {
                // Fetch the resign request to get the employee ID
                var resignRequest = await _dbContext.ResignRequests
                    .Where(r => r.Id == resignRequestId && r.CompanyId == companyId)
                    .Select(r => new { r.EmpId })
                    .FirstOrDefaultAsync(cancellationToken);

                if (resignRequest == null)
                {
                    Console.WriteLine($"Resign request with ID {resignRequestId} not found.");
                    return false;
                }

                // Fetch employee's relevant information
                var employee = await _dbContext.Employees
                    .Where(e => e.Id == resignRequest.EmpId && e.CompanyId == companyId)
                    .Select(e => new
                    {
                        e.DepartmentId,
                        e.DesignationId,
                        e.SectionId,
                        e.LineId,
                        e.FloorId,
                        e.UnitId
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (employee == null)
                {
                    Console.WriteLine($"Employee with ID {resignRequest.EmpId} not found.");
                    return false;
                }

                // Fetch approval levels for Resignation Request
                var approvalLevels = await _dbContext.approvalLevels
                    .Where(al => al.ApprovalType == "Resign Request" && al.CompanyId == companyId)
                    .ToListAsync(cancellationToken);

                if (!approvalLevels.Any())
                {
                    Console.WriteLine($"No approval levels found for Resignation Request in company {companyId}.");
                    return true; // No approval levels configured, proceed without creating approval data
                }

                // Process Approval Levels
                var approvalDataList = new List<ApprovalData>();

                foreach (var level in approvalLevels)
                {
                    var associatedType = level.AssociatedType ?? string.Empty;
                    bool isMatching = false;

                    switch (associatedType.ToLower())
                    {
                        case "all":
                            isMatching = true;
                            break;
                        case "department":
                            isMatching = level.AssociatedId == employee.DepartmentId;
                            break;
                        case "designation":
                            isMatching = level.AssociatedId == employee.DesignationId;
                            break;
                        case "section":
                            isMatching = level.AssociatedId == employee.SectionId;
                            break;
                        case "line":
                            isMatching = level.AssociatedId == employee.LineId;
                            break;
                        case "unit":
                            isMatching = level.AssociatedId == employee.UnitId;
                            break;
                        case "floor":
                            isMatching = level.AssociatedId == employee.FloorId;
                            break;
                        default:
                            isMatching = false;
                            break;
                    }

                    if (isMatching)
                    {
                        approvalDataList.Add(new ApprovalData
                        {
                            Id = Guid.NewGuid().ToString(),
                            ApprovalType = "Resign Request",
                            ApprovaerID = level.ApproverId,
                            Status = Status.Pending,
                            tblvalueid = resignRequestId,
                            CompanyId = companyId,
                            CreatedByUserId = userId,
                            DateAdded = DateTime.UtcNow,
                            DateUpdated = DateTime.UtcNow,
                            UpdateByUserId = userId,
                            IsDelete = false
                        });
                    }
                }

                if (approvalDataList.Any())
                {
                    _dbContext.approvalDatas.AddRange(approvalDataList);
                    await _dbContext.SaveChangesAsync(cancellationToken);
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving approval data for resignation {resignRequestId}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateResignRequestStatusAsync(string id, Status status, string remarks, CancellationToken cancellationToken = default)
        {
            var resignRequest = await _dbContext.ResignRequests
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            if (resignRequest == null)
            {
                return false;
            }

            resignRequest.Status = status;
            resignRequest.Remarks = remarks; // Update the Remarks field
            resignRequest.DateUpdated = DateTime.UtcNow;

            _dbContext.ResignRequests.Update(resignRequest);
            var result = await _dbContext.SaveChangesAsync(cancellationToken);
            return result > 0;
        }


        public async Task<int?> GetNoticePeriodAsync(string companyId)
        {
            try
            {
                var variableData = await _dbContext.VariableData
                    .Where(v => v.Type == "Notice Period" && v.CompanyId == companyId)
                    .Select(v => v.Value)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(variableData))
                    return null;

                if (int.TryParse(variableData, out int noticePeriod))
                    return noticePeriod;

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving notice period: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdateNoticePeriodAsync(string companyId, string userId, int noticePeriod)
        {
            try
            {
                // Check if notice period entry already exists for this company
                var existingEntry = await _dbContext.VariableData
                    .FirstOrDefaultAsync(v => v.Type == "Notice Period" && v.CompanyId == companyId);

                if (existingEntry != null)
                {
                    // Update existing entry
                    existingEntry.Value = noticePeriod.ToString();
                    existingEntry.DateUpdated = DateTime.UtcNow;

                    _dbContext.VariableData.Update(existingEntry);
                }
                else
                {
                    // Create new entry
                    var newEntry = new VariableData
                    {
                        Id = Guid.NewGuid().ToString(),
                        Type = "Notice Period",
                        Value = noticePeriod.ToString(),
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        IsDelete = false,
                        Order = 0
                    };

                    await _dbContext.VariableData.AddAsync(newEntry);
                }

                var result = await _dbContext.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating notice period: {ex.Message}");
                return false;
            }
        }
    }
}
