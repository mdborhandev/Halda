using Halda.Application.AuthorizationAttribute;
using Halda.Application.Handler;
using Halda.Core.Const;
using Halda.Core.Models.Learning;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Halda.Application.Controllers
{
   // [ChitraAuthorization]
    public class CareerPathController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        public CareerPathController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : base(unitOfWork, httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult CreateCareerPath()
        {
            return View();
        }
        public class PositionModel
        {
            public string position { get; set; }
            public string est_time { get; set; }
            public string designation { get; set; }  // Added designation field
        }

        [HttpPost]
        public async Task<IActionResult> SavePositions([FromBody] List<PositionModel> positions, CancellationToken token)
        {
            try
            {
                var careerPaths = new List<CareerPath>();

                // Process each position
                foreach (var position in positions)
                {


                    // Optionally associate the Designation with the DesignationId if needed
                    var designations = await _unitOfWork.designationRepository.GetAllAsync(token);
                    var designation = designations.FirstOrDefault(d => d.DesigName.Equals(position.designation, StringComparison.OrdinalIgnoreCase));

                    var careerPath = new CareerPath
                    {
                        Title = position.position, // Set Title
                        DesignationId = designation.Id, // Set DesignationId
                                                        //EstimatedTime = DateOnly.Parse(position.est_time) // Parse the estimated time (assuming it's a valid date string)

                    };// Corrected the await
                    //if (designation != null)
                    //{
                    //    careerPath.Designation = designation;  // Set the related Designation entity
                    //}
                    //else
                    //{

                    //}
                    careerPaths.Add(careerPath);
                }

                // Save the career paths to the database (using a loop to add each careerPath individually)
                foreach (var careerPath in careerPaths)
                {
                    await _unitOfWork.careerPathRepository.AddAsync(careerPath);  // Add each career path
                }

                // Process the data (e.g., save it to the database)
                await _unitOfWork.SaveAsync(token);  // Ensure changes are committed

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Handle error
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetDesignation(string designationId, CancellationToken cancellationToken)
        {
            var designation = await _unitOfWork.designationRepository.GetByIdAsync(designationId, cancellationToken);
            if (designation == null)
            {
                return NotFound();
            }

            return Json(new { Designation = designation.DesigName });
        }


        [HttpGet]
        [Route("api/handover-template/create")]
        public async Task<ActionResult> FetchDesignations(CancellationToken token)
        {
            // Retrieve companyId from user claims
            var companyId =  User.GetCompanyId();;

            // Fetch designations from the repository
            var designations = await _unitOfWork.designationRepository.GetAllDesignation(null, null, companyId, null, token);

            // Return designations as JSON
            return Json(designations);
        }

        ////From Here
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

        //[HttpPost]
        //public async Task<IActionResult> AddCareerPath(string designationId, string title, List<string> paths, CancellationToken cancellationToken)
        //{


        //    try
        //    {
        //        if (string.IsNullOrEmpty(designationId) || string.IsNullOrEmpty(title))
        //            return BadRequest(new { message = "DesignationId and Title are required." });

        //        var comid =  User.GetCompanyId();;
        //        var userid = User.GetUserId();

        //        if (string.IsNullOrEmpty(comid) || string.IsNullOrEmpty(userid))
        //            return BadRequest(new { message = "User authentication information is missing." });

        //        var careerPath = new CareerPath
        //        {
        //            DesignationId = designationId,
        //            Title = title,
        //            EstimatedTime = DateTime.UtcNow,
        //            CompanyId = comid,
        //            CreatedByUserId = userid
        //        };

        //        await _unitOfWork.careerPathRepository.AddAsync(careerPath);

        //        foreach (string path in paths)
        //        {
        //            if (string.IsNullOrEmpty(path))
        //                continue;

        //            var p = new Paths
        //            {
        //                CareerPathId = careerPath.Id,
        //                PathName = path,
        //                CompanyId = comid,
        //                CreatedByUserId = userid
        //            };
        //            await _unitOfWork.pathsRepository.AddAsync(p);
        //        }

        //        await _unitOfWork.Save(cancellationToken);
        //        return Ok(new { message = "CareerPath added successfully" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
        //    }
        //}







        [HttpPost]
        public async Task<IActionResult> AddCareerPath(string designationId, string title, string estTime, List<string> paths, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(designationId) || string.IsNullOrEmpty(title))
                    return BadRequest(new { message = "DesignationId and Title are required." });

                var comid =  User.GetCompanyId();;
                var userid = User.GetUserId();

                if (string.IsNullOrEmpty(comid) || string.IsNullOrEmpty(userid))
                    return BadRequest(new { message = "User authentication information is missing." });

                // Check if the CareerPath already exists by designationId and companyId
                var existingCareerPath = await _unitOfWork.careerPathRepository
                    .GetFirstOrDefaultAsync(cp => cp.DesignationId == designationId && cp.CompanyId == comid);

                if (existingCareerPath != null)
                {
                    return Ok(new { message = "CareerPath already exists." });
                }

                var careerPath = new CareerPath
                {
                    DesignationId = designationId,
                    Title = title,
                    EstimatedTime = estTime,
                    CompanyId = comid,
                    CreatedByUserId = userid
                };

                await _unitOfWork.careerPathRepository.AddAsync(careerPath);

                foreach (string path in paths)
                {
                    if (string.IsNullOrEmpty(path))
                        continue;

                    var p = new Paths
                    {
                        CareerPathId = careerPath.Id,
                        PathName = path,
                        CompanyId = comid,
                        CreatedByUserId = userid
                    };
                    await _unitOfWork.pathsRepository.AddAsync(p);
                    await _unitOfWork.SaveAsync(cancellationToken);
                }

                
                await _unitOfWork.careerPathRepository.AssignCareerPathToEmployeesAsync(comid, userid, careerPath.Id);
                await _unitOfWork.SaveAsync(cancellationToken);

                return Ok(new { message = "CareerPath added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }



        public class CareerPathUpdateDto
        {
            public string Id { get; set; }
            public string DesignationId { get; set; }
            public string estimatedTime { get; set; }
            public string Title { get; set; }
            public List<string> Paths { get; set; }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCareerPath([FromBody] CareerPathUpdateDto data, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(data.Id) || string.IsNullOrEmpty(data.DesignationId) || string.IsNullOrEmpty(data.Title))
                    return BadRequest(new { message = "Id, DesignationId, and Title are required." });

                var comid =  User.GetCompanyId();;
                var userid = User.GetUserId();

                if (string.IsNullOrEmpty(comid) || string.IsNullOrEmpty(userid))
                    return BadRequest(new { message = "User authentication information is missing." });

                // Fetch the existing CareerPath
                var careerPath = _unitOfWork.careerPathRepository.GetById(data.Id);
                if (careerPath == null)
                    return NotFound(new { message = "CareerPath not found." });

                // Update CareerPath fields
                careerPath.DesignationId = data.DesignationId;
                careerPath.EstimatedTime = data.estimatedTime;
                careerPath.Title = data.Title;


                await _unitOfWork.careerPathRepository.UpdateAsync(careerPath);

                // Manage associated Paths using the CareerPathId
                var existingPaths = await _unitOfWork.pathsRepository.GetByPathsIdAsync(data.Id);

                // Remove paths that are no longer in the updated list
                var pathsToRemove = existingPaths.Where(ep => !data.Paths.Contains(ep.PathName)).ToList();
                foreach (var path in pathsToRemove)
                {
                    await _unitOfWork.pathsRepository.RemoveAsync(path.Id);
                }

                // Add new paths
                var pathsToAdd = data.Paths.Where(p => !existingPaths.Any(ep => ep.PathName == p)).ToList();
                foreach (string path in pathsToAdd)
                {
                    if (string.IsNullOrEmpty(path))
                        continue;

                    var newPath = new Paths
                    {
                        CareerPathId = careerPath.Id,
                        PathName = path,
                        CompanyId = comid,
                        CreatedByUserId = userid
                    };
                    await _unitOfWork.pathsRepository.AddAsync(newPath);
                }

                await _unitOfWork.SaveAsync(cancellationToken);
                return Ok(new { message = "CareerPath updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }





        [HttpGet]
        public async Task<IActionResult> GetCareerPaths()
        {
            var companyId =  User.GetCompanyId();;
            if (string.IsNullOrEmpty(companyId))
                return BadRequest(new { message = "CompanyId is required." });

            try
            {
                var careerPaths = await _unitOfWork.careerPathRepository.GetCareerPathsByCompanyIdAsync(companyId);

                //if (careerPaths == null || !careerPaths.Any())
                //return NotFound(new { message = "No CareerPaths found for the provided CompanyId." });

                return Ok(careerPaths);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetCareerPathsbyDesignation(string designationId)
        {
            var companyId =  User.GetCompanyId();;
            if (string.IsNullOrEmpty(companyId))
                return BadRequest(new { message = "CompanyId is required." });

            try
            {
                var careerPaths = await _unitOfWork.careerPathRepository.GetCareerPathsByCompanyIdAndDesignationIdAsync(companyId, designationId);

                if (careerPaths == null || !careerPaths.Any())
                    return NotFound(new { message = "No CareerPaths found for the provided CompanyId and DesignationId." });

                return Ok(careerPaths);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> RemoveCareerPath(string id, CancellationToken token)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest(new { message = "CareerPath ID is required." });

            try
            {
                var careerPath = _unitOfWork.careerPathRepository.GetById(id);
                if (careerPath == null)
                    return NotFound(new { message = "CareerPath not found." });

                await _unitOfWork.careerPathRepository.DeleteCareerPathAsync(id);
                await _unitOfWork.SaveAsync(token);

                return Ok(new { message = "CareerPath removed successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }



        //Add path
        public IActionResult CreatePath()
        {
            return View();
        }




        [HttpGet]
        public async Task<IActionResult> GetDepartmentsByCompanyId()
        {
            var companyId =  User.GetCompanyId();;

            if (string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Company ID cannot be null or empty.");
            }

            var departments = await _unitOfWork.departmentRepository.GetDepartmentsByCompanyIdAsync(companyId);

            if (departments == null || departments.Count == 0)
            {
                return NotFound("No departments found for the provided company ID.");
            }

            return Json(departments);   // You can return this as a view or as JSON if it's an API.
        }


        [HttpGet]
        public async Task<IActionResult> GetDesignationsByDepartmentAndCompany(string deptId)

        {
            var companyId =  User.GetCompanyId();;
            if (string.IsNullOrEmpty(deptId) || string.IsNullOrEmpty(companyId))
            {
                return BadRequest("Department ID and Company ID are required.");
            }

            var designations = await _unitOfWork.designationRepository.GetDesignationsByDepartmentAndCompanyAsync(deptId, companyId);

            if (designations == null || designations.Count == 0)
            {
                return NotFound("No designations found for the provided department and company.");
            }

            return Json(designations);  // Or return Json(designations) for API response
        }


        [HttpPost]
        public async Task<IActionResult> UpdateDesignationSerial([FromBody] Dictionary<string, string> serialDictionary)
        {
            if (serialDictionary == null || serialDictionary.Count == 0)
            {
                return BadRequest("No serial data provided.");
            }

            // Call the service to update the serials
            try
            {
                await _unitOfWork.designationRepository.UpdateDesignationsSerialAsync(serialDictionary);
                return Ok(new { message = "Designations updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating designations.", error = ex.Message });
            }
        }

    }
}
