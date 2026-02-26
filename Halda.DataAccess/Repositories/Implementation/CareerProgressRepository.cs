using Halda.Core.DTO.LearningAdmin;
using Halda.Core.Enums;
using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
namespace Halda.DataAccess.Repositories.Implementation
{
    public class CareerProgressRepository : BaseRepository<CareerProgress, string>, ICareerProgressRepository
    {
        public CareerProgressRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        // Method to get CareerProgress by EmployeeId and CareerPathId
        public async Task<CareerProgress> GetCareerProgressAsync(string employeeId, string careerPathId)
        {
            return await _dbContext.CareerProgress
                .FirstOrDefaultAsync(cp => cp.EmployeeId == employeeId && cp.CareerPathId == careerPathId && cp.IsDelete == false);
        }

        // Method to update the Status
        public async Task<bool> UpdateCareerProgressStatusAsync(string employeeId, string careerPathId, string status)
        {
            var careerProgress = await GetCareerProgressAsync(employeeId, careerPathId);

            if (careerProgress == null)
                return false;

            careerProgress.Status = status;
            _dbContext.CareerProgress.Update(careerProgress);

            return true;
        }


        public async Task<CareerProgress> GetCareerProgressByEmployeeAndCareerPathAsync(string employeeId, string careerPathId)
        {
            // Query the CareerProgress table based on EmployeeId and CareerPathId
            var careerProgress = await _dbContext.CareerProgress
                .FirstOrDefaultAsync(cp => cp.EmployeeId == employeeId && cp.CareerPathId == careerPathId && cp.IsDelete == false);

            // If no CareerProgress is found, throw an exception or return null
            if (careerProgress == null)
            {
                throw new Exception("Career Progress not found for the given Employee and CareerPath.");
            }

            return careerProgress;
        }

        public async Task<CareerProgress> GetByEmployeeAndCareerPathAsync(string employeeId, string careerPathId)
        {
            return await _dbContext.CareerProgress.FirstOrDefaultAsync(cp => cp.EmployeeId == employeeId && cp.CareerPathId == careerPathId && cp.IsDelete == false);
        }

        public async Task UpdateAsync(CareerProgress careerProgress)
        {
            _dbContext.CareerProgress.Update(careerProgress);
            await _dbContext.SaveChangesAsync();
        }

        public class CareerPathStatus
        {
            public string careerPathId { get; set; }
            public string status { get; set; }
        }

        public async Task<CareerPathApprovalDetails> GetEmployeeCareerPathDetailsForApprovalAsync(string id, CancellationToken cancellation)
        {
            string careerprogressid = id.Substring(0, 18);
            string pathid = id.Substring(18, 18);
            var careerprogress = await _dbContext.CareerProgress
                .Where(cp => cp.Id.Substring(0, 18).Contains(careerprogressid) && cp.Status.Contains(pathid) && cp.IsDelete == false)
                .FirstOrDefaultAsync();

            if (careerprogress == null)
            {
                throw new Exception("Career Progress not found.");
            }

            var careerPaths = JsonConvert.DeserializeObject<List<CareerPathStatus>>(careerprogress.Status);

            // Find the first item where careerPathId contains "abc"
            var filteredPathId = careerPaths?
            .Where(path => path.careerPathId.Contains(pathid))
            .Select(path => path.careerPathId) // Select only the careerPathId
            .FirstOrDefault();

            var filteredPath = _dbContext.Paths
            .FirstOrDefault(path => path.Id == filteredPathId);

            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e => e.Id == careerprogress.EmployeeId && !e.IsDelete);

            var designation = employee != null
                ? await _dbContext.Designations
                    .Where(d => d.Id == employee.DesignationId && !d.IsDelete)
                    .Select(d => d.DesigName)
                    .FirstOrDefaultAsync()
                : null;

            return new CareerPathApprovalDetails
            {
                CareerProgress = careerprogress,
                Path = filteredPath,
                Employee = employee,
                Designation = designation

            };


        }


        public async Task<bool> CareerpathProcessApprovalDataAsync(string employeeId, string careerPathId)
        {
            var careerprogress = await _dbContext.CareerProgress
                .FirstOrDefaultAsync(cp => cp.EmployeeId == employeeId && cp.CareerPathId == careerPathId && cp.IsDelete == false);

            if (careerprogress == null || string.IsNullOrEmpty(careerprogress.Status))
                return false; // Handle case where no matching record exists

            List<CareerPathStatus> careerPaths = null;
            try
            {
                careerPaths = JsonConvert.DeserializeObject<List<CareerPathStatus>>(careerprogress.Status);
            }
            catch (Exception ex)
            {

                return false;
            }
            if (careerPaths == null) return false;

            var pendingPathIds = careerPaths
                .Where(path => path.status == "Pending for Approval")
                .Select(path => path.careerPathId)
                .ToList();

            if (pendingPathIds == null || !pendingPathIds.Any())
                return false; // If no pending approvals, return false

            string careerprogressid = careerprogress.Id.Length >= 18 ? careerprogress.Id.Substring(0, 18) : careerprogress.Id;

            foreach (var pathid in pendingPathIds)
            {
                if (pathid.Length < 18) continue; // Ensure pathid is long enough

                var id = pathid.Substring(18, 18);
                var tvid = careerprogressid + id;

                var approvals = await _dbContext.approvalDatas
                    .Where(a => a.tblvalueid == tvid && !a.IsDelete)
                    .ToListAsync();

                if (!approvals.Any())
                    continue;

                if (approvals.All(a => a.Status == Status.Completed || a.Status == Status.Rejected))
                {
                    if (approvals.All(a => a.Status == Status.Completed))
                    {
                        careerPaths
                            .Where(path => path.careerPathId == pathid)
                            .ToList()
                            .ForEach(path => path.status = "Done");
                        approvals.ForEach(a => a.IsDelete = true);
                    }
                    else
                    {
                        careerPaths
                            .Where(path => path.careerPathId == pathid)
                            .ToList()
                            .ForEach(path => path.status = "Not Approved");
                        approvals.ForEach(a => a.IsDelete = true);
                    }



                }
                else if (!approvals.Any(a => a.Status == Status.Pending))
                {
                    careerPaths
                            .Where(path => path.careerPathId == pathid)
                            .ToList()
                            .ForEach(path => path.status = "Not Approved");
                    approvals.ForEach(a => a.IsDelete = true);
                }
                careerprogress.Status = JsonConvert.SerializeObject(careerPaths); // Update status

                await _dbContext.SaveChangesAsync();
            }

            return true; // Successfully processed approvals
        }


        public async Task<PathEmployeeId> GetPathEmployeeId(string id)
        {
            string careerprogressid = id.Substring(0, 18);
            string pathid = id.Substring(18, 18);
            var careerprogress = await _dbContext.CareerProgress
                .Where(cp => cp.Id.Substring(0, 18).Contains(careerprogressid) && cp.Status.Contains(pathid) && cp.IsDelete == false)
                .FirstOrDefaultAsync();
            if (careerprogress != null)
            {
                var careerPaths = JsonConvert.DeserializeObject<List<CareerPathStatus>>(careerprogress.Status);
                var filteredPathId = careerPaths?
                .Where(path => path.careerPathId.Contains(pathid))
                .Select(path => path.careerPathId)
                .FirstOrDefault();
                return new PathEmployeeId
                {
                    EmployeeId = careerprogress.EmployeeId,
                    PathId = filteredPathId
                };


            }
            else
            {
                return null;
            }
        }

        public async Task<bool> DefaultCareerpathProcessApprovalDataAsync(string employeeId, string careerPathId, string pathid)
        {

            var careerprogress = await _dbContext.CareerProgress
                .FirstOrDefaultAsync(cp => cp.EmployeeId == employeeId && cp.CareerPathId == careerPathId && cp.IsDelete == false);

            if (careerprogress == null || string.IsNullOrEmpty(careerprogress.Status))
                return false; // Handle case where no matching record exists

            List<CareerPathStatus> careerPaths = null;
            try
            {
                careerPaths = JsonConvert.DeserializeObject<List<CareerPathStatus>>(careerprogress.Status);
            }
            catch (Exception ex)
            {

                return false;
            }
            if (careerPaths == null) return false;



            var pendingPathIds = careerPaths
                .Where(path => path.careerPathId == pathid).FirstOrDefault();

            if (pendingPathIds == null)
                return false; // If no pending approvals, return false

            careerPaths
             .Where(path => path.careerPathId == pathid)
              .ToList().ForEach(path => path.status = "Done");

            careerprogress.Status = JsonConvert.SerializeObject(careerPaths); // Update status

            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
