using Halda.Core.Models.Learning;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmplopyeeTrainingRepository : IBaseRepository<EmployeeTraining, string>
    {
        Task<(int EnrolledCount, int OngoingCount, int CompletedCount)> GetTrainingStatusCountsAsync(string employeeId);
        Task AddRangeAsync(IEnumerable<EmployeeTraining> entities, CancellationToken cancellationToken);
        Task BulkDeleteByEmployeeIdsAsync(List<string> employeeIds, CancellationToken cancellationToken);
        Task BulkChangeStatusByEmployeeIdsAsync(List<string> employeeIds, string newStatus, CancellationToken cancellationToken);
        IQueryable<EmployeeTraining> Query();
        void Update(EmployeeTraining entity);
        void RemoveRange(IEnumerable<EmployeeTraining> entities); // Add this
        Task<int> CountByStatusAsync(IEnumerable<string> trainingIds, string status);
        Task<int> GetCompletedTrainingHoursByEmployeeAsync(string employeeId);
    }
}
