using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class EmployeeController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService fileService;
        private readonly AuditLogDbContext _auditContext;

        public EmployeeController(IUnitOfWork unitOfWork, IFileService fileService, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            this.fileService = fileService;
            _auditContext = auditContext;
        }

        public IActionResult Index()
        {
            var employeeId = Request.GetEmployeeId();
            ViewBag.EmployeeId = employeeId;
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }


        //Employee save action method by borhan

        [HttpPost]
        public async Task<IActionResult> SaveEmployee([FromBody] Employee model, CancellationToken token)
        {
            try
            {
                // Retrieve the company ID from the authenticated user's claims
                var comid = User.GetCompanyId(); ;

                // Set the company ID in the employee model (assuming there is a property for it)
                model.CompanyId = comid; // You need to have a CompanyId property in the Employee model

                // Save changes with the cancellation token, ensuring the operation is awaited
                await _unitOfWork.SaveAsync(token);

                return Ok(new { error = false, message = "Employee saved successfully" });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                // Handle exceptions and return a meaningful response
                return StatusCode(500, new { error = true, message = "Internal Server Error" });
            }
        }

        //get employee action method by borhan

        [HttpGet]
        public async Task<IActionResult> GetEmployee(string searchTerm, DateTime? dob, CancellationToken token)
        {
            try
            {
                // Validate input parameters if necessary
                if (string.IsNullOrEmpty(searchTerm) && dob == null)
                {
                    // return BadRequest(new { success = false, message = "Either search term or date of birth must be provided." });
                    throw new CustomException("Either search term or date of birth must be provided.", 400);
                }

                // Fetch employee list
                var employeeList = await _unitOfWork.employeeRepository.GetEmployess(searchTerm, dob, token);

                // Check if the employee list is empty
                if (employeeList == null || !employeeList.Any())
                {
                    // return NotFound(new { success = false, message = "No employees found." });

                    throw new CustomException("No employees found.", 404);
                }

                return Ok(new { success = true, data = employeeList });
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                // _logger.LogError(ex, "Error occurred while fetching employee data.");

                // return StatusCode(500, new { success = false, message = "Internal Server Error." });
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeById(string id)
        {
            var employeeData = await _unitOfWork.employeeRepository.GetEmployeeByIdAsync(id, CancellationToken.None);
            if (employeeData == null)
            {
                return NotFound();
            }

            return Ok(employeeData);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeDto employeeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var comid = User.GetCompanyId(); // Assuming User.GetCompanyId() is available to get the company ID

                // ✅ Validate PrimaryMNo uniqueness within the company
                if (!string.IsNullOrWhiteSpace(employeeDto.PrimaryMNo))
                {
                    var primaryMNoExists = await _unitOfWork.employeeRepository.AnyAsync(
                        e => e.CompanyId == comid && e.PrimaryMNo == employeeDto.PrimaryMNo && e.Id != employeeDto.Id, CancellationToken.None);
                    if (primaryMNoExists)
                        return BadRequest(new { Message = "Primary mobile number already exists for another employee in this company." });
                }

                // ✅ Validate PrimaryEmail uniqueness within the company
                if (!string.IsNullOrWhiteSpace(employeeDto.PrimaryEmail))
                {
                    var primaryEmailExists = await _unitOfWork.employeeRepository.AnyAsync(
                        e => e.CompanyId == comid && e.PrimaryEmail == employeeDto.PrimaryEmail && e.Id != employeeDto.Id, CancellationToken.None);
                    if (primaryEmailExists)
                        return BadRequest(new { Message = "Primary email already exists for another employee in this company." });
                }

                await _unitOfWork.employeeRepository.UpdateEmployeeAsync(employeeDto, CancellationToken.None);
                return Ok("Employee updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        //Employee get action method by borhan

        //[HttpGet]
        //public async Task<IActionResult> GetEmployeeById(string id, CancellationToken token)
        //{
        //    try
        //    {
        //        // Validate the input
        //        if (string.IsNullOrEmpty(id))
        //        {
        //            // return BadRequest(new { success = false, message = "Employee ID is required." });
        //            throw new CustomException("Employee ID is required.", 400);
        //        }

        //        // Fetch the employee by ID, passing the cancellation token
        //        var employee = await _unitOfWork.employeeRepository.GetByIdAsync(id, token);

        //        // Check if the employee was found
        //        if (employee == null)
        //        {
        //         //   return NotFound(new { success = false, message = "Employee not found." });
        //            throw new CustomException("Employee not found.", 404);
        //        }

        //        return Ok(new { success = true, data = employee });
        //    }
        //    catch (OperationCanceledException ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }

        //    catch (Exception ex)
        //    {
        //        // Log the exception (optional)
        //        // _logger.LogError(ex, "Error occurred while fetching employee data by ID.");

        //      //  return StatusCode(500, new { success = false, message = "Internal Server Error." });
        //        throw;
        //    }
        //}

        //Employee update action method by borhan

        //[HttpPut]
        //public async Task<IActionResult> UpdateEmployee(string id, [FromBody] Employee employee, CancellationToken token)
        //{
        //    if (id != employee.Id)
        //    {
        //        return BadRequest("Employee ID mismatch");
        //    }

        //    var success = await _unitOfWork.employeeRepository.UpdateEmployeeAsync(employee, token);

        //    if (!success)
        //    {
        //        return NotFound($"Employee with ID {id} not found");
        //    }

        //    return Ok(employee);
        //}

        public IActionResult UserInfo()
        {
            var employeeId = Request.GetEmployeeId();

            ViewBag.EmployeeId = employeeId;
            ViewBag.CompanyId = User.GetCompanyId(); ;
            ViewBag.UserId = User.GetUserId();
            return View();
        }

        //SaveChangesCompletedEventData employee education by borhan

        //[HttpPost]
        //public async Task<IActionResult> SaveEmployeeEdu([FromBody] EmpEdu model, CancellationToken token)
        //{
        //    try
        //    {
        //        // Add the new employee education record
        //        await _unitOfWork.employeeeduRepository.AddAsync(model);

        //        // Save changes with the cancellation token
        //        await _unitOfWork.SaveAsync(token);

        //        return Ok("Education saved successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle general errors
        //        // return StatusCode(500, "Internal Server Error");
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> SaveEmployeeEdu([FromBody] EmpEdu model, CancellationToken token)
        {
            try
            {
                
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

               
                var newDetached = JsonSerializer.Deserialize<EmpEdu>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Add the new employee education record
                await _unitOfWork.employeeeduRepository.AddAsync(model);

                // Save changes with the cancellation token
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpEdu",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {model.EmployeeId} | Title: {model.Title} | Subject: {model.SubjectName}"
                );

                return Ok("Education saved successfully.");
            }
            catch (Exception ex)
            {
                
                throw;
            }
        }

        //Employee Education get by id by borhan

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpEdu>>> GetEducationByEmployeeId(string employeeId, CancellationToken token)
        {
            try
            {
                var educationRecords = await _unitOfWork.employeeeduRepository.GetEducationByEmployeeIdAsync(employeeId, token);

                if (educationRecords == null || !educationRecords.Any())
                {
                    // return NotFound($"No education records found for employee with ID: {employeeId}");
                    throw new CustomException($"No education records found for employee with ID: {employeeId}", 400);
                }

                return Ok(educationRecords);
            }
            catch (OperationCanceledException ex)
            {
                // Handle cancellation explicitly
                // return StatusCode(StatusCodes.Status400BadRequest, "Operation was canceled.");
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                // Log the exception
                //  return StatusCode(500, "An error occurred while retrieving the education records.");
                throw;
            }
        }

        //Delete employee education by id by borhan

        //[HttpPost("educationdelete/{id}")]
        //public async Task<IActionResult> DeleteEmployeeEdu(string id, CancellationToken token)
        //{
        //    try
        //    {
        //        // Fetch the education record with the provided cancellation token
        //        var educationRecord = await _unitOfWork.employeeeduRepository.GetByIdAsync(id, token);

        //        if (educationRecord == null)
        //        {
        //            return NotFound($"Education record with ID {id} not found.");
        //        }

        //        // Remove the education record asynchronously
        //        await _unitOfWork.employeeeduRepository.SoftDeleteAsync(id);

        //        // Save changes with the cancellation token
        //        await _unitOfWork.SaveAsync(token);

        //        // Check if the operation was canceled before completing
        //        if (token.IsCancellationRequested)
        //        {
        //            return StatusCode(499, "Request was canceled.");
        //        }

        //        return Ok($"Education record with ID {id} deleted successfully.");
        //    }
        //    catch (OperationCanceledException ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception and return a generic error response
        //        throw;
        //    }
        //}

        [HttpPost("educationdelete/{id}")]
        public async Task<IActionResult> DeleteEmployeeEdu(string id, CancellationToken token)
        {
            try
            {
                // Fetch the education record with the provided cancellation token
                var educationRecord = await _unitOfWork.employeeeduRepository.GetByIdAsync(id, token);
                if (educationRecord == null)
                {
                    return NotFound($"Education record with ID {id} not found.");
                }

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = JsonSerializer.Deserialize<EmpEdu>(
                    JsonSerializer.Serialize(educationRecord, jsonOptions), jsonOptions
                );

                // Remove the education record asynchronously
                await _unitOfWork.employeeeduRepository.SoftDeleteAsync(id);

                // Save changes with the cancellation token
                await _unitOfWork.SaveAsync(token);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpEdu",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"EmployeeId: {educationRecord.EmployeeId ?? "N/A"} | Title: {educationRecord.Title ?? "N/A"} | ID: {id}"
                );

                // Check if the operation was canceled before completing
                if (token.IsCancellationRequested)
                {
                    return StatusCode(499, "Request was canceled.");
                }

                return Ok($"Education record with ID {id} deleted successfully.");
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                // Log the exception and return a generic error response
                throw;
            }
        }

        //Update employee education by id by borhan

        //[HttpPost("education/{id}")]
        //public async Task<IActionResult> EditEmployeeEdu(string id, [FromBody] EmpEdu model, CancellationToken token)
        //{
        //    try
        //    {
        //        // Set the ID on the model (in case it's not set in the incoming request)
        //        model.Id = id;

        //        // Update the education record using the repository
        //        var success = await _unitOfWork.employeeeduRepository.UpdateEducationRecordAsync(model, token);

        //        if (!success)
        //        {
        //            throw new CustomException($"Education record with ID {id} not found.", 404);
        //        }

        //        return Ok($"Education record with ID {id} updated successfully.");
        //    }
        //    catch (OperationCanceledException ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception (e.g., using a logger)
        //        throw;
        //    }
        //}
        [HttpPost("education/{id}")]
        public async Task<IActionResult> EditEmployeeEdu(string id, [FromBody] EmpEdu model, CancellationToken token)
        {
            try
            {
                // Set the ID on the model (in case it's not set in the incoming request)
                model.Id = id;

                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // Existing record 
                var existing = await _unitOfWork.employeeeduRepository.GetByIdAsync(id, token);
                object? oldDetached = null;

                if (existing != null)
                {
                    oldDetached = JsonSerializer.Deserialize<EmpEdu>(
                        JsonSerializer.Serialize(existing, jsonOptions), jsonOptions
                    );
                }

                // Update the education record using the repository
                var success = await _unitOfWork.employeeeduRepository.UpdateEducationRecordAsync(model, token);
                if (!success)
                {
                    throw new CustomException($"Education record with ID {id} not found.", 404);
                }

                // Save changes 
                await _unitOfWork.SaveAsync(token);

                // New values capture (updated model)
                var newDetached = JsonSerializer.Deserialize<EmpEdu>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmpEdu",
                    action: "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {model.EmployeeId ?? "N/A"} | Title: {model.Title ?? "N/A"} | ID: {id}"
                );

                return Ok($"Education record with ID {id} updated successfully.");
            }
            catch (OperationCanceledException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., using a logger)
                throw;
            }
        }

        // save or update family and nominee info action method by borhan

        [HttpPost]
        public async Task<IActionResult> SaveOrUpdateEmployeeAddress([FromBody] EmployeeAddress model, CancellationToken token)
        {
            try
            {
                
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;

                
                if (!string.IsNullOrEmpty(model.Id))
                {
                    var existing = await _unitOfWork.employeeAddRepo.GetByIdAsync(model.Id, token);
                    if (existing != null)
                    {
                        oldDetached = JsonSerializer.Deserialize<EmployeeAddress>(
                            JsonSerializer.Serialize(existing, jsonOptions), jsonOptions
                        );
                    }
                }

                
                await _unitOfWork.employeeAddRepo.SaveOrUpdateAsync(model, token);
                await _unitOfWork.SaveAsync(token);

                //  values capture
                var newDetached = JsonSerializer.Deserialize<EmployeeAddress>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Audit log insert 
                string action = string.IsNullOrEmpty(model.Id) ? "Create" : "Update";

                await InsertIntoAuditLog(
                    tableName: "EmployeeAddress",
                    action: action,
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {model.EmployeeId ?? "N/A"} | AddressType: {model.AddressTypes}"
                );

                return Ok("Employee address saved or updated successfully");
            }
            catch (OperationCanceledException ex)
            {
                return StatusCode(500, $"Operation canceled: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeAddress(string employeeId, CancellationToken token)
        {
            try
            {
                // Fetch the address information based on employeeId
                var addresses = await _unitOfWork.employeeAddRepo.GetAsync(token,
                    filter: a => a.EmployeeId == employeeId,
                    include: null
                );

                if (addresses == null || !addresses.Any())
                {
                    return NotFound(new { message = "No address information found for the provided employee ID." });
                }

                // Return the fetched information
                return Ok(addresses);
            }
            catch (Exception ex)
            {
                // Handle general exceptions
                return StatusCode(500, new { message = "An error occurred while retrieving employee address information.", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveOrUpdateBankDetails([FromBody] EmployeeBank model, CancellationToken token)
        {
            try
            {
                model.CompanyId = User.GetCompanyId()?.ToString(); // Get CompanyId from current user
                model.CreatedByUserId = User.GetUserId()?.ToString();

                await _unitOfWork.employeeBankRepository.SaveOrUpdateAsync(model, token);
                await _unitOfWork.SaveAsync(token);

                return Ok("Bank details saved or updated successfully");
            }
            catch (OperationCanceledException ex)
            {
                return StatusCode(500, $"Operation canceled: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }




        [HttpGet]
        public async Task<IActionResult> GetBankDetails(string employeeId, CancellationToken token)
        {
            try
            {
                // Fetch the bank details based on employeeId and include the necessary related entities
                var bankDetails = await _unitOfWork.employeeBankRepository.GetAsync(
                    token,
                    filter: ec => ec.EmployeeId == employeeId,
                    include: source => source
                        .Include(e => e.Bank)          // Include Bank to get the bank name
                        .Include(e => e.Bankbranch)    // Include Bankbranch to get the branch name
                        .Include(e => e.Employee)      // Include Employee to get the name and company/user info
                );

                // Now, perform the Select projection to map to DTO
                var bankDetailsDTO = bankDetails.Select(e => new BankDetailsDTO
                {
                    // Map the fields to the DTO
                    AccType = e.AccType,
                    AccHolderName = e.AccHolderName,
                    AccNumber = e.AccNumber,
                    ServiceProvider = e.ServiceProvider,
                    ExpiryDate = e.ExpiryDate,
                    CVV = e.CVV,
                    BankId = e.BankId,
                    BranchId = e.BankbranchId,

                    // Safe access to Bank and Bankbranch properties to handle nulls
                    BankName = e.Bank?.BankName ?? "N/A", // If Bank is null, use "N/A" as a default value
                    BranchName = e.Bankbranch?.BranchName ?? "N/A", // If Bankbranch is null, use "N/A" as a default value
                    RountingNumber = e.Bankbranch?.RoutingNumber ?? "N/A",
                    // Full name concatenation
                    FullName = e.Employee.FirstName + " " + e.Employee.LastName, // Full name concatenation

                    // Get CompanyId and CreatedByUserId from EmployeeBank model itself
                    CompanyId = e.CompanyId, // Now using CompanyId from EmployeeBank
                    UserId = e.CreatedByUserId       // Now using CreatedByUserId from EmployeeBank
                }).ToList();

                if (bankDetailsDTO == null || !bankDetailsDTO.Any())
                {
                    return NotFound(new { message = "No bank details found for the provided employee ID." });
                }

                // Return the fetched and optimized information as DTOs
                return Ok(bankDetailsDTO);
            }
            catch (Exception ex)
            {
                // Handle general exceptions
                return StatusCode(500, new { message = "An error occurred while retrieving bank details.", error = ex.Message });
            }
        }



        [HttpPost]
        public async Task<IActionResult> SaveOrUpdateTaxDetails([FromBody] EmployeeTax model, CancellationToken token)
        {
            try
            {
                // Audit logging setup 
                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                object? oldDetached = null;
                bool isUpdate = !string.IsNullOrEmpty(model.Id);

                if (isUpdate)
                {
                    // Existing record 
                    var existing = await _unitOfWork.employeeTaxRepository.GetByIdAsync(model.Id, token);
                    if (existing != null)
                    {
                        oldDetached = JsonSerializer.Deserialize<EmployeeTax>(
                            JsonSerializer.Serialize(existing, jsonOptions), jsonOptions
                        );
                    }
                }

               
                await _unitOfWork.employeeTaxRepository.SaveOrUpdateAsync(model, token);
                await _unitOfWork.SaveAsync(token);

               
                var newDetached = JsonSerializer.Deserialize<EmployeeTax>(
                    JsonSerializer.Serialize(model, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "EmployeeTax",
                    action: isUpdate ? "Update" : "Create",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"EmployeeId: {model.EmployeeId ?? "N/A"} | TinNumber: {model.TinNumber ?? "N/A"}"
                );

                return Ok("Emergency contact information saved or updated successfully");
            }
            catch (OperationCanceledException ex)
            {
                return StatusCode(500, $"Operation canceled: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTaxDetails(string employeeId, CancellationToken token)
        {
            try
            {
                var taxDetails = await _unitOfWork.employeeTaxRepository.GetAsync(token,
                    filter: ec => ec.EmployeeId == employeeId,
                    include: src => src.Include(e => e.Employee)
                );

                if (taxDetails == null || !taxDetails.Any())
                {
                    return NotFound(new { message = "No tax information found for the provided employee ID." });
                }

                var result = taxDetails.Select(td => new EmployeeTaxDTO
                {
                    Id = td.Id,
                    TaxYear = td.TaxYear,
                    TinNumber = td.TinNumber,
                    ReturnSubmit = td.ReturnSubmit,
                    ReturnSubmitDate = td.ReturnSubmitDate,
                    AcknowledgmentSlipRecDate = td.AcknowledgmentSlipRecDate,
                    TaxCertificateReceive = td.TaxCertificateReceive,
                    TaxApplicable = td.TaxApplicable,
                    TaxExtension = td.TaxExtension,
                    EmployeeId = td.EmployeeId,
                    EmployeeName = td.Employee != null
                        ? $"{td.Employee.FirstName} {td.Employee.LastName}"
                        : null
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving tax information.",
                    error = ex.Message
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> DownloadNID([FromBody] string attachmentPath, CancellationToken cancellationToken)
        {
            // Deserialize the input string to get the file paths
            var filePaths = System.Text.Json.JsonSerializer.Deserialize<List<string>>(attachmentPath);

            // Create a zip file in a memory stream
            using (var zipStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
                {
                    foreach (var filePath in filePaths)
                    {
                        // Determine the entry name based on the prefix
                        string entryName = GetEntryNameFromFilePath(filePath);

                        // Clean the file path by removing "front:" and "back:"
                        string cleanedPath = filePath.Replace("front:", "").Replace("back:", "");

                        // Download the file as a stream
                        using (var fileStream = fileService.PrepareFileDownload(cleanedPath))
                        {
                            // Create a zip entry for each downloaded file with the specified name
                            var zipEntry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                            using (var entryStream = zipEntry.Open())
                            {
                                await fileStream.CopyToAsync(entryStream, cancellationToken);
                            }
                        }
                    }
                }

                zipStream.Position = 0; // Reset the position to the beginning of the stream
                var zipFileName = "NIDFiles.zip"; // Name for the zip file
                return File(zipStream.ToArray(), "application/zip", zipFileName); // Return the zip file
            }
        }

        private string GetEntryNameFromFilePath(string filePath)
        {
            // Determine the entry name based on the prefix
            if (filePath.StartsWith("front:"))
            {
                return "Front" + Path.GetExtension(filePath.Replace("front:", ""));
            }
            else if (filePath.StartsWith("back:"))
            {
                return "Back" + Path.GetExtension(filePath.Replace("back:", ""));
            }
            return Path.GetFileName(filePath); // Fallback to original file name if no prefix
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePhoto([FromForm] string employeeId, IFormFile profilePic, CancellationToken token)
        {
            // Check if the employee exists
            var employee = await _unitOfWork.employeeRepository.GetByIdAsync(employeeId, token);

            if (employee == null)
            {
                throw new Exception("Employee not found.");
            }

            // Check if a profile picture is provided
            if (profilePic == null)
            {
                throw new Exception("Profile picture file is required.");
            }

            try
            {
                // Delete the old file if it exists
                if (!string.IsNullOrEmpty(employee.PhotoPath))
                {
                    fileService.DeleteFile(employee.PhotoPath);
                }

                // Process the new profile picture
                var photoPath = fileService.FileUploadProcessing(profilePic, "Media/Photos");

                // Update the employee's photo path
                employee.PhotoPath = photoPath;

                // Save the changes to the database
                await _unitOfWork.SaveAsync(token);

                // Return success message
                return Ok("Profile photo updated successfully.");
            }
            catch (Exception ex)
            {
                // Log error (consider using a logger instead of just throwing)
                // Example: _logger.LogError(ex, "Error updating profile picture.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInstituteSuggestions([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Query cannot be empty.");
            }

            var suggestions = await _unitOfWork.employeeeduRepository.GetInstituteSuggestionsAsync(query);
            return Ok(suggestions);
        }

        [HttpGet]
        public async Task<IActionResult> GetDegreeSuggestions([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Query cannot be empty.");
            }

            var suggestions = await _unitOfWork.employeeeduRepository.GetDegreeSuggestionsAsync(query);
            return Ok(suggestions);
        }

        [HttpGet]
        public async Task<IActionResult> GetSubjectSuggestions([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Query cannot be empty.");
            }

            var suggestions = await _unitOfWork.employeeeduRepository.GetSubjectSuggestionsAsync(query);
            return Ok(suggestions);
        }
    }
}