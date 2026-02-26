using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Models.Offboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class HandoverTemplateController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditLogDbContext _auditContext;

        public HandoverTemplateController(IUnitOfWork unitOfWork, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, auditContext, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _auditContext = auditContext;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return View("Error", "No Company ID found for the current user.");
                }

                return View();
            }
            catch (Exception ex)
            {
                return View("Error", ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHandoverTemplates()
        {
            try
            {
                // Get Company ID from user claims
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Fetch templates for the specified company
                var templates = await _unitOfWork.handoverTemplateRepository.GetAllHandoverTemplatesDesignationWiseAsync(companyId);
                return Ok(new
                {
                    success = true,
                    message = "Handover templates retrieved successfully",
                    data = templates
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving handover templates {ex}");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An error occurred while retrieving handover templates",
                    error = ex.Message
                });
            }
        }



        //[HttpPost]
        //public async Task<IActionResult> CreateHandoverTemplate([FromBody] HandoverTemplateRequest request)
        //{
        //    if (request?.JsonData == null)
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = "Invalid request data"
        //        });
        //    }

        //    try
        //    {
        //        // Get company ID from user claims
        //        var companyId = User.GetCompanyId(); ;
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        // Deserialize the JSON data into the DTO
        //        var templateDto = JsonSerializer.Deserialize<HandoverTemplateDTO>(
        //            JsonSerializer.Serialize(request.JsonData),
        //            new JsonSerializerOptions
        //            {
        //                PropertyNameCaseInsensitive = true,
        //                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        //            }
        //        );

        //        // Validate DTO before passing to repository
        //        if (templateDto == null)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Unable to parse template data"
        //            });
        //        }

        //        // Pass the companyId to the repository method
        //        var template = await _unitOfWork.handoverTemplateRepository.CreateHandoverTemplateAsync(templateDto, companyId);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Template created successfully",
        //            data = new
        //            {
        //                TemplateId = template.Id,
        //            }
        //        });
        //    }
        //    catch (ArgumentNullException ex)
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An unexpected error occurred while creating the template",
        //            traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        //        });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> CreateHandoverTemplate([FromBody] HandoverTemplateRequest request)
        {
            if (request?.JsonData == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data"
                });
            }

            try
            {
                // Audit logging setup 
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                // Get company ID from user claims
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Deserialize the JSON data into the DTO
                var templateDto = System.Text.Json.JsonSerializer.Deserialize<HandoverTemplateDTO>(
                    System.Text.Json.JsonSerializer.Serialize(request.JsonData),
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                    }
                );

                // Validate DTO before passing to repository
                if (templateDto == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Unable to parse template data"
                    });
                }

                // Pass the companyId to the repository method
                var template = await _unitOfWork.handoverTemplateRepository.CreateHandoverTemplateAsync(templateDto, companyId);

               
                var newDetached = System.Text.Json.JsonSerializer.Deserialize<HandoverTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(template, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "HandoverTemplate",
                    action: "Create",
                    oldValues: null,
                    newValues: newDetached,
                    changedColumns: $"TemplateId: {template.Id ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
                );

                return Ok(new
                {
                    success = true,
                    message = "Template created successfully",
                    data = new
                    {
                        TemplateId = template.Id,
                    }
                });
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred while creating the template",
                    traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                });
            }
        }




        public class HandoverTemplateRequest
        {
            public HandoverTemplateDTO JsonData { get; set; }
        }



        [HttpGet]
        public async Task<IActionResult> GetDesignations()
        {
            try
            {
                string? companyId = User.GetCompanyId();
                if (companyId == null)
                {
                    return Json(new { success = false, message = "Company ID not found" });
                }

                var designations = await _unitOfWork.handoverTemplateRepository.GetDesignationsAsync(companyId);

                if (designations == null || !designations.Any())
                {
                    return Json(new { success = true, message = "No designations found", data = new List<HandoverDesignationDTO>() });
                }

                return Json(new { success = true, data = designations });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to fetch designations", details = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found" });
                }

                var departments = await _unitOfWork.handoverTemplateRepository.GetAllDepartmentsAsync(companyId);

                return Json(new
                {
                    success = true,
                    departments = departments.Select(d => new
                    {
                        id = d.Id,
                        name = d.DeptName
                    })
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load departments {ex}");
                return Json(new
                {
                    success = false,
                    message = "Failed to load departments",
                    details = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var companyId = User.GetCompanyId(); ;
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found" });
                }

                var employees = await _unitOfWork.handoverTemplateRepository.GetAllEmployeesAsync(companyId);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to fetch employees", details = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeesWithEmail()
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID not found" });
                }

                var employees = await _unitOfWork.handoverTemplateRepository.GetAllEmployeesWithEmailAsync(companyId);
                return Json(new { success = true, data = employees });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to fetch employees", details = ex.Message });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> DeleteHandoverTemplate(string id)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(id))
        //        {
        //            return BadRequest(new { success = false, message = "Invalid template ID" });
        //        }

        //        await _unitOfWork.handoverTemplateRepository.DeleteHandoverTemplateAsync(id);
        //        await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

        //        return Json(new { success = true, message = "Template deleted successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        // If it's the specific "not found" case, return a NotFound response
        //        if (ex.Message.Contains("not found"))
        //        {
        //            return NotFound(new { success = false, message = ex.Message });
        //        }

        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An error occurred while deleting the template",
        //            error = ex.Message
        //        });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> DeleteHandoverTemplate(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest(new { success = false, message = "Invalid template ID" });
                }

                // Fetch the existing handover template for audit
                var existingTemplate = await _unitOfWork.handoverTemplateRepository.GetByIdAsync(id, HttpContext.RequestAborted);
                if (existingTemplate == null)
                {
                    return NotFound(new { success = false, message = "Handover template not found" });
                }

                // Audit logging setup 
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                // old values capture (deep copy)
                var oldDetached = System.Text.Json.JsonSerializer.Deserialize<HandoverTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
                );

               
                await _unitOfWork.handoverTemplateRepository.DeleteHandoverTemplateAsync(id);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "HandoverTemplate",
                    action: "Delete",
                    oldValues: oldDetached,
                    newValues: null,
                    changedColumns: $"TemplateId: {id} | CompanyId: {existingTemplate.CompanyId ?? "N/A"}"
                );

                return Json(new { success = true, message = "Template deleted successfully" });
            }
            catch (Exception ex)
            {
                // If it's the specific "not found" case, return a NotFound response
                if (ex.Message.Contains("not found"))
                {
                    return NotFound(new { success = false, message = ex.Message });
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while deleting the template",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHandoverTemplateById(string id)
        {
            var companyId = User.GetCompanyId(); // Assuming GetCompanyId() returns the company ID from the user's context

            if (string.IsNullOrEmpty(companyId))
            {
                return Json(new { success = false, message = "Company ID not found" });
            }

            var template = await _unitOfWork.handoverTemplateRepository.GetHandoverTemplateByIdAsync(id, companyId);

            if (template == null)
            {
                return NotFound(new { success = false, message = "Template not found" });
            }

            return Ok(new { success = true, data = template });
        }

        //[HttpPost]
        //public async Task<IActionResult> UpdateHandoverTemplate([FromBody] HandoverTemplateRequest request)
        //{
        //    if (request?.JsonData == null)
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = "Invalid request data"
        //        });
        //    }

        //    try
        //    {
        //        // Get company ID from user claims
        //        var companyId = User.GetCompanyId();
        //        if (string.IsNullOrEmpty(companyId))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "No Company ID found for the current user."
        //            });
        //        }

        //        // Deserialize the JSON data into the DTO
        //        var templateDto = JsonSerializer.Deserialize<HandoverTemplateDTO>(
        //            JsonSerializer.Serialize(request.JsonData),
        //            new JsonSerializerOptions
        //            {
        //                PropertyNameCaseInsensitive = true,
        //                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        //            }
        //        );

        //        // Validate DTO before passing to repository
        //        if (templateDto == null)
        //        {
        //            return BadRequest(new
        //            {
        //                success = false,
        //                message = "Unable to parse template data"
        //            });
        //        }

        //        // Pass the companyId to the repository method
        //        var template = await _unitOfWork.handoverTemplateRepository.UpdateHandoverTemplateAsync(templateDto, companyId);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Template updated successfully",
        //            data = new
        //            {
        //                TemplateId = template.Id,
        //            }
        //        });
        //    }
        //    catch (ArgumentNullException ex)
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new
        //        {
        //            success = false,
        //            message = ex.Message
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An unexpected error occurred while updating the template",
        //            traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        //        });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> UpdateHandoverTemplate([FromBody] HandoverTemplateRequest request, CancellationToken token = default)
        {
            if (request?.JsonData == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data"
                });
            }

            try
            {
                // Audit logging setup
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };

                // Get company ID from user claims
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No Company ID found for the current user."
                    });
                }

                // Deserialize the JSON data into the DTO
                var templateDto = System.Text.Json.JsonSerializer.Deserialize<HandoverTemplateDTO>(
                    System.Text.Json.JsonSerializer.Serialize(request.JsonData),
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                    }
                );

                // Validate DTO before passing to repository
                if (templateDto == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Unable to parse template data"
                    });
                }

                // Fetch existing template for audit (old values)
                var existingTemplate = await _unitOfWork.handoverTemplateRepository.GetByIdAsync(templateDto.Id, token);
                object? oldDetached = null;

                if (existingTemplate != null)
                {
                    oldDetached = System.Text.Json.JsonSerializer.Deserialize<HandoverTemplate>(
                        System.Text.Json.JsonSerializer.Serialize(existingTemplate, jsonOptions), jsonOptions
                    );
                }

                // Pass the companyId to the repository method
                var template = await _unitOfWork.handoverTemplateRepository.UpdateHandoverTemplateAsync(templateDto, companyId);

                
                var newDetached = System.Text.Json.JsonSerializer.Deserialize<HandoverTemplate>(
                    System.Text.Json.JsonSerializer.Serialize(template, jsonOptions), jsonOptions
                );

                // Audit log insert 
                await InsertIntoAuditLog(
                    tableName: "HandoverTemplate",
                    action: "Update",
                    oldValues: oldDetached,
                    newValues: newDetached,
                    changedColumns: $"TemplateId: {template.Id ?? "N/A"} | CompanyId: {companyId ?? "N/A"}"
                );

                return Ok(new
                {
                    success = true,
                    message = "Template updated successfully",
                    data = new
                    {
                        TemplateId = template.Id,
                    }
                });
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred while updating the template",
                    traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> CopyHandoverTemplate([FromBody] CopyHandoverTemplateRequest request)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "No Company ID found for the current user." });
                }
                if (string.IsNullOrEmpty(request.TemplateId))
                {
                    return BadRequest(new { success = false, message = "Template ID is required" });
                }

                await _unitOfWork.handoverTemplateRepository.CopyHandoverTemplateAsync(request.TemplateId, companyId);
                await _unitOfWork.SaveAsync(HttpContext.RequestAborted);
                return Ok(new { success = true, message = "Template copied successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while copying the template",
                    error = ex.Message
                });
            }
        }

        public class CopyHandoverTemplateRequest
        {
            public string TemplateId { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> SaveTemplateDetails([FromBody] HandoverTemplateDetailsDTO detailsDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)) });
                }

                var companyId = User.GetCompanyId();
                await _unitOfWork.handoverTemplateRepository.SaveHandoverTemplateDetailsAsync(detailsDto, companyId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Return inner exception message for debugging
                return Json(new { success = false, message = ex.InnerException?.Message ?? ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadTemplateAttachments(List<IFormFile> files)
        {
            try
            {
                var companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Json(new { success = false, message = "Company ID is missing." });
                }

                if (files == null || !files.Any())
                {
                    return Json(new { success = false, message = "No files were uploaded." });
                }

                List<string> filePaths = new List<string>();
                var fileService = HttpContext.RequestServices.GetService(typeof(IFileService)) as IFileService;

                if (fileService == null)
                {
                    return Json(new { success = false, message = "File service is not available." });
                }

                // Define the folder where files will be stored
                string saveFolder = Path.Combine("Media", "HandoverDetails");
                string physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", saveFolder);

                // Create directory if it doesn't exist
                if (!Directory.Exists(physicalPath))
                {
                    Directory.CreateDirectory(physicalPath);
                }

                // Optional: Define maximum file size (e.g., 10MB)
                const long maxFileSize = 10 * 1024 * 1024; // 10MB in bytes

                foreach (var file in files)
                {
                    if (file.Length == 0)
                    {
                        continue; // Skip empty files
                    }

                    // Validate file size
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { success = false, message = $"File {file.FileName} exceeds the maximum size of 10MB." });
                    }

                    try
                    {
                        // Get original filename and extension
                        string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                        string extension = Path.GetExtension(file.FileName)?.ToLower() ?? "";
                        if (string.IsNullOrEmpty(fileName))
                        {
                            fileName = "unnamed"; // Handle files with no name
                        }

                        // Generate a unique filename
                        string finalFileName = $"{fileName}{extension}";
                        string fullPath = Path.Combine(physicalPath, finalFileName);
                        int counter = 1;

                        // Handle duplicate filenames
                        while (System.IO.File.Exists(fullPath))
                        {
                            finalFileName = $"{fileName}_{counter}{extension}";
                            fullPath = Path.Combine(physicalPath, finalFileName);
                            counter++;
                        }

                        // Save the file
                        using (var fileStream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        // Add the relative path to be saved in the database
                        string relativePath = Path.Combine(saveFolder, finalFileName).Replace("\\", "/");
                        filePaths.Add(relativePath);
                    }
                    catch (Exception ex)
                    {
                        // Log the error (you can use a logging framework like Serilog or NLog)
                        Console.WriteLine($"Error uploading file {file.FileName}: {ex.Message}");
                        return Json(new { success = false, message = $"Error uploading file {file.FileName}: {ex.Message}" });
                    }
                }

                if (!filePaths.Any())
                {
                    return Json(new { success = false, message = "No valid files were uploaded." });
                }

                return Json(new { success = true, filePaths });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in UploadTemplateAttachments: {ex.Message}");
                return Json(new { success = false, message = "An unexpected error occurred while uploading files." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTemplateDetails(string designationId)
        {
            try
            {
                if (string.IsNullOrEmpty(designationId))
                {
                    return Json(new { success = false, message = "Designation ID is required." });
                }

                var companyId = User.GetCompanyId();
                var templateDetails = await _unitOfWork.handoverTemplateRepository.GetHandoverTemplateDetailsByDesignationAsync(designationId, companyId);

                // If no details exist, return a success response with default values
                var responseData = templateDetails ?? new HandoverTemplateDetails
                {
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    DesignationId = designationId,
                    Purpose = null,
                    EffectiveDate = null,
                    IsActive = true, // Default to active
                    Remarks = null,
                    Attachments = null,
                    DateAdded = DateTime.UtcNow // Default to current time for display
                };

                return Json(new { success = true, data = responseData });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.InnerException?.Message ?? ex.Message });
            }
        }
    }
}