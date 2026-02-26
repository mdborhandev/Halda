using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.DTO;
using Halda.Core.Models;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Services.Interface.ICompany;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class CompanyController : BaseController
    {
        private readonly ICompanyService _companyService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        public CompanyController(IWebHostEnvironment env,ICompanyService companyService, IUnitOfWork unitOfWork, IFileService fileService, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _companyService = companyService;
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _configuration = configuration;
            _env = env;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Details(int id)
        {
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { error = true, message = "Company ID is required" });
            }

            try
            {
                var companyData = await _unitOfWork.companyRepository.GetCompanyByIdAsync(id, CancellationToken.None);
                if (companyData == null)
                {
                    return NotFound(new { error = true, message = "Company not found" });
                }

                return Ok(companyData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = $"Error fetching company data: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetCompanyData()
        {
            var companyId = User.GetCompanyId();
            var companyData = await _unitOfWork.companyRepository.GetCompanyByIdAsync(companyId, CancellationToken.None);
            if (companyData == null)
            {
                return NotFound(new { error = true, message = "Company not found" });
            }
            return Ok(companyData);
        }

        [HttpPost]
        public async Task<IActionResult> EditCompany([FromForm] CompanyDto model, CancellationToken token)
        {
            if (model == null)
            {
                return BadRequest(new { error = true, message = "Invalid company data" });
            }

            // Validate mandatory fields
            if (string.IsNullOrEmpty(model.Id))
            {
                return BadRequest(new { error = true, message = "Company ID is required" });
            }

            if (string.IsNullOrEmpty(model.CompanyName))
            {
                return BadRequest(new { error = true, message = "Company Name is required" });
            }

            if (string.IsNullOrEmpty(model.comPhone))
            {
                return BadRequest(new { error = true, message = "Phone Number is required" });
            }

            if (string.IsNullOrEmpty(model.comEmail))
            {
                return BadRequest(new { error = true, message = "Email Address is required" });
            }

            if (string.IsNullOrEmpty(model.CountryId))
            {
                return BadRequest(new { error = true, message = "Country is required" });
            }

            try
            {
                // Fetch the existing company details
                var existingCompany = await _unitOfWork.companyRepository.GetCompanyByIdAsync(model.Id, token);
                if (existingCompany == null)
                {
                    return NotFound(new { error = true, message = "Company not found" });
                }

                // Define the folder for company assets
                string folder = "Media/CompanyAssets";
                const long maxFileSize = 10 * 1024 * 1024; // 10 MB

                // Handle Logo File
                if (model.LogoFile != null && model.LogoFile.Length > 0)
                {
                    if (model.LogoFile.Length > maxFileSize)
                    {
                        return BadRequest(new { error = true, message = "Logo file exceeds 10MB" });
                    }
                    if (!string.IsNullOrEmpty(existingCompany.LogoImagePath))
                    {
                        _fileService.DeleteFile(existingCompany.LogoImagePath);
                    }
                    var logoFileName = $"logo_{model.Id}{Path.GetExtension(model.LogoFile.FileName)}";
                    model.LogoImagePath = _fileService.FileUploadProcessing(model.LogoFile, folder, logoFileName);
                }

                // Handle Header File
                if (model.HeaderFile != null && model.HeaderFile.Length > 0)
                {
                    if (model.HeaderFile.Length > maxFileSize)
                    {
                        return BadRequest(new { error = true, message = "Header file exceeds 10MB" });
                    }
                    if (!string.IsNullOrEmpty(existingCompany.HeaderImagePath))
                    {
                        _fileService.DeleteFile(existingCompany.HeaderImagePath);
                    }
                    var headerFileName = $"header_{model.Id}{Path.GetExtension(model.HeaderFile.FileName)}";
                    model.HeaderImagePath = _fileService.FileUploadProcessing(model.HeaderFile, folder, headerFileName);
                }

                // Handle Sign File
                if (model.SignFile != null && model.SignFile.Length > 0)
                {
                    if (model.SignFile.Length > maxFileSize)
                    {
                        return BadRequest(new { error = true, message = "Sign file exceeds 10MB" });
                    }
                    if (!string.IsNullOrEmpty(existingCompany.SignImagePath))
                    {
                        _fileService.DeleteFile(existingCompany.SignImagePath);
                    }
                    var signFileName = $"signature_{model.Id}{Path.GetExtension(model.SignFile.FileName)}";
                    model.SignImagePath = _fileService.FileUploadProcessing(model.SignFile, folder, signFileName);
                }

                // Update the company
                await _unitOfWork.companyRepository.UpdateCompanyAsync(model.Id, model, token);

                return Ok(new { error = false, message = "Company updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = $"Error updating company: {ex.Message}" });
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> EditCompany([FromBody] Company model, CancellationToken token)
        //{
        //    if (model == null)
        //    {
        //        return BadRequest(new { error = true, message = "Invalid Unit data" });
        //    }

        //    try
        //    {
        //        ViewBag.CompanyId =  User.GetCompanyId();;
        //        ViewBag.CreatedByUserId = User.GetUserId();

        //        if (!string.IsNullOrEmpty(model.Id))
        //        {
        //            // Update existing entry
        //            await _unitOfWork.companyRepository.EditAsync(model);
        //            await _unitOfWork.Save(token);
        //            return Ok(new { error = false, message = "Updated successfully" });
        //        }
        //        else
        //        {
        //            // Create new entry
        //            model.Id = Guid.NewGuid().ToString(); // Ensure a new Id is set
        //            await _unitOfWork.companyRepository.AddAsync(model);
        //            await _unitOfWork.Save(token);
        //            return Ok(new { error = false, message = "Saved successfully" });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //updated by Ishmom for Chitra&Halda collaboration
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CompanyDTO companyDTO, CancellationToken token)
        {
            // Validate the model state before processing
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if the file is provided
            if (companyDTO.CompanyLogoFile != null && companyDTO.CompanyLogoFile.Length > 0)
            {
                // Save the file to a specific directory
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                // Ensure the uploads directory exists
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var filePath = Path.Combine(uploadsPath, companyDTO.CompanyLogoFile.FileName);

                // Save the file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await companyDTO.CompanyLogoFile.CopyToAsync(stream);
                }

                // Optionally, save the file as a byte array to your DTO's ComLogo field
                using (var memoryStream = new MemoryStream())
                {
                    await companyDTO.CompanyLogoFile.CopyToAsync(memoryStream);
                    companyDTO.ComLogo = memoryStream.ToArray(); // Save as byte array if needed
                }
            }

            // Retrieve the existing company by comId (if it exists)
            var existingCompany = await _unitOfWork.companyRepository.GetByIdAsync(companyDTO.ComId, token);

            if (existingCompany != null)
            {
                // Company already exists, update it
                existingCompany.CompanyName = companyDTO.CompanyName;
                existingCompany.comEmail = companyDTO.comEmail;
                existingCompany.comPhone = companyDTO.comPhone;
                existingCompany.IsInActive = companyDTO.IsInActive;
                existingCompany.PrimaryAddress = companyDTO.PrimaryAddress;
                existingCompany.ComLogo = companyDTO.ComLogo;

                // You can update other fields as necessary here

                await _unitOfWork.companyRepository.EditAsync(existingCompany);
            }
            else
            {
                // Create a new company without setting the comId (will be auto-generated)
                var company = new Company
                {
                    CompanyName = companyDTO.CompanyName,
                    comEmail = companyDTO.comEmail,
                    comPhone = companyDTO.comPhone,
                    IsInActive = companyDTO.IsInActive,
                    PrimaryAddress = companyDTO.PrimaryAddress,
                    ComLogo = companyDTO.ComLogo,
                    // comId will be generated automatically by the database
                };

                await _unitOfWork.companyRepository.AddAsync(company);
            }

            // Save the changes
            await _unitOfWork.SaveAsync(token);
            var userId = Request.Cookies["UserId"];
            // After creating/updating the company, call the stored procedure to initialize the employee tables
            await InitializeEmployeeTables(companyDTO.ComId, userId);

            // Return a success response
            return Json(new { ff = 0, redirectUrl = "Administration/Company" });
        }

        // Function to call the stored procedure for initializing employee tables
        private async Task InitializeEmployeeTables(string companyId, string userId)
        {
            // Retrieve the connection string from appsettings.json
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Ensure the procedure name matches the one in the database (in your case: 'initializeemployeetables')
                using (var command = new NpgsqlCommand("CALL public.initializeemployeetables(@companyId, @userId)", connection))
                {
                    // Add parameters to the SQL command
                    command.Parameters.AddWithValue("companyId", companyId);
                    command.Parameters.AddWithValue("userId", userId);

                    // Execute the stored procedure
                    await command.ExecuteNonQueryAsync();
                }

            }
        }

        public ActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return View();
                throw new Exception(ex.Message);
            }
        }

        public ActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return View();
                throw new Exception(ex.Message);
            }
        }
    }
}
