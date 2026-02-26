using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.DTO;
using Halda.Core.DTO.MobileDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Models;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Repositories;
using Halda.Utilities.FileUpload;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Halda.Application.APIControllers
{
   // [ChitraAuthorization]
    public class MEmployeeController : MApiBaseController
    {
        // image - employee controller UpdatePhoto, get image - homeController
        private readonly IUnitOfWork unitOfWork;
        private readonly IFileService _fileService;
        //private readonly IMediaUploader mediaUploader;

        public MEmployeeController(IUnitOfWork unitOfWork, IFileService fileService
            ///IMediaUploader mediaUploader
            )
        {
            this.unitOfWork = unitOfWork;
            _fileService = fileService;
            //this.mediaUploader = mediaUploader;
        }
        [HttpGet]
        public async Task<IActionResult> GetList(CancellationToken token)
        {
            var companyId = User.GetCompanyId();

            var UserId = User.GetUserId();

            await Task.CompletedTask;
            var emplist = await unitOfWork.employeeRepository.GetByConditionAsync(predicate: u => u.CompanyId == companyId && u.IsDelete == false, token);
            return Ok(emplist);
        }


        [HttpGet("GetProfileInfo")]
        public async Task<ActionResult<UserProfileModel>> GetProfileInfo(CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            var UserId = User.GetUserId();

            try
            {
                //var UserProfile = await unitOfWork.employeeRepository.Single(e => e.Id == "97a5ca17-5eba-470b-a8cf-0d3b1fde1710" && e.CompanyId == "d5ba21d9-e99c-46a5-8ab0-191039dc4e06");
                var UserProfile = await unitOfWork.employeeRepository.Single(e => e.EmpUserId == UserId && e.CompanyId == companyId);
                if (UserProfile is null)
                {
                    return BadRequest("Not found");
                }
                UserProfileModel userProfileModel = new UserProfileModel();

                userProfileModel.Id = UserProfile.Id;
                userProfileModel.ImageLink = UserProfile.PhotoPath;
                userProfileModel.FirstName = UserProfile.FirstName;
                userProfileModel.LastName = UserProfile.LastName;
                userProfileModel.EmailAddress = UserProfile.PrimaryEmail;
                userProfileModel.Phone = UserProfile.PrimaryMNo;
                userProfileModel.Location = UserProfile.Location;

                return Ok(userProfileModel);
            }
            catch (Exception e)
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpPost]
        [Route("SaveEmployee")]
        public async Task<ActionResult> SaveEmployee([FromBody] MEmployeeDto employeeDto, string? ComId, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = true, message = "Invalid model state", errors = ModelState });
            }

            try
            {
                var companyId = !string.IsNullOrEmpty(ComId) ? ComId : User.GetCompanyId();
                var userId = User.GetUserId();
                var employee = await unitOfWork.employeeRepository.GetByIdAsync(employeeDto.Id, token);
                var uploadedpath = employee?.PhotoPath ?? "";

                // Handle logo if provided as base64 string
                if (!string.IsNullOrEmpty(employeeDto.EmpPhoto))
                {
                    if (employee != null && !string.IsNullOrEmpty(employee.PhotoPath))
                    {
                        _fileService.DeleteFile(employee.PhotoPath);
                    }

                    uploadedpath = _fileService.FileUploadProcessing(employeeDto.EmpPhoto, "", "Media/Photos");
                }

                if (employee is null)
                {
                    employee = new Employee
                    {
                        FirstName = employeeDto.FirstName,
                        LastName = employeeDto.LastName,
                        DesignationId = employeeDto.DesignationId,
                        DepartmentId = employeeDto.DepartmentId,
                        PrimaryMNo = employeeDto.PrimaryMNo,
                        PrimaryEmail = employeeDto.PrimaryEmail,
                        DOB = employeeDto.DOB,
                        JoiningDate = employeeDto.JoiningDate,
                        Gender = employeeDto.Gender,
                        ShiftId = employeeDto.ShiftId,
                        CompanyId = companyId,
                        CreatedByUserId = userId,
                        EmpUserId = !string.IsNullOrEmpty(ComId) ? userId : null,
                        DateAdded = DateTime.UtcNow,
                        PhotoPath = uploadedpath,
                        IsActive = employeeDto.IsActive ?? true,
                        FingerId = employeeDto.FingerId,
                        EmployeeType = employeeDto.EmployeeType,
                        EmployeeCode = employeeDto.EmployeeCode
                    };
                    await unitOfWork.employeeRepository.AddAsync(employee);
                }
                else
                {
                    employee.Id = employeeDto.Id;
                    employee.FirstName = employeeDto.FirstName;
                    employee.LastName = employeeDto.LastName;
                    employee.DesignationId = employeeDto.DesignationId;
                    employee.DepartmentId = employeeDto.DepartmentId;
                    employee.PrimaryMNo = employeeDto.PrimaryMNo;
                    employee.PrimaryEmail = employeeDto.PrimaryEmail;
                    employee.DOB = employeeDto.DOB;
                    employee.JoiningDate = employeeDto.JoiningDate;
                    employee.Gender = employeeDto.Gender;
                    employee.ShiftId = employeeDto.ShiftId;
                    employee.CompanyId = companyId;
                    employee.CreatedByUserId = userId;
                    employee.PhotoPath = uploadedpath;
                    employee.IsActive = employeeDto.IsActive ?? true;
                    employee.FingerId = employeeDto.FingerId;
                    employee.DateUpdated = DateTime.UtcNow;
                    employee.EmployeeType = employeeDto.EmployeeType;
                    employee.EmployeeCode = employeeDto.EmployeeCode;

                    await unitOfWork.employeeRepository.EditAsync(employee);
                }

                await unitOfWork.SaveAsync(token);
                return Ok(new { error = false, message = "Saved successfully", employee });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = true, message = "An error occurred while saving the team member" });
            }
        }

        [HttpGet]
        [Route("DeleteEmployee")]
        public async Task<IActionResult> DeleteEmployee(string employeeId, CancellationToken token)
        {
            if (string.IsNullOrEmpty(employeeId))
            {
                return BadRequest(new { success = false, msg = "Employee ID is required" });
            }

            try
            {
                var existingEmployee = await unitOfWork.employeeRepository.Single(x => x.Id == employeeId);

                if (existingEmployee == null)
                {
                    return NotFound(new { success = false, msg = "Employee not found" });
                }

                if (existingEmployee.IsDelete)
                {
                    return Ok(new { success = true, msg = "Employee already deleted" });
                }

                existingEmployee.IsDelete = true;
                await unitOfWork.SaveAsync(token);

                return Ok(new { success = true, msg = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                // Log the exception (assuming a logger is available)
                // logger.LogError(ex, "Error deleting employee with ID {EmployeeId}", employeeId);

                return StatusCode(500, new { success = false, msg = "An error occurred while deleting the employee", error = ex.Message });
            }
        }






        [HttpPost]
        [Route("ChangeProfileInfo")]
        public async Task<ActionResult<UserProfileModel>> ChangeProfileInfo([FromBody] UserProfileModel userProfileModel, CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            var UserId = User.GetUserId();

            if (userProfileModel is null)
            {
                return BadRequest("Invalid Request Body");
            }

            try
            {
                var UserProfile = await unitOfWork.employeeRepository.Single(e => e.EmpUserId == UserId && e.CompanyId == companyId);
                var uploadedpath = UserProfile?.PhotoPath ?? "";

                // Handle logo if provided as base64 string
                if (!string.IsNullOrEmpty(userProfileModel.EmpPhoto))
                {
                    if (UserProfile != null && !string.IsNullOrEmpty(UserProfile.PhotoPath))
                    {
                        _fileService.DeleteFile(UserProfile.PhotoPath);
                    }

                    uploadedpath = _fileService.FileUploadProcessing(userProfileModel.EmpPhoto, "", "Media/Photos");
                }

                if (UserProfile is null)
                {
                    return NotFound("User profile not found");
                }

                if (!string.IsNullOrEmpty(userProfileModel.FirstName))
                {
                    UserProfile.FirstName = userProfileModel.FirstName;
                }
                if (!string.IsNullOrEmpty(userProfileModel.LastName))
                {
                    UserProfile.LastName = userProfileModel.LastName;
                }
                if (!string.IsNullOrEmpty(userProfileModel.EmailAddress))
                {
                    UserProfile.PrimaryEmail = userProfileModel.EmailAddress;
                }
                if (!string.IsNullOrEmpty(userProfileModel.Phone))
                {
                    UserProfile.PrimaryMNo = userProfileModel.Phone;
                }
                if (userProfileModel.ImageLink != null)
                {
                    UserProfile.PhotoPath = uploadedpath;
                }
                if (!string.IsNullOrEmpty(userProfileModel.Location))
                {
                    UserProfile.Location = userProfileModel.Location;
                }

                await unitOfWork.SaveAsync(token);
                //await chitra
                return Ok(new { Success = true, Message = "User profile updated successfully" });
            }
            catch (Exception e)
            {
                return StatusCode(500, "Internal Server Error");
            }
        }


        [HttpPost("ChangeProfileInfoTest")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<UserProfileModel>> UpdateUserInfo([FromForm] UserProfileModel userProfileModel, CancellationToken token)
        {
            var companyId = User.GetCompanyId();
            var UserId = User.GetUserId();

            if (userProfileModel is null)
            {
                return BadRequest("Invalid Request Body");
            }

            var UserProfile = await unitOfWork.employeeRepository.Single(e => e.EmpUserId == UserId && e.CompanyId == companyId);
            if (UserProfile is null)
            {
                return NotFound("User profile not found");
            }

            // Handle image upload
            //if (userProfileModel.Image != null && userProfileModel.Image.Length > 0)
            //{
            //    string filePath = Path.Combine("wwwroot/images", userProfileModel.Image.FileName);

            //    if (!Directory.Exists("wwwroot/images"))
            //    {
            //        Directory.CreateDirectory("wwwroot/images");
            //    }

            //    using (var stream = new FileStream(filePath, FileMode.Create))
            //    {
            //        await userProfileModel.Image.CopyToAsync(stream);
            //    }

            //    UserProfile.PhotoPath = filePath;
            //}



            //if (userProfileModel.Image != null)
            //{
            //    var photoPath = _fileService.FileUploadProcessing(userProfileModel.Image, "Media/Mobile/Protrait");
            //    UserProfile.PhotoPath = photoPath;
            //}
            // Update user profile fields
            if (!string.IsNullOrEmpty(userProfileModel.FirstName))
            {
                UserProfile.FirstName = userProfileModel.FirstName;
            }
            if (!string.IsNullOrEmpty(userProfileModel.LastName))
            {
                UserProfile.LastName = userProfileModel.LastName;
            }
            if (!string.IsNullOrEmpty(userProfileModel.EmailAddress))
            {
                UserProfile.PrimaryEmail = userProfileModel.EmailAddress;
            }
            if (!string.IsNullOrEmpty(userProfileModel.Phone))
            {
                UserProfile.PrimaryMNo = userProfileModel.Phone;
            }
            if (!string.IsNullOrEmpty(userProfileModel.ImageLink))
            {
                UserProfile.PhotoPath = userProfileModel.ImageLink;
            }
            if (!string.IsNullOrEmpty(userProfileModel.Location))
            {
                UserProfile.Location = userProfileModel.Location;
            }

            await unitOfWork.SaveAsync(token);

            return Ok(new { Success = true, Message = "User profile updated successfully" });
        }

        [HttpPost]
        [Route("ChangeEmployeeRole")]
        public async Task<ActionResult<UserProfileModel>> ChangeEmployeeRole([FromBody] List<string> memberId, bool? isAdmin = null, CancellationToken token = default)
        {
            var companyId = User.GetCompanyId();
            var UserId = User.GetUserId();

            if (memberId is null)
            {
                return BadRequest("Invalid request body");
            }

            try
            {
                if (isAdmin is not null)
                {
                    var adminMember = memberId.Take(1);
                    foreach (var member in adminMember)
                    {
                        var userProfile = await unitOfWork.teamMemberRepository.Single(e => e.EmployeeId == member && e.CompanyId == companyId);

                        if (userProfile is null)
                        {
                            return NotFound("User profile not found");
                        }
                        userProfile.IsTeamHead = isAdmin;
                    }
                }

                await unitOfWork.SaveAsync(token);

                return Ok(new { Success = true, Message = "User profile updated successfully" });
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        //[HttpPost]
        //[Route("AddShiftOrTeamMembers")]
        //public async Task<ActionResult> AddShiftOrTeamMembers(string shiftID = null, [FromBody] List<string> membersId = null)
        //{
        //    var companyId =  User.GetCompanyId();
        //    var CreatedByUserId = User.GetUserId();

        //    if(companyId is null || CreatedByUserId is null)
        //    {
        //        return Unauthorized();
        //    }
        //    if(membersId is null)
        //    {
        //        return BadRequest("Invalid request body");
        //    }

        //    try
        //    {
        //        if(shiftID is null)
        //        {
        //            var team = await unitOfWork.teamMemberRepository.Single(t => t.Id == CreatedByUserId)
        //        }
        //    }
        //}


        // Comment for git change


        [HttpGet("GetTeamMember")]
        public async Task<IActionResult> GetPagedEmployees(string? serachTerm, string? department, CancellationToken token, [FromQuery] int pageNo = 1, [FromQuery] int pageSize = 20)
        {
            var companyId = User.GetCompanyId();
            var UserId = User.GetUserId();

            try
            {
                var UserProfile = await unitOfWork.employeeRepository.Single(e => e.EmpUserId == UserId && e.CompanyId == companyId);
                if (UserProfile is null)
                {
                    return BadRequest("Not found");
                }

                //var employees = await unitOfWork.employeeRepository.GetPagedEmployeesAsync(pageNo, pageSize);
                var employees = await unitOfWork.employeeRepository.GetMEmployeeListAsync(serachTerm, department, companyId!, token, pageNo, pageSize);
                var totalRecordCount = unitOfWork.employeeRepository.GetAll().Count();
                var response = new PagedResponse<EmpListResponseDTO>
                {
                    PageInfo = new PageInfo
                    {
                        PageNo = pageNo,
                        PageSize = pageSize,
                        PageCount = (int)Math.Ceiling(totalRecordCount / (double)pageSize),
                        TotalRecordCount = totalRecordCount
                    },
                    MemberList = employees
                };
                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

        // .....

        //[HttpPost]
        //[Route("SaveEmployee")]
        //public async Task<ActionResult> SaveEmployee([FromBody] MEmployeeDto employeeDto, CancellationToken token)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(new { error = true, message = "Invalid model state", errors = ModelState });
        //    }

        //    try
        //    {
        //        var companyId = User.GetCompanyId();
        //        var userId = User.GetUserId();
        //        var employee = await unitOfWork.employeeRepository.GetByIdAsync(employeeDto.Id, token);
        //        var uploadedpath = "";
        //        // Handle logo if provided as base64 string
        //        if (!string.IsNullOrEmpty(employeeDto.EmpPhoto))
        //        {
        //            uploadedpath = _fileService.FileUploadProcessing(employeeDto.EmpPhoto, "", "Media/Photos");

        //        }
        //        if (employee is null)
        //        {
        //            employee = new Employee
        //            {
        //                FirstName = employeeDto.FirstName,
        //                LastName = employeeDto.LastName,
        //                DesignationId = employeeDto.DesignationId,
        //                DepartmentId = employeeDto.DepartmentId,
        //                PrimaryMNo = employeeDto.PrimaryMNo,
        //                PrimaryEmail = employeeDto.PrimaryEmail,
        //                DOB = employeeDto.DOB,
        //                JoiningDate = employeeDto.JoiningDate,
        //                Gender = employeeDto.Gender,
        //                ShiftId = employeeDto.ShiftId,
        //                CompanyId = companyId,
        //                CreatedByUserId = userId,
        //                DateAdded = DateTime.UtcNow,
        //                PhotoPath = uploadedpath,
        //            };
        //            await unitOfWork.employeeRepository.AddAsync(employee);

        //        }
        //        else
        //        {

        //            employee.Id = employeeDto.Id;
        //            employee.FirstName = employeeDto.FirstName;
        //            employee.LastName = employeeDto.LastName;
        //            employee.DesignationId = employeeDto.DesignationId;
        //            employee.DepartmentId = employeeDto.DepartmentId;
        //            employee.PrimaryMNo = employeeDto.PrimaryMNo;
        //            employee.PrimaryEmail = employeeDto.PrimaryEmail;
        //            employee.DOB = employeeDto.DOB;
        //            employee.JoiningDate = employeeDto.JoiningDate;
        //            employee.Gender = employeeDto.Gender;
        //            employee.ShiftId = employeeDto.ShiftId;
        //            employee.CompanyId = companyId;
        //            employee.CreatedByUserId = userId;
        //            employee.PhotoPath = uploadedpath;
        //            employee.DateUpdated = DateTime.UtcNow;

        //            await unitOfWork.employeeRepository.EditAsync(employee);
        //        }

        //        await unitOfWork.Save(token);
        //        return Ok(new { error = false, message = "Saved successfully", employee });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { error = true, message = "An error occurred while saving the team member" });
        //    }
        //}


        [HttpGet("GetVariableByCom")]
        public async Task<IActionResult> GetVariableByCom(string type, string? comId, string? searchTerm, CancellationToken token)
        {
            try
            {
                var companyId = comId != null ? comId : User.GetCompanyId();
                //var companyId = User.GetCompanyId(); // Get the company ID from the authenticated user
                var variableData = await unitOfWork.variableRepository.GetAllVariableDataByCom(type, searchTerm, companyId, token);

                return Ok(variableData);
            }
            catch (Exception)
            {
                // Consider logging the exception before throwing
                throw;
            }
        }


    }


}
