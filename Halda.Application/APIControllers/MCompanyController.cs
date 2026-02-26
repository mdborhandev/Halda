using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO;
using Halda.Core.Models;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Services.Interface.ICompany;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class MCompanyController : MApiBaseController
    {

        private readonly ICompanyService _companyService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IConfiguration _configuration;
        public MCompanyController(ICompanyService companyService, IUnitOfWork unitOfWork, IFileService fileService, IConfiguration configuration)
        {
            _companyService = companyService;
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _configuration = configuration;
        }

        [HttpGet]
        [Route("GetCompany")]
        public async Task<IActionResult> GetCompanyById(string id)
        {
            var companyData = await _unitOfWork.companyRepository.GetCompanyByIdAsync(id, CancellationToken.None);
            if (companyData == null)
            {
                return NotFound(new { error = true, message = "Company not found" });
            }

            return Ok(companyData);
        }


        //public async Task<IActionResult> Create([FromForm] CompanyDTO? data, CancellationToken token)
        //{
        //    try
        //    {
        //        if (data == null)
        //        {
        //            return BadRequest(new { error = true, message = "Data cannot be null" });
        //        }

        //        if (data.CompanyLogoFile != null)
        //        {
        //            var fileName = $"{Guid.NewGuid()}_{data.CompanyLogoFile.FileName}";
        //            var filePath = Path.Combine("Media/Mobile/Companylogo", fileName);

        //            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

        //            await using var fileStream = new FileStream(filePath, FileMode.Create);
        //            await data.CompanyLogoFile.CopyToAsync(fileStream, token);

        //            data.CompanyLogoImagePath = filePath;
        //        }

        //        var createResult = await _companyService.CreateCompany(data, token);

        //        // if (!createResult)
        //        // {
        //        //     return BadRequest(new { error = true, message = "Failed to create company" });
        //        // }


        //        return Ok(new { success = true, message = "Company created successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, new { error = true, message = ex.Message });
        //    }
        //}

        [HttpPost]
        [Route("CreateCompany")]
        public async Task<ActionResult<ApiResponse>> CreateCompany([FromBody] CompanyDTO companyDTO, CancellationToken token)
        {
            var userId = User.GetUserId();
            var companyId = User.GetCompanyId();
            if (companyDTO is null)
            {
                return BadRequest(new APIResponseDTO
                {
                    Success = false,
                    Message = "Invalid request body"
                });
            }

            try
            {
                // Create new company
                var company = new Company
                {
                    Id= companyId,
                    CompanyName = companyDTO.CompanyName,
                    comEmail = companyDTO.comEmail,
                    comPhone = companyDTO.comPhone,
                    IsInActive = companyDTO.IsInActive ?? false,
                    EmployeeSize = companyDTO.EmployeeSize,
                    CompanyType = companyDTO.CompanyType,
                    PrimaryAddress = companyDTO.PrimaryAddress,
                    comWeb = companyDTO.comWeb,
                    ComLogo = companyDTO.ComLogo
                };

                // Handle logo if provided as base64 string
                if (!string.IsNullOrEmpty(companyDTO.CompanyLogoImagePath))
                {
                    string uploadedPath =  _fileService.FileUploadProcessing(companyDTO.CompanyLogoImagePath,"", "Media/Photos");
                    company.LogoImagePath = uploadedPath;

                    // If you need to store the binary data as well
                    if (!string.IsNullOrEmpty(uploadedPath))
                    {
                        // Convert base64 to byte array for ComLogo
                        string base64 = companyDTO.CompanyLogoImagePath.Split(',').Last();
                        company.ComLogo = Convert.FromBase64String(base64);

                        // Set file extension
                        string fileExtension = companyDTO.CompanyLogoImagePath.Split(';').First().Split('/').Last();
                        company.LogoFileExtension = $".{fileExtension}";
                    }
                }


                // Save company
                await _unitOfWork.companyRepository.AddAsync(company);
                await _unitOfWork.SaveAsync(token);

                // Initialize employee tables if needed
                if (!string.IsNullOrEmpty(userId))
                {
                    await InitializeEmployeeTables(companyId, userId);
                }

                return Ok(new APIResponseDTO
                {
                    Success = true,
                    Message = "Company created successfully",
                    Data = new CompanyDTO
                    {
                        Id = company.Id,
                        ComId = company.Id.ToString(),
                        CompanyName = company.CompanyName,
                        comEmail = company.comEmail,
                        comPhone = company.comPhone,
                        IsInActive = company.IsInActive,
                        EmployeeSize = company.EmployeeSize,
                        CompanyType = company.CompanyType,
                        PrimaryAddress = company.PrimaryAddress,
                        CompanyLogoImagePath = company.LogoImagePath,
                        ComLogo = company.ComLogo
                    }
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, new APIResponseDTO
                {
                    Success = false,
                    Message = "An error occurred while creating the company",
                    Errors = new[] { ex.Message }
                });
            }
        }

        [HttpPost]
        [Route("UpdateCompany")]
        public async Task<ActionResult<ApiResponse>> UpdateCompany([FromBody] CompanyDTO companyDTO, CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest(new APIResponseDTO
                {
                    Success = false,
                    Message = "Company ID not found in claims"
                });
            }

            if (companyDTO is null)
            {
                return BadRequest(new APIResponseDTO
                {
                    Success = false,
                    Message = "Invalid request body"
                });
            }

            try
            {
                // Fetch company from repository
                var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);

                if (company == null)
                {
                    return NotFound(new APIResponseDTO
                    {
                        Success = false,
                        Message = "Company not found"
                    });
                }

                // Update company details
                company.CompanyName = companyDTO.CompanyName;
                company.comEmail = companyDTO.comEmail;
                company.comPhone = companyDTO.comPhone;
                company.IsInActive = companyDTO.IsInActive ?? false;
                company.EmployeeSize = companyDTO.EmployeeSize;
                company.CompanyType = companyDTO.CompanyType;
                company.PrimaryAddress = companyDTO.PrimaryAddress;
                company.comWeb = companyDTO.comWeb;

                // Handle logo if provided as base64 string
                if (!string.IsNullOrEmpty(companyDTO.CompanyLogoImagePath))
                {
                    string uploadedPath = _fileService.FileUploadProcessing(companyDTO.CompanyLogoImagePath,"", "Media/Photos");
                    company.LogoImagePath = uploadedPath;

                    // If you need to store the binary data as well
                    if (!string.IsNullOrEmpty(uploadedPath))
                    {
                        // Convert base64 to byte array for ComLogo
                        string base64 = companyDTO.CompanyLogoImagePath.Split(',').Last();
                        company.ComLogo = Convert.FromBase64String(base64);

                        // Set file extension
                        string fileExtension = companyDTO.CompanyLogoImagePath.Split(';').First().Split('/').Last();
                        company.LogoFileExtension = $".{fileExtension}";
                    }
                }

                // Save company
                await _unitOfWork.companyRepository.EditAsync( company);
                await _unitOfWork.SaveAsync(token);

                return Ok(new APIResponseDTO
                {
                    Success = true,
                    Message = "Company updated successfully",
                    Data = new CompanyDTO
                    {
                        Id = company.Id,
                        ComId = company.Id.ToString(),
                        CompanyName = company.CompanyName,
                        comEmail = company.comEmail,
                        comPhone = company.comPhone,
                        IsInActive = company.IsInActive,
                        EmployeeSize = company.EmployeeSize,
                        CompanyType = company.CompanyType,
                        PrimaryAddress = company.PrimaryAddress,
                        CompanyLogoImagePath = company.LogoImagePath,
                        ComLogo = company.ComLogo
                    }
                });
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, new APIResponseDTO
                {
                    Success = false,
                    Message = "An error occurred while updating the company",
                    Errors = new[] { ex.Message }
                });
            }
        }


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








        [HttpGet]
        [Route("GetCompanyDetails")]
        public async Task<IActionResult> GetCompanyDetails(CancellationToken token)
        {
            try
            {
                // Get company ID from claims
                var companyId =  User.GetCompanyId();
                var userId = User.GetUserId();

                if (string.IsNullOrEmpty(companyId))
                {
                    return BadRequest(new APIResponseDTO
                    {
                        Success = false,
                        Message = "Company ID not found in claims"
                    });
                }


                // Fetch company details from repository
                var company = await _unitOfWork.companyRepository.GetByIdAsync(companyId, token);

                if (company == null)
                {
                    return Ok(new APIResponseDTO
                    {
                        Success = false,
                        Message = "Company not found"
                    });
                }

                // Map company details to DTO
                var companyDTO = new CompanyDTO
                {
                    Id = company.Id,
                    ComId = company.Id.ToString(),
                    CompanyName = company.CompanyName,
                    comEmail = company.comEmail,
                    comPhone = company.comPhone,
                    IsInActive = company.IsInActive,
                    EmployeeSize = company.EmployeeSize,
                    CompanyType = company.CompanyType,
                    PrimaryAddress = company.PrimaryAddress,
                    comWeb = company.comWeb,
                    CompanyLogoImagePath = company.LogoImagePath,
                    ComLogo = company.ComLogo

                };

                return Ok(
                
                    companyDTO
                );
            }
            catch (Exception ex)
            {
                // Log the exception here
                return StatusCode(500, new APIResponseDTO
                {
                    Success = false,
                    Message = "An error occurred while retrieving company details",
                    Errors = new[] { ex.Message }
                });
            }
        }
    }
}