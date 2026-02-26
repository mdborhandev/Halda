using Halda.Core.Enums;
using Halda.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFestivalBonusRepository
    {
        Task<List<CommonDataTypeDto>> GetBonusTypesByCompanyAsync(string companyId);
        Task<bool> CheckBonusTypeExistsAsync(string companyId, string bonusTypeName);
        Task<int> GetMaxOrderByTypeAsync(string companyId, string type);
        Task AddAsync(VariableData variableData);
        Task<(bool success, int processedCount, string message)> ProcessFestivalBonusAsync(
    string companyId,
    List<string> employeeIds,
    string bonusTypeId,
    DateTime bonusDate,
    SalaryType salaryType,
    List<ServiceLengthRangeDto> serviceLengthRanges, decimal stamp);
        //Task<List<FestivalBonusProcessDataDto>> GetFestivalBonusDataAsync(string companyId);
        Task<bool> DeleteFestivalBonusAsync(string id, string companyId);
        Task<List<FestivalBonusProcessDataDto>> GetFestivalBonusDataAsync(
        string companyId,
        FestivalBonusFilterDto filter);
    }
}