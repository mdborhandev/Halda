using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmployeeTrainingRepository : BaseRepository<EmployeeTraining, string>, IEmplopyeeTrainingRepository
    {
        public EmployeeTrainingRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<(int EnrolledCount, int OngoingCount, int CompletedCount)> GetTrainingStatusCountsAsync(string employeeId)
        {
            // Query the EmployeeCourse table to get counts for each status
            var counts = await _dbContext.Set<EmployeeTraining>()
                .Where(ec => ec.EmployeeId == employeeId)
                .GroupBy(ec => ec.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            // Set the counts for each status
            int enrolledCount = counts.FirstOrDefault(c => c.Status == "Enrolled")?.Count ?? 0;
            int ongoingCount = counts.FirstOrDefault(c => c.Status == "Ongoing")?.Count ?? 0;
            int completedCount = counts.FirstOrDefault(c => c.Status == "Completed")?.Count ?? 0;

            return (enrolledCount, ongoingCount, completedCount);
        }
        public async Task AddRangeAsync(IEnumerable<EmployeeTraining> entities, CancellationToken cancellationToken)
        {
            await _dbContext.Set<EmployeeTraining>().AddRangeAsync(entities, cancellationToken);
        }
        public IQueryable<EmployeeTraining> Query()
        {
            return _dbContext.Set<EmployeeTraining>().AsQueryable();
        }
        public void Update(EmployeeTraining entity)
        {
            _dbContext.Set<EmployeeTraining>().Update(entity);
        }



        public void RemoveRange(IEnumerable<EmployeeTraining> entities)
        {
            _dbContext.Set<EmployeeTraining>().RemoveRange(entities);
        }

        public async Task<int> CountByStatusAsync(IEnumerable<string> trainingIds, string status)
        {
            return await _dbContext.Set<EmployeeTraining>()
                .Where(et => trainingIds.Contains(et.TrainingId)
                             && et.Status == status
                             && !et.IsDelete) // Only include records that are not deleted
                .Select(et => et.TrainingId)
                .Distinct()
                .CountAsync();
        }

        public async Task<int> GetCompletedTrainingHoursByEmployeeAsync(string employeeId)
        {


            // Step 1: Get all unique TrainingId values for the given employeeId
            var trainingIds = await _dbContext.EmployeeTraining
                .Where(et => et.EmployeeId == employeeId && et.Status == "Completed" && et.IsDelete==false)
                .Select(et => et.TrainingId)
                .Distinct()
                .ToListAsync();

            // Step 2: Get the total training time for each TrainingId where status is "Completed"
            int totalTrainingTime = 0;
            foreach (var trainingId in trainingIds)
            {
                var trainingTime = await _dbContext.Training
    .Where(t => t.Id == trainingId && t.IsDelete == false)
    .Select(t => t.Duration)
    .FirstOrDefaultAsync();


                totalTrainingTime += trainingTime??0;
            }

            return totalTrainingTime;




            //return await (from t in _dbContext.Set<Training>()
            //              join et in _dbContext.Set<EmployeeTraining>()
            //                  on t.Id equals et.TrainingId
            //              where et.EmployeeId == employeeId
            //                    && et.Status == "Completed"
            //                    && !et.IsDelete    // If EmployeeTraining has an IsDelete column
            //                    && !t.IsDelete     // If Training has an IsDelete column
            //              select t.Duration ?? 0
            //             )
            //             .SumAsync();
        }



        public async Task BulkDeleteByEmployeeIdsAsync(List<string> employeeIds, CancellationToken cancellationToken)
        {
            var trainings = await _dbContext.EmployeeTraining
                .Where(et => employeeIds.Contains(et.EmployeeId) && !et.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var training in trainings)
            {
                training.IsDelete = true;
            }
        }

        public async Task BulkChangeStatusByEmployeeIdsAsync(List<string> employeeIds, string newStatus, CancellationToken cancellationToken)
        {
            var trainings = await _dbContext.EmployeeTraining
                .Where(et => employeeIds.Contains(et.EmployeeId) && !et.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var training in trainings)
            {
                training.Status = newStatus;
            }
        }





    }
}
