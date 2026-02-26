using Halda.Core.DTO.Learning;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class CareerPathRepository : BaseRepository<CareerPath, string>, ICareerPathRepository
    {
        public CareerPathRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<CareerPathDto>> GetCareerPathsByCompanyIdAsync(string companyId)
        {
            return await _dbContext.CareerPath
                .Where(cp => cp.Designation != null && cp.Designation.CompanyId == companyId && cp.IsDelete == false) // Ensure Designation is not null
                .Select(cp => new CareerPathDto
                {
                    Id = cp.Id,
                    DesignationId = cp.DesignationId,
                    EstimatedTime = cp.EstimatedTime,
                    Designation = new Designation
                    {
                        Id = cp.Designation.Id,
                        DesigName = cp.Designation.DesigName,
                        DepartmentId = cp.Designation.DepartmentId,
                        CompanyId = cp.Designation.CompanyId
                    },
                    Modules = cp.Modules.Select(m => new PathDto
                    {
                        Id = m.Id,
                        CareerPathId = m.CareerPathId,
                        PathName = m.PathName,
                        Time=m.DateAdded
                    }).ToList()
                })
                .ToListAsync();
        }


        public async Task<List<CareerPathDto>> GetCareerPathsByCompanyIdAndDesignationIdAsync(string companyId, string designationId)
        {
            // Fetch the career paths based on companyId and designationId
            var careerPaths = await _dbContext.CareerPath
                .Where(cp => cp.CompanyId == companyId && cp.DesignationId == designationId && cp.IsDelete == false )
                .Include(cp => cp.Modules) // Ensure modules are included
                .ToListAsync();

            // Map to CareerPathDto
            var careerPathDtos = careerPaths.Select(cp => new CareerPathDto
            {
                Id = cp.Id,
                DesignationId = cp.DesignationId,
                EstimatedTime = cp.EstimatedTime,
                Designation = cp.Designation, // Assuming Designation is an object you want to include
                Modules = cp.Modules.Select(m => new PathDto
                {
                    Id = m.Id,
                    CareerPathId = m.CareerPathId,
                    PathName = m.PathName
                }).ToList() // Map the modules to PathDto
            }).ToList();

            return careerPathDtos;
        }




        public async Task<CareerPath> UpdateAsync(CareerPath careerPath)
        {
            // Find the entity by its id
            var existingCareerPath = await _dbContext.CareerPath
                                                    .FirstOrDefaultAsync(cp => cp.Id == careerPath.Id && cp.IsDelete==false);
            if (existingCareerPath == null)
                return null;

            existingCareerPath.DesignationId = careerPath.DesignationId;
            existingCareerPath.Title = careerPath.Title;
            existingCareerPath.EstimatedTime = careerPath.EstimatedTime;
            existingCareerPath.CompanyId = careerPath.CompanyId;
            existingCareerPath.CreatedByUserId = careerPath.CreatedByUserId;


            _dbContext.CareerPath.Update(existingCareerPath);
            return existingCareerPath;
        }



        public async Task<bool> DeleteCareerPathAsync(string careerPathId)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // Find the career path
                var careerPath = await _dbContext.CareerPath.FindAsync(careerPathId);
                if (careerPath == null)
                    return false;


                // Step 1: Get related Paths
                var paths = await _dbContext.Paths
                    .Where(p => p.CareerPathId == careerPathId && p.IsDelete == false)
                    .ToListAsync();

                // Step 2: Get related CareerProgress entries
                var careerProgressEntries = await _dbContext.CareerProgress
                    .Where(cp => cp.CareerPathId == careerPathId && cp.IsDelete == false)
                    .ToListAsync();

                // Step 3: Delete related entities
                _dbContext.Paths.RemoveRange(paths);
                _dbContext.CareerProgress.RemoveRange(careerProgressEntries);

                // Step 4: Delete the CareerPath
                _dbContext.CareerPath.Remove(careerPath);

                // Save changes and commit transaction
                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<IEnumerable<CareerProgress>> GetCareerProgressByEmployeeIdAsync(string employeeId, string title)
        {
            var careerProgressList = await _dbContext.CareerProgress
                .Include(cp => cp.Employee) // Include Employee details
                .Include(cp => cp.CareerPath) // Include CareerPath
                    .ThenInclude(cp => cp.Modules) // Include related Paths of the CareerPath
                .Where(cp => cp.EmployeeId == employeeId && cp.CareerPath != null && cp.CareerPath.Title == title && cp.IsDelete==false)
                .ToListAsync();

            return careerProgressList;
        }

        public async Task AssignCareerPathToEmployeesAsync(string companyId, string userId, string careerPathId)
        {
            // Retrieve the CareerPath by Id, including related Paths (Modules)
            var careerPath = await _dbContext.CareerPath
                .Include(cp => cp.Modules)  // Include associated Paths (Modules)
                .FirstOrDefaultAsync(cp => cp.Id == careerPathId && cp.IsDelete == false);

            if (careerPath == null)
                throw new ArgumentException("Invalid CareerPathId. Career path not found.");

            // Retrieve employees with matching CompanyId and designation matching the career path title
            var employees = await _dbContext.Employees
                .Include(e => e.Designation)
                .Where(e => e.CompanyId == companyId
                            && e.Designation != null
                            && e.Designation.Id == careerPath.DesignationId && e.IsDelete==false )
                .ToListAsync();

            var careerProgressEntries = new List<CareerProgress>();
            var employeeCareerPathEntries = new List<EmployeeCareerpath>();

            foreach (var employee in employees)
            {
                // Create a CareerProgress entry
                var careerProgress = new CareerProgress
                {
                    EmployeeId = employee.Id,
                    CareerPathId = careerPathId,
                    Status = "0",
                    CompanyId = companyId,
                    CreatedByUserId = userId
                };
                careerProgressEntries.Add(careerProgress);

                // Iterate over the Paths associated with the CareerPath and assign them to the employee
                foreach (var path in careerPath.Modules)
                {
                    // Create an EmployeeCareerpath entry for each Path in the CareerPath
                    var employeeCareerPath = new EmployeeCareerpath
                    {
                        EmployeeId = employee.Id,
                        PathId = path.Id,  // Use PathId from the Paths collection
                        Status = "Not Done",
                        CreatedByUserId = userId,
                        CompanyId = companyId,
                    };
                    employeeCareerPathEntries.Add(employeeCareerPath);
                }
            }

            // Add and save CareerProgress entries in bulk
            if (careerProgressEntries.Any())
            {
                await _dbContext.CareerProgress.AddRangeAsync(careerProgressEntries);
            }

            // Add and save EmployeeCareerpath entries in bulk
            if (employeeCareerPathEntries.Any())
            {
                // await _dbContext.EmployeeCareerpath.AddRangeAsync(employeeCareerPathEntries);
            }

            // Save changes to the database
            await _dbContext.SaveChangesAsync();
        }

        //33234b54-2383-495f-a9b2-bf14a15ead48
        //33234b54-2383-495f-a9b2-bf14a15ead49
        public async Task<string> GetCareerPathIdByDesignationIdAsync(string desigId)
        {
            
            // Fetch the CareerPath where the DesignationId matches the given desigId
            var careerPath = await _dbContext.CareerPath
                .FirstOrDefaultAsync(cp => cp.DesignationId == desigId && cp.IsDelete == false);

            // If the CareerPath is not found, throw an exception or return a message
            if (careerPath == null)
            {
                throw new Exception("CareerPath not found for the given Designation ID.");
            }

            // Return the CareerPath Id
            return careerPath.Id;
        }


        public async Task<IEnumerable<Paths>> GetCareerPathModulesAsync(string careerPathId)
        {
            return await _dbContext.Paths
                .Where(p => p.CareerPathId == careerPathId && p.IsDelete == false )
                .ToListAsync();
        }

        public async Task<CareerPath> GetFirstOrDefaultAsync(Expression<Func<CareerPath, bool>> predicate)
        {
            return await _dbContext.Set<CareerPath>().FirstOrDefaultAsync(predicate);
        }
    }
}
