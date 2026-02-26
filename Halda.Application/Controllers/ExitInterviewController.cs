using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
namespace Halda.Application.Controllers
{
  //  [ChitraAuthorization]
    public class ExitInterviewController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ExitInterviewController> _logger;

        public ExitInterviewController(IUnitOfWork unitOfWork, ILogger<ExitInterviewController> logger, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        //var companyId =  User.GetCompanyId();;

        public IActionResult ExitInterviewIndex()
        {
            //var templates = _unitOfWork.exitInterviewRepository.GetAllTemplates();
            return View();
        }

        public IActionResult ExitInterview()
        {
            return View();
        }



        public async Task<IList<Designation>> GetDesignationForDropDown(CancellationToken token)
        {
            try
            {
                var companyId = User.GetCompanyId();
                // Modify the repository method to return Designations instead of just names
                var designations = await _unitOfWork.exitInterviewRepository.GetDesignationsAsync(companyId);
                return designations;
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error retrieving designations");
                return new List<Designation>(); // Return empty list instead of throwing
            }
        }




        //public async Task<IActionResult> GetDesignationDropdown(CancellationToken token)
        //{
        //    try
        //    {
        //        var desig = await _unitOfWork.designationRepository.GetAllForDropDownAsync(token);
        //        return Ok(desig);
        //    }

        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}




        [HttpPost]
        public async Task<JsonResult> SaveQuestions([FromBody] TemplateRequest request)
        {
            if (request?.templates == null)
            {
                return new JsonResult(new { success = false, message = "No templates provided" });
            }

            var companyId = User.GetCompanyId();
            var userId = User.GetUserId();

            foreach (var template in request.templates)
            {
                var question = new ExitInterviewTemplate
                {
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    Question = template.Question,
                    DesignationId = template.DesignationId,
                    QuestionType = (ExitInterviewQuestionType)template.QuestionType,
                    Options = template.Options ?? new List<string>(),
                    IsCopy = false
                };
                await _unitOfWork.exitInterviewRepository.AddAsync(question);
            }

            await _unitOfWork.exitInterviewRepository.SaveAsync();
            return new JsonResult(new { success = true, message = "Questions saved successfully" });
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExitInterviewTemplateDTO>>> GetTemplates(string designationId)
        {
            try
            {
                string? companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("Company ID is required");
                }

                var templates = await _unitOfWork.exitInterviewRepository.GetTemplatesByCompanyAndDesignationAsync(companyId, designationId);
                var templateDTOs = templates
                    .Where(t => !t.IsDelete) // Exclude deleted templates
                    .Select(t => new ExitInterviewTemplateDTO
                    {
                        Id = t.Id,
                        Question = t.Question,
                        DesignationId = t.DesignationId,
                        DesignationName = t.Designation?.DesigName,
                        QuestionType = t.QuestionType,
                        Options = t.Options ?? new List<string>(),
                        IsCopy = t.IsCopy,
                        IsDelete = t.IsDelete,
                        DateAdded = t.DateAdded
                    }).ToList();

                return Ok(templateDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving templates for company");
                return StatusCode(500, "An error occurred while retrieving templates");
            }
        }



        // Add these methods to your ExitInterviewController class

        // Update the GetTemplate method to include question type and options
        [HttpGet]
        public async Task<IActionResult> GetTemplate(string id)
        {
            try
            {
                var template = await _unitOfWork.exitInterviewRepository.GetByIdAsync(id);
                if (template == null)
                {
                    return NotFound();
                }
                var templateDTO = new ExitInterviewTemplateDTO
                {
                    Id = template.Id,
                    Question = template.Question,
                    DesignationId = template.DesignationId,
                    DesignationName = template.Designation?.DesigName,
                    QuestionType = template.QuestionType,
                    Options = template.Options ?? new List<string>()
                };
                return Ok(templateDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving template with ID {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the template");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTemplate([FromBody] ExitInterviewTemplateDTO templateDTO)
        {
            try
            {
                var template = await _unitOfWork.exitInterviewRepository.GetByIdAsync(templateDTO.Id);
                if (template == null)
                {
                    return NotFound();
                }

                template.Question = templateDTO.Question;
                template.DesignationId = templateDTO.DesignationId;
                template.QuestionType = templateDTO.QuestionType;
                template.Options = templateDTO.Options ?? new List<string>();
                template.DateUpdated = DateTime.UtcNow;

                await _unitOfWork.exitInterviewRepository.UpdateTemplateAsync(template);
                await _unitOfWork.exitInterviewRepository.SaveChangesAsync();
                return Ok(new { success = true, message = "Template updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating template with ID {Id}", templateDTO.Id);
                return StatusCode(500, "An error occurred while updating the template");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTemplatesByDesignation([FromBody] DesignationRequest request)
        {
            try
            {
                string? companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("Company ID is required");
                }

                if (string.IsNullOrEmpty(request.DesignationId))
                {
                    return BadRequest("Designation ID is required");
                }

                await _unitOfWork.exitInterviewRepository.DeleteTemplatesByDesignationAsync(companyId, request.DesignationId);
                await _unitOfWork.exitInterviewRepository.SaveChangesAsync();
                return Ok(new { success = true, message = "Templates deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting templates for designation {DesignationId}", request.DesignationId);
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the templates" });
            }
        }

        public class DesignationRequest
        {
            public string DesignationId { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTemplate(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return BadRequest("Template ID is required");
                }
                var success = await _unitOfWork.exitInterviewRepository.DeleteTemplateAsync(id);
                if (!success)
                {
                    return NotFound("Template not found");
                }

                await _unitOfWork.exitInterviewRepository.SaveChangesAsync();
                return Ok(new { success = true, message = "Template deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting template with ID {Id}", id);
                return StatusCode(500, "An error occurred while deleting the template");
            }
        }


        [HttpPost]
        public async Task<IActionResult> CopyTemplates([FromBody] CopyTemplateRequest request)
        {
            try
            {
                string? companyId = User.GetCompanyId();
                string? userId = User.GetUserId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized("Company ID is required");
                }
                if (string.IsNullOrEmpty(request.DesignationId))
                {
                    return BadRequest("Designation ID is required");
                }

                await _unitOfWork.exitInterviewRepository.CopyTemplatesAsync(companyId, request.DesignationId, userId);
                await _unitOfWork.exitInterviewRepository.SaveChangesAsync();
                return Ok(new { success = true, message = "Templates copied successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error copying templates for designation {DesignationId}", request.DesignationId);
                return StatusCode(500, "An error occurred while copying templates");
            }
        }

        public class CopyTemplateRequest
        {
            public string DesignationId { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> SaveTemplateDetails([FromBody] ExitInterviewTemplateDetailsDTO templateDetails)
        {
            try
            {
                if (templateDetails == null || string.IsNullOrEmpty(templateDetails.DesignationId))
                {
                    return BadRequest(new { success = false, message = "Invalid template details or missing designation ID" });
                }

                string? companyId = User.GetCompanyId();
                string? userId = User.GetUserId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized(new { success = false, message = "Company ID is required" });
                }

                // Verify the DesignationId exists in the Designation table
                var designationExists = await _unitOfWork.exitInterviewRepository.GetDesignationByIdAsync(companyId, templateDetails.DesignationId);
                if (designationExists == null)
                {
                    return BadRequest(new { success = false, message = "Invalid designation ID" });
                }

                var details = new ExitInterviewTemplateDetails
                {
                    DesignationId = templateDetails.DesignationId,
                    Purpose = templateDetails.Purpose,
                    EffectiveDate = templateDetails.EffectiveDate.HasValue ? templateDetails.EffectiveDate.Value.ToUniversalTime() : null,
                    IsActive = templateDetails.IsActive,
                    Remarks = templateDetails.Remarks,
                    Attachments = templateDetails.Attachments, // JSON string of file paths
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow,
                    IsDelete = false
                };

                await _unitOfWork.exitInterviewRepository.AddTemplateDetailsAsync(details);
                await _unitOfWork.exitInterviewRepository.SaveChangesAsync();

                return Ok(new { success = true, message = "Template details saved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving template details for designation ID {DesignationId}", templateDetails?.DesignationId);
                return StatusCode(500, new { success = false, message = "An error occurred while saving template details" });
            }
        }

        public class ExitInterviewTemplateDetailsDTO
        {
            public string ExitInterviewTemplateId { get; set; }
            // Add DesignationId
            public string DesignationId { get; set; }
            public string? Purpose { get; set; }
            public DateTime? EffectiveDate { get; set; }
            public bool IsActive { get; set; }
            public string? Remarks { get; set; }
            public string? Attachments { get; set; }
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
                string saveFolder = Path.Combine("Media", "ExitInterview");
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
                string? companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized(new { success = false, message = "Company ID is required" });
                }

                if (string.IsNullOrEmpty(designationId))
                {
                    return BadRequest(new { success = false, message = "Designation ID is required" });
                }

                var details = await _unitOfWork.exitInterviewRepository.GetTemplateDetailsByDesignationAsync(companyId, designationId);
                if (details == null)
                {
                    return NotFound(new { success = false, message = "No template details found for this designation" });
                }

                var detailsDTO = new ExitInterviewTemplateDetailsDTO
                {
                    DesignationId = details.DesignationId,
                    Purpose = details.Purpose,
                    EffectiveDate = details.EffectiveDate,
                    IsActive = details.IsActive,
                    Remarks = details.Remarks,
                    Attachments = details.Attachments
                };

                return Ok(new { success = true, data = detailsDTO });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving template details for designation {DesignationId}", designationId);
                return StatusCode(500, new { success = false, message = "An error occurred while retrieving template details" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> DownloadTemplateAttachment(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return BadRequest(new { success = false, message = "File path is required" });
                }

                string? companyId = User.GetCompanyId();
                if (string.IsNullOrEmpty(companyId))
                {
                    return Unauthorized(new { success = false, message = "Company ID is required" });
                }

                // Construct the full physical path
                string physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

                // Check if the file exists
                if (!System.IO.File.Exists(physicalPath))
                {
                    return NotFound(new { success = false, message = "File not found" });
                }

                // Get the file's MIME type
                string contentType = "application/octet-stream"; // Default fallback
                var provider = new FileExtensionContentTypeProvider();
                if (provider.Mappings.TryGetValue(Path.GetExtension(filePath).ToLower(), out var mimeType))
                {
                    contentType = mimeType;
                }

                // Read the file into a stream
                var fileStream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read);
                string fileName = Path.GetFileName(filePath);

                // Return the file for download
                return File(fileStream, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file at path {FilePath}", filePath);
                return StatusCode(500, new { success = false, message = "An error occurred while downloading the file" });
            }
        }
    }
}



