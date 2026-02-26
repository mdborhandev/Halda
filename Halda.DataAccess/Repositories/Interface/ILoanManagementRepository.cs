using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Payroll;
using Halda.Core.Enums;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;
using static Halda.DataAccess.Repositories.Implementation.LoanManagementRepository;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ILoanManagementRepository : IBaseRepository<LoanMain, string>
    {
        Task AddAsync(LoanSetup loanSetup, CancellationToken cancellationToken);
        Task<List<LoanDetailsDTO>> GetAllLoansByCompanyIdAsync(string companyId, CancellationToken cancellationToken, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<bool> SoftDeleteLoanAsync(string loanId, string companyId, CancellationToken cancellationToken);
        Task<LoanDetailsDTO> GetLoanByIdAsync(string loanId, string companyId, CancellationToken cancellationToken);
        void Update(LoanSetup loanSetup);
        //Task<List<object>> GetActiveLoansByCompanyIdAsync(string companyId, string employeeId, CancellationToken cancellationToken);
        Task<List<object>> GetActiveLoansByCompanyIdAsync(string companyId, string employeeId, CancellationToken cancellationToken, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task UpdateAsync(LoanSetup loanSetup, string companyId, CancellationToken cancellationToken);
        Task<object> GetLoanByIdReq(string loanId, string companyId, string employeeId, CancellationToken cancellationToken);
        Task<bool> CreateLoanRequestAsync(LoanRequest request, string companyId, CancellationToken cancellationToken);
        //Task<List<LoanRequest>> GetLoanRequestsByCompanyIdAsync(string companyId, CancellationToken cancellationToken);
        Task<List<object>> GetLoanRequestsByCompanyIdAsync(string companyId, CancellationToken cancellationToken, string searchTerm, Dictionary<string, FilterDTO.FilterField> filters = null);
        //Task<bool> UpdateLoanStatusAsync(string loanId, string companyId, int status, CancellationToken cancellationToken);
        Task<bool> UpdateLoanStatusAsync(string loanId, string companyId, int status, string remarks, CancellationToken cancellationToken);

        Task<List<LoanMain>> GetLoansByEmployeeIdAsync(string employeeId, string companyId, CancellationToken cancellationToken);
        //Task<List<LoanHalt>> GetLoanHaltRequestsAsync(string companyId, string? loanInstallmentId, CancellationToken cancellationToken);
        Task<List<object>> GetLoanHaltRequestsAsync(
                    string companyId,
                    string? loanInstallmentId,
                    string searchTerm = "",
                    Dictionary<string, FilterDTO.FilterField> filters = null,
                    CancellationToken cancellationToken = default);
        Task<List<EmployeeWithLoanDto>> GetEmployeesWithLoansAsync(string companyId, CancellationToken cancellationToken);

        Task<List<LoanTypeDto>> GetLoanTypesForEmployeeAsync(string employeeId, string companyId, CancellationToken cancellationToken);
        Task<string> GetLoanMainIdByLoanRequestId(string loanRequestId, string companyId, CancellationToken cancellationToken);
        Task AddLoanReturnAsync(LoanReturn loanReturn, string companyId, CancellationToken cancellationToken);
        //Task<List<LoanReturn>> GetLoanReturnDataAsync(string companyId, CancellationToken cancellationToken);
        Task<List<object>> GetLoanReturnDataAsync(
                    string companyId,
                    CancellationToken cancellationToken,
                    string searchTerm = "",
                    Dictionary<string, FilterDTO.FilterField> filters = null);
        //Task<List<object>> GetOpenedLoansFromMainAsync(string companyId, CancellationToken cancellationToken);
        Task<List<object>> GetOpenedLoansFromMainAsync(
                    string companyId,
                    CancellationToken cancellationToken,
                    string searchTerm = "",
                    Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<bool> DeleteLoanMainsAsync(string loanId, string companyId);
        Task<(bool success, string message)> CloseLoanAsync(string loanReturnId, string companyId, CancellationToken cancellationToken);
        Task<IEnumerable<LoanHistoryDto>> GetLoanHistoryByEmployeeIdAsync(string employeeId, string companyId, CancellationToken cancellationToken);
        Task<bool> SoftDeleteLoanReturnAsync(string loanReturnId, string companyId, CancellationToken cancellationToken);
        Task<Status> GetLoanHaltStatusAsync(string loanMainId, CancellationToken cancellationToken);
        Task<IEnumerable<OpenLoanDto>> GetOpenLoansAsync(string employeeId, string companyId, CancellationToken cancellationToken);
        Task<LoanSummaryDto> GetLoanSummaryAsync(string employeeId, string companyId, CancellationToken cancellationToken);
        Task<LoanSummaryDto> GetAdminLoanSummaryAsync(string companyId, CancellationToken cancellationToken);
        Task<string> SaveFilesAsync(IFormFileCollection files, string companyId, CancellationToken cancellationToken);
        Task<bool> DownloadLoanSetupDocument(string filePath, string companyId, CancellationToken cancellationToken);
        Task<bool> CanTakeLoanAgainAsync(string employeeId, string loanSetupId, string companyId, CancellationToken cancellationToken);
        Task<(bool canTake, string restrictingLoanType)> CanTakeNewLoanAsync(string employeeId, string companyId, CancellationToken cancellationToken);
        Task<bool> HasPendingLoanAsync(string employeeId, string loanSetupId, string companyId, CancellationToken cancellationToken);
        //Task<IEnumerable<LoanHistoryDto>> GetAllClosedLoansAsync(string companyId, CancellationToken cancellationToken);
        Task<List<object>> GetAllClosedLoansAsync(
                    string companyId,
                    CancellationToken cancellationToken,
                    string searchTerm = "",
                    Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<LoanRequest> GetLoanRequestByIdAndCompanyIdAsync(string id, string companyId, CancellationToken cancellationToken);
        void UpdateLoanRequest(LoanRequest loanRequest);
        Task<IEnumerable<FileDownloadDto>> GetLoanFiles(string loanId);
        Task<LoanRequestDto> GetLoanRequestFilesAsync(string loanRequestId);
        Task<object> GetLoanDetailsByIdAsync(string loanMainId, string companyId, CancellationToken cancellationToken);
        Task<IEnumerable<LoanInstallmentDto>> GetLoanInstallmentsAsync(
        string loanId, string employeeId, string companyId, CancellationToken cancellationToken);
        Task<LoanSetupDto> GetLoanSetupFilesAsync(string loanSetupId);
        Task<LoanHaltDto> GetLoanHaltFilesAsync(string loanHaltId);
        Task<LoanDetailsDto> GetLoanDetailsAsync(string loanMainId, string employeeId, string companyId, CancellationToken cancellationToken);
        Task<bool> SaveLoanReturnAsync(LoanReturn loanReturn, string companyId, CancellationToken cancellationToken);
        //    Task<(bool Success, string Message)> UpdateLoanInstallmentStatusAsync(
        //string loanInstallmentId,
        //bool isPaid,
        //DateTime? paidOn,
        //double amount,
        //string companyId,
        //CancellationToken cancellationToken);
        Task<(bool success, string message)> UpdateLoanInstallmentStatusAsync(
        string loanInstallmentId,
        bool isPaid,
        DateTime? paidOn,
        double amount,
        double? beginningBalance,
        double? endingBalance,
        string companyId,
        CancellationToken cancellationToken);

        Task<(bool success, string message, bool requiresFurtherApproval)> ApproveLoanRequestAndCreateLoanMainAsync(
     string loanRequestId,
     string companyId,
     string userId,
     CancellationToken cancellationToken);
        Task<List<LoanInstallment>> GetLoanInstallmentsAsync(string loanMainId, CancellationToken cancellationToken);
        Task<IEnumerable<LoanInstallment>> GetLoanInstallmentsByEmployeeIdAsync(string empId, string companyId, CancellationToken cancellationToken);

        Task AddLoanHaltAsync(LoanHalt loanHalt, string companyId, CancellationToken cancellationToken);
        Task<List<LoanHaltViewModel>> GetLoanHaltsWithDetailsAsync(string companyId, CancellationToken cancellationToken);
        Task<IEnumerable<LoanHalt>> GetLoanHaltsByEmployeeIdAsync(string empId, string companyId, CancellationToken cancellationToken);
        Task<LoanHalt> GetLoanHaltByIdAsync(string loanHaltId, string companyId, CancellationToken cancellationToken);
        Task<LoanInstallment> GetLoanInstallmentByIdAsync(string loanInstallmentId, CancellationToken cancellationToken);
        void UpdateLoanInstallment(LoanInstallment loanInstallment);
        Task<List<LoanInstallment>> GetLoanInstallmentsByLoanMainIdAsync(string loanMainId, string companyId, CancellationToken cancellationToken);
        Task AddLoanInstallmentAsync(LoanInstallment installment, CancellationToken cancellationToken);
        Task<LoanMain> GetLoanMainByIdAsync(string loanMainId, string companyId, CancellationToken cancellationToken);
        Task<SalarySetup?> GetSalarySetupAsync(string companyId, CancellationToken cancellationToken);
        Task<LoanSetup> GetLoanSetupByIdAsync(string loanSetupId, string companyId, CancellationToken cancellationToken);
        Task<bool> UpdateLoanInterestRateAsync(LoanInterestUpdate interestUpdate, string companyId, CancellationToken cancellationToken);
        Task<bool> HasLoanRequestApprovalTypeAsync(string companyId, CancellationToken cancellationToken);

        Task<bool> SaveApprovalDataForLoanAsync(
            string loanRequestId,
            string companyId,
            string userId,
            CancellationToken cancellationToken);

        Task<IEnumerable<LoanRequestDetailsDTO>> GetLoanRequestsDetails(string loanRequestId, string comId, CancellationToken token);
        Task<bool> UpdateLoanRequestStatusAsync(string loanRequestId, Status status, CancellationToken cancellationToken);
        Task<LoanRequest> GetByIdAsync(string loanRequestId, string companyId, CancellationToken cancellationToken);
        Task<bool> HasLoanHaltApprovalTypeAsync(string companyId, CancellationToken cancellationToken);
        Task<bool> SaveApprovalDataForLoanHaltAsync(string loanHaltId, string companyId, string userId, CancellationToken cancellationToken);
        Task<(bool success, string message)> InitiateLoanHaltApprovalAsync(
            string loanHaltId, string companyId, string userId, CancellationToken cancellationToken);
        void UpdateLoanHalt(LoanHalt loanHalt);
        Task<IEnumerable<LoanHaltDetailsDTO>> GetLoanHaltDetails(string loanHaltId, string companyId, CancellationToken cancellationToken);
        Task<List<LoanSetup>> GetSpecialRateLoansAsync(string companyId, CancellationToken cancellationToken);
        Task<List<EmployeeDto>> GetEmployeesByLoanSetupIdAsync(string loanSetupId, string companyId, CancellationToken cancellationToken);
        Task<int> UpdateLoanRequestTotalLoanAsync(
    string loanSetupId,
    List<string> employeeIds,
    double totalLoan,
    double totalInterest, // Add this parameter
    string companyId,
    CancellationToken cancellationToken);
        Task<IEnumerable<SalaryComponent>> GetActiveSalaryComponentsAsync(string companyId, CancellationToken cancellationToken);
        Task<decimal> CalculateFormulaAmountAsync(string companyId, string employeeId, string formula, CancellationToken cancellationToken);
        //Task<List<object>> GetAllLoansWithDetailsAsync(string companyId, CancellationToken cancellationToken);
        Task<List<object>> GetAllLoansWithDetailsAsync(string companyId, CancellationToken cancellationToken, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<LoanInterestUpdate?> GetLatestInterestRateUpdateAsync(string loanSetupId, string companyId, CancellationToken cancellationToken);
        Task<bool> HasExistingLoanReturnAsync(string loanMainId, string employeeId, string companyId, CancellationToken cancellationToken);
        Task<LoanPreviewDto> GenerateLoanInstallmentPreviewAsync(
    string loanRequestId,
    string companyId,
    CancellationToken cancellationToken);
        Task<List<string>> GetDistinctLoanNamesAsync(string companyId);
        Task<List<EmployeeBasicInfo>> GetEmployeesByLoanNameAsync(string companyId, string loanName);
        Task<LoanHaltCreationResult> CreateLoanHaltRequestsAsync(
    string companyId,
    string loanName,
    List<string> employeeIds,
    DateTime haltDate);
        Task<bool> CheckDefaultLoanExistsAsync(string companyId, CancellationToken cancellationToken);
    }
}


