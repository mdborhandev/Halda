// In IAdvanceSalaryRepository interface
using Halda.Core.Models.Process;
using Halda.DataAccess.Repositories;

public interface IAdvanceSalaryRepository : IRepository<AdvanceSalary, string>
{
    Task<AdvanceSalarySetting?> GetSettingAsync(string companyId);
    Task SaveSettingAsync(AdvanceSalarySetting setting);
    Task DeleteSettingAsync(string id);
    Task GenerateAdvanceSalaryForEmployeesAsync(
        string companyId,
        IReadOnlyCollection<string> employeeIds,
        DateTime fromDate,
        DateTime toDate);
}