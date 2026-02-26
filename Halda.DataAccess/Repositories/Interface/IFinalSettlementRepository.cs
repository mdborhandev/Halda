using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Setting_Configuration;
using Halda.DataAccess.Repositories.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFinalSettlementRepository : IBaseRepository<FinalSettlement, string>
    {
        Task<List<SalaryComponent>> GetSalaryComponentsByTypeAndCompany(string companyId, int componentType);

        Task<SalaryTemplateComponent> GetSalaryTemplateComponentByComponentId(string componentId, string companyId);
        Task<IEnumerable<FinalSettlement>> GetByTemplateName(string templateName, string companyId);
        Task<List<dynamic>> GetAllTemplatesByCompany(string companyId, string searchTerm = "", bool forDropdown = false);
        // Add this to IFinalSettlementRepository
        public Task<bool> SoftDeleteTemplateAsync(string templateName, string companyId);
        Task<List<EmployeeDTO>> GetEmployeesByCompany(string companyId, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null);
        //Task<List<UserFinalSettlementDTO>> GetUserFinalSettlementsByEmployeeIdAsyncAdmin(string employeeId, string companyId);
        //Task AddRangeAsync(IEnumerable<UserFinalSettlement> entities);
    //    Task<List<UserFinalSettlement>> GetUserFinalSettlementsByEmployeeIdAsync(
    //string employeeId,
    //string companyId,
    //string finalSettlementId = null);
        Task<List<FinalSettlement>> GetTemplateDetailsByName(string templateName, string companyId);

        // NewComponent-specific methods
        Task<NewComponent> SingleOrDefaultNewComponentAsync(
            Expression<Func<NewComponent, NewComponent>> selector,
            CancellationToken cancellationToken,
            Expression<Func<NewComponent, bool>> predicate = null);
        Task<int> CountNewComponentsAsync(
            Expression<Func<NewComponent, bool>> predicate,
            CancellationToken cancellationToken);
        Task AddNewComponentAsync(NewComponent entity, CancellationToken cancellationToken);
        Task<IQueryable<NewComponent>> GetAllNewComponents(
    Expression<Func<NewComponent, NewComponent>> selector,
    CancellationToken cancellationToken);
        // Add this method to your IFinalSettlementRepository interface
        Task<List<string>> ValidateSalaryComponentIds(List<string> componentIds, string companyId);
        Task<List<string>> ValidateNewComponentIds(List<string> componentIds, string companyId);
        Task ProcessFinalSettlement(
    string templateName,
    string employeeIds,
    string companyId, string componentIds);

        Task<List<dynamic>> GetSystemComponents(string companyId);
        void Add(FinalSettlement finalSettlement);
        Task<(List<FinalSettlementSheetDTO> Data, int TotalRecords)> GetFinalSettlementSheetData(
          string companyId,
          string year = null,
          string month = null,
          string searchTerm = null,
          Dictionary<string, FilterDTO.FilterField> filters = null,
          int page = 1,
          int size = 10,
          CancellationToken cancellationToken = default);
        Task<List<YearMonthDTO>> GetAvailableYearsAndMonths(string companyId, CancellationToken cancellationToken = default); // Updated return type    }
        decimal CalculatePerDaySalary(string processType, decimal baseOrNetPayable, DateTime releaseDate);
        Task<List<FinalSettlementSheetDTO>> GetFinalSettlementSheetDataByEmployeeId(string employeeId, string companyId, CancellationToken cancellationToken = default);
        Task<List<fixedcomponent>> GetFixedComponents(int? processType);
        Task<List<string>> ValidateFixedComponentIds(List<string> fixedComponentIds);
        Task AddSettlementSetupAsync(settlement_setup_TEST model, CancellationToken cancellationToken);
        Task<settlement_setup_TEST> SingleOrDefaultSettlementSetupAsync(
            Expression<Func<settlement_setup_TEST, bool>> predicate,
            CancellationToken cancellationToken);
        void UpdateSettlementSetup(settlement_setup_TEST model);
        Task<List<Leave>> GetLeavesByCompany(string companyId);
        Task<List<string>> ValidateLeaveIds(List<string> leaveIds, string companyId);
        //Task<bool> CopyFinalSettlementTemplateAsync(string templateName, string companyId);

        Task AddFinalSettlementDetailsAsync(FinalSettlementDetails entity, CancellationToken cancellationToken);

        Task<FinalSettlementDetails> GetLatestFinalSettlementDetailsAsync(
    Expression<Func<FinalSettlementDetails, bool>> predicate,
    CancellationToken cancellationToken);

        Task<FinalSettlement> GetLatestFinalSettlementAsync(
    Expression<Func<FinalSettlement, bool>> predicate,
    CancellationToken cancellationToken);
        Task<List<string>> GetAssignedEmployeeIdsByTemplate(string templateName, string companyId);
        Task<decimal?> GetNoticePeriodValue();
        Task<(bool Success, string Message)> CreateDefaultTemplateAsync(string companyId);
        Task UpdateAndRecalculateFinalSettlement(
      string employeeId,
      string companyId,
      string componentIds,
      Dictionary<string, double> componentValues,
      string installmentJson,
      Dictionary<string, double> componentDays = null,
      Dictionary<string, Dictionary<string, object>> allowanceDetails = null,
      CancellationToken cancellationToken = default);

        Task UpdateIsPaidAsync(List<string> ids, string companyId, bool isPaid, CancellationToken cancellationToken);
        Task<List<AllowanceVariable>> GetAllowanceVariablesAsync(string companyId, CancellationToken cancellationToken = default);
        Task<bool> ValidateAllowanceComponentId(string allowanceId, string companyId);
    }
}




