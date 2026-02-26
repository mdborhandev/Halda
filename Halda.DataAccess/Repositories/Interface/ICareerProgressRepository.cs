using Halda.Core.DTO.LearningAdmin;
using Halda.Core.Models.Learning;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICareerProgressRepository : IBaseRepository<CareerProgress, string>
    {
        // Method to get CareerProgress by EmployeeId and CareerPathId
        Task<CareerProgress> GetCareerProgressAsync(string employeeId, string careerPathId);


        // Method to update the Status
        Task<bool> UpdateCareerProgressStatusAsync(string employeeId, string careerPathId, string status);
        Task<CareerProgress> GetCareerProgressByEmployeeAndCareerPathAsync(string employeeId, string careerPathId);
        Task<CareerProgress> GetByEmployeeAndCareerPathAsync(string employeeId, string careerPathId);
        Task UpdateAsync(CareerProgress careerProgress);
        Task<CareerPathApprovalDetails> GetEmployeeCareerPathDetailsForApprovalAsync(string id,CancellationToken cancellation);
        Task<bool> CareerpathProcessApprovalDataAsync(string employeeId, string careerPathId);
        Task<PathEmployeeId> GetPathEmployeeId(string id);
        Task<bool> DefaultCareerpathProcessApprovalDataAsync(string employeeId, string careerPathId, string pathid);
    }
}
