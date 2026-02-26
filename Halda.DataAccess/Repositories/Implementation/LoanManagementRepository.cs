using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTO.Payroll;
using Halda.Core.Enums;
using Halda.Core.Models.Budgeting;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class LoanManagementRepository : BaseRepository<LoanMain, string>, ILoanManagementRepository
    {
        public LoanManagementRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task AddAsync(LoanSetup loanSetup, CancellationToken cancellationToken)
        {
            await _dbContext.LoanSetups.AddAsync(loanSetup, cancellationToken);
        }


        public async Task<List<LoanDetailsDTO>> GetAllLoansByCompanyIdAsync(string companyId, CancellationToken cancellationToken, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            Console.WriteLine($"GetAllLoansByCompanyIdAsync called with companyId: {companyId}, searchTerm: {searchTerm}, filters: {System.Text.Json.JsonSerializer.Serialize(filters)}");

            // Fetch salary components to map ColumnName to SalaryComponentName
            var salaryComponents = await _dbContext.SalaryComponents
                .Where(sc => sc.CompanyId == companyId && sc.IsActive)
                .Select(sc => new { sc.ColumnName, sc.SalaryComponentName })
                .ToListAsync(cancellationToken);

            var componentMap = salaryComponents.ToDictionary(
                sc => sc.ColumnName,
                sc => sc.SalaryComponentName,
                StringComparer.OrdinalIgnoreCase
            );

            // Start with base query
            var query = _dbContext.LoanSetups
                .Where(loan => loan.CompanyId == companyId && !loan.IsDelete)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                Console.WriteLine($"Applying search term: {searchTerm}");
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(loan =>
                        (loan.LoanType != null && loan.LoanType.ToLower().Contains(lowerTerm)) ||
                        (loan.Amount != null && loan.Amount.ToString().Contains(lowerTerm)) ||
                        (loan.Formula != null && loan.Formula.ToLower().Contains(lowerTerm)) ||
                        (loan.Installment != null && loan.Installment.ToLower().Contains(lowerTerm)) ||
                        (loan.JobDuration != null && loan.JobDuration.ToString().Contains(lowerTerm)) ||
                        (loan.Description != null && loan.Description.ToLower().Contains(lowerTerm)) ||
                        (loan.InterestRate != null && loan.InterestRate.ToString().Contains(lowerTerm)) ||
                        (loan.InterestType != null && loan.InterestType.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.PayPerInstallment != null && loan.PayPerInstallment.ToString().Contains(lowerTerm)) ||
                        (loan.PenaltyCost != null && loan.PenaltyCost.ToString().Contains(lowerTerm)) ||
                        (loan.ProcessingTime != null && loan.ProcessingTime.ToString().Contains(lowerTerm)) ||
                        (loan.LoanTypes != null && loan.LoanTypes.ToString().ToLower().Contains(lowerTerm)) ||
                        loan.LoanPeriod.ToString().ToLower().Contains(lowerTerm) ||
                        (loan.EnableOverduePenalty != null && loan.EnableOverduePenalty.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.MinSalary != null && loan.MinSalary.ToLower().Contains(lowerTerm)) ||
                        (loan.PermissionForEdit != null && loan.PermissionForEdit.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.LoanPolicy != null && loan.LoanPolicy.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.MinAmount != null && loan.MinAmount.ToString().Contains(lowerTerm)) ||
                        (loan.MaxAmount != null && loan.MaxAmount.ToString().Contains(lowerTerm)) ||
                        (loan.MinInstallment != null && loan.MinInstallment.ToString().Contains(lowerTerm)) ||
                        (loan.MaxInstallment != null && loan.MaxInstallment.ToString().Contains(lowerTerm)) ||
                        (loan.InsPaymentMethod != null && (
                            (loan.InsPaymentMethod == InsPaymentMethod.WithSalary && "with salary".Contains(lowerTerm)) ||
                            (loan.InsPaymentMethod == InsPaymentMethod.WithoutSalary && "without salary".Contains(lowerTerm)) ||
                            loan.InsPaymentMethod.ToString().ToLower().Contains(lowerTerm)
                        ))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;
                    Console.WriteLine($"Applying filter: field={field}, values={System.Text.Json.JsonSerializer.Serialize(values)}");
                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "loantype":
                        case "loanType":
                            query = query.Where(loan => values.Any(v =>
                                loan.LoanType != null && loan.LoanType.ToLower().Contains(v.ToLower())));
                            break;
                        case "amount":
                            var parsedAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedAmounts.Any())
                            {
                                query = query.Where(loan => loan.Amount != null && parsedAmounts.Contains(loan.Amount.Value));
                            }
                            break;
                        case "formula":
                            query = query.Where(loan => values.Any(v =>
                                loan.Formula != null && loan.Formula.ToLower().Contains(v.ToLower())));
                            break;
                        case "installment":
                            query = query.Where(loan => values.Any(v =>
                                loan.Installment != null && loan.Installment.ToLower().Contains(v.ToLower())));
                            break;
                        case "jobduration":
                            var parsedJobDurations = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedJobDurations.Any())
                            {
                                query = query.Where(loan => loan.JobDuration != null && parsedJobDurations.Contains(loan.JobDuration.Value));
                            }
                            break;
                        case "interestrate":
                            var parsedInterestRates = values
                                .Select(v => double.TryParse(v.Replace("%", ""), out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedInterestRates.Any())
                            {
                                query = query.Where(loan => loan.InterestRate != null && parsedInterestRates.Contains(loan.InterestRate.Value));
                            }
                            break;
                        case "interesttype":
                            var interestTypeValues = new List<int>();
                            foreach (var value in values)
                            {
                                if (value.ToLower() == "fixed amount" || value.ToLower() == "fixed")
                                    interestTypeValues.Add(0);
                                else if (value.ToLower() == "on previous amount" || value.ToLower() == "previous")
                                    interestTypeValues.Add(1);
                                else if (int.TryParse(value, out int interestTypeInt))
                                    interestTypeValues.Add(interestTypeInt);
                            }
                            if (interestTypeValues.Any())
                            {
                                query = query.Where(loan => loan.InterestType != null && interestTypeValues.Contains((int)loan.InterestType.Value));
                            }
                            break;
                        case "paymentperinstallment":
                        case "payperinstallment":
                            var parsedPayments = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedPayments.Any())
                            {
                                query = query.Where(loan => loan.PayPerInstallment != null && parsedPayments.Contains(loan.PayPerInstallment.Value));
                            }
                            break;
                        case "penaltycost":
                            var parsedPenalties = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedPenalties.Any())
                            {
                                query = query.Where(loan => loan.PenaltyCost != null && parsedPenalties.Contains(loan.PenaltyCost.Value));
                            }
                            break;
                        case "processingtime":
                            var parsedProcessingTimes = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedProcessingTimes.Any())
                            {
                                query = query.Where(loan => loan.ProcessingTime != null && parsedProcessingTimes.Contains(loan.ProcessingTime.Value));
                            }
                            break;
                        case "effectivedate":
                            var parsedDates = values
                                .Select(v => DateTime.TryParse(v, out var result) ? (DateTime?)result.ToUniversalTime() : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedDates.Any())
                            {
                                query = query.Where(loan => loan.EffectiveDate != null && parsedDates.Contains(loan.EffectiveDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "loantypes":
                            var parsedLoanTypes = values
                                .Select(v => Enum.TryParse<LoanTypes>(v, true, out var result) ? (LoanTypes?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedLoanTypes.Any())
                            {
                                query = query.Where(loan => loan.LoanTypes != null && parsedLoanTypes.Contains(loan.LoanTypes.Value));
                            }
                            break;
                        case "loanperiod":
                            var parsedLoanPeriods = values
                                .Select(v => Enum.TryParse<LoanPeriod>(v, true, out var result) ? (LoanPeriod?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedLoanPeriods.Any())
                            {
                                query = query.Where(loan => parsedLoanPeriods.Contains(loan.LoanPeriod));
                            }
                            break;
                        case "loanpolicy":
                            var parsedLoanPolicies = values
                                .Select(v => Enum.TryParse<LoanPolicy>(v, true, out var result) ? (LoanPolicy?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedLoanPolicies.Any())
                            {
                                query = query.Where(loan => loan.LoanPolicy != null && parsedLoanPolicies.Contains(loan.LoanPolicy.Value));
                            }
                            break;
                        case "minamount":
                            var parsedMinAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMinAmounts.Any())
                            {
                                query = query.Where(loan => loan.MinAmount != null && parsedMinAmounts.Contains(loan.MinAmount.Value));
                            }
                            break;
                        case "maxamount":
                            var parsedMaxAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMaxAmounts.Any())
                            {
                                query = query.Where(loan => loan.MaxAmount != null && parsedMaxAmounts.Contains(loan.MaxAmount.Value));
                            }
                            break;
                        case "mininstallment":
                            var parsedMinInstallments = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMinInstallments.Any())
                            {
                                query = query.Where(loan => loan.MinInstallment != null && parsedMinInstallments.Contains(loan.MinInstallment.Value));
                            }
                            break;
                        case "maxinstallment":
                            var parsedMaxInstallments = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMaxInstallments.Any())
                            {
                                query = query.Where(loan => loan.MaxInstallment != null && parsedMaxInstallments.Contains(loan.MaxInstallment.Value));
                            }
                            break;
                        case "description":
                            query = query.Where(loan => values.Any(v =>
                                loan.Description != null && loan.Description.ToLower().Contains(v.ToLower())));
                            break;
                        case "enableoverduepenalty":
                            var parsedEnableOverduePenalties = values
                                .Select(v => bool.TryParse(v, out var result) ? (bool?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedEnableOverduePenalties.Any())
                            {
                                query = query.Where(loan => loan.EnableOverduePenalty != null && parsedEnableOverduePenalties.Contains(loan.EnableOverduePenalty.Value));
                            }
                            break;
                        case "minsalary":
                            query = query.Where(loan => values.Any(v =>
                                loan.MinSalary != null && loan.MinSalary.ToLower().Contains(v.ToLower())));
                            break;
                        case "permissionforedit":
                            var parsedPermissionForEdit = values
                                .Select(v => bool.TryParse(v, out var result) ? (bool?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedPermissionForEdit.Any())
                            {
                                query = query.Where(loan => loan.PermissionForEdit != null && parsedPermissionForEdit.Contains(loan.PermissionForEdit.Value));
                            }
                            break;
                        case "inspaymentmethod":
                        case "payment method":
                        case "installment payment method":
                            var paymentMethodValues = new List<InsPaymentMethod>();
                            foreach (var value in values)
                            {
                                if (value.ToLower() == "with salary" || value.ToLower() == "with")
                                    paymentMethodValues.Add(InsPaymentMethod.WithSalary);
                                else if (value.ToLower() == "without salary" || value.ToLower() == "without")
                                    paymentMethodValues.Add(InsPaymentMethod.WithoutSalary);
                                else if (Enum.TryParse<InsPaymentMethod>(value, true, out var parsedMethod))
                                    paymentMethodValues.Add(parsedMethod);
                                else if (int.TryParse(value, out int paymentMethodInt) &&
                                         Enum.IsDefined(typeof(InsPaymentMethod), paymentMethodInt))
                                    paymentMethodValues.Add((InsPaymentMethod)paymentMethodInt);
                            }
                            if (paymentMethodValues.Any())
                            {
                                query = query.Where(loan => paymentMethodValues.Contains(loan.InsPaymentMethod));
                            }
                            break;
                    }
                }
            }

            // Execute query and map results
            Console.WriteLine("Executing query...");
            var result = await query
                .Select(loan => new
                {
                    Id = loan.Id,
                    LoanType = loan.LoanType,
                    Amount = loan.Amount,
                    Formula = loan.Formula,
                    Installment = loan.Installment,
                    JobDuration = loan.JobDuration,
                    InterestRate = loan.InterestRate,
                    InterestType = loan.InterestType,
                    InterestCalculationType = loan.InterestCalculationType,
                    PayPerInstallment = loan.PayPerInstallment,
                    PenaltyCost = loan.PenaltyCost,
                    ProcessingTime = loan.ProcessingTime,
                    EffectiveDate = loan.EffectiveDate,
                    LoanTypes = loan.LoanTypes,
                    LoanPeriod = loan.LoanPeriod,
                    NewLoanPermission = loan.NewLoanPermission,
                    MultipleTimeApproval = loan.MultipleTimeApproval,
                    LoanSecurity = loan.LoanSecurity,
                    Description = loan.Description,
                    IsActive = loan.IsActive,
                    DocPath = loan.DocPath,
                    EnableOverduePenalty = loan.EnableOverduePenalty,
                    MinSalary = loan.MinSalary,
                    PermissionForEdit = loan.PermissionForEdit,
                    CalculationType = loan.CalculationType,
                    PermissionEditOptions = loan.PermissionEditOptions,
                    InsPaymentMethod = loan.InsPaymentMethod,
                    LoanPolicy = loan.LoanPolicy,
                    MinAmount = loan.MinAmount,
                    MaxAmount = loan.MaxAmount,
                    MinInstallment = loan.MinInstallment,
                    MaxInstallment = loan.MaxInstallment,
                    IsInterestEnabled = loan.IsInterestEnabled
                })
                .ToListAsync(cancellationToken);

            // Map to DTO with inline formula transformation
            var mappedResult = result.Select(loan => new LoanDetailsDTO
            {
                Id = loan.Id,
                LoanType = loan.LoanType,
                Amount = loan.Amount,
                Formula = string.IsNullOrEmpty(loan.Formula)
                    ? loan.Formula
                    : componentMap.Aggregate(loan.Formula, (current, component) =>
                    {
                        return Regex.Replace(current, $@"\b{Regex.Escape(component.Key)}\b", component.Value);
                    }),
                Installment = loan.Installment,
                JobDuration = loan.JobDuration,
                InterestRate = loan.InterestRate,
                InterestType = loan.InterestType,
                PayPerInstallment = loan.PayPerInstallment,
                PenaltyCost = loan.PenaltyCost,
                ProcessingTime = loan.ProcessingTime,
                EffectiveDate = loan.EffectiveDate,
                LoanTypes = loan.LoanTypes,
                LoanPeriod = loan.LoanPeriod,
                NewLoanPermission = loan.NewLoanPermission,
                MultipleTimeApproval = loan.MultipleTimeApproval,
                LoanSecurity = loan.LoanSecurity,
                Description = loan.Description,
                IsActive = loan.IsActive,
                EnableOverduePenalty = loan.EnableOverduePenalty,
                MinSalary = loan.MinSalary,
                PermissionForEdit = loan.PermissionForEdit,
                CalculationType = loan.CalculationType,
                InsPaymentMethod = loan.InsPaymentMethod,
                InterestCalculationType = loan.InterestCalculationType,
                PermissionEditOptions = loan.PermissionEditOptions,
                LoanPolicy = loan.LoanPolicy,
                MinAmount = loan.MinAmount,
                MaxAmount = loan.MaxAmount,
                MinInstallment = loan.MinInstallment,
                MaxInstallment = loan.MaxInstallment,
                IsInterestEnabled = loan.IsInterestEnabled,
                Documents = !string.IsNullOrEmpty(loan.DocPath)
                    ? loan.DocPath.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(path => new Halda.Core.DTO.Payroll.DocumentInfos
                        {
                            Path = path,
                            FileName = Path.GetFileName(path),
                            Extension = Path.GetExtension(path).TrimStart('.').ToLower()
                        }).ToList()
                    : new List<Halda.Core.DTO.Payroll.DocumentInfos>()
            }).ToList();

            Console.WriteLine($"Query returned {mappedResult.Count} loans");
            return mappedResult;
        }

        private List<Halda.Core.DTO.Payroll.DocumentInfos> GetDocumentsList(string docPath)
        {
            if (string.IsNullOrEmpty(docPath)) return new List<Halda.Core.DTO.Payroll.DocumentInfos>();

            return docPath.Split(',')
                .Select(path => new Halda.Core.DTO.Payroll.DocumentInfos
                {
                    Path = path,
                    FileName = Path.GetFileName(path),
                    Extension = Path.GetExtension(path).TrimStart('.').ToLower()
                })
                .ToList();
        }

        public class DocumentInfos
        {
            public string Path { get; set; }
            public string FileName { get; set; }
            public string Extension { get; set; }
        }

        public async Task<bool> DownloadLoanSetupDocument(string filePath, string companyId, CancellationToken cancellationToken)
        {
            // Check if the document belongs to the company
            return await _dbContext.Set<LoanSetup>()
                .AnyAsync(lh => lh.CompanyId == companyId && lh.DocPath.Contains(filePath), cancellationToken);
        }

        public async Task<bool> SoftDeleteLoanAsync(string loanId, string companyId, CancellationToken cancellationToken)
        {
            var loan = await _dbContext.LoanSetups
                .FirstOrDefaultAsync(loan => loan.Id == loanId && loan.CompanyId == companyId, cancellationToken);

            if (loan == null)
            {
                return false; // Loan not found
            }

            // Perform soft delete
            loan.IsDelete = true;
            _dbContext.LoanSetups.Update(loan);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<string> SaveFilesAsync(IFormFileCollection files, string companyId, CancellationToken cancellationToken)
        {
            var uploadPaths = new List<string>();
            // Create path relative to wwwroot
            var baseDirectory = Path.Combine("wwwroot", "Media", "Payroll", companyId);

            // Get absolute path for file saving
            var absoluteBaseDirectory = Path.Combine(Directory.GetCurrentDirectory(), baseDirectory);

            // Ensure directory exists
            if (!Directory.Exists(absoluteBaseDirectory))
            {
                Directory.CreateDirectory(absoluteBaseDirectory);
            }

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    // Generate unique filename
                    var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

                    // Create absolute path for saving the file
                    var absoluteFilePath = Path.Combine(absoluteBaseDirectory, fileName);

                    // Create relative path for storing in database
                    var relativeFilePath = Path.Combine("Media", "Payroll", companyId, fileName)
                        .Replace("\\", "/"); // Store with forward slashes

                    // Save file
                    using (var stream = new FileStream(absoluteFilePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream, cancellationToken);
                    }

                    // Add relative path to list
                    uploadPaths.Add(relativeFilePath);
                }
            }

            // Return comma-separated relative paths
            return string.Join(",", uploadPaths);
        }

        public async Task<LoanDetailsDTO> GetLoanByIdAsync(string loanId, string companyId, CancellationToken cancellationToken)
        {
            var salaryComponents = await _dbContext.SalaryComponents
                .Where(sc => sc.CompanyId == companyId && sc.IsActive)
                .Select(sc => new { sc.ColumnName, sc.SalaryComponentName })
                .ToListAsync(cancellationToken);

            var componentMap = salaryComponents.ToDictionary(
                sc => sc.ColumnName,
                sc => sc.SalaryComponentName,
                StringComparer.OrdinalIgnoreCase
            );

            var loan = await _dbContext.LoanSetups
                .Where(l => l.Id == loanId && l.CompanyId == companyId && !l.IsDelete)
                .Select(loan => new
                {
                    Id = loan.Id,
                    LoanType = loan.LoanType,
                    LoanPolicy = loan.LoanPolicy,  // ADD THIS
                    Amount = loan.Amount,
                    Formula = loan.Formula,
                    Installment = loan.Installment,
                    MinAmount = loan.MinAmount,  // ADD THIS
                    MaxAmount = loan.MaxAmount,  // ADD THIS
                    MinInstallment = loan.MinInstallment,  // ADD THIS
                    MaxInstallment = loan.MaxInstallment,  // ADD THIS
                    JobDuration = loan.JobDuration,
                    MinSalary = loan.MinSalary,
                    InterestRate = loan.InterestRate,
                    InterestType = loan.InterestType,
                    PermissionEditOptions = loan.PermissionEditOptions,
                    InterestCalculationType = loan.InterestCalculationType,
                    PayPerInstallment = loan.PayPerInstallment,
                    PenaltyCost = loan.PenaltyCost,
                    ProcessingTime = loan.ProcessingTime,
                    EffectiveDate = loan.EffectiveDate,
                    LoanTypes = loan.LoanTypes,
                    LoanPeriod = loan.LoanPeriod,
                    NewLoanPermission = loan.NewLoanPermission,
                    MultipleTimeApproval = loan.MultipleTimeApproval,
                    LoanSecurity = loan.LoanSecurity,
                    Description = loan.Description,
                    IsActive = loan.IsActive,
                    DocPath = loan.DocPath,
                    EnableOverduePenalty = loan.EnableOverduePenalty,
                    PermissionForEdit = loan.PermissionForEdit,
                    CalculationType = loan.CalculationType,
                    InsPaymentMethod = loan.InsPaymentMethod,
                    IsInterestEnabled = loan.IsInterestEnabled
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (loan == null)
            {
                return null;
            }

            string transformedFormula = null;
            if (!string.IsNullOrEmpty(loan.Formula) && componentMap.Any())
            {
                transformedFormula = componentMap.Aggregate(loan.Formula, (current, component) =>
                {
                    return Regex.Replace(current, $@"\b{Regex.Escape(component.Key)}\b", component.Value);
                });
            }
            else
            {
                transformedFormula = loan.Formula;
            }

            // Determine if interest is enabled based on data
            bool isInterestEnabled = loan.IsInterestEnabled ??
                                    (loan.InterestRate.HasValue ||
                                     loan.InterestType.HasValue ||
                                     loan.InterestCalculationType.HasValue ||
                                     loan.LoanTypes.HasValue);

            return new LoanDetailsDTO
            {
                Id = loan.Id,
                LoanType = loan.LoanType,
                LoanPolicy = loan.LoanPolicy,  // ADD THIS
                Amount = loan.Amount,
                Formula = transformedFormula,
                Installment = loan.Installment,
                MinAmount = loan.MinAmount,  // ADD THIS
                MaxAmount = loan.MaxAmount,  // ADD THIS
                MinInstallment = loan.MinInstallment,  // ADD THIS
                MaxInstallment = loan.MaxInstallment,  // ADD THIS
                JobDuration = loan.JobDuration,
                MinSalary = loan.MinSalary,
                InterestRate = loan.InterestRate,
                InterestType = loan.InterestType,
                InterestCalculationType = loan.InterestCalculationType,
                PayPerInstallment = loan.PayPerInstallment,
                PenaltyCost = loan.PenaltyCost,
                ProcessingTime = loan.ProcessingTime,
                EffectiveDate = loan.EffectiveDate,
                LoanTypes = loan.LoanTypes,
                LoanPeriod = loan.LoanPeriod,
                NewLoanPermission = loan.NewLoanPermission,
                MultipleTimeApproval = loan.MultipleTimeApproval,
                LoanSecurity = loan.LoanSecurity,
                Description = loan.Description,
                IsActive = loan.IsActive,
                EnableOverduePenalty = loan.EnableOverduePenalty,
                PermissionForEdit = loan.PermissionForEdit,
                PermissionEditOptions = loan.PermissionEditOptions,
                InsPaymentMethod = loan.InsPaymentMethod,
                CalculationType = loan.CalculationType,
                IsInterestEnabled = isInterestEnabled,
                Documents = !string.IsNullOrEmpty(loan.DocPath)
                    ? loan.DocPath.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(path => new Halda.Core.DTO.Payroll.DocumentInfos
                        {
                            Path = path,
                            FileName = Path.GetFileName(path),
                            Extension = Path.GetExtension(path).TrimStart('.').ToLower()
                        }).ToList()
                    : new List<Halda.Core.DTO.Payroll.DocumentInfos>()
            };
        }

        public void Update(LoanSetup loanSetup)
        {
            _dbContext.LoanSetups.Update(loanSetup);
        }


        public async Task UpdateAsync(LoanSetup loanSetup, string companyId, CancellationToken cancellationToken)
        {
            var existingLoan = await _dbContext.LoanSetups
                .FirstOrDefaultAsync(l => l.Id == loanSetup.Id && l.CompanyId == companyId && !l.IsDelete, cancellationToken);

            if (existingLoan == null)
            {
                throw new ArgumentException("Loan not found for the given company.");
            }

            // Update basic properties
            existingLoan.LoanType = loanSetup.LoanType;
            existingLoan.JobDuration = loanSetup.JobDuration;
            existingLoan.MinSalary = loanSetup.MinSalary;
            existingLoan.PenaltyCost = loanSetup.PenaltyCost;
            existingLoan.ProcessingTime = loanSetup.ProcessingTime;
            existingLoan.LoanSecurity = loanSetup.LoanSecurity;
            existingLoan.EffectiveDate = loanSetup.EffectiveDate;
            existingLoan.Description = loanSetup.Description;
            existingLoan.LoanPeriod = loanSetup.LoanPeriod;
            existingLoan.IsActive = loanSetup.IsActive;
            existingLoan.EnableOverduePenalty = loanSetup.EnableOverduePenalty;
            existingLoan.InsPaymentMethod = loanSetup.InsPaymentMethod;
            existingLoan.CompanyId = companyId;
            existingLoan.NewLoanPermission = loanSetup.NewLoanPermission;
            existingLoan.MultipleTimeApproval = loanSetup.MultipleTimeApproval;

            // Update Loan Policy
            existingLoan.LoanPolicy = loanSetup.LoanPolicy;

            // Handle fields based on Loan Policy
            if (loanSetup.LoanPolicy == LoanPolicy.Logically) // 0 = Logically
            {
                // Update Logically fields
                existingLoan.Amount = loanSetup.Amount;
                existingLoan.Formula = loanSetup.Formula;
                existingLoan.CalculationType = loanSetup.CalculationType;
                existingLoan.Installment = loanSetup.Installment;
                existingLoan.PayPerInstallment = loanSetup.PayPerInstallment;

                // Clear Manually fields
                existingLoan.MinAmount = null;
                existingLoan.MaxAmount = null;
                existingLoan.MinInstallment = null;
                existingLoan.MaxInstallment = null;
            }
            else // 1 = Manually
            {
                // Update Manually fields
                existingLoan.MinAmount = loanSetup.MinAmount;
                existingLoan.MaxAmount = loanSetup.MaxAmount;
                existingLoan.MinInstallment = loanSetup.MinInstallment;
                existingLoan.MaxInstallment = loanSetup.MaxInstallment;

                // Clear Logically fields
                existingLoan.Amount = null;
                existingLoan.Formula = null;
                existingLoan.CalculationType = CalculationType.Amount; // Default value
                existingLoan.Installment = null;
                existingLoan.PayPerInstallment = null;
            }

            // Handle Interest-related fields
            existingLoan.IsInterestEnabled = loanSetup.IsInterestEnabled;
            if (loanSetup.IsInterestEnabled == true)
            {
                existingLoan.InterestRate = loanSetup.InterestRate;
                existingLoan.InterestType = loanSetup.InterestType;
                existingLoan.InterestCalculationType = loanSetup.InterestCalculationType;
                existingLoan.LoanTypes = loanSetup.LoanTypes;
            }
            else
            {
                existingLoan.InterestRate = null;
                existingLoan.InterestType = null;
                existingLoan.InterestCalculationType = null;
                existingLoan.LoanTypes = null;
            }

            // Handle Permission Edit fields
            existingLoan.PermissionForEdit = loanSetup.PermissionForEdit;
            if (loanSetup.PermissionForEdit == true)
            {
                existingLoan.PermissionEditOptions = loanSetup.PermissionEditOptions;
            }
            else
            {
                existingLoan.PermissionEditOptions = null;
            }

            // Update document paths if new files are uploaded
            if (!string.IsNullOrEmpty(loanSetup.DocPath))
            {
                existingLoan.DocPath = loanSetup.DocPath;
            }

            _dbContext.LoanSetups.Update(existingLoan);
        }

        public async Task<List<object>> GetActiveLoansByCompanyIdAsync(string companyId, string employeeId, CancellationToken cancellationToken, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Fetch the employee's joining date with timezone consideration
            var employee = await _dbContext.Employees
                .Where(e => e.Id == employeeId && e.CompanyId == companyId)
                .Select(e => new { e.JoiningDate })
                .FirstOrDefaultAsync(cancellationToken);

            if (employee == null || !employee.JoiningDate.HasValue)
            {
                Console.WriteLine("Employee not found or joining date missing.");
                return new List<object>();
            }

            // Handle the timezone offset - convert to UTC for consistent calculation
            var joiningDate = employee.JoiningDate.Value;

            // If the date has a timezone offset, convert to UTC
            if (joiningDate.Kind == DateTimeKind.Unspecified && joiningDate.ToString("yyyy-MM-dd HH:mm:ss").Contains("+"))
            {
                joiningDate = new DateTime(joiningDate.Year, joiningDate.Month, joiningDate.Day, 0, 0, 0, DateTimeKind.Utc);
            }
            else if (joiningDate.Kind == DateTimeKind.Local)
            {
                joiningDate = joiningDate.ToUniversalTime();
            }

            var today = DateTime.UtcNow;

            // Calculate months of service accurately
            int monthsOfService = CalculateMonthsBetween(joiningDate, today);

            Console.WriteLine($"Joining Date: {joiningDate:yyyy-MM-dd HH:mm:ss} (UTC)");
            Console.WriteLine($"Today: {today:yyyy-MM-dd HH:mm:ss} (UTC)");
            Console.WriteLine($"Months of service: {monthsOfService}");

            // Get the employee's final salary (nullable - may be null)
            var empSalary = await _dbContext.Emp_Sals
                .Where(s => s.EmployeeId == employeeId)
                .Select(s => s.Final)
                .FirstOrDefaultAsync(cancellationToken);

            // Log salary info but don't return empty list if no salary
            if (!empSalary.HasValue)
            {
                Console.WriteLine("Employee salary not found. Will show loans without salary requirements.");
            }
            else
            {
                Console.WriteLine($"Employee final salary: {empSalary.Value}");
            }

            // Fetch salary components to map ColumnName to SalaryComponentName
            var salaryComponents = await _dbContext.SalaryComponents
                .Where(sc => sc.CompanyId == companyId && sc.IsActive)
                .Select(sc => new { sc.ColumnName, sc.SalaryComponentName })
                .ToListAsync(cancellationToken);

            var componentMap = salaryComponents.ToDictionary(
                sc => sc.ColumnName,
                sc => sc.SalaryComponentName,
                StringComparer.OrdinalIgnoreCase
            );
            Console.WriteLine($"Salary components fetched: {componentMap.Count}");

            // Start with base query
            var query = _dbContext.LoanSetups
                .Where(loan => loan.CompanyId == companyId &&
                               loan.IsActive == true &&
                               !loan.IsDelete &&
                               loan.JobDuration <= monthsOfService &&
                               (loan.EffectiveDate == null || loan.EffectiveDate <= today))
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                Console.WriteLine($"Applying search term: {searchTerm}");
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(loan =>
                        (loan.LoanType != null && loan.LoanType.ToLower().Contains(lowerTerm)) ||
                        (loan.Description != null && loan.Description.ToLower().Contains(lowerTerm)) ||
                        (loan.LoanSecurity != null && loan.LoanSecurity.ToLower().Contains(lowerTerm)) ||
                        (loan.LoanTypes != null && loan.LoanTypes.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.LoanPeriod.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.InterestType == InterestType.FixedAmount && "fixed amount".Contains(lowerTerm)) ||
                        (loan.InterestType == InterestType.Previous && "on previous amount previous".Contains(lowerTerm)) ||
                        (loan.InterestType != null && loan.InterestType.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.LoanPolicy != null && loan.LoanPolicy.ToString().ToLower().Contains(lowerTerm)) ||
                        (loan.MinAmount != null && loan.MinAmount.ToString().Contains(lowerTerm)) ||
                        (loan.MaxAmount != null && loan.MaxAmount.ToString().Contains(lowerTerm)) ||
                        (loan.MinInstallment != null && loan.MinInstallment.ToString().Contains(lowerTerm)) ||
                        (loan.MaxInstallment != null && loan.MaxInstallment.ToString().Contains(lowerTerm))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;
                    Console.WriteLine($"Applying filter: field={field}, values={System.Text.Json.JsonSerializer.Serialize(values)}");
                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "loanname":
                        case "loan name":
                            query = query.Where(loan => values.Any(v =>
                                loan.LoanType != null && loan.LoanType.ToLower().Contains(v.ToLower())));
                            break;

                        case "amount":
                        case "principle amount":
                            var parsedAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedAmounts.Any())
                            {
                                query = query.Where(loan => loan.Amount != null && parsedAmounts.Contains(loan.Amount.Value));
                            }
                            break;

                        case "installment":
                        case "installments":
                            query = query.Where(loan => values.Any(v =>
                                loan.Installment != null && loan.Installment.ToLower().Contains(v.ToLower())));
                            break;

                        case "jobduration":
                        case "job duration":
                            var parsedJobDurations = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedJobDurations.Any())
                            {
                                query = query.Where(loan => loan.JobDuration != null && parsedJobDurations.Contains(loan.JobDuration.Value));
                            }
                            break;

                        case "interesttype":
                        case "interest type":
                            query = query.Where(loan => values.Any(v =>
                                (loan.InterestType == InterestType.FixedAmount &&
                                 ("fixed amount".Contains(v.ToLower()) || "fixed".Contains(v.ToLower()) || v == "0")) ||
                                (loan.InterestType == InterestType.Previous &&
                                 ("on previous amount".Contains(v.ToLower()) || "previous".Contains(v.ToLower()) || "on previous".Contains(v.ToLower()) || v == "1")) ||
                                (loan.InterestType != null && loan.InterestType.ToString().ToLower().Contains(v.ToLower()))
                            ));
                            break;

                        case "paymenteverymonth":
                        case "payment every month":
                            var parsedPayments = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedPayments.Any())
                            {
                                query = query.Where(loan => loan.PayPerInstallment != null && parsedPayments.Contains(loan.PayPerInstallment.Value));
                            }
                            break;

                        case "penaltycost":
                        case "penalty cost":
                            var parsedPenalties = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedPenalties.Any())
                            {
                                query = query.Where(loan => loan.PenaltyCost != null && parsedPenalties.Contains(loan.PenaltyCost.Value));
                            }
                            break;

                        case "processingtime":
                        case "processing time":
                            var parsedProcessingTimes = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedProcessingTimes.Any())
                            {
                                query = query.Where(loan => loan.ProcessingTime != null && parsedProcessingTimes.Contains(loan.ProcessingTime.Value));
                            }
                            break;

                        case "loantype":
                        case "loan type":
                            var loanTypeValues = new List<int>();
                            foreach (var value in values)
                            {
                                if (value.ToLower() == "fixed type" || value.ToLower() == "fixed")
                                    loanTypeValues.Add(0);
                                else if (value.ToLower() == "variable")
                                    loanTypeValues.Add(1);
                                else if (value.ToLower() == "special rate" || value.ToLower() == "special")
                                    loanTypeValues.Add(2);
                                else if (int.TryParse(value, out int loanTypeInt))
                                    loanTypeValues.Add(loanTypeInt);
                            }
                            if (loanTypeValues.Any())
                            {
                                query = query.Where(loan => loan.LoanTypes != null && loanTypeValues.Contains((int)loan.LoanTypes.Value));
                            }
                            break;

                        case "loansecurity":
                        case "loan security":
                            query = query.Where(loan => values.Any(v =>
                                loan.LoanSecurity != null && loan.LoanSecurity.ToLower().Contains(v.ToLower())));
                            break;

                        case "paymentmethod":
                        case "payment method":
                            var paymentMethodValues = new List<int>();
                            foreach (var value in values)
                            {
                                if (value.ToLower() == "with salary" || value.ToLower() == "withsalary")
                                    paymentMethodValues.Add(0);
                                else if (value.ToLower() == "without salary" || value.ToLower() == "withoutsalary")
                                    paymentMethodValues.Add(1);
                                else if (int.TryParse(value, out int methodInt))
                                    paymentMethodValues.Add(methodInt);
                            }
                            if (paymentMethodValues.Any())
                            {
                                query = query.Where(loan => paymentMethodValues.Contains((int)loan.InsPaymentMethod));
                            }
                            break;

                        case "loanpolicy":
                        case "loan policy":
                            var parsedLoanPolicies = values
                                .Select(v => Enum.TryParse<LoanPolicy>(v, true, out var result) ? (LoanPolicy?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedLoanPolicies.Any())
                            {
                                query = query.Where(loan => loan.LoanPolicy != null && parsedLoanPolicies.Contains(loan.LoanPolicy.Value));
                            }
                            break;

                        case "minamount":
                        case "min amount":
                            var parsedMinAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMinAmounts.Any())
                            {
                                query = query.Where(loan => loan.MinAmount != null && parsedMinAmounts.Contains(loan.MinAmount.Value));
                            }
                            break;

                        case "maxamount":
                        case "max amount":
                            var parsedMaxAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMaxAmounts.Any())
                            {
                                query = query.Where(loan => loan.MaxAmount != null && parsedMaxAmounts.Contains(loan.MaxAmount.Value));
                            }
                            break;

                        case "mininstallment":
                        case "min installment":
                            var parsedMinInstallments = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMinInstallments.Any())
                            {
                                query = query.Where(loan => loan.MinInstallment != null && parsedMinInstallments.Contains(loan.MinInstallment.Value));
                            }
                            break;

                        case "maxinstallment":
                        case "max installment":
                            var parsedMaxInstallments = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedMaxInstallments.Any())
                            {
                                query = query.Where(loan => loan.MaxInstallment != null && parsedMaxInstallments.Contains(loan.MaxInstallment.Value));
                            }
                            break;
                    }
                }
            }

            // Execute query and apply MinSalary filter in memory
            var loansFromDb = await query.ToListAsync(cancellationToken);
            Console.WriteLine($"Loans fetched from DB: {loansFromDb.Count}");

            // Modified MinSalary filter logic
            var loans = loansFromDb
                .Where(loan =>
                {
                    if (string.IsNullOrWhiteSpace(loan.MinSalary))
                        return true; // No restriction - show loan

                    // If loan has MinSalary requirement but employee has no salary data
                    if (!empSalary.HasValue)
                        return false; // Can't verify salary requirement - hide loan

                    // If loan has MinSalary requirement and employee has salary data
                    if (double.TryParse(loan.MinSalary, out double minSalaryValue))
                        return empSalary.Value >= minSalaryValue;

                    return false; // If MinSalary is not parsable, exclude it
                })
                .ToList();

            Console.WriteLine($"Loans after MinSalary filter: {loans.Count}");

            // Map to required format with formula transformation and new fields
            var mappedLoans = loans.Select(loan => new
            {
                loanId = loan.Id,
                loanName = loan.LoanType,
                amount = loan.Amount,
                formula = string.IsNullOrEmpty(loan.Formula)
                    ? loan.Formula
                    : componentMap.Aggregate(loan.Formula, (current, component) =>
                    {
                        return Regex.Replace(current, $@"\b{Regex.Escape(component.Key)}\b", component.Value);
                    }),
                installment = loan.Installment,
                jobDuration = loan.JobDuration,
                interestRate = loan.InterestRate,
                interestType = loan.InterestType.HasValue ? (int)loan.InterestType.Value : (int?)null,
                interestCalculationType = loan.InterestCalculationType.HasValue ? (int)loan.InterestCalculationType.Value : (int?)null,
                paymentEveryMonth = loan.PayPerInstallment,
                penaltyCost = loan.PenaltyCost,
                processingTime = loan.ProcessingTime,
                effectiveDate = loan.EffectiveDate?.ToString("yyyy-MM-dd"),
                loanType = loan.LoanTypes?.ToString() ?? "Unknown",
                loanPeriod = loan.LoanPeriod.ToString(),
                newLoanPermission = loan.NewLoanPermission,
                multipleTimeApproval = loan.MultipleTimeApproval,
                insPaymentMethod = (int)loan.InsPaymentMethod,
                loanSecurity = loan.LoanSecurity,
                description = loan.Description,
                isActive = loan.IsActive,
                permissionForEdit = loan.PermissionForEdit,
                permissionEditOptions = loan.PermissionEditOptions.HasValue ? (int)loan.PermissionEditOptions.Value : (int?)null,
                loanPolicy = loan.LoanPolicy.HasValue ? (int)loan.LoanPolicy.Value : (int?)null,
                minAmount = loan.MinAmount,
                maxAmount = loan.MaxAmount,
                minInstallment = loan.MinInstallment,
                maxInstallment = loan.MaxInstallment,
                isInterestEnabled = loan.IsInterestEnabled,

                documents = string.IsNullOrEmpty(loan.DocPath)
                    ? new List<DocumentInfos>()
                    : loan.DocPath.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(path => new DocumentInfos
                    {
                        Path = path,
                        FileName = Path.GetFileName(path),
                        Extension = Path.GetExtension(path).TrimStart('.').ToLower()
                    }).ToList()
            }).ToList<object>();

            Console.WriteLine($"Mapped loans: {mappedLoans.Count}");
            return mappedLoans;
        }


        //public async Task<List<object>> GetActiveLoansByCompanyIdAsync(string companyId, string employeeId, CancellationToken cancellationToken, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null)
        //{
        //    // Fetch the employee's joining date with timezone consideration
        //    var employee = await _dbContext.Employees
        //        .Where(e => e.Id == employeeId && e.CompanyId == companyId)
        //        .Select(e => new { e.JoiningDate })
        //        .FirstOrDefaultAsync(cancellationToken);

        //    if (employee == null || !employee.JoiningDate.HasValue)
        //    {
        //        Console.WriteLine("Employee not found or joining date missing.");
        //        return new List<object>();
        //    }

        //    // Handle the timezone offset - convert to UTC for consistent calculation
        //    var joiningDate = employee.JoiningDate.Value;

        //    // If the date has a timezone offset, convert to UTC
        //    if (joiningDate.Kind == DateTimeKind.Unspecified && joiningDate.ToString("yyyy-MM-dd HH:mm:ss").Contains("+"))
        //    {
        //        joiningDate = new DateTime(joiningDate.Year, joiningDate.Month, joiningDate.Day, 0, 0, 0, DateTimeKind.Utc);
        //    }
        //    else if (joiningDate.Kind == DateTimeKind.Local)
        //    {
        //        joiningDate = joiningDate.ToUniversalTime();
        //    }

        //    var today = DateTime.UtcNow;

        //    // Calculate months of service accurately
        //    int monthsOfService = CalculateMonthsBetween(joiningDate, today);

        //    Console.WriteLine($"Joining Date: {joiningDate:yyyy-MM-dd HH:mm:ss} (UTC)");
        //    Console.WriteLine($"Today: {today:yyyy-MM-dd HH:mm:ss} (UTC)");
        //    Console.WriteLine($"Months of service: {monthsOfService}");

        //    // Get the employee's final salary
        //    var empSalary = await _dbContext.Emp_Sals
        //        .Where(s => s.EmployeeId == employeeId)
        //        .Select(s => s.Final)
        //        .FirstOrDefaultAsync(cancellationToken);

        //    if (!empSalary.HasValue)
        //    {
        //        Console.WriteLine("Employee salary not found.");
        //        return new List<object>();
        //    }
        //    Console.WriteLine($"Employee final salary: {empSalary.Value}");

        //    // Fetch salary components to map ColumnName to SalaryComponentName
        //    var salaryComponents = await _dbContext.SalaryComponents
        //        .Where(sc => sc.CompanyId == companyId && sc.IsActive)
        //        .Select(sc => new { sc.ColumnName, sc.SalaryComponentName })
        //        .ToListAsync(cancellationToken);

        //    var componentMap = salaryComponents.ToDictionary(
        //        sc => sc.ColumnName,
        //        sc => sc.SalaryComponentName,
        //        StringComparer.OrdinalIgnoreCase
        //    );
        //    Console.WriteLine($"Salary components fetched: {componentMap.Count}");

        //    // Start with base query
        //    var query = _dbContext.LoanSetups
        //        .Where(loan => loan.CompanyId == companyId &&
        //                       loan.IsActive == true &&
        //                       !loan.IsDelete &&
        //                       loan.JobDuration <= monthsOfService &&
        //                       (loan.EffectiveDate == null || loan.EffectiveDate <= today))
        //        .AsQueryable();

        //    // Apply search filter
        //    if (!string.IsNullOrEmpty(searchTerm))
        //    {
        //        Console.WriteLine($"Applying search term: {searchTerm}");
        //        var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        //        foreach (var term in searchTerms)
        //        {
        //            var lowerTerm = term.ToLower();
        //            query = query.Where(loan =>
        //                (loan.LoanType != null && loan.LoanType.ToLower().Contains(lowerTerm)) ||
        //                (loan.Description != null && loan.Description.ToLower().Contains(lowerTerm)) ||
        //                (loan.LoanSecurity != null && loan.LoanSecurity.ToLower().Contains(lowerTerm)) ||
        //                (loan.LoanTypes != null && loan.LoanTypes.ToString().ToLower().Contains(lowerTerm)) ||
        //                (loan.LoanPeriod.ToString().ToLower().Contains(lowerTerm)) ||
        //                (loan.InterestType == InterestType.FixedAmount && "fixed amount".Contains(lowerTerm)) ||
        //                (loan.InterestType == InterestType.Previous && "on previous amount previous".Contains(lowerTerm)) ||
        //                (loan.InterestType != null && loan.InterestType.ToString().ToLower().Contains(lowerTerm)) ||
        //                (loan.LoanPolicy != null && loan.LoanPolicy.ToString().ToLower().Contains(lowerTerm)) ||
        //                (loan.MinAmount != null && loan.MinAmount.ToString().Contains(lowerTerm)) ||
        //                (loan.MaxAmount != null && loan.MaxAmount.ToString().Contains(lowerTerm)) ||
        //                (loan.MinInstallment != null && loan.MinInstallment.ToString().Contains(lowerTerm)) ||
        //                (loan.MaxInstallment != null && loan.MaxInstallment.ToString().Contains(lowerTerm))
        //            );
        //        }
        //    }

        //    // Apply filters
        //    if (filters != null && filters.Any())
        //    {
        //        foreach (var filter in filters)
        //        {
        //            var field = filter.Key.ToLower();
        //            var values = filter.Value.Values;
        //            Console.WriteLine($"Applying filter: field={field}, values={System.Text.Json.JsonSerializer.Serialize(values)}");
        //            if (values == null || !values.Any())
        //                continue;

        //            switch (field)
        //            {
        //                case "loanname":
        //                case "loan name":
        //                    query = query.Where(loan => values.Any(v =>
        //                        loan.LoanType != null && loan.LoanType.ToLower().Contains(v.ToLower())));
        //                    break;

        //                case "amount":
        //                case "principle amount":
        //                    var parsedAmounts = values
        //                        .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedAmounts.Any())
        //                    {
        //                        query = query.Where(loan => loan.Amount != null && parsedAmounts.Contains(loan.Amount.Value));
        //                    }
        //                    break;

        //                case "installment":
        //                case "installments":
        //                    query = query.Where(loan => values.Any(v =>
        //                        loan.Installment != null && loan.Installment.ToLower().Contains(v.ToLower())));
        //                    break;

        //                case "jobduration":
        //                case "job duration":
        //                    var parsedJobDurations = values
        //                        .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedJobDurations.Any())
        //                    {
        //                        query = query.Where(loan => loan.JobDuration != null && parsedJobDurations.Contains(loan.JobDuration.Value));
        //                    }
        //                    break;

        //                case "interesttype":
        //                case "interest type":
        //                    query = query.Where(loan => values.Any(v =>
        //                        (loan.InterestType == InterestType.FixedAmount &&
        //                         ("fixed amount".Contains(v.ToLower()) || "fixed".Contains(v.ToLower()) || v == "0")) ||
        //                        (loan.InterestType == InterestType.Previous &&
        //                         ("on previous amount".Contains(v.ToLower()) || "previous".Contains(v.ToLower()) || "on previous".Contains(v.ToLower()) || v == "1")) ||
        //                        (loan.InterestType != null && loan.InterestType.ToString().ToLower().Contains(v.ToLower()))
        //                    ));
        //                    break;

        //                case "paymenteverymonth":
        //                case "payment every month":
        //                    var parsedPayments = values
        //                        .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedPayments.Any())
        //                    {
        //                        query = query.Where(loan => loan.PayPerInstallment != null && parsedPayments.Contains(loan.PayPerInstallment.Value));
        //                    }
        //                    break;

        //                case "penaltycost":
        //                case "penalty cost":
        //                    var parsedPenalties = values
        //                        .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedPenalties.Any())
        //                    {
        //                        query = query.Where(loan => loan.PenaltyCost != null && parsedPenalties.Contains(loan.PenaltyCost.Value));
        //                    }
        //                    break;

        //                case "processingtime":
        //                case "processing time":
        //                    var parsedProcessingTimes = values
        //                        .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedProcessingTimes.Any())
        //                    {
        //                        query = query.Where(loan => loan.ProcessingTime != null && parsedProcessingTimes.Contains(loan.ProcessingTime.Value));
        //                    }
        //                    break;

        //                case "loantype":
        //                case "loan type":
        //                    var loanTypeValues = new List<int>();
        //                    foreach (var value in values)
        //                    {
        //                        if (value.ToLower() == "fixed type" || value.ToLower() == "fixed")
        //                            loanTypeValues.Add(0);
        //                        else if (value.ToLower() == "variable")
        //                            loanTypeValues.Add(1);
        //                        else if (value.ToLower() == "special rate" || value.ToLower() == "special")
        //                            loanTypeValues.Add(2);
        //                        else if (int.TryParse(value, out int loanTypeInt))
        //                            loanTypeValues.Add(loanTypeInt);
        //                    }
        //                    if (loanTypeValues.Any())
        //                    {
        //                        query = query.Where(loan => loan.LoanTypes != null && loanTypeValues.Contains((int)loan.LoanTypes.Value));
        //                    }
        //                    break;

        //                case "loansecurity":
        //                case "loan security":
        //                    query = query.Where(loan => values.Any(v =>
        //                        loan.LoanSecurity != null && loan.LoanSecurity.ToLower().Contains(v.ToLower())));
        //                    break;

        //                case "paymentmethod":
        //                case "payment method":
        //                    var paymentMethodValues = new List<int>();
        //                    foreach (var value in values)
        //                    {
        //                        if (value.ToLower() == "with salary" || value.ToLower() == "withsalary")
        //                            paymentMethodValues.Add(0);
        //                        else if (value.ToLower() == "without salary" || value.ToLower() == "withoutsalary")
        //                            paymentMethodValues.Add(1);
        //                        else if (int.TryParse(value, out int methodInt))
        //                            paymentMethodValues.Add(methodInt);
        //                    }
        //                    if (paymentMethodValues.Any())
        //                    {
        //                        query = query.Where(loan => paymentMethodValues.Contains((int)loan.InsPaymentMethod));
        //                    }
        //                    break;

        //                case "loanpolicy":
        //                case "loan policy":
        //                    var parsedLoanPolicies = values
        //                        .Select(v => Enum.TryParse<LoanPolicy>(v, true, out var result) ? (LoanPolicy?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedLoanPolicies.Any())
        //                    {
        //                        query = query.Where(loan => loan.LoanPolicy != null && parsedLoanPolicies.Contains(loan.LoanPolicy.Value));
        //                    }
        //                    break;

        //                case "minamount":
        //                case "min amount":
        //                    var parsedMinAmounts = values
        //                        .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedMinAmounts.Any())
        //                    {
        //                        query = query.Where(loan => loan.MinAmount != null && parsedMinAmounts.Contains(loan.MinAmount.Value));
        //                    }
        //                    break;

        //                case "maxamount":
        //                case "max amount":
        //                    var parsedMaxAmounts = values
        //                        .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedMaxAmounts.Any())
        //                    {
        //                        query = query.Where(loan => loan.MaxAmount != null && parsedMaxAmounts.Contains(loan.MaxAmount.Value));
        //                    }
        //                    break;

        //                case "mininstallment":
        //                case "min installment":
        //                    var parsedMinInstallments = values
        //                        .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedMinInstallments.Any())
        //                    {
        //                        query = query.Where(loan => loan.MinInstallment != null && parsedMinInstallments.Contains(loan.MinInstallment.Value));
        //                    }
        //                    break;

        //                case "maxinstallment":
        //                case "max installment":
        //                    var parsedMaxInstallments = values
        //                        .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
        //                        .Where(v => v.HasValue)
        //                        .Select(v => v.Value)
        //                        .ToList();
        //                    if (parsedMaxInstallments.Any())
        //                    {
        //                        query = query.Where(loan => loan.MaxInstallment != null && parsedMaxInstallments.Contains(loan.MaxInstallment.Value));
        //                    }
        //                    break;
        //            }
        //        }
        //    }

        //    // Execute query and apply MinSalary filter in memory
        //    var loansFromDb = await query.ToListAsync(cancellationToken);
        //    Console.WriteLine($"Loans fetched from DB: {loansFromDb.Count}");

        //    var loans = loansFromDb
        //        .Where(loan =>
        //        {
        //            if (string.IsNullOrWhiteSpace(loan.MinSalary))
        //                return true; // No restriction

        //            if (double.TryParse(loan.MinSalary, out double minSalaryValue))
        //                return empSalary.Value >= minSalaryValue;

        //            return false; // If MinSalary is not parsable, exclude it
        //        })
        //        .ToList();

        //    Console.WriteLine($"Loans after MinSalary filter: {loans.Count}");

        //    // Map to required format with formula transformation and new fields
        //    var mappedLoans = loans.Select(loan => new
        //    {
        //        loanId = loan.Id,
        //        loanName = loan.LoanType,
        //        amount = loan.Amount,
        //        formula = string.IsNullOrEmpty(loan.Formula)
        //            ? loan.Formula
        //            : componentMap.Aggregate(loan.Formula, (current, component) =>
        //            {
        //                return Regex.Replace(current, $@"\b{Regex.Escape(component.Key)}\b", component.Value);
        //            }),
        //        installment = loan.Installment,
        //        jobDuration = loan.JobDuration,
        //        interestRate = loan.InterestRate,
        //        interestType = loan.InterestType.HasValue ? (int)loan.InterestType.Value : (int?)null,
        //        interestCalculationType = loan.InterestCalculationType.HasValue ? (int)loan.InterestCalculationType.Value : (int?)null,
        //        paymentEveryMonth = loan.PayPerInstallment,
        //        penaltyCost = loan.PenaltyCost,
        //        processingTime = loan.ProcessingTime,
        //        effectiveDate = loan.EffectiveDate?.ToString("yyyy-MM-dd"),
        //        loanType = loan.LoanTypes?.ToString() ?? "Unknown",
        //        loanPeriod = loan.LoanPeriod.ToString(),
        //        newLoanPermission = loan.NewLoanPermission,
        //        multipleTimeApproval = loan.MultipleTimeApproval,
        //        insPaymentMethod = (int)loan.InsPaymentMethod,
        //        loanSecurity = loan.LoanSecurity,
        //        description = loan.Description,
        //        isActive = loan.IsActive,
        //        permissionForEdit = loan.PermissionForEdit,
        //        permissionEditOptions = loan.PermissionEditOptions.HasValue ? (int)loan.PermissionEditOptions.Value : (int?)null,
        //        loanPolicy = loan.LoanPolicy.HasValue ? (int)loan.LoanPolicy.Value : (int?)null,
        //        minAmount = loan.MinAmount,
        //        maxAmount = loan.MaxAmount,
        //        minInstallment = loan.MinInstallment,
        //        maxInstallment = loan.MaxInstallment,
        //        isInterestEnabled = loan.IsInterestEnabled,

        //        documents = string.IsNullOrEmpty(loan.DocPath)
        //            ? new List<DocumentInfos>()
        //            : loan.DocPath.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(path => new DocumentInfos
        //            {
        //                Path = path,
        //                FileName = Path.GetFileName(path),
        //                Extension = Path.GetExtension(path).TrimStart('.').ToLower()
        //            }).ToList()
        //    }).ToList<object>();

        //    Console.WriteLine($"Mapped loans: {mappedLoans.Count}");
        //    return mappedLoans;
        //}

        private int CalculateMonthsBetween(DateTime startDate, DateTime endDate)
        {
            // Ensure both dates are in UTC for consistent calculation
            if (startDate.Kind != DateTimeKind.Utc)
                startDate = startDate.ToUniversalTime();
            if (endDate.Kind != DateTimeKind.Utc)
                endDate = endDate.ToUniversalTime();

            // Calculate total months
            int months = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month);

            // Adjust if end day is less than start day (partial month)
            if (endDate.Day < startDate.Day)
            {
                months--;
            }

            // Ensure non-negative result
            return Math.Max(0, months);
        }

        public async Task<object> GetLoanByIdReq(string loanId, string companyId, string employeeId, CancellationToken cancellationToken)
        {
            var loan = await _dbContext.LoanSetups
                .FirstOrDefaultAsync(loan => loan.Id == loanId && loan.CompanyId == companyId && !loan.IsDelete, cancellationToken);

            if (loan == null) return null;

            // Get employee salary data
            var empSalary = await _dbContext.Emp_Sals
                .Where(s => s.EmployeeId == employeeId)
                .FirstOrDefaultAsync(cancellationToken);

            double? calculatedAmount = null;
            string transformedFormula = null;

            if (!string.IsNullOrEmpty(loan.Formula) && empSalary != null)
            {
                // Get salary components for formula transformation (display purposes)
                var salaryComponents = await _dbContext.SalaryComponents
                    .Where(sc => sc.CompanyId == companyId && sc.IsActive)
                    .Select(sc => new { sc.ColumnName, sc.SalaryComponentName })
                    .ToListAsync(cancellationToken);

                var componentMap = salaryComponents.ToDictionary(
                    sc => sc.ColumnName,
                    sc => sc.SalaryComponentName,
                    StringComparer.OrdinalIgnoreCase
                );

                // Transform formula for display
                transformedFormula = componentMap.Aggregate(loan.Formula, (current, component) =>
                {
                    return Regex.Replace(current, $@"\b{Regex.Escape(component.Key)}\b", component.Value);
                });

                // Calculate actual amount using original formula
                try
                {
                    calculatedAmount = EvaluateFormula(loan.Formula, empSalary);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error evaluating formula: {ex.Message}");
                    calculatedAmount = null;
                }
            }

            // Create response object with null-safe handling - return null for null fields
            var result = new
            {
                loanId = loan.Id,
                loanType = loan.LoanType,
                amount = loan.Amount, // Can be null
                formula = transformedFormula, // Can be null
                calculatedAmount = calculatedAmount, // Can be null
                installment = loan.Installment,
                interestRate = loan.InterestRate, // Can be null
                                                  // Return null instead of 0 if InterestType is null
                interestType = loan.InterestType.HasValue ? (int?)loan.InterestType.Value : null,
                // Return null instead of 0 if InterestCalculationType is null
                interestCalculationType = loan.InterestCalculationType.HasValue ? (int?)loan.InterestCalculationType.Value : null,
                payPerMonth = loan.PayPerInstallment, // Can be null
                jobDuration = loan.JobDuration, // Can be null
                penaltyCost = loan.PenaltyCost, // Can be null
                docPath = loan.DocPath, // Can be null
                processingTime = loan.ProcessingTime, // Can be null
                loanSecurity = loan.LoanSecurity, // Can be null
                description = loan.Description, // Can be null
                newLoanPermission = loan.NewLoanPermission, // Can be null
                multipleTimeApproval = loan.MultipleTimeApproval, // Can be null
                                                                  // Return null instead of 0 if LoanTypes is null
                loanTypes = loan.LoanTypes.HasValue ? (int?)loan.LoanTypes.Value : null,
                loanPeriod = (int)loan.LoanPeriod,
                permissionForEdit = loan.PermissionForEdit, // Can be null
                                                            // Return null instead of 0 if PermissionEditOptions is null
                permissionEditOptions = loan.PermissionEditOptions.HasValue ? (int?)loan.PermissionEditOptions.Value : null,
                insPaymentMethod = (int)loan.InsPaymentMethod,
                // Return null or false if IsInterestEnabled is null
                isInterestEnabled = loan.IsInterestEnabled ?? false,
                // ✅ NEW: Add Loan Policy and Range fields
                loanPolicy = loan.LoanPolicy.HasValue ? (int?)loan.LoanPolicy.Value : null,
                minAmount = loan.MinAmount, // Can be null
                maxAmount = loan.MaxAmount, // Can be null
                minInstallment = loan.MinInstallment, // Can be null
                maxInstallment = loan.MaxInstallment // Can be null
            };

            return result;
        }

        private double EvaluateFormula(string formula, Emp_Sal empSalary)
        {
            try
            {
                // Dictionary to map column names to their values
                var salaryValues = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

                // Add Base salary
                salaryValues["Base"] = empSalary.Base;
                salaryValues["Final"] = empSalary.Final ?? 0;

                // Add earnings
                for (int i = 1; i <= 25; i++)
                {
                    var propertyName = $"earn{i}";
                    var value = GetPropertyValue(empSalary, propertyName);
                    salaryValues[propertyName] = value;
                }

                // Add additions
                for (int i = 1; i <= 25; i++)
                {
                    var propertyName = $"add{i}";
                    var value = GetPropertyValue(empSalary, propertyName);
                    salaryValues[propertyName] = value;
                }

                // Add deductions
                for (int i = 1; i <= 25; i++)
                {
                    var propertyName = $"ded{i}";
                    var value = GetPropertyValue(empSalary, propertyName);
                    salaryValues[propertyName] = value;
                }

                // Parse and evaluate the formula
                return ParseAndEvaluateFormula(formula, salaryValues);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error evaluating formula: {ex.Message}");
                return 0;
            }
        }

        // Helper method to get property value using reflection
        private double GetPropertyValue(object obj, string propertyName)
        {
            var property = obj.GetType().GetProperty(propertyName);
            if (property != null)
            {
                var value = property.GetValue(obj);
                if (value is double doubleValue)
                    return doubleValue;
                if (value != null && double.TryParse(value.ToString(), out double parsedValue))
                    return parsedValue;
            }
            return 0;
        }

        // Formula parser and evaluator
        private double ParseAndEvaluateFormula(string formula, Dictionary<string, double> values)
        {
            // Clean the formula
            formula = formula.Trim();

            // Split by spaces to get components
            var parts = formula.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 3)
            {
                throw new ArgumentException("Invalid formula format");
            }

            var componentName = parts[0];
            var operatorSymbol = parts[1];
            var valueText = parts[2];

            // Get the component value
            if (!values.ContainsKey(componentName))
            {
                throw new ArgumentException($"Component '{componentName}' not found");
            }

            double componentValue = values[componentName];
            double operandValue;

            // Handle percentage values
            if (valueText.EndsWith("%"))
            {
                var percentText = valueText.Substring(0, valueText.Length - 1);
                if (!double.TryParse(percentText, out double percentValue))
                {
                    throw new ArgumentException($"Invalid percentage value: {valueText}");
                }
                operandValue = percentValue / 100.0;
            }
            else
            {
                if (!double.TryParse(valueText, out operandValue))
                {
                    throw new ArgumentException($"Invalid numeric value: {valueText}");
                }
            }

            // Perform the operation
            switch (operatorSymbol)
            {
                case "*":
                    return componentValue * operandValue;
                case "+":
                    return componentValue + operandValue;
                case "-":
                    return componentValue - operandValue;
                case "/":
                    if (operandValue == 0)
                        throw new DivideByZeroException("Cannot divide by zero");
                    return componentValue / operandValue;
                default:
                    throw new ArgumentException($"Unsupported operator: {operatorSymbol}");
            }
        }



        public async Task<List<object>> GetLoanRequestsByCompanyIdAsync(string companyId, CancellationToken cancellationToken, string searchTerm, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Check if there are any approval levels for Loan Request
            var hasApprovalLevels = await _dbContext.approvalLevels
                .AnyAsync(al => al.ApprovalType == "Loan Request" && al.CompanyId == companyId, cancellationToken);

            var query = _dbContext.LoanRequests
                .Include(lr => lr.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(lr => lr.Emp)
                    .ThenInclude(e => e.Department)
                .Include(lr => lr.LoanSetup)
                .Where(lr => lr.CompanyId == companyId && !lr.IsDelete);

            // If approval levels exist, only show Pending requests
            if (hasApprovalLevels)
            {
                query = query.Where(lr => lr.Status == Status.Pending);
            }
            else
            {
                query = query.Where(lr => lr.Status == Status.Pending);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(lr =>
                        (lr.Emp.EmployeeCode != null && lr.Emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.FirstName != null && lr.Emp.FirstName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.LastName != null && lr.Emp.LastName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.Department != null && lr.Emp.Department.DeptName != null &&
                            lr.Emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.Designation != null && lr.Emp.Designation.DesigName != null &&
                            lr.Emp.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                        (lr.LoanSetup.LoanType != null && lr.LoanSetup.LoanType.ToLower().Contains(lowerTerm)) ||
                        (lr.Remarks != null && lr.Remarks.ToLower().Contains(lowerTerm))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    // Normalize the field name to handle both camelCase and PascalCase
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "employeecode":
                        case "employee code":
                            query = query.Where(lr => values.Contains(lr.Emp.EmployeeCode));
                            break;

                        case "employee":
                        case "employeename":
                            query = query.Where(lr => values.Any(v =>
                                ((lr.Emp.FirstName + " " + lr.Emp.LastName).ToLower().Contains(v.ToLower()) ||
                                 lr.Emp.FirstName.ToLower().Contains(v.ToLower()) ||
                                 lr.Emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;

                        case "loantype":  // ADD THIS CASE
                        case "loan type":
                            query = query.Where(lr => values.Any(v =>
                                lr.LoanSetup.LoanType.ToLower().Contains(v.ToLower())));
                            break;

                        case "principleamount":
                        case "amount":
                            var amountValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (amountValues.Any())
                            {
                                query = query.Where(lr => lr.LoanSetup.Amount.HasValue && amountValues.Contains(lr.LoanSetup.Amount.Value));
                            }
                            break;

                        case "totalloan":
                            var totalLoanValues = values
                                .Select(v => double.TryParse(v, out double parsedTotal) ? parsedTotal : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (totalLoanValues.Any())
                            {
                                query = query.Where(lr => lr.TotalLoan.HasValue && totalLoanValues.Contains(lr.TotalLoan.Value));
                            }
                            break;

                        case "installment":
                            var installmentValues = values
                                .Select(v => int.TryParse(v, out int parsedInstallment) ? parsedInstallment : (int?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (installmentValues.Any())
                            {
                                query = query.Where(lr => installmentValues.Contains(lr.Installment));
                            }
                            break;

                        case "payback":
                            var paybackValues = values
                                .Select(v => int.TryParse(v, out int parsedPayback) ? parsedPayback : (int?)null)
                                .Where(p => p.HasValue)
                                .Select(p => p.Value)
                                .ToList();

                            if (paybackValues.Any())
                            {
                                query = query.Where(lr => paybackValues.Contains((int)lr.Payback));
                            }
                            break;

                        case "inspaymentmethod":
                        case "paymentmethod":
                            var paymentMethodValues = values
                                .Select(v => int.TryParse(v, out int parsedMethod) ? parsedMethod : (int?)null)
                                .Where(p => p.HasValue)
                                .Select(p => p.Value)
                                .ToList();

                            if (paymentMethodValues.Any())
                            {
                                query = query.Where(lr => paymentMethodValues.Contains((int)lr.InsPaymentMethod));
                            }
                            break;

                        case "status":
                            var statusValues = values
                                .Select(v => int.TryParse(v, out int parsedStatus) ? parsedStatus : (int?)null)
                                .Where(s => s.HasValue)
                                .Select(s => s.Value)
                                .ToList();

                            if (statusValues.Any())
                            {
                                query = query.Where(lr => statusValues.Contains((int)lr.Status));
                            }
                            break;

                        case "remarks":
                            query = query.Where(lr => values.Any(v =>
                                lr.Remarks != null && lr.Remarks.ToLower().Contains(v.ToLower())));
                            break;
                    }
                }
            }

            var loanRequests = await query
                .Select(lr => new
                {
                    Id = lr.Id,
                    // Flat fields for filtering - IMPORTANT: Match the Tabulator field names
                    employeeCode = lr.Emp.EmployeeCode,
                    employeeName = lr.Emp.FirstName + " " + lr.Emp.LastName,
                    department = lr.Emp.Department.DeptName,
                    designation = lr.Emp.Designation.DesigName,
                    loanType = lr.LoanSetup.LoanType,
                    principleAmount = lr.PrincipleAmount,
                    totalLoan = lr.TotalLoan,
                    installment = lr.Installment,
                    payback = lr.Payback,
                    status = (int)lr.Status,
                    companyId = lr.CompanyId,
                    docPath = lr.DocPath,
                    startDate = lr.StartDate,
                    endDate = lr.EndDate,
                    insPaymentMethod = lr.InsPaymentMethod,
                    remarks = lr.Remarks,
                    // Nested objects for display
                    Emp = lr.Emp == null ? null : new
                    {
                        Id = lr.Emp.Id,
                        FirstName = lr.Emp.FirstName,
                        LastName = lr.Emp.LastName,
                        EmployeeCode = lr.Emp.EmployeeCode,
                        PhotoPath = string.IsNullOrEmpty(lr.Emp.PhotoPath)
                                   ? "/Media/Photos/default-user.jpg"
                                   : lr.Emp.PhotoPath,
                        Designation = lr.Emp.Designation == null ? null : new { DesigName = lr.Emp.Designation.DesigName },
                        Department = lr.Emp.Department == null ? null : new { DeptName = lr.Emp.Department.DeptName }
                    },
                    LoanSetup = lr.LoanSetup == null ? null : new
                    {
                        Id = lr.LoanSetup.Id,
                        LoanType = lr.LoanSetup.LoanType,
                        Amount = lr.LoanSetup.Amount,
                        Installment = lr.LoanSetup.Installment,
                        InterestRate = lr.LoanSetup.InterestRate
                    }
                })
                .ToListAsync(cancellationToken);

            return loanRequests.Cast<object>().ToList();
        }

        public async Task<bool> CreateLoanRequestAsync(LoanRequest request, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                // Validate company ID
                if (request.CompanyId != companyId)
                {
                    return false;
                }

                // Status is already set by the controller based on approval levels
                // Just save the request without additional approval logic
                await _dbContext.LoanRequests.AddAsync(request, cancellationToken);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateLoanStatusAsync(string loanId, string companyId, int status, string remarks, CancellationToken cancellationToken)
        {
            var loan = await _dbContext.LoanRequests
                .FirstOrDefaultAsync(lr => lr.Id == loanId && lr.CompanyId == companyId, cancellationToken);

            if (loan == null)
            {
                return false;
            }

            // Cast the int value to the Status enum
            loan.Status = (Status)status;

            // Update remarks if provided
            if (!string.IsNullOrEmpty(remarks))
            {
                loan.Remarks = remarks;
            }

            _dbContext.LoanRequests.Update(loan);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<List<LoanMain>> GetLoansByEmployeeIdAsync(string employeeId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanMains
                .Include(loan => loan.LoanRequest)
                .ThenInclude(lr => lr.LoanSetup)
                .Where(loan => loan.EmpId == employeeId && loan.CompanyId == companyId)
                .ToListAsync(cancellationToken);
        }



        public async Task<List<object>> GetLoanHaltRequestsAsync(
            string companyId,
            string? loanInstallmentId,
            string searchTerm = "",
            Dictionary<string, FilterDTO.FilterField> filters = null,
            CancellationToken cancellationToken = default)
        {
            // Check if there are any approval levels for Loan Halt Request
            var hasApprovalLevels = await _dbContext.approvalLevels
                .AnyAsync(al => al.ApprovalType == "Loan Halt Request" && al.CompanyId == companyId, cancellationToken);

            var query = _dbContext.Set<LoanHalt>()
                .Include(lh => lh.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(lh => lh.Emp)
                    .ThenInclude(e => e.Department)
                .Include(lh => lh.LoanMain)
                    .ThenInclude(lm => lm.LoanRequest)
                        .ThenInclude(lr => lr.LoanSetup)
                .Include(lh => lh.LoanInstallment)
                .Where(lh => lh.CompanyId == companyId);

            if (!string.IsNullOrEmpty(loanInstallmentId))
            {
                query = query.Where(lh => lh.LoanInstallmentId == loanInstallmentId);
            }

            // If approval levels exist, only show Pending requests
            if (hasApprovalLevels)
            {
                query = query.Where(lh => lh.Status == Status.Pending);
            }
            else
            {
                query = query.Where(lh => lh.Status == Status.Pending);
            }

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(lh =>
                        (lh.Emp.EmployeeCode != null && lh.Emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (lh.Emp.FirstName != null && lh.Emp.FirstName.ToLower().Contains(lowerTerm)) ||
                        (lh.Emp.LastName != null && lh.Emp.LastName.ToLower().Contains(lowerTerm)) ||
                        (lh.Emp.Department != null && lh.Emp.Department.DeptName != null &&
                            lh.Emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                        (lh.Emp.Designation != null && lh.Emp.Designation.DesigName != null &&
                            lh.Emp.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                        (lh.LoanMain.LoanRequest.LoanSetup != null && lh.LoanMain.LoanRequest.LoanSetup.LoanType != null &&
                            lh.LoanMain.LoanRequest.LoanSetup.LoanType.ToLower().Contains(lowerTerm))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;
                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "empcode":
                        case "emp. code":
                        case "employeecode":
                        case "employee code":
                            query = query.Where(lh => lh.Emp.EmployeeCode != null &&
                                values.Contains(lh.Emp.EmployeeCode));
                            break;

                        case "empname":
                        case "employeename":
                        case "employee name":
                            query = query.Where(lh => values.Any(v =>
                                (lh.Emp.FirstName != null && lh.Emp.LastName != null &&
                                 (lh.Emp.FirstName + " " + lh.Emp.LastName).ToLower().Contains(v.ToLower())) ||
                                (lh.Emp.FirstName != null && lh.Emp.FirstName.ToLower().Contains(v.ToLower())) ||
                                (lh.Emp.LastName != null && lh.Emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;

                        case "loanname":
                        case "loan name":
                        case "loantype":
                        case "loan type":
                            query = query.Where(lh => lh.LoanMain.LoanRequest.LoanSetup != null &&
                                lh.LoanMain.LoanRequest.LoanSetup.LoanType != null &&
                                values.Any(v => lh.LoanMain.LoanRequest.LoanSetup.LoanType.ToLower().Contains(v.ToLower())));
                            break;

                        case "principleamount":
                        case "principle amount":
                            var principleValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (principleValues.Any())
                            {
                                query = query.Where(lh => lh.LoanMain.LoanRequest.PrincipleAmount.HasValue &&
                                    principleValues.Contains(lh.LoanMain.LoanRequest.PrincipleAmount.Value));
                            }
                            break;

                        case "loanamount":
                        case "loan amount":
                            var loanAmountValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (loanAmountValues.Any())
                            {
                                query = query.Where(lh => lh.LoanMain.TotalLoan.HasValue &&
                                    loanAmountValues.Contains(lh.LoanMain.TotalLoan.Value));
                            }
                            break;

                        case "department":
                            query = query.Where(lh => lh.Emp.Department != null &&
                                lh.Emp.Department.DeptName != null &&
                                values.Any(v => lh.Emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                            break;

                        case "designation":
                            query = query.Where(lh => lh.Emp.Designation != null &&
                                lh.Emp.Designation.DesigName != null &&
                                values.Any(v => lh.Emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            break;

                        case "installmentmonth":
                        case "installment month":
                        case "loanprocessdate":
                        case "loan process date":
                            var processDateValues = values
                                .Select(v =>
                                {
                                    if (DateTime.TryParse(v, out DateTime parsedDate))
                                    {
                                        // Match by month and year only
                                        return new DateTime(parsedDate.Year, parsedDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                                    }
                                    return (DateTime?)null;
                                })
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (processDateValues.Any())
                            {
                                // LoanProcessDate is DateTime (not nullable), so no need for .HasValue
                                query = query.Where(lh =>
                                    processDateValues.Any(pd =>
                                        pd.Year == lh.LoanInstallment.LoanProcessDate.Year &&
                                        pd.Month == lh.LoanInstallment.LoanProcessDate.Month));
                            }
                            break;

                        case "status":
                            var statusValues = values.Select(v => int.TryParse(v, out int parsedStatus) ? parsedStatus : (int?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (statusValues.Any())
                            {
                                query = query.Where(lh => statusValues.Contains((int)lh.Status));
                            }
                            break;

                        case "remarks":
                            query = query.Where(lh => lh.Remarks != null &&
                                values.Any(v => lh.Remarks.ToLower().Contains(v.ToLower())));
                            break;
                    }
                }
            }

            var loanHalts = await query.Select(lh => new
            {
                id = lh.Id,
                empCode = lh.Emp.EmployeeCode,
                empName = $"{lh.Emp.FirstName} {lh.Emp.LastName}",
                photoPath = lh.Emp.PhotoPath,
                designation = lh.Emp.Designation.DesigName,
                department = lh.Emp.Department.DeptName,
                loanName = lh.LoanMain.LoanRequest.LoanSetup.LoanType,
                principleAmount = lh.LoanMain.LoanRequest.PrincipleAmount ?? 0,
                loanAmount = lh.LoanMain.TotalLoan ?? 0,
                docPath = lh.DocPath,
                status = lh.Status,
                loanProcessDate = lh.LoanInstallment.LoanProcessDate,
                remarks = lh.Remarks
            }).ToListAsync(cancellationToken);

            return loanHalts.Cast<object>().ToList();
        }

        public class LoanHaltTrackingDto // store the original dates
        {
            public string LoanHaltId { get; set; }
            public Dictionary<string, DateTime> OriginalEndDates { get; set; } = new();
        }

        public class LoanHaltStateManager
        {
            private static readonly ConcurrentDictionary<string, LoanHaltTrackingDto> _stateTracker = new();

            public static void StoreOriginalDates(string loanHaltId, List<LoanInstallment> installments)
            {
                var tracking = new LoanHaltTrackingDto
                {
                    LoanHaltId = loanHaltId,
                    OriginalEndDates = installments.ToDictionary(i => i.Id, i => i.InstallmentEndDate)
                };
                _stateTracker.AddOrUpdate(loanHaltId, tracking, (_, __) => tracking);
            }

            public static Dictionary<string, DateTime> GetOriginalDates(string loanHaltId)
            {
                return _stateTracker.TryGetValue(loanHaltId, out var tracking)
                    ? tracking.OriginalEndDates
                    : new Dictionary<string, DateTime>();
            }

            public static void ClearTracking(string loanHaltId)
            {
                _stateTracker.TryRemove(loanHaltId, out _);
            }
        }



        public async Task<bool> DocumentDownload(string filePath, string companyId, CancellationToken cancellationToken)
        {
            // Check if the document belongs to the company
            return await _dbContext.Set<LoanHalt>()
                .AnyAsync(lh => lh.CompanyId == companyId && lh.DocPath.Contains(filePath), cancellationToken);
        }

        public async Task<List<EmployeeWithLoanDto>> GetEmployeesWithLoansAsync(string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<LoanMain>()
                .Where(lm => lm.CompanyId == companyId)
                .Select(lm => new EmployeeWithLoanDto
                {
                    EmployeeId = lm.EmpId,
                    EmployeeCode = lm.Emp.EmployeeCode,
                    EmployeeName = $"{lm.Emp.FirstName} {lm.Emp.LastName}"
                })
                .Distinct()
                .ToListAsync(cancellationToken);
        }


        public async Task<List<LoanTypeDto>> GetLoanTypesForEmployeeAsync(string employeeId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<LoanMain>()
                .Where(lm => lm.EmpId == employeeId && lm.CompanyId == companyId)
                .Select(lm => new LoanTypeDto
                {
                    LoanRequestId = lm.LoanRequestId,
                    LoanType = lm.LoanRequest.LoanSetup.LoanType,
                    JoiningDate = lm.Emp.JoiningDate, // Assuming `Emp` is a navigation property in `LoanMain`
                    RemainingAmount = lm.RemainingAmount
                })
                .Distinct()
                .ToListAsync(cancellationToken);
        }

        public async Task<string> GetLoanMainIdByLoanRequestId(string loanRequestId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<LoanMain>()
                .Where(lm => lm.LoanRequestId == loanRequestId && lm.CompanyId == companyId)
                .Select(lm => lm.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddLoanReturnAsync(LoanReturn loanReturn, string companyId, CancellationToken cancellationToken)
        {
            loanReturn.CompanyId = companyId; // Ensure the companyId is set
            await _dbContext.Set<LoanReturn>().AddAsync(loanReturn, cancellationToken);
        }

        public async Task<List<object>> GetLoanReturnDataAsync(
     string companyId,
     CancellationToken cancellationToken,
     string searchTerm = "",
     Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            var query = _dbContext.Set<LoanReturn>()
                .Include(lr => lr.Emp)
                    .ThenInclude(emp => emp.Designation)
                .Include(lr => lr.Emp)
                    .ThenInclude(emp => emp.Department)
                .Include(lr => lr.LoanMain)
                    .ThenInclude(lm => lm.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                .Where(lr => lr.CompanyId == companyId && !lr.IsDelete);

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(lr =>
                        (lr.Emp.EmployeeCode != null && lr.Emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.FirstName != null && lr.Emp.FirstName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.LastName != null && lr.Emp.LastName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.Department != null && lr.Emp.Department.DeptName != null &&
                            lr.Emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.Designation != null && lr.Emp.Designation.DesigName != null &&
                            lr.Emp.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                        (lr.LoanMain.LoanRequest.LoanSetup != null && lr.LoanMain.LoanRequest.LoanSetup.LoanType != null &&
                            lr.LoanMain.LoanRequest.LoanSetup.LoanType.ToLower().Contains(lowerTerm)) ||
                        (lr.ReturnAmount != null && lr.ReturnAmount.ToString().ToLower().Contains(lowerTerm))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    // Normalize the field name to handle both camelCase and PascalCase
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;
                    if (values == null || !values.Any())
                        continue;
                    switch (field)
                    {
                        case "empcode":
                        case "emp. code":
                        case "employeecode":
                        case "employee code":
                            query = query.Where(lr => lr.Emp.EmployeeCode != null &&
                                values.Contains(lr.Emp.EmployeeCode));
                            break;
                        case "employeename":
                        case "employee name":
                            query = query.Where(lr => values.Any(v =>
                                (lr.Emp.FirstName != null && lr.Emp.LastName != null &&
                                 (lr.Emp.FirstName + " " + lr.Emp.LastName).ToLower().Contains(v.ToLower())) ||
                                (lr.Emp.FirstName != null && lr.Emp.FirstName.ToLower().Contains(v.ToLower())) ||
                                (lr.Emp.LastName != null && lr.Emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;
                        case "loantype":
                        case "loan type":
                        case "loanname":
                            query = query.Where(lr => lr.LoanMain.LoanRequest.LoanSetup != null &&
                                lr.LoanMain.LoanRequest.LoanSetup.LoanType != null &&
                                values.Any(v => lr.LoanMain.LoanRequest.LoanSetup.LoanType.ToLower().Contains(v.ToLower())));
                            break;
                        case "principleamount":
                        case "principle amount":
                            var principleValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (principleValues.Any())
                            {
                                query = query.Where(lr => lr.LoanMain.LoanRequest.LoanSetup != null &&
                                    lr.LoanMain.LoanRequest.LoanSetup.Amount.HasValue &&
                                    principleValues.Contains(lr.LoanMain.LoanRequest.LoanSetup.Amount.Value));
                            }
                            break;
                        case "returnamount":
                        case "return amount":
                            var returnValues = values
                                .Select(v => {
                                    // Try parsing as double, handling both decimal separators
                                    var normalized = v.Replace(",", "");
                                    return double.TryParse(normalized, out double parsedAmount) ? parsedAmount : (double?)null;
                                })
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            
                            Console.WriteLine($"Return Amount Filter - Parsed values: {string.Join(", ", returnValues)}");

                            if (returnValues.Any())
                            {
                                query = query.Where(lr => lr.ReturnAmount.HasValue &&
                                    returnValues.Any(rv => Math.Abs(lr.ReturnAmount.Value - rv) < 0.01)); // Use tolerance for floating point comparison
                            }
                            break;
                        case "department":
                            query = query.Where(lr => lr.Emp.Department != null &&
                                lr.Emp.Department.DeptName != null &&
                                values.Any(v => lr.Emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                            break;
                        case "designation":
                            query = query.Where(lr => lr.Emp.Designation != null &&
                                lr.Emp.Designation.DesigName != null &&
                                values.Any(v => lr.Emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            break;
                        case "joindate":
                        case "join date":
                            var joinDates = values
                                .Select(v =>
                                {
                                    if (DateTime.TryParse(v, out DateTime parsedDate))
                                    {
                                        var date = parsedDate.Date;
                                        return DateTime.SpecifyKind(date, DateTimeKind.Utc);
                                    }
                                    return (DateTime?)null;
                                })
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (joinDates.Any())
                            {
                                query = query.Where(lr => lr.Emp.JoiningDate.HasValue &&
                                    joinDates.Contains(DateTime.SpecifyKind(lr.Emp.JoiningDate.Value.Date, DateTimeKind.Utc)));
                            }
                            break;
                        case "returndate":
                        case "return date":
                            var returnDates = values
                                .Select(v =>
                                {
                                    if (DateTime.TryParse(v, out DateTime parsedDate))
                                    {
                                        var date = parsedDate.Date;
                                        return DateTime.SpecifyKind(date, DateTimeKind.Utc);
                                    }
                                    return (DateTime?)null;
                                })
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (returnDates.Any())
                            {
                                query = query.Where(lr => lr.ReturnDate.HasValue &&
                                    returnDates.Contains(DateTime.SpecifyKind(lr.ReturnDate.Value.Date, DateTimeKind.Utc)));
                            }
                            break;
                        case "enddate":
                        case "end date":
                            var endDates = values
                                .Select(v =>
                                {
                                    if (DateTime.TryParse(v, out DateTime parsedDate))
                                    {
                                        var date = parsedDate.Date;
                                        return DateTime.SpecifyKind(date, DateTimeKind.Utc);
                                    }
                                    return (DateTime?)null;
                                })
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (endDates.Any())
                            {
                                query = query.Where(lr => lr.LoanMain.LoanRequest.EndDate.HasValue &&
                                    endDates.Contains(DateTime.SpecifyKind(lr.LoanMain.LoanRequest.EndDate.Value.Date, DateTimeKind.Utc)));
                            }
                            break;
                        case "status":
                            // Assuming status is an enum/int; adjust based on actual type (e.g., string conversion if needed)
                            var statusValues = values.Select(v => int.TryParse(v, out int parsedStatus) ? parsedStatus : (int?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (statusValues.Any())
                            {
                                query = query.Where(lr => statusValues.Contains((int)lr.LoanMain.LoanRequest.Status));
                            }
                            break;
                    }
                }
            }

            var loanReturns = await query
                .Select(lr => new
                {
                    id = lr.Id,
                    empCode = lr.Emp.EmployeeCode,
                    employeeName = $"{lr.Emp.FirstName} {lr.Emp.LastName}",
                    photoPath = lr.Emp.PhotoPath ?? "default-avatar.png",
                    designation = lr.Emp.Designation.DesigName ?? "N/A",
                    department = lr.Emp.Department.DeptName ?? "N/A",
                    joinDate = lr.Emp.JoiningDate.HasValue ? lr.Emp.JoiningDate.Value.ToString("yyyy-MM-dd") : "N/A",
                    loanType = lr.LoanMain.LoanRequest.LoanSetup.LoanType,
                    principleAmount = lr.LoanMain.LoanRequest.LoanSetup.Amount ?? 0,
                    returnAmount = lr.ReturnAmount,
                    returnDate = lr.ReturnDate.HasValue ? lr.ReturnDate.Value.ToString("yyyy-MM-dd") : "N/A",
                    status = lr.LoanMain.LoanRequest.Status,
                    endDate = lr.LoanMain.LoanRequest.EndDate.HasValue ? lr.LoanMain.LoanRequest.EndDate.Value.ToString("yyyy-MM-dd") : "N/A"
                })
                .ToListAsync(cancellationToken);
            return loanReturns.Cast<object>().ToList();
        }

        public async Task<List<object>> GetOpenedLoansFromMainAsync(
            string companyId,
            CancellationToken cancellationToken,
            string searchTerm = "",
            Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            var query = _dbContext.LoanMains
                .Include(lm => lm.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                .Include(lm => lm.Emp)
                    .ThenInclude(e => e.Department)
                .Include(lm => lm.Emp)
                    .ThenInclude(e => e.Designation)
                .Where(lm => lm.CompanyId == companyId &&
                             lm.LoanRequest.Status == Status.Approved &&
                             !lm.IsDelete &&
                             lm.RemainingAmount > 0); // Only loans with remaining amount

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(lm =>
                        (lm.Emp.EmployeeCode != null && lm.Emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.FirstName != null && lm.Emp.FirstName.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.LastName != null && lm.Emp.LastName.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.Department != null && lm.Emp.Department.DeptName != null &&
                            lm.Emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.Designation != null && lm.Emp.Designation.DesigName != null &&
                            lm.Emp.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                        (lm.LoanRequest.LoanSetup != null && lm.LoanRequest.LoanSetup.LoanType != null &&
                            lm.LoanRequest.LoanSetup.LoanType.ToLower().Contains(lowerTerm))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    // Normalize the field name to handle both camelCase and PascalCase
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "empcode":
                        case "emp. code":
                        case "employeecode":
                        case "employee code":
                            query = query.Where(lm => lm.Emp.EmployeeCode != null &&
                                values.Contains(lm.Emp.EmployeeCode));
                            break;

                        case "employeename":
                        case "employee name":
                            query = query.Where(lm => values.Any(v =>
                                (lm.Emp.FirstName != null && lm.Emp.LastName != null &&
                                 (lm.Emp.FirstName + " " + lm.Emp.LastName).ToLower().Contains(v.ToLower())) ||
                                (lm.Emp.FirstName != null && lm.Emp.FirstName.ToLower().Contains(v.ToLower())) ||
                                (lm.Emp.LastName != null && lm.Emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;

                        case "loantype":
                        case "loan type":
                        case "loanname":
                            query = query.Where(lm => lm.LoanRequest.LoanSetup != null &&
                                lm.LoanRequest.LoanSetup.LoanType != null &&
                                values.Any(v => lm.LoanRequest.LoanSetup.LoanType.ToLower().Contains(v.ToLower())));
                            break;

                        case "principleamount":
                        case "principle amount":
                            var principleValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (principleValues.Any())
                            {
                                query = query.Where(lm => lm.LoanRequest.PrincipleAmount.HasValue &&
                                    principleValues.Contains(lm.LoanRequest.PrincipleAmount.Value));
                            }
                            break;

                        case "loanamount":
                        case "loan amount":
                            var loanAmountValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (loanAmountValues.Any())
                            {
                                query = query.Where(lm => lm.TotalLoan.HasValue &&
                                    loanAmountValues.Contains(lm.TotalLoan.Value));
                            }
                            break;

                        case "installments":
                        case "installment":
                            // Installment is a string, so compare as strings
                            query = query.Where(lm => lm.LoanRequest.LoanSetup != null &&
                                lm.LoanRequest.LoanSetup.Installment != null &&
                                values.Any(v => lm.LoanRequest.LoanSetup.Installment.Equals(v, StringComparison.OrdinalIgnoreCase)));
                            break;

                        case "amountrepaid":
                        case "amount repaid":
                        case "repaidamount":
                        case "repaid amount":
                            var repaidValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (repaidValues.Any())
                            {
                                query = query.Where(lm => lm.RepaidAmount.HasValue &&
                                    repaidValues.Contains(lm.RepaidAmount.Value));
                            }
                            break;

                        case "remainingamount":
                        case "remaining amount":
                        case "dueamount":
                        case "due amount":
                            var remainingValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (remainingValues.Any())
                            {
                                query = query.Where(lm => lm.RemainingAmount.HasValue &&
                                    remainingValues.Contains(lm.RemainingAmount.Value));
                            }
                            break;

                        case "department":
                            query = query.Where(lm => lm.Emp.Department != null &&
                                lm.Emp.Department.DeptName != null &&
                                values.Any(v => lm.Emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                            break;

                        case "designation":
                            query = query.Where(lm => lm.Emp.Designation != null &&
                                lm.Emp.Designation.DesigName != null &&
                                values.Any(v => lm.Emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            break;

                        case "startdate":
                        case "start date":
                            var startDates = values
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? parsedDate : (DateTime?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value.Date)
                                .ToList();

                            if (startDates.Any())
                            {
                                query = query.Where(lm => lm.LoanRequest.StartDate.HasValue &&
                                    startDates.Contains(lm.LoanRequest.StartDate.Value.Date));
                            }
                            break;

                        case "enddate":
                        case "end date":
                            var endDates = values
                                .Select(v => DateTime.TryParse(v, out DateTime parsedDate) ? parsedDate : (DateTime?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value.Date)
                                .ToList();

                            if (endDates.Any())
                            {
                                query = query.Where(lm => lm.LoanRequest.EndDate.HasValue &&
                                    endDates.Contains(lm.LoanRequest.EndDate.Value.Date));
                            }
                            break;

                        case "status":
                            // For opened loans, status is always "Approved"
                            query = query.Where(lm => values.Any(v => v.ToLower() == "approved" || v.ToLower() == "open"));
                            break;
                    }
                }
            }

            var openedLoans = await query
                .Select(lm => new
                {
                    id = lm.Id,
                    empCode = lm.Emp.EmployeeCode ?? "",
                    employeeName = (lm.Emp.FirstName ?? "") + " " + (lm.Emp.LastName ?? ""),
                    image = lm.Emp.PhotoPath ?? "",
                    designationName = lm.Emp.Designation != null ? lm.Emp.Designation.DesigName : "N/A",
                    department = lm.Emp.Department != null ? lm.Emp.Department.DeptName : "N/A",
                    loanType = lm.LoanRequest.LoanSetup != null ? (lm.LoanRequest.LoanSetup.LoanType ?? "N/A") : "N/A",
                    principleAmount = lm.LoanRequest.PrincipleAmount ?? 0,
                    loanAmount = lm.TotalLoan ?? 0,
                    installments = lm.LoanRequest.Installment.ToString(),
                    amountRepaid = lm.RepaidAmount ?? 0,
                    remainingAmount = lm.RemainingAmount ?? 0,
                    startDate = lm.LoanRequest.StartDate,
                    endDate = lm.LoanRequest.EndDate,
                    status = "Open"
                })
                .ToListAsync(cancellationToken);

            return openedLoans.Cast<object>().ToList();
        }

        public async Task<bool> DeleteLoanMainsAsync(string loanId, string companyId)
        {
            try
            {
                var loan = await _dbContext.LoanMains
                    .FirstOrDefaultAsync(l =>
                        l.Id == loanId &&
                        l.CompanyId == companyId &&
                        !l.IsDelete);

                if (loan == null)
                {
                    return false;
                }

                loan.IsDelete = true;
                loan.DateUpdated = DateTime.UtcNow;

                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return false;
            }
        }

        

        public async Task<(bool success, string message)> CloseLoanAsync(
    string loanReturnId,
    string companyId,
    CancellationToken cancellationToken)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                Console.WriteLine($"Starting CloseLoanAsync for loanReturnId: {loanReturnId}");

                var loanReturn = await _dbContext.LoanReturns
                    .Include(lr => lr.LoanMain)
                        .ThenInclude(lm => lm.LoanRequest)
                    .Include(lr => lr.LoanMain)
                        .ThenInclude(lm => lm.LoanInstallment)
                    .FirstOrDefaultAsync(lr => lr.Id == loanReturnId && lr.CompanyId == companyId, cancellationToken);

                if (loanReturn == null)
                {
                    Console.WriteLine("Loan return record not found");
                    return (false, "Loan return record not found.");
                }

                Console.WriteLine($"Found loan return with amount: {loanReturn.ReturnAmount}");

                var loanMain = loanReturn.LoanMain;
                var loanRequest = loanMain.LoanRequest;
                if (loanRequest.Status == Status.Closed) return (false, "Loan is already closed.");

                // Get unpaid installments in order
                var unpaidInstallments = loanMain.LoanInstallment
                    .Where(li => !li.IsPaid && !li.IsDelete)
                    .OrderBy(li => li.InstallmentNumber)
                    .ToList();

                Console.WriteLine($"Found {unpaidInstallments.Count} unpaid installments");

                double returnAmount = loanReturn.ReturnAmount ?? 0;
                double remainingReturnAmount = Math.Round(returnAmount, 2);

                // Tolerance for floating-point comparison (0.01 = 1 cent)
                const double TOLERANCE = 0.01;

                // Distribute return amount
                foreach (var installment in unpaidInstallments)
                {
                    if (remainingReturnAmount <= TOLERANCE) break;

                    double originalAmount = Math.Round(installment.InstAmountPerMonth, 2);
                    double amountToPay = Math.Round(Math.Min(remainingReturnAmount, originalAmount), 2);

                    Console.WriteLine($"Processing Installment #{installment.InstallmentNumber}:");
                    Console.WriteLine($"  Original Amount: {originalAmount}");
                    Console.WriteLine($"  Amount to Pay from Return: {amountToPay}");
                    Console.WriteLine($"  Remaining Return Amount: {remainingReturnAmount}");

                    // Set ReturnAmountDistributed
                    double currentDistributed = installment.ReturnAmountDistributed ?? 0;
                    installment.ReturnAmountDistributed = Math.Round(currentDistributed + amountToPay, 2);

                    Console.WriteLine($"  ReturnAmountDistributed set to: {installment.ReturnAmountDistributed}");

                    // Calculate new installment amount
                    double newAmount = Math.Round(originalAmount - amountToPay, 2);

                    // 🔥 FIX: Use tolerance check instead of exact equality
                    if (newAmount <= TOLERANCE)
                    {
                        // Round to exactly zero to avoid floating-point errors
                        installment.InstAmountPerMonth = 0;
                        installment.IsPaid = true;
                        installment.PaidOn = loanReturn.ReturnDate;
                        installment.EndingBalance = 0; // Ensure ending balance is exactly zero
                        Console.WriteLine($"  Installment marked as PAID (amount within tolerance: {newAmount})");
                    }
                    else
                    {
                        installment.InstAmountPerMonth = newAmount;
                        installment.IsPaid = false;
                        installment.PaidOn = null;
                        Console.WriteLine($"  Installment remains unpaid with amount: {newAmount}");
                    }

                    remainingReturnAmount = Math.Round(remainingReturnAmount - amountToPay, 2);
                    installment.DateUpdated = DateTime.UtcNow;

                    _dbContext.Entry(installment).State = EntityState.Modified;
                }

                Console.WriteLine("Saving changes to database...");

                var saveResult = await _dbContext.SaveChangesAsync(cancellationToken);
                Console.WriteLine($"SaveChanges result: {saveResult} rows affected");

                // Update LoanMain RepaidAmount with the return amount
                double currentRepaidAmount = Math.Round(loanMain.RepaidAmount ?? 0, 2);
                double totalReturnAmountUsed = Math.Round(returnAmount - remainingReturnAmount, 2);

                loanMain.RepaidAmount = Math.Round(currentRepaidAmount + totalReturnAmountUsed, 2);
                //loanMain.RemainingAmount = Math.Round((loanMain.TotalLoan ?? 0) - loanMain.RepaidAmount, 2);
                loanMain.RemainingAmount = Math.Round(
    ((double)(loanMain.TotalLoan ?? 0)) - (loanMain.RepaidAmount ?? 0),
    2
);

                // 🔥 FIX: Use tolerance check for remaining amount
                if (loanMain.RemainingAmount <= TOLERANCE)
                {
                    loanMain.RemainingAmount = 0;
                    Console.WriteLine("  LoanMain remaining amount rounded to zero (within tolerance)");
                }

                loanMain.DateUpdated = DateTime.UtcNow;

                Console.WriteLine($"Updated LoanMain RepaidAmount: {currentRepaidAmount} + {totalReturnAmountUsed} = {loanMain.RepaidAmount}");
                Console.WriteLine($"Updated LoanMain RemainingAmount: {loanMain.RemainingAmount}");

                // Update LoanRequest status
                loanRequest.Status = Status.Closed;
                loanRequest.EndDate = loanReturn.ReturnDate;
                loanRequest.DateUpdated = DateTime.UtcNow;

                _dbContext.Entry(loanRequest).State = EntityState.Modified;
                _dbContext.Entry(loanMain).State = EntityState.Modified;

                await _dbContext.SaveChangesAsync(cancellationToken);

                Console.WriteLine("LoanRequest status updated to Closed (8)");

                await transaction.CommitAsync(cancellationToken);
                Console.WriteLine("Transaction committed successfully");

                // Verification
                var updatedInstallments = await _dbContext.LoanInstallments
                    .Where(li => unpaidInstallments.Select(ui => ui.Id).Contains(li.Id))
                    .Select(li => new {
                        li.Id,
                        li.InstallmentNumber,
                        li.ReturnAmountDistributed,
                        li.InstAmountPerMonth,
                        li.IsPaid
                    })
                    .ToListAsync(cancellationToken);

                Console.WriteLine("Verification - Updated installments:");
                foreach (var inst in updatedInstallments)
                {
                    Console.WriteLine($"  Installment #{inst.InstallmentNumber}: " +
                                    $"ReturnDistributed={inst.ReturnAmountDistributed}, " +
                                    $"Remaining={inst.InstAmountPerMonth}, " +
                                    $"IsPaid={inst.IsPaid}");
                }

                // Verify LoanMain update
                var updatedLoanMain = await _dbContext.LoanMains
                    .FirstOrDefaultAsync(lm => lm.Id == loanMain.Id, cancellationToken);

                Console.WriteLine($"Final LoanMain Verification - " +
                                $"RepaidAmount: {updatedLoanMain?.RepaidAmount}, " +
                                $"RemainingAmount: {updatedLoanMain?.RemainingAmount}");

                return (true, "Loan closed successfully with return amount tracking.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CloseLoanAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                await transaction.RollbackAsync(cancellationToken);
                return (false, $"Error processing loan closure: {ex.Message}");
            }
        }

        public async Task<IEnumerable<LoanHistoryDto>> GetLoanHistoryByEmployeeIdAsync(
    string employeeId,
    string companyId,
    CancellationToken cancellationToken)
        {
            return await _dbContext.LoanRequests
                .Include(lr => lr.LoanSetup)
                .Include(lr => lr.Emp)
                .Where(lr =>
                    lr.EmpId == employeeId &&
                    lr.CompanyId == companyId)
                .Select(lr => new LoanHistoryDto
                {
                    LoanId = lr.Id.ToString(),
                    LoanName = lr.LoanSetup.LoanType,
                    LoanAmount = lr.TotalLoan ?? 0,
                    // FIXED: Use lr.Installment from LoanRequest table instead of LoanSetup
                    Installments = lr.Installment,
                    StartDate = lr.StartDate,
                    ClosedDate = lr.EndDate,
                    Status = lr.Status.ToString(),
                    StatusCode = (int)lr.Status
                })
                .ToListAsync(cancellationToken);
        }


        public async Task<IEnumerable<LoanInstallmentDto>> GetLoanInstallmentsAsync(
     string loanId, string employeeId, string companyId, CancellationToken cancellationToken)
        {
            // First, get the LoanMain record
            var loanMain = await _dbContext.LoanMains
                .FirstOrDefaultAsync(lm =>
                    lm.LoanRequestId == loanId &&
                    lm.EmpId == employeeId &&
                    lm.CompanyId == companyId,
                    cancellationToken);

            if (loanMain == null)
                return Enumerable.Empty<LoanInstallmentDto>();

            // Get all installments for this loan, including soft-deleted ones
            return await _dbContext.LoanInstallments
                .Where(li =>
                    li.LoanMainId == loanMain.Id &&
                    li.EmpId == employeeId &&
                    li.CompanyId == companyId)
                .OrderBy(li => li.InstallmentNumber)
                .Select(li => new LoanInstallmentDto
                {
                    InstallmentNo = li.InstallmentNumber,
                    PaidAmount = li.InstallmentAmount,
                    PaidOn = li.PaidOn,
                    Status = li.IsDelete ? "Halted" : (li.IsPaid ? "Paid" : "Not Paid")
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> SoftDeleteLoanReturnAsync(string loanReturnId, string companyId, CancellationToken cancellationToken)
        {
            var loanReturn = await _dbContext.LoanReturns
                .FirstOrDefaultAsync(lr => lr.Id == loanReturnId && lr.CompanyId == companyId, cancellationToken);

            if (loanReturn == null)
            {
                return false;
            }

            loanReturn.IsDelete = true;
            _dbContext.LoanReturns.Update(loanReturn);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<List<LoanInstallment>> GetLoanInstallmentsAsync(string loanMainId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanInstallments
                .Where(x => x.LoanMainId == loanMainId)
                .OrderBy(x => x.InstallmentNumber)
                .ToListAsync(cancellationToken);
        }

        public async Task<Status> GetLoanHaltStatusAsync(string loanMainId, CancellationToken cancellationToken)
        {
            var loanHalt = await _dbContext.LoanHalts
                .Where(x => x.LoanMainId == loanMainId)
                .FirstOrDefaultAsync(cancellationToken);

            return loanHalt?.Status ?? Status.NotStarted;
        }

        public async Task<IEnumerable<OpenLoanDto>> GetOpenLoansAsync(string employeeId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanMains
                .Include(l => l.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                .Where(l => l.EmpId == employeeId &&
                           l.CompanyId == companyId &&
                           l.LoanRequest.Status == Status.Approved)
                .Select(l => new OpenLoanDto
                {
                    Id = l.Id,
                    LoanType = l.LoanRequest.LoanSetup.LoanType,
                    LoanAmount = l.TotalLoan,
                    PaidAmount = l.RepaidAmount,
                    DueAmount = l.RemainingAmount,
                    LoanStartDate = l.LoanRequest.StartDate,
                    EndDate = l.LoanRequest.EndDate
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<LoanSummaryDto> GetLoanSummaryAsync(string employeeId, string companyId, CancellationToken cancellationToken)
        {
            var loans = await _dbContext.LoanMains
                .Include(l => l.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                .Where(l => l.EmpId == employeeId &&
                           l.CompanyId == companyId &&
                           l.LoanRequest.Status == Status.Approved)
                .ToListAsync(cancellationToken);

            return new LoanSummaryDto
            {
                UniqueLoanTypes = loans.Select(l => l.LoanRequest.LoanSetup.LoanType).Distinct().Count(),
                TotalLoans = loans.Count,
                TotalAmount = loans.Sum(l => l.TotalLoan ?? 0),
                TotalPaidAmount = loans.Sum(l => l.RepaidAmount ?? 0),
                TotalDueAmount = loans.Sum(l => l.RemainingAmount ?? 0)
            };
        }

        public async Task<LoanSummaryDto> GetAdminLoanSummaryAsync(string companyId, CancellationToken cancellationToken)
        {

            var loanSummary = await _dbContext.LoanMains
           .Include(lm => lm.LoanRequest) // Ensure LoanRequest is loaded
           .Where(lm => lm.CompanyId == companyId && lm.LoanRequest != null && lm.LoanRequest.Status == Status.Approved)
           .GroupBy(lm => 1)
           .Select(g => new LoanSummaryDto
           {
               UniqueLoanTypes = g.Select(lm => lm.LoanRequest.LoanSetup.LoanType).Distinct().Count(),
               TotalLoans = g.Count(),
               TotalAmount = g.Sum(lm => (double)(lm.TotalLoan ?? 0)),   // Ensure non-null value
               TotalPaidAmount = g.Sum(lm => (double)(lm.RepaidAmount ?? 0)),
               TotalDueAmount = g.Sum(lm => (double)(lm.RemainingAmount ?? 0)),
               TotalEmployees = g.Select(lm => lm.LoanRequest.EmpId).Distinct().Count()
           })
           .FirstOrDefaultAsync(cancellationToken);

            return loanSummary ?? new LoanSummaryDto();
        }

        public async Task<(bool canTake, string restrictingLoanType)> CanTakeNewLoanAsync(string employeeId, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                // Get all approved loans for the employee
                var activeLoan = await _dbContext.LoanRequests
                    .Include(lr => lr.LoanSetup)
                    .Where(lr =>
                        lr.EmpId == employeeId &&
                        lr.CompanyId == companyId &&
                        lr.Status == Status.Approved &&
                        lr.LoanSetup.NewLoanPermission == false)
                    .FirstOrDefaultAsync(cancellationToken);

                if (activeLoan != null)
                {
                    return (false, activeLoan.LoanSetup.LoanType ?? "existing");
                }

                return (true, string.Empty);
            }
            catch
            {
                return (false, "unknown");
            }
        }

        public async Task<bool> CanTakeLoanAgainAsync(string employeeId, string loanSetupId, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                // Get loan setup details
                var loanSetup = await _dbContext.LoanSetups
                    .FirstOrDefaultAsync(ls => ls.Id == loanSetupId && ls.CompanyId == companyId, cancellationToken);

                if (loanSetup == null || !loanSetup.MultipleTimeApproval.HasValue || loanSetup.MultipleTimeApproval.Value)
                {
                    return true; // If MultipleTimeApproval is true or null, allow the loan
                }

                // Check if user has any approved loans of this type
                var existingLoan = await _dbContext.LoanRequests
                    .AnyAsync(lr =>
                        lr.EmpId == employeeId &&
                        lr.LoanSetupId == loanSetupId &&
                        lr.CompanyId == companyId &&
                        lr.Status == Status.Approved,
                        cancellationToken);

                return !existingLoan; // Return false if an approved loan exists
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> HasPendingLoanAsync(string employeeId, string loanSetupId, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                // Check if user has any pending loans of this type
                var hasPendingLoan = await _dbContext.LoanRequests
                    .AnyAsync(lr =>
                        lr.EmpId == employeeId &&
                        lr.LoanSetupId == loanSetupId &&
                        lr.CompanyId == companyId &&
                        lr.Status == Status.Pending,
                        cancellationToken);

                return hasPendingLoan; // Return true if a pending loan exists
            }
            catch
            {
                return true; // Assume there is a pending loan to prevent duplicate requests
            }
        }

        public async Task<List<object>> GetAllClosedLoansAsync(
            string companyId,
            CancellationToken cancellationToken,
            string searchTerm = "",
            Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            var query = _dbContext.LoanRequests
                .Include(lr => lr.LoanSetup)
                .Include(lr => lr.Emp)
                    .ThenInclude(e => e.Department)
                .Include(lr => lr.Emp)
                    .ThenInclude(e => e.Designation)
                .Where(lr => lr.CompanyId == companyId && lr.Status == Status.Closed && !lr.IsDelete);

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(lr =>
                        (lr.Emp.EmployeeCode != null && lr.Emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.FirstName != null && lr.Emp.FirstName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.LastName != null && lr.Emp.LastName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.Department != null && lr.Emp.Department.DeptName != null &&
                            lr.Emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                        (lr.Emp.Designation != null && lr.Emp.Designation.DesigName != null &&
                            lr.Emp.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                        (lr.LoanSetup != null && lr.LoanSetup.LoanType != null &&
                            lr.LoanSetup.LoanType.ToLower().Contains(lowerTerm))
                    );
                }
            }

            // Apply filters
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    // Normalize the field name to handle both camelCase and PascalCase
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;

                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "empcode":
                        case "emp. code":
                        case "employeecode":
                        case "employee code":
                            query = query.Where(lr => lr.Emp.EmployeeCode != null &&
                                values.Contains(lr.Emp.EmployeeCode));
                            break;

                        case "employeename":
                        case "employee name":
                            query = query.Where(lr => values.Any(v =>
                                (lr.Emp.FirstName != null && lr.Emp.LastName != null &&
                                 (lr.Emp.FirstName + " " + lr.Emp.LastName).ToLower().Contains(v.ToLower())) ||
                                (lr.Emp.FirstName != null && lr.Emp.FirstName.ToLower().Contains(v.ToLower())) ||
                                (lr.Emp.LastName != null && lr.Emp.LastName.ToLower().Contains(v.ToLower()))));
                            break;

                        case "loantype":
                        case "loan type":
                        case "loanname":
                            query = query.Where(lr => lr.LoanSetup != null &&
                                lr.LoanSetup.LoanType != null &&
                                values.Any(v => lr.LoanSetup.LoanType.ToLower().Contains(v.ToLower())));
                            break;

                        case "principleamount":
                        case "principle amount":
                            var principleValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (principleValues.Any())
                            {
                                query = query.Where(lr => lr.LoanSetup != null &&
                                    lr.LoanSetup.Amount.HasValue &&
                                    principleValues.Contains(lr.LoanSetup.Amount.Value));
                            }
                            break;

                        case "loanamount":
                        case "loan amount":
                            var loanAmountValues = values
                                .Select(v => double.TryParse(v, out double parsedAmount) ? parsedAmount : (double?)null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (loanAmountValues.Any())
                            {
                                query = query.Where(lr => lr.TotalLoan.HasValue &&
                                    loanAmountValues.Contains(lr.TotalLoan.Value));
                            }
                            break;

                        case "installments":
                        case "installment":
                            // FIXED: Use ToLower() instead of StringComparison
                            var lowerInstallments = values.Select(v => v.ToLower()).ToList();
                            query = query.Where(lr => lr.LoanSetup != null &&
                                lr.LoanSetup.Installment != null &&
                                lowerInstallments.Contains(lr.LoanSetup.Installment.ToLower()));
                            break;

                        case "department":
                            query = query.Where(lr => lr.Emp.Department != null &&
                                lr.Emp.Department.DeptName != null &&
                                values.Any(v => lr.Emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                            break;

                        case "designation":
                            query = query.Where(lr => lr.Emp.Designation != null &&
                                lr.Emp.Designation.DesigName != null &&
                                values.Any(v => lr.Emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            break;

                        case "startdate":
                        case "start date":
                            var startDates = values
                                .Select(v => {
                                    if (DateTime.TryParse(v, out DateTime parsedDate))
                                    {
                                        // 🔹 Convert to UTC to avoid PostgreSQL timezone errors
                                        return DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc).Date;
                                    }
                                    return (DateTime?)null;
                                })
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (startDates.Any())
                            {
                                query = query.Where(lr => lr.StartDate.HasValue &&
                                    startDates.Contains(
                                        DateTime.SpecifyKind(lr.StartDate.Value.Date, DateTimeKind.Utc)
                                    ));
                            }
                            break;

                        case "closeddate":
                        case "closed date":
                        case "closedon":
                        case "closed on":
                            var closedDates = values
                                .Select(v => {
                                    if (DateTime.TryParse(v, out DateTime parsedDate))
                                    {
                                        // 🔹 Convert to UTC to avoid PostgreSQL timezone errors
                                        return DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc).Date;
                                    }
                                    return (DateTime?)null;
                                })
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();

                            if (closedDates.Any())
                            {
                                query = query.Where(lr => lr.EndDate.HasValue &&
                                    closedDates.Contains(
                                        DateTime.SpecifyKind(lr.EndDate.Value.Date, DateTimeKind.Utc)
                                    ));
                            }
                            break;

                        case "status":
                            // For closed loans, status is always "Closed"
                            query = query.Where(lr => values.Any(v => v.ToLower() == "closed"));
                            break;
                    }
                }
            }

            var closedLoans = await query
                .Select(lr => new
                {
                    // Flat fields for filtering - IMPORTANT: Match the Tabulator field names
                    empCode = lr.Emp.EmployeeCode ?? "",
                    employeeName = (lr.Emp.FirstName ?? "") + " " + (lr.Emp.LastName ?? ""),
                    imagePath = lr.Emp.PhotoPath ?? "",
                    designation = lr.Emp.Designation != null ? lr.Emp.Designation.DesigName : "N/A",
                    department = lr.Emp.Department != null ? lr.Emp.Department.DeptName : "N/A",
                    loanName = lr.LoanSetup != null ? (lr.LoanSetup.LoanType ?? "N/A") : "N/A",
                    principleAmount = lr.LoanSetup != null ? (lr.LoanSetup.Amount ?? 0) : 0,
                    loanAmount = lr.TotalLoan ?? 0,
                    installments = lr.LoanSetup != null ? (lr.LoanSetup.Installment ?? "") : "",
                    startDate = lr.StartDate,
                    closedDate = lr.EndDate,
                    status = "Closed"
                })
                .ToListAsync(cancellationToken);

            return closedLoans.Cast<object>().ToList();
        }
       
        public async Task<LoanRequest> GetLoanRequestByIdAndCompanyIdAsync(string id, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanRequests
                .Include(lr => lr.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(lr => lr.Emp)
                    .ThenInclude(e => e.Department)
                .Include(lr => lr.LoanSetup)
                .FirstOrDefaultAsync(lr => lr.Id == id && lr.CompanyId == companyId, cancellationToken);
        }
        public void UpdateLoanRequest(LoanRequest loanRequest)
        {
            _dbContext.LoanRequests.Update(loanRequest);
        }


        public async Task<IEnumerable<FileDownloadDto>> GetLoanFiles(string loanId)
        {
            var loan = await _dbContext.LoanSetups
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan == null || string.IsNullOrEmpty(loan.DocPath))
                return Enumerable.Empty<FileDownloadDto>();

            return loan.DocPath.Split(',')
                .Select(path => new FileDownloadDto
                {
                    FilePath = path.Trim(),
                    FileName = Path.GetFileName(path)
                })
                .ToList();
        }

        public async Task<LoanRequestDto> GetLoanRequestFilesAsync(string loanRequestId)
        {
            var query = from lr in _dbContext.LoanRequests
                        where lr.Id == loanRequestId
                        select new LoanRequestDto
                        {
                            Id = lr.Id,
                            DocPath = lr.DocPath
                        };

            return await query.FirstOrDefaultAsync();
        }

        public async Task<object> GetLoanDetailsByIdAsync(string loanMainId, string companyId, CancellationToken cancellationToken)
        {
            var loan = await _dbContext.LoanMains
                .Include(lm => lm.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(lm => lm.Emp)
                    .ThenInclude(e => e.Department)
                .Include(lm => lm.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                .Include(lm => lm.LoanInstallment)
                .Where(lm => lm.Id == loanMainId && lm.Emp.CompanyId == companyId)
                .FirstOrDefaultAsync(cancellationToken);

            if (loan == null)
            {
                return null;
            }

            return new
            {
                loanTotalAmount = loan.TotalLoan ?? 0,
                principleAmount = loan.LoanRequest?.PrincipleAmount ?? 0,
                loanType = loan.LoanRequest?.LoanSetup?.LoanType ?? "N/A",
                startDate = loan.StartDate?.ToString("yyyy-MM-dd") ?? "N/A",
                endDate = loan.ClosedOn?.ToString("yyyy-MM-dd") ?? "N/A",
                amountRepaid = loan.RepaidAmount ?? 0,
                remainingAmount = loan.RemainingAmount ?? 0,
                employeeName = loan.Emp != null ? $"{loan.Emp.FirstName} {loan.Emp.LastName}" : "Unknown",
                empCode = loan.Emp?.EmployeeCode ?? "N/A",
                designationName = loan.Emp?.Designation?.DesigName ?? "N/A",
                departmentName = loan.Emp?.Department?.DeptName ?? "N/A",
                insPaymentMethod = (int?)loan.LoanRequest?.InsPaymentMethod ?? 0,
                installments = loan.LoanInstallment
                    .Where(i => !i.IsDelete)
                    .OrderBy(i => i.LoanProcessDate)
                    .Select(i => new
                    {
                        id = i.Id,
                        installmentNumber = i.InstallmentNumber,
                        installmentStartDate = i.InstallmentStartDate.ToString("yyyy-MM-dd"),
                        installmentEndDate = i.InstallmentEndDate.ToString("yyyy-MM-dd"),
                        amount = i.InstAmountPerMonth,
                        isPaid = i.IsPaid,
                        paidOn = i.PaidOn.HasValue ? i.PaidOn.Value.ToString("yyyy-MM-dd") : null,
                        beginningBalance = i.BeginningBalance,
                        endingBalance = i.EndingBalance,
                        principle = i.Principle ?? 0,
                        interest = i.Interest ?? 0,
                        installmentAmount = i.InstallmentAmount, // Add this for reference
                        returnAmountDistributed = i.ReturnAmountDistributed ?? 0
                    })
            };
        }


        public async Task<(bool success, string message)> UpdateLoanInstallmentStatusAsync(
    string loanInstallmentId,
    bool isPaid,
    DateTime? paidOn,
    double amount,
    double? beginningBalance,
    double? endingBalance,
    string companyId,
    CancellationToken cancellationToken)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var installment = await _dbContext.LoanInstallments
                    .FirstOrDefaultAsync(li =>
                        li.Id == loanInstallmentId &&
                        li.CompanyId == companyId,
                        cancellationToken);
                if (installment == null)
                {
                    return (false, "Loan installment not found or does not belong to the current company.");
                }

                var loanMain = await _dbContext.LoanMains
                    .FirstOrDefaultAsync(lm =>
                        lm.Id == installment.LoanMainId,
                        cancellationToken);
                if (loanMain == null)
                {
                    return (false, "Loan main record not found.");
                }

                // Check for skipped installments when trying to mark as paid
                if (isPaid && !installment.IsPaid)
                {
                    var hasSkippedInstallments = await _dbContext.LoanInstallments
                        .AnyAsync(li =>
                            li.LoanMainId == installment.LoanMainId &&
                            li.InstallmentNumber < installment.InstallmentNumber &&
                            !li.IsPaid &&
                            !li.IsDelete,
                            cancellationToken);

                    if (hasSkippedInstallments)
                    {
                        var skippedInstallments = await _dbContext.LoanInstallments
                            .Where(li =>
                                li.LoanMainId == installment.LoanMainId &&
                                li.InstallmentNumber < installment.InstallmentNumber &&
                                !li.IsPaid &&
                                !li.IsDelete)
                            .Select(li => li.InstallmentNumber)
                            .OrderBy(num => num)
                            .ToListAsync(cancellationToken);

                        var skippedNumbers = string.Join(", ", skippedInstallments);
                        return (false, $"Warning: You are trying to pay installment #{installment.InstallmentNumber} but have unpaid previous installments: #{skippedNumbers}. Please pay previous installments first.");
                    }
                }

                var loanRequest = await _dbContext.LoanRequests
                    .FirstOrDefaultAsync(lr =>
                        lr.Id == loanMain.LoanRequestId,
                        cancellationToken);
                if (loanRequest == null)
                {
                    return (false, "Loan request record not found.");
                }

                var loanSetup = await _dbContext.LoanSetups
                    .FirstOrDefaultAsync(ls =>
                        ls.Id == loanRequest.LoanSetupId,
                        cancellationToken);
                if (loanSetup == null)
                {
                    return (false, "Loan setup record not found.");
                }

                // Calculate the remaining loan amount excluding the current installment
                var totalRepaidAmount = await _dbContext.LoanInstallments
                    .Where(li =>
                        li.LoanMainId == installment.LoanMainId &&
                        li.IsPaid &&
                        li.Id != loanInstallmentId)
                    .SumAsync(li => li.InstAmountPerMonth, cancellationToken);

                var remainingAmount = loanMain.TotalLoan - totalRepaidAmount;

                // If this is the last installment, ensure the paid amount matches the remaining amount
                var nextInstallments = await _dbContext.LoanInstallments
                    .Where(li =>
                        li.LoanMainId == installment.LoanMainId &&
                        !li.IsPaid &&
                        li.InstallmentNumber > installment.InstallmentNumber)
                    .OrderBy(li => li.InstallmentNumber)
                    .ToListAsync(cancellationToken);

                // Calculate extra amount paid
                var originalInstallmentAmount = installment.InstAmountPerMonth;
                var extraAmount = isPaid ? amount - originalInstallmentAmount : 0;

                // Update current installment with ALL fields including balances
                installment.IsPaid = isPaid;
                installment.PaidOn = isPaid ?
                    (paidOn.HasValue ? DateTime.SpecifyKind(paidOn.Value, DateTimeKind.Utc) : DateTime.UtcNow)
                    : null;
                installment.InstAmountPerMonth = Math.Round(amount, 2); // ✅ Round here
                installment.BeginningBalance = Math.Round(beginningBalance ?? 0, 2); // ✅ Round here
                installment.EndingBalance = Math.Round(endingBalance ?? 0, 2);

                await _dbContext.SaveChangesAsync(cancellationToken);

                // Distribute extra amount to subsequent unpaid installments
                if (isPaid && extraAmount > 0 && nextInstallments.Count > 0)
                {
                    var remainingExtra = extraAmount;
                    var paidOnDate = installment.PaidOn ?? DateTime.UtcNow;

                    foreach (var nextInstallment in nextInstallments)
                    {
                        if (remainingExtra <= 0) break;

                        var newAmount = Math.Max(0, nextInstallment.InstAmountPerMonth - remainingExtra);
                        remainingExtra -= (nextInstallment.InstAmountPerMonth - newAmount);
                        nextInstallment.InstAmountPerMonth = newAmount;

                        // If the installment amount becomes 0, mark it as paid
                        if (newAmount == 0)
                        {
                            nextInstallment.IsPaid = true;
                            nextInstallment.PaidOn = paidOnDate;
                        }

                        await _dbContext.SaveChangesAsync(cancellationToken);
                    }
                }

                // Apply penalty if conditions are met
                if (isPaid && loanSetup.EnableOverduePenalty == true && installment.InsPayMethod == "1" &&
                    installment.PaidOn.HasValue && installment.PaidOn.Value.Date > installment.InstallmentEndDate.Date)
                {
                    var penaltyInstallment = await _dbContext.LoanInstallments
                        .Where(li =>
                            li.LoanMainId == installment.LoanMainId &&
                            !li.IsPaid &&
                            li.InstallmentNumber == installment.InstallmentNumber + 1 &&
                            !li.IsPenaltyApplied)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (penaltyInstallment != null && loanSetup.PenaltyCost.HasValue)
                    {
                        var penaltyPercentage = loanSetup.PenaltyCost.Value / 100;
                        var penaltyAmount = penaltyInstallment.InstAmountPerMonth * penaltyPercentage;
                        penaltyInstallment.InstAmountPerMonth += penaltyAmount;
                        penaltyInstallment.IsPenaltyApplied = true;
                        await _dbContext.SaveChangesAsync(cancellationToken);
                    }
                }

                // Update loan main amounts without modifying TotalLoan
                totalRepaidAmount = await _dbContext.LoanInstallments
                    .Where(li =>
                        li.LoanMainId == installment.LoanMainId &&
                        li.IsPaid)
                    .SumAsync(li => li.InstAmountPerMonth, cancellationToken);

                loanMain.RepaidAmount = totalRepaidAmount;
                loanMain.RemainingAmount = loanMain.TotalLoan - totalRepaidAmount;
                await _dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
                return (true, "Installment status and amount updated successfully.");
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }


        public async Task<LoanSetupDto> GetLoanSetupFilesAsync(string loanSetupId)
        {
            var loanSetup = await _dbContext.LoanSetups
                .Where(ls => ls.Id == loanSetupId)
                .Select(ls => new LoanSetupDto
                {
                    Id = ls.Id,
                    DocPath = ls.DocPath,
                    Documents = new List<LoanSetupDocumentDto>()
                })
                .FirstOrDefaultAsync();

            if (loanSetup != null && !string.IsNullOrEmpty(loanSetup.DocPath))
            {
                loanSetup.Documents = loanSetup.DocPath
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrEmpty(p))
                    .Select(p => new LoanSetupDocumentDto
                    {
                        Path = p.Replace("\\", "/"),
                        FileName = Path.GetFileName(p),
                        Extension = Path.GetExtension(p)
                    })
                    .ToList();
            }

            return loanSetup;
        }

        public async Task<LoanHaltDto> GetLoanHaltFilesAsync(string loanHaltId)
        {
            var loanHalt = await _dbContext.LoanHalts
                .Where(lh => lh.Id == loanHaltId)
                .Select(lh => new LoanHaltDto
                {
                    Id = lh.Id,
                    DocPath = lh.DocPath,
                    Documents = new List<LoanHaltDocumentDto>()
                })
                .FirstOrDefaultAsync();

            if (loanHalt != null && !string.IsNullOrEmpty(loanHalt.DocPath))
            {
                loanHalt.Documents = loanHalt.DocPath
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrEmpty(p))
                    .Select(p => new LoanHaltDocumentDto
                    {
                        Path = p.Replace("\\", "/"),
                        FileName = Path.GetFileName(p),
                        Extension = Path.GetExtension(p)
                    })
                    .ToList();
            }
            return loanHalt;
        }

        public async Task<LoanDetailsDto> GetLoanDetailsAsync(string loanMainId, string employeeId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanMains
                .Include(l => l.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                .Include(l => l.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(l => l.LoanInstallment)
                .Where(l => l.Id == loanMainId &&
                           l.EmpId == employeeId &&
                           l.CompanyId == companyId)
                .Select(l => new LoanDetailsDto
                {
                    LoanMainId = l.Id,
                    TotalLoan = l.TotalLoan ?? 0,
                    LoanType = l.LoanRequest.LoanSetup.LoanType,
                    StartDate = l.LoanRequest.StartDate ?? DateTime.MinValue,
                    EndDate = l.LoanRequest.EndDate ?? DateTime.MinValue,
                    AmountRepaid = l.RepaidAmount ?? 0,
                    RemainingAmount = l.RemainingAmount ?? 0,
                    EmployeeName = $"{l.Emp.FirstName} {l.Emp.LastName}".Trim(),
                    EmployeeCode = l.Emp.EmployeeCode,
                    Designation = l.Emp.Designation != null ? l.Emp.Designation.DesigName : string.Empty,
                    LoanSetupAmount = l.LoanRequest.LoanSetup.Amount ?? 0,
                    InterestRate = l.LoanRequest.InterestRate ?? 0,
                    TotalInterest = l.LoanRequest.TotalInterest ?? 0,
                    // New mappings for installment
                    InstallmentStartDate = l.LoanInstallment
                        .Where(i => !i.IsPaid)
                        .OrderBy(i => i.InstallmentStartDate)
                        .Select(i => i.InstallmentStartDate)
                        .FirstOrDefault(),
                    HasActiveInstallment = l.LoanInstallment.Any(i => !i.IsPaid)
                })
                .FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<bool> SaveLoanReturnAsync(LoanReturn loanReturn, string companyId, CancellationToken cancellationToken)
        {
            if (loanReturn.CompanyId != companyId)
            {
                return false; // Prevent saving if companyId does not match
            }

            // Additional validation to prevent duplicate returns
            var existingReturn = await _dbContext.LoanReturns
                .AnyAsync(lr => lr.LoanMainId == loanReturn.LoanMainId &&
                               lr.EmpId == loanReturn.EmpId &&
                               lr.CompanyId == companyId &&
                               !lr.IsDelete,
                         cancellationToken);

            if (existingReturn)
            {
                return false; // Return already exists
            }

            await _dbContext.LoanReturns.AddAsync(loanReturn, cancellationToken);
            var result = await _dbContext.SaveChangesAsync(cancellationToken);
            return result > 0;
        }

        public async Task<(bool success, string message, bool requiresFurtherApproval)> ApproveLoanRequestAndCreateLoanMainAsync(
    string loanRequestId,
    string companyId,
    string userId,
    CancellationToken cancellationToken)
        {
            try
            {
                var loanRequest = await _dbContext.LoanRequests
                    .Include(lr => lr.LoanSetup)
                    .Include(lr => lr.Emp)
                    .FirstOrDefaultAsync(lr =>
                        lr.Id == loanRequestId &&
                        lr.CompanyId == companyId,
                        cancellationToken);
                if (loanRequest == null || loanRequest.LoanSetup == null)
                    return (false, "Loan request not found", false);

                // Get principle amount from LoanRequest, fallback to LoanSetup if needed
                double principleAmount = loanRequest.PrincipleAmount ?? loanRequest.LoanSetup.Amount ?? 0;
                double totalLoan = loanRequest.TotalLoan ?? 0;
                double totalInterest = loanRequest.TotalInterest ?? 0;

                // Create new LoanMain entry
                var loanMain = new LoanMain
                {
                    EmpId = loanRequest.EmpId,
                    LoanRequestId = loanRequest.Id,
                    StartDate = loanRequest.StartDate,
                    ClosedOn = loanRequest.EndDate,
                    TotalLoan = totalLoan,
                    RemainingAmount = totalLoan,
                    RepaidAmount = 0,
                    InsNumber = loanRequest.Installment,
                    CompanyId = companyId,
                    CreatedByUserId = userId,
                    DateAdded = DateTime.UtcNow
                };

                await _dbContext.LoanMains.AddAsync(loanMain, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                // Create loan installments (handles both interest and no-interest scenarios)
                var installments = await GenerateLoanInstallments(loanMain, loanRequest, cancellationToken);
                await _dbContext.LoanInstallments.AddRangeAsync(installments, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                // Calculate RepaidAmount and RemainingAmount
                double totalRepaidAmount = await CalculateRepaidAmount(loanMain.Id, cancellationToken);
                loanMain.RepaidAmount = totalRepaidAmount;
                loanMain.RemainingAmount = loanMain.TotalLoan - totalRepaidAmount;
                await _dbContext.SaveChangesAsync(cancellationToken);

                // Update loan request status to Approved
                loanRequest.Status = Status.Approved;
                await _dbContext.SaveChangesAsync(cancellationToken);

                return (true, "Loan approved successfully", false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in loan approval: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        private async Task<List<LoanInstallment>> GenerateLoanInstallments(LoanMain loanMain, LoanRequest loanRequest, CancellationToken cancellationToken)
        {
            var installments = new List<LoanInstallment>();
            var totalInstallments = loanMain.InsNumber.Value;
            var currentStartDate = loanMain.StartDate.Value;
            var endDate = loanMain.ClosedOn.Value;

            // Get the company's salary setup
            var salarySetup = await _dbContext.salarySetups
                .FirstOrDefaultAsync(ss => ss.CompanyId == loanMain.CompanyId, cancellationToken)
                ?? new SalarySetup { ProcessDate = 0, IsLastDayProcess = false, IsEndDayLastDay = false };

            // Determine months per installment based on Payback (only used for Monthly)
            int monthsPerInstallment = loanRequest.Payback switch
            {
                Payback.EveryMonth => 1,
                Payback.EveryThreeMonths => 3,
                Payback.EverySixMonths => 6,
                _ => 1
            };

            // Get loan setup details
            var loanSetup = await _dbContext.LoanSetups
                .FirstOrDefaultAsync(ls => ls.Id == loanRequest.LoanSetupId, cancellationToken);
            if (loanSetup == null)
            {
                throw new InvalidOperationException("Loan setup not found");
            }

            // Use PrincipleAmount from LoanRequest (this is the original loan amount)
            double principalAmount = loanRequest.PrincipleAmount ?? loanSetup.Amount ?? 0;
            double interestRate = loanRequest.InterestRate ?? loanSetup.InterestRate ?? 0;
            double totalInterest = loanRequest.TotalInterest ?? 0;
            double totalLoan = loanRequest.TotalLoan ?? 0;

            bool hasInterest = loanSetup.IsInterestEnabled == true && totalInterest > 0;

            Console.WriteLine($"Installment Generation - Principal: {principalAmount}, TotalInterest: {totalInterest}, TotalLoan: {totalLoan}, HasInterest: {hasInterest}");

            List<InstallmentCalculation> installmentCalculations = new List<InstallmentCalculation>();

            if (hasInterest)
            {
                if (loanSetup.InterestCalculationType == InterestInputType.Amount) // Fixed Amount
                {
                    installmentCalculations = CalculateFixedAmountInstallments(principalAmount, totalInterest, totalInstallments);
                }
                else if (loanSetup.InterestCalculationType == InterestInputType.Rate) // Rate/Percentage
                {
                    if (loanSetup.InterestType == InterestType.FixedAmount) // Simple Interest
                    {
                        installmentCalculations = CalculateSimpleInterestInstallments(principalAmount, totalInterest, totalInstallments);
                    }
                    else if (loanSetup.InterestType == InterestType.Previous) // Reducing Balance
                    {
                        installmentCalculations = CalculateReducingBalanceInstallments(principalAmount, interestRate / 100, totalInstallments);
                    }
                }
            }
            else
            {
                installmentCalculations = CalculateNoInterestInstallments(principalAmount, totalInstallments);
            }

            // Verify total
            double calculatedTotal = installmentCalculations.Sum(c => c.TotalPayment);
            if (Math.Abs(calculatedTotal - totalLoan) > 1.00)
            {
                Console.WriteLine($"Warning: Calculated total {calculatedTotal} doesn't match expected total {totalLoan}");
            }

            // Create installment records
            for (int i = 0; i < totalInstallments; i++)
            {
                var calculation = installmentCalculations[i];

                DateTime installmentStartDate;
                DateTime installmentEndDate;

                var loanPeriod = loanSetup.LoanPeriod; // Monthly = 0, Weekly = 1, Quarterly = 2

                if (loanPeriod == LoanPeriod.Weekly)
                {
                    // Weekly: each installment = 7 days
                    installmentStartDate = i == 0
                        ? currentStartDate
                        : currentStartDate.AddDays(7 * i);

                    installmentEndDate = i == totalInstallments - 1
                        ? endDate
                        : installmentStartDate.AddDays(6); // 7-day period: start to start+6
                }
                else if (loanPeriod == LoanPeriod.Quartarly)
                {
                    // Quarterly: each installment = 3 months
                    installmentStartDate = i == 0
                        ? currentStartDate
                        : currentStartDate.AddMonths(3 * i);

                    installmentEndDate = i == totalInstallments - 1
                        ? endDate
                        : installmentStartDate.AddMonths(3).AddDays(-1); // Same as frontend: -1 day
                }
                else // Monthly (default) - unchanged, already working correctly
                {
                    installmentStartDate = i == 0
                        ? currentStartDate
                        : currentStartDate.AddMonths(monthsPerInstallment * i);

                    installmentEndDate = i == totalInstallments - 1
                        ? endDate
                        : installmentStartDate.AddMonths(monthsPerInstallment).AddDays(-1);
                }

                // Strip time and ensure UTC
                installmentStartDate = DateTime.SpecifyKind(installmentStartDate.Date, DateTimeKind.Utc);
                installmentEndDate = DateTime.SpecifyKind(installmentEndDate.Date, DateTimeKind.Utc);

                // Determine LoanProcessDate (based on salary setup)
                DateTime loanProcessDate = salarySetup.IsLastDayProcess
                    ? GetLastDayOfMonth(installmentStartDate.Year, installmentStartDate.Month)
                    : new DateTime(
                        installmentStartDate.Year,
                        installmentStartDate.Month,
                        Math.Min(salarySetup.ProcessDate > 0 ? salarySetup.ProcessDate : 1,
                                DateTime.DaysInMonth(installmentStartDate.Year, installmentStartDate.Month)),
                        0, 0, 0, DateTimeKind.Utc);

                var installment = new LoanInstallment
                {
                    Id = Guid.NewGuid().ToString(),
                    EmpId = loanMain.EmpId,
                    LoanMainId = loanMain.Id,
                    InstallmentNumber = i + 1,
                    InstallmentStartDate = installmentStartDate,
                    InstallmentEndDate = installmentEndDate,
                    InstallmentAmount = Math.Round(calculation.TotalPayment, 2),
                    InstAmountPerMonth = Math.Round(calculation.TotalPayment, 2),
                    BeginningBalance = Math.Round(calculation.BeginningBalance, 2),
                    EndingBalance = Math.Round(calculation.EndingBalance, 2),
                    Principle = Math.Round(calculation.PrincipalAmount, 2),
                    Interest = Math.Round(calculation.InterestAmount, 2),
                    LoanProcessDate = loanProcessDate,
                    IsPaid = false,
                    PaidOn = null,
                    CompanyId = loanMain.CompanyId,
                    CreatedByUserId = loanMain.CreatedByUserId,
                    DateAdded = DateTime.UtcNow,
                    InsPayMethod = loanRequest.InsPaymentMethod == InsPaymentMethod.WithSalary ? "0" : "1"
                };

                installments.Add(installment);

                Console.WriteLine($"Created Installment {i + 1}: " +
                                 $"Start={installmentStartDate:dd MMM yyyy}, " +
                                 $"End={installmentEndDate:dd MMM yyyy}, " +
                                 $"BeginningBalance={calculation.BeginningBalance}, " +
                                 $"Payment={calculation.TotalPayment}, " +
                                 $"Interest={calculation.InterestAmount}, " +
                                 $"Principal={calculation.PrincipalAmount}, " +
                                 $"EndingBalance={calculation.EndingBalance}");
            }

            return installments;
        }


        // No Interest calculation
        private List<InstallmentCalculation> CalculateNoInterestInstallments(double principal, int totalInstallments)
        {
            var calculations = new List<InstallmentCalculation>();

            // Simple calculation - principal divided equally across installments
            double installmentPayment = Math.Round(principal / totalInstallments, 2);
            double principalPerInstallment = installmentPayment; // All payment goes to principal
            double interestPerInstallment = 0; // No interest

            double runningBalance = Math.Round(principal, 2); // Start with just the principal

            for (int i = 0; i < totalInstallments; i++)
            {
                double principalPayment = principalPerInstallment;
                double interestPayment = 0; // No interest
                double totalPayment = installmentPayment;
                // For last installment, adjust to ensure total matches exactly
                if (i == totalInstallments - 1)
                {
                    totalPayment = Math.Round(runningBalance, 2);
                    principalPayment = totalPayment;
                }

                double endingBalance = Math.Round(runningBalance - totalPayment, 2);

                calculations.Add(new InstallmentCalculation
                {
                    InstallmentNumber = i + 1,
                    BeginningBalance = runningBalance,
                    InterestAmount = Math.Round(interestPayment, 2), // ✅ Round here
                    PrincipalAmount = Math.Round(principalPayment, 2), // ✅ Round here
                    TotalPayment = Math.Round(totalPayment, 2),
                    EndingBalance = endingBalance
                });

                runningBalance = endingBalance;
            }

            Console.WriteLine($"No Interest Calculation - Principal: {principal}, Total Installments: {totalInstallments}, Installment Payment: {installmentPayment}");

            return calculations;
        }

        public class InstallmentCalculation
        {
            public int InstallmentNumber { get; set; }
            public double BeginningBalance { get; set; }
            public double InterestAmount { get; set; }
            public double PrincipalAmount { get; set; }
            public double TotalPayment { get; set; }
            public double EndingBalance { get; set; }
        }

        // ✅ NEW: Simple Interest calculation (for Rate + Fixed Amount interest type)
        private List<InstallmentCalculation> CalculateSimpleInterestInstallments(double principal, double totalInterest, int totalInstallments)
        {
            var calculations = new List<InstallmentCalculation>();

            double totalLoan = Math.Round(principal + totalInterest, 2);
            double installmentPayment = Math.Round(totalLoan / totalInstallments, 2);
            double interestPerInstallment = Math.Round(totalInterest / totalInstallments, 2);
            double principalPerInstallment = Math.Round(principal / totalInstallments, 2);

            double runningBalance = totalLoan;

            for (int i = 0; i < totalInstallments; i++)
            {
                double principalPayment = principalPerInstallment;
                double interestPayment = interestPerInstallment;
                double totalPayment = installmentPayment;
                // For last installment, adjust to ensure total matches exactly
                if (i == totalInstallments - 1)
                {
                    totalPayment = Math.Round(runningBalance, 2);
                    principalPayment = Math.Round(totalPayment - interestPayment, 2);
                }
                double endingBalance = Math.Round(runningBalance - totalPayment, 2);

                calculations.Add(new InstallmentCalculation
                {
                    InstallmentNumber = i + 1,
                    BeginningBalance = Math.Round(runningBalance, 2),
                    InterestAmount = Math.Round(interestPayment, 2),
                    PrincipalAmount = Math.Round(principalPayment, 2),
                    TotalPayment = Math.Round(totalPayment, 2),
                    EndingBalance = endingBalance
                });

                runningBalance = endingBalance;
            }

            Console.WriteLine($"Simple Interest Calculation - Principal: {principal}, Total Interest: {totalInterest}, Total Loan: {totalLoan}, Installments: {totalInstallments}");

            return calculations;
        }

        private List<InstallmentCalculation> CalculateFixedAmountInstallments(double principal, double totalInterest, int totalInstallments)
        {
            var calculations = new List<InstallmentCalculation>();

            double totalLoan = Math.Round(principal + totalInterest, 2);
            double installmentPayment = Math.Round(totalLoan / totalInstallments, 2);
            double interestPerInstallment = Math.Round(totalInterest / totalInstallments, 2);
            double principalPerInstallment = Math.Round(principal / totalInstallments, 2);

            double runningBalance = totalLoan;

            for (int i = 0; i < totalInstallments; i++)
            {
                double principalPayment = principalPerInstallment;
                double interestPayment = interestPerInstallment;
                double totalPayment = installmentPayment;
                // For last installment, adjust to ensure total matches exactly
                if (i == totalInstallments - 1)
                {
                    totalPayment = Math.Round(runningBalance, 2);
                    principalPayment = Math.Round(totalPayment - interestPayment, 2);
                }

                double endingBalance = Math.Round(runningBalance - totalPayment, 2);

                calculations.Add(new InstallmentCalculation
                {
                    InstallmentNumber = i + 1,
                    BeginningBalance = Math.Round(runningBalance, 2),
                    InterestAmount = Math.Round(interestPayment, 2),
                    PrincipalAmount = Math.Round(principalPayment, 2),
                    TotalPayment = Math.Round(totalPayment, 2),
                    EndingBalance = endingBalance
                });

                runningBalance = endingBalance;
            }

            Console.WriteLine($"Fixed Amount Calculation - Principal: {principal}, Total Interest: {totalInterest}, Total Loan: {totalLoan}, Installments: {totalInstallments}");

            return calculations;
        }


        private List<InstallmentCalculation> CalculateReducingBalanceInstallments(double principal, double interestRate, int totalInstallments)
        {
            var calculations = new List<InstallmentCalculation>();

            double principalPerInstallment = Math.Round(principal / totalInstallments, 2);
            double runningPrincipal = principal;
            double totalInterest = 0;

            // First calculate total interest
            for (int i = 0; i < totalInstallments; i++)
            {
                double interestForPeriod = Math.Round(runningPrincipal * interestRate, 2);
                totalInterest += interestForPeriod;
                runningPrincipal -= principalPerInstallment;
            }

            totalInterest = Math.Round(totalInterest, 2);
            double totalLoan = Math.Round(principal + totalInterest, 2);
            double installmentPayment = Math.Round(totalLoan / totalInstallments, 2);

            // Reset for installment breakdown
            runningPrincipal = principal;
            double runningBalance = totalLoan;

            for (int i = 0; i < totalInstallments; i++)
            {
                double interestPayment = Math.Round(runningPrincipal * interestRate, 2);
                double principalPayment = principalPerInstallment;
                double totalPayment = Math.Round(principalPayment + interestPayment, 2);
                // For last installment, adjust to ensure total matches exactly
                if (i == totalInstallments - 1)
                {
                    totalPayment = Math.Round(runningBalance, 2);
                    principalPayment = Math.Round(totalPayment - interestPayment, 2);
                }

                double endingBalance = Math.Round(runningBalance - totalPayment, 2);

                calculations.Add(new InstallmentCalculation
                {
                    InstallmentNumber = i + 1,
                    BeginningBalance = Math.Round(runningBalance, 2),
                    InterestAmount = Math.Round(interestPayment, 2),
                    PrincipalAmount = Math.Round(principalPayment, 2),
                    TotalPayment = Math.Round(totalPayment, 2),
                    EndingBalance = endingBalance
                });

                runningPrincipal = Math.Round(runningPrincipal - principalPerInstallment, 2);
                runningBalance = endingBalance;
            }

            Console.WriteLine($"Reducing Balance Calculation - Principal: {principal}, Total Loan: {totalLoan}, Total Interest: {totalInterest}, Installments: {totalInstallments}");

            return calculations;
        }



//        Installment-wise breakdown:
//- Principal per installment = 1000 ÷ 4 = 250

//Installment 1: Interest on 1000 = 1000 × 10% = 100
//Installment 2: Interest on 750  = 750 × 10% = 75
//Installment 3: Interest on 500  = 500 × 10% = 50
//Installment 4: Interest on 250  = 250 × 10% = 25

//Total Interest = 100 + 75 + 50 + 25 = 250

//Total Loan = 1000 + 250 = 1250

//Payment Per Installment = 1250 ÷ 4 = 312.50



        /// ////////////////////
   


//        1. Fixed Amount(10 Tk as Fixed Interest)
//When interest is a fixed amount rather than a percentage, the calculation is straightforward:

//text
//Total Interest = Interest Amount × Installments
//               = 10 × 4 = 40

//Total Loan = Principal + Total Interest
//           = 1000 + 40 = 1040

//Payment Per Installment = Total Loan ÷ Installments
//                        = 1040 ÷ 4 = 260
//2.On Previous Amount(10 Tk per Installment)
//Even though it's called "On Previous Amount," when the interest is a fixed amount (not a percentage), each installment has the same interest charge:

//text
//Installment - wise breakdown:
//-Principal per installment = 1000 ÷ 4 = 250
//- Interest per installment = 10(fixed amount)

//Installment 1: 250(principal) + 10(interest) = 260
//Installment 2: 250 + 10 = 260
//Installment 3: 250 + 10 = 260
//Installment 4: 250 + 10 = 260

//Total Interest = 10 × 4 = 40
//Total Loan = 1000 + 40 = 1040


        private async Task<double> CalculateRepaidAmount(string loanMainId, CancellationToken cancellationToken)
        {
            var installments = await _dbContext.LoanInstallments
                .Where(i => i.LoanMainId == loanMainId)
                .ToListAsync(cancellationToken);

            double totalRepaidAmount = 0;

            // Group installments by InstallmentNumber to process each installment
            var groupedInstallments = installments.GroupBy(i => i.InstallmentNumber);

            foreach (var installmentGroup in groupedInstallments)
            {
                // Check if all monthly segments for this installment are explicitly paid
                bool allPaid = installmentGroup.All(i => i.IsPaid);

                if (allPaid)
                {
                    // If all monthly segments are paid, add the full installment amount
                    totalRepaidAmount += installmentGroup.First().InstallmentAmount;
                }
                else
                {
                    // Calculate partial payments based on explicitly paid monthly segments
                    foreach (var installment in installmentGroup)
                    {
                        if (installment.IsPaid)
                        {
                            // Only add the monthly amount if IsPaid is true
                            totalRepaidAmount += installment.InstAmountPerMonth;
                        }
                    }
                }
            }

            return totalRepaidAmount;
        }


        private int CalculateMonthsElapsed(DateTime startDate, DateTime endDate)
        {
            int months = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

            // Adjust for partial months
            if (endDate.Day < startDate.Day)
            {
                months--;
            }

            return Math.Max(0, months);
        }


        // Create a new method to calculate monthly deductions for a given installment
        private double CalculateMonthlyDeduction(LoanInstallment installment, LoanRequest loanRequest)
        {
            int paybackMonths = loanRequest.Payback switch
            {
                Payback.EveryMonth => 1,
                Payback.EveryThreeMonths => 3,
                Payback.EverySixMonths => 6,
                _ => 1
            };

            // Calculate the monthly deduction amount
            return installment.InstallmentAmount / paybackMonths;
        }

        // Unchanged helper methods
        private (bool hasPaymentDate, DateTime? paymentDate) CalculatePaymentDateByProcessDate(int processDate, DateTime startDate, DateTime endDate)
        {
            if (processDate <= 0)
            {
                return (false, null);
            }

            // First, check start month
            DateTime processDateInStartMonth = GetProcessDateInMonth(processDate, startDate.Year, startDate.Month);
            if (processDateInStartMonth >= startDate && processDateInStartMonth <= endDate)
            {
                return (true, processDateInStartMonth);
            }

            // Check end month
            DateTime processDateInEndMonth = GetProcessDateInMonth(processDate, endDate.Year, endDate.Month);
            if (processDateInEndMonth >= startDate && processDateInEndMonth <= endDate)
            {
                return (true, processDateInEndMonth);
            }

            // Check months in between
            var currentMonth = startDate.AddMonths(1);
            while (currentMonth.Year < endDate.Year ||
                  (currentMonth.Year == endDate.Year && currentMonth.Month < endDate.Month))
            {
                DateTime processDateInCurrentMonth = GetProcessDateInMonth(processDate, currentMonth.Year, currentMonth.Month);
                if (processDateInCurrentMonth >= startDate && processDateInCurrentMonth <= endDate)
                {
                    return (true, processDateInCurrentMonth);
                }
                currentMonth = currentMonth.AddMonths(1);
            }

            return (false, null);
        }

        private (bool hasPaymentDate, DateTime? paymentDate) CalculatePaymentDateByLastDayOfMonth(DateTime startDate, DateTime endDate)
        {
            // First, check start month's last day
            DateTime lastDayOfStartMonth = GetLastDayOfMonth(startDate.Year, startDate.Month);
            if (lastDayOfStartMonth >= startDate && lastDayOfStartMonth <= endDate)
            {
                return (true, lastDayOfStartMonth);
            }

            // Check end month's last day
            DateTime lastDayOfEndMonth = GetLastDayOfMonth(endDate.Year, endDate.Month);
            if (lastDayOfEndMonth >= startDate && lastDayOfEndMonth <= endDate)
            {
                return (true, lastDayOfEndMonth);
            }

            // Check months in between
            var currentMonth = startDate.AddMonths(1);
            while (currentMonth.Year < endDate.Year ||
                  (currentMonth.Year == endDate.Year && currentMonth.Month < endDate.Month))
            {
                DateTime lastDayOfCurrentMonth = GetLastDayOfMonth(currentMonth.Year, currentMonth.Month);
                if (lastDayOfCurrentMonth >= startDate && lastDayOfCurrentMonth <= endDate)
                {
                    return (true, lastDayOfCurrentMonth);
                }
                currentMonth = currentMonth.AddMonths(1);
            }

            return (false, null);
        }

        private DateTime GetProcessDateInMonth(int processDate, int year, int month)
        {
            // Ensure we don't exceed the number of days in the month
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int day = Math.Min(processDate, daysInMonth);

            // Create date with time component matching the pattern in your examples (6:00:00)
            return new DateTime(year, month, day, 0, 0, 0);
        }

        private DateTime GetLastDayOfMonth(int year, int month)
        {
            // Get the number of days in the month
            int daysInMonth = DateTime.DaysInMonth(year, month);

            // Create a date for the last day of the month with the same time component (6:00:00)
            return new DateTime(year, month, daysInMonth, 0, 0, 0, DateTimeKind.Utc);
        }

        public async Task<IEnumerable<LoanInstallment>> GetLoanInstallmentsByEmployeeIdAsync(
    string empId,
    string companyId,
    CancellationToken cancellationToken)
        {
            return await _dbContext.LoanInstallments
                .Include(l => l.LoanMain)
                    .ThenInclude(lm => lm.LoanRequest)
                        .ThenInclude(lr => lr.LoanSetup)
                .Where(l => l.EmpId == empId && l.CompanyId == companyId)
                .OrderBy(l => l.LoanProcessDate) // Sort by InsStartDatePerMonth for chronological order
                .ToListAsync(cancellationToken);
        }


        public async Task AddLoanHaltAsync(LoanHalt loanHalt, string companyId, CancellationToken cancellationToken)
        {
            // Ensure the LoanHalt entity is associated with the companyId
            if (loanHalt.CompanyId != companyId)
            {
                throw new InvalidOperationException("The LoanHalt entity does not belong to the current company.");
            }

            // Add the LoanHalt entity to the context
            await _dbContext.LoanHalts.AddAsync(loanHalt, cancellationToken);
        }


        public async Task<List<LoanHaltViewModel>> GetLoanHaltsWithDetailsAsync(string companyId, CancellationToken cancellationToken)
        {
            var loanHalts = await _dbContext.LoanHalts
                .Include(lh => lh.Emp)
                .Include(lh => lh.LoanMain)
                    .ThenInclude(lm => lm.LoanRequest)
                        .ThenInclude(lr => lr.LoanSetup)
                .Where(lh => lh.CompanyId == companyId)
                .Select(lh => new LoanHaltViewModel
                {
                    EmployeeCode = lh.Emp.EmployeeCode,
                    EmployeeName = lh.Emp.FirstName + " " + lh.Emp.LastName,
                    LoanName = lh.LoanMain.LoanRequest.LoanSetup.LoanType,
                    LoanAmount = (decimal?)lh.LoanMain.LoanRequest.TotalLoan ?? 0,
                    //DateRange = lh.LoanHaltStartDate.HasValue && lh.LoanHaltEndDate.HasValue
                    //    ? lh.LoanHaltStartDate.Value.ToString("yyyy-MM-dd") + " - " + lh.LoanHaltEndDate.Value.ToString("yyyy-MM-dd")
                    //    : "N/A", // Handle null dates
                    //Status = lh.Status.ToString()
                })
                .ToListAsync(cancellationToken);

            return loanHalts;
        }

        public async Task<IEnumerable<LoanHalt>> GetLoanHaltsByEmployeeIdAsync(string empId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanHalts
                .Where(h => h.EmpId == empId && h.CompanyId == companyId && !h.IsDelete)
                .ToListAsync(cancellationToken);
        }

        public async Task<LoanHalt> GetLoanHaltByIdAsync(string loanHaltId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<LoanHalt>()
                .Include(lh => lh.LoanInstallment)
                .FirstOrDefaultAsync(lh => lh.Id == loanHaltId && lh.CompanyId == companyId, cancellationToken);
        }

        public async Task<LoanInstallment> GetLoanInstallmentByIdAsync(string loanInstallmentId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<LoanInstallment>()
                .FirstOrDefaultAsync(li => li.Id == loanInstallmentId, cancellationToken);
        }

        public void UpdateLoanInstallment(LoanInstallment loanInstallment)
        {
            _dbContext.Entry(loanInstallment).State = EntityState.Modified;
        }

        public async Task<List<LoanInstallment>> GetLoanInstallmentsByLoanMainIdAsync(string loanMainId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<LoanInstallment>()
                .Where(li => li.LoanMainId == loanMainId && li.CompanyId == companyId) // Filter by LoanMainId and CompanyId
                .ToListAsync(cancellationToken);
        }

        public async Task AddLoanInstallmentAsync(LoanInstallment installment, CancellationToken cancellationToken)
        {
            await _dbContext.Set<LoanInstallment>().AddAsync(installment, cancellationToken);
        }
        public async Task<LoanMain> GetLoanMainByIdAsync(string loanMainId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.Set<LoanMain>()
                .Where(lm => lm.Id == loanMainId && lm.CompanyId == companyId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<SalarySetup?> GetSalarySetupAsync(string companyId, CancellationToken cancellationToken)
        {
            try
            {
                // Attempt to get employee-specific salary setup; fallback to company-level if not found
                var salarySetup = await _dbContext.salarySetups
                    .Where(ss => ss.CompanyId == companyId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (salarySetup == null)
                {
                    Console.WriteLine($"No SalarySetup found for CompanyId: {companyId}");
                }

                return salarySetup;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Operation canceled in GetSalarySetupAsync. CompanyId: {companyId}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetSalarySetupAsync: {ex.Message}. CompanyId: {companyId}");
                throw;
            }
        }


        // Updated UpdateLoanInterestRateAsync method in your repository
        //public async Task<bool> UpdateLoanInterestRateAsync(LoanInterestUpdate interestUpdate, string companyId, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        if (interestUpdate == null || string.IsNullOrEmpty(interestUpdate.LoanSetupId))
        //            throw new ArgumentException("Invalid interest update data.");

        //        // Save the interest rate update
        //        interestUpdate.Id = Guid.NewGuid().ToString();
        //        interestUpdate.CompanyId = companyId;
        //        interestUpdate.DateAdded = DateTime.UtcNow;
        //        await _dbContext.LoanInterestUpdates.AddAsync(interestUpdate, cancellationToken);

        //        // Get the loan setup to check InterestCalculationType
        //        var loanSetup = await _dbContext.LoanSetups
        //            .FirstOrDefaultAsync(ls => ls.Id == interestUpdate.LoanSetupId && ls.CompanyId == companyId, cancellationToken);

        //        if (loanSetup == null)
        //            throw new InvalidOperationException("Loan setup not found.");

        //        // Determine if it's rate (0) or fixed amount (1)
        //        bool isRateBased = loanSetup.InterestCalculationType == InterestInputType.Rate;

        //        // Get related LoanMain records with their loan requests
        //        var loanMains = await _dbContext.LoanMains
        //            .Include(lm => lm.LoanInstallment)
        //            .Include(lm => lm.LoanRequest)
        //            .ThenInclude(lr => lr.LoanSetup)
        //            .Where(lm => lm.LoanRequest.LoanSetupId == interestUpdate.LoanSetupId && lm.CompanyId == companyId)
        //            .ToListAsync(cancellationToken);

        //        foreach (var loanMain in loanMains)
        //        {
        //            // Get unpaid installments ordered by LoanProcessDate
        //            var unpaidInstallments = loanMain.LoanInstallment
        //                .Where(i => !i.IsPaid)
        //                .OrderBy(i => i.LoanProcessDate)
        //                .ToList();

        //            if (!unpaidInstallments.Any())
        //                continue;

        //            // Get principal amount from loan setup
        //            double principal = loanSetup.Amount ?? throw new InvalidOperationException("Loan amount is null.");

        //            // Calculate new total loan based on interest type
        //            double newTotalLoan;
        //            double newTotalInterest;

        //            if (isRateBased)
        //            {
        //                // Interest is a percentage
        //                double newInterestRate = interestUpdate.NewInterestRate / 100.0;
        //                newTotalInterest = principal * newInterestRate;
        //                newTotalLoan = principal + newTotalInterest;
        //            }
        //            else
        //            {
        //                // Interest is a fixed amount
        //                newTotalInterest = interestUpdate.NewInterestRate;
        //                newTotalLoan = principal + newTotalInterest;
        //            }

        //            // Split installments based on the effective date
        //            var unaffectedInstallments = unpaidInstallments
        //                .Where(i => i.LoanProcessDate.Date < interestUpdate.EffectiveDate.Date)
        //                .ToList();

        //            var affectedInstallments = unpaidInstallments
        //                .Where(i => i.LoanProcessDate.Date >= interestUpdate.EffectiveDate.Date)
        //                .ToList();

        //            // Calculate total amount already allocated to unaffected monthly segments
        //            double unaffectedTotal = unaffectedInstallments.Sum(i => i.InstAmountPerMonth);

        //            // Calculate remaining amount to be distributed among affected monthly segments
        //            double remainingAmount = newTotalLoan - unaffectedTotal;

        //            // Count the number of affected monthly segments
        //            int affectedMonthCount = affectedInstallments.Count;

        //            if (affectedMonthCount > 0)
        //            {
        //                // Calculate new monthly amount for affected installments
        //                double newMonthlyAmount = remainingAmount / affectedMonthCount;

        //                // Update affected installments
        //                foreach (var installment in affectedInstallments)
        //                {
        //                    installment.InstAmountPerMonth = newMonthlyAmount;
        //                    installment.DateUpdated = DateTime.UtcNow;
        //                }

        //                // Update InstallmentAmount for each InstallmentNumber group
        //                var installmentGroups = unpaidInstallments
        //                    .GroupBy(i => i.InstallmentNumber)
        //                    .ToDictionary(g => g.Key, g => g.ToList());

        //                foreach (var group in installmentGroups)
        //                {
        //                    var groupInstallments = group.Value;
        //                    double groupInstallmentAmount = groupInstallments.Sum(i => i.InstAmountPerMonth);
        //                    foreach (var installment in groupInstallments)
        //                    {
        //                        installment.InstallmentAmount = groupInstallmentAmount;
        //                        installment.DateUpdated = DateTime.UtcNow;
        //                    }
        //                }

        //                // Recalculate the remaining amount for LoanMain
        //                double totalPaidAmount = await CalculateRepaidAmountForLoan(loanMain.Id, cancellationToken);
        //                loanMain.RemainingAmount = newTotalLoan - totalPaidAmount;
        //            }

        //            // Update LoanMain with new total
        //            loanMain.TotalLoan = newTotalLoan;
        //            loanMain.DateUpdated = DateTime.UtcNow;

        //            // Update LoanRequest with new total loan and total interest
        //            if (loanMain.LoanRequest != null)
        //            {
        //                loanMain.LoanRequest.TotalLoan = newTotalLoan;
        //                loanMain.LoanRequest.TotalInterest = newTotalInterest;

        //                // Update monthly interest if needed
        //                if (loanMain.LoanRequest.Installment > 0)
        //                {
        //                    loanMain.LoanRequest.MonthlyInterest = newTotalInterest / loanMain.LoanRequest.Installment;
        //                }

        //                loanMain.LoanRequest.DateUpdated = DateTime.UtcNow;
        //            }
        //        }

        //        // Update the loan setup with new interest rate/amount
        //        loanSetup.InterestRate = interestUpdate.NewInterestRate;
        //        loanSetup.DateUpdated = DateTime.UtcNow;

        //        await _dbContext.SaveChangesAsync(cancellationToken);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error updating loan interest rate: {ex.Message}");
        //        Console.WriteLine($"Stack trace: {ex.StackTrace}");
        //        throw;
        //    }
        //}


        public async Task<bool> UpdateLoanInterestRateAsync(LoanInterestUpdate interestUpdate, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                if (interestUpdate == null || string.IsNullOrEmpty(interestUpdate.LoanSetupId))
                    throw new ArgumentException("Invalid interest update data.");

                // Save the interest rate update
                interestUpdate.Id = Guid.NewGuid().ToString();
                interestUpdate.CompanyId = companyId;
                interestUpdate.DateAdded = DateTime.UtcNow;
                await _dbContext.LoanInterestUpdates.AddAsync(interestUpdate, cancellationToken);

                // Get the loan setup to check InterestCalculationType and get principal amount
                var loanSetup = await _dbContext.LoanSetups
                    .FirstOrDefaultAsync(ls => ls.Id == interestUpdate.LoanSetupId && ls.CompanyId == companyId, cancellationToken);

                if (loanSetup == null)
                    throw new InvalidOperationException("Loan setup not found.");

                // Get the principal amount from loan setup
                double principal = loanSetup.Amount ?? throw new InvalidOperationException("Loan amount is null.");

                // Determine if it's rate (0) or fixed amount (1)
                bool isRateBased = loanSetup.InterestCalculationType == InterestInputType.Rate;

                // Calculate new total interest and total loan based on interest type
                double newTotalInterest;
                double newTotalLoan;

                if (isRateBased)
                {
                    // Interest is a percentage
                    double newInterestRate = interestUpdate.NewInterestRate / 100.0;
                    newTotalInterest = principal * newInterestRate;
                    newTotalLoan = principal + newTotalInterest;
                }
                else
                {
                    // Interest is a fixed amount
                    newTotalInterest = interestUpdate.NewInterestRate;
                    newTotalLoan = principal + newTotalInterest;
                }

                Console.WriteLine($"New Total Loan: {newTotalLoan}, New Total Interest: {newTotalInterest}");

                // Get related LoanMain records with their loan requests and installments
                var loanMains = await _dbContext.LoanMains
                    .Include(lm => lm.LoanInstallment)
                    .Include(lm => lm.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                    .Where(lm => lm.LoanRequest.LoanSetupId == interestUpdate.LoanSetupId && lm.CompanyId == companyId)
                    .ToListAsync(cancellationToken);

                foreach (var loanMain in loanMains)
                {
                    Console.WriteLine($"Processing LoanMain: {loanMain.Id}");

                    // Get all installments ordered by InstallmentNumber and LoanProcessDate
                    var allInstallments = loanMain.LoanInstallment
                        .OrderBy(i => i.InstallmentNumber)
                        .ThenBy(i => i.LoanProcessDate)
                        .ToList();

                    if (!allInstallments.Any())
                        continue;

                    // Categorize installments based on effective date and payment status
                    var effectiveDate = interestUpdate.EffectiveDate.Date;

                    // 1. Paid installments
                    var paidInstallments = allInstallments
                        .Where(i => i.IsPaid)
                        .ToList();

                    // 2. Unaffected installments (not paid AND starts before effective date)
                    var unaffectedInstallments = allInstallments
                        .Where(i => !i.IsPaid && i.InstallmentStartDate.Date < effectiveDate)
                        .ToList();

                    // 3. Affected installments (not paid AND starts on or after effective date)
                    var affectedInstallments = allInstallments
                        .Where(i => !i.IsPaid && i.InstallmentStartDate.Date >= effectiveDate)
                        .ToList();

                    Console.WriteLine($"Paid: {paidInstallments.Count}, Unaffected: {unaffectedInstallments.Count}, Affected: {affectedInstallments.Count}");

                    // Calculate total amounts already allocated
                    double totalPaidAmount = paidInstallments.Sum(i => i.InstallmentAmount);
                    double totalUnaffectedAmount = unaffectedInstallments.Sum(i => i.InstallmentAmount);

                    Console.WriteLine($"Total Paid Amount: {totalPaidAmount}");
                    Console.WriteLine($"Total Unaffected Amount: {totalUnaffectedAmount}");

                    // Calculate remaining amount to distribute among affected installments
                    double remainingAmount = newTotalLoan - totalPaidAmount - totalUnaffectedAmount;
                    int affectedMonthCount = affectedInstallments.Count;

                    Console.WriteLine($"Remaining Amount to distribute: {remainingAmount}");
                    Console.WriteLine($"Affected Month Count: {affectedMonthCount}");

                    if (affectedMonthCount > 0)
                    {
                        // Calculate new installment amount for affected installments
                        double newInstallmentAmount = remainingAmount / affectedMonthCount;

                        Console.WriteLine($"New Installment Amount for affected: {newInstallmentAmount}");

                        // Calculate interest distribution
                        // First, calculate total interest already allocated
                        double totalPaidInterest = paidInstallments.Sum(i => i.Interest ?? 0);
                        double totalUnaffectedInterest = unaffectedInstallments.Sum(i => i.Interest ?? 0);
                        double remainingInterest = newTotalInterest - totalPaidInterest - totalUnaffectedInterest;
                        double newInterestPerInstallment = remainingInterest / affectedMonthCount;
                        double newPrincipalPerInstallment = newInstallmentAmount - newInterestPerInstallment;

                        Console.WriteLine($"Total Paid Interest: {totalPaidInterest}");
                        Console.WriteLine($"Total Unaffected Interest: {totalUnaffectedInterest}");
                        Console.WriteLine($"Remaining Interest to distribute: {remainingInterest}");
                        Console.WriteLine($"New Interest per affected installment: {newInterestPerInstallment}");
                        Console.WriteLine($"New Principal per affected installment: {newPrincipalPerInstallment}");

                        // Update affected installments
                        foreach (var installment in affectedInstallments)
                        {
                            installment.Interest = Math.Round(newInterestPerInstallment, 2); // ✅ Round here
                            installment.Principle = Math.Round(newPrincipalPerInstallment, 2); // ✅ Round here
                            installment.InstallmentAmount = Math.Round(newInstallmentAmount, 2); // ✅ Round here
                            installment.InstAmountPerMonth = Math.Round(newInstallmentAmount, 2);
                            installment.DateUpdated = DateTime.UtcNow;

                            Console.WriteLine($"Updated Installment #{installment.InstallmentNumber}: Amount={installment.InstallmentAmount}, Interest={installment.Interest}, Principal={installment.Principle}");
                        }

                        // Update InstallmentAmount for each InstallmentNumber group (if there are multiple monthly segments)
                        var installmentGroups = allInstallments
                            .GroupBy(i => i.InstallmentNumber)
                            .ToDictionary(g => g.Key, g => g.ToList());

                        foreach (var group in installmentGroups)
                        {
                            var groupInstallments = group.Value;
                            double groupInstallmentAmount = groupInstallments.Sum(i => i.InstAmountPerMonth);
                            foreach (var installment in groupInstallments)
                            {
                                installment.InstallmentAmount = groupInstallmentAmount;
                                installment.DateUpdated = DateTime.UtcNow;
                            }
                        }

                        // Recalculate balances for all installments
                        double runningBalance = newTotalLoan;

                        foreach (var installment in allInstallments.OrderBy(i => i.InstallmentNumber).ThenBy(i => i.LoanProcessDate))
                        {
                            installment.BeginningBalance = Math.Round(runningBalance, 2);

                            if (installment.IsPaid)
                            {
                                runningBalance -= installment.InstallmentAmount;
                            }

                            installment.EndingBalance = Math.Round(runningBalance, 2);
                            installment.DateUpdated = DateTime.UtcNow;

                            Console.WriteLine($"Installment #{installment.InstallmentNumber}: Beginning={installment.BeginningBalance}, Ending={installment.EndingBalance}, Paid={installment.IsPaid}");
                        }

                        // Recalculate the remaining amount for LoanMain
                        double currentRemainingAmount = allInstallments
                            .Where(i => !i.IsPaid)
                            .Sum(i => i.InstallmentAmount);

                        loanMain.RemainingAmount = currentRemainingAmount;
                    }

                    // Update LoanMain with new total
                    loanMain.TotalLoan = newTotalLoan;
                    loanMain.DateUpdated = DateTime.UtcNow;

                    // Update LoanRequest with new total loan and total interest
                    if (loanMain.LoanRequest != null)
                    {
                        loanMain.LoanRequest.TotalLoan = newTotalLoan;
                        loanMain.LoanRequest.TotalInterest = newTotalInterest;

                        // Update monthly interest if needed
                        if (loanMain.LoanRequest.Installment > 0)
                        {
                            loanMain.LoanRequest.MonthlyInterest = newTotalInterest / loanMain.LoanRequest.Installment;
                        }

                        loanMain.LoanRequest.DateUpdated = DateTime.UtcNow;
                    }
                }

                // Update the loan setup with new interest rate/amount
                loanSetup.InterestRate = interestUpdate.NewInterestRate;
                loanSetup.DateUpdated = DateTime.UtcNow;

                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating loan interest rate: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        private async Task<double> CalculateRepaidAmountForLoan(string loanMainId, CancellationToken cancellationToken)
        {
            var installments = await _dbContext.LoanInstallments
                .Where(i => i.LoanMainId == loanMainId)
                .ToListAsync(cancellationToken);

            double totalRepaidAmount = 0;

            // Group installments by InstallmentNumber to process each installment
            var groupedInstallments = installments.GroupBy(i => i.InstallmentNumber);

            foreach (var installmentGroup in groupedInstallments)
            {
                // Check if all monthly segments for this installment are explicitly paid
                bool allPaid = installmentGroup.All(i => i.IsPaid);

                if (allPaid)
                {
                    // If all monthly segments are paid, add the full installment amount
                    totalRepaidAmount += installmentGroup.First().InstallmentAmount;
                }
                else
                {
                    // Calculate partial payments based on explicitly paid monthly segments
                    foreach (var installment in installmentGroup)
                    {
                        if (installment.IsPaid)
                        {
                            // Only add the monthly amount if IsPaid is true
                            totalRepaidAmount += installment.InstAmountPerMonth;
                        }
                    }
                }
            }

            return totalRepaidAmount;
        }

        public async Task<LoanSetup?> GetLoanSetupByIdAsync(string loanSetupId, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                return await _dbContext.LoanSetups
                    .Where(ls => ls.Id == loanSetupId && ls.CompanyId == companyId)
                    .SingleOrDefaultAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching loan setup by ID: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> HasLoanRequestApprovalTypeAsync(string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.approvalLevels
                .AnyAsync(al => al.ApprovalType == "Loan Request" && al.CompanyId == companyId, cancellationToken);
        }

        private async Task<bool> CheckAllApprovalsCompleted(string loanRequestId, CancellationToken cancellationToken)
        {
            var approvalRecords = await _dbContext.approvalDatas
                .Where(a => a.tblvalueid == loanRequestId && a.ApprovalType == "Loan Request")
                .ToListAsync(cancellationToken);

            if (!approvalRecords.Any())
            {
                return false; // No approvals exist, so not completed
            }

            return approvalRecords.All(a => a.Status == Status.Completed); // All must be completed
        }


        public async Task<bool> SaveApprovalDataForLoanAsync(string loanRequestId, string companyId, string userId, CancellationToken cancellationToken)
        {
            try
            {
                // Fetch approval levels for Loan Request
                var approvalLevels = await _dbContext.approvalLevels
                    .Where(al => al.ApprovalType == "Loan Request" && al.CompanyId == companyId)
                    .OrderBy(al => al.LevelOrder) // ✅ Ensure proper ordering
                    .ToListAsync(cancellationToken);

                if (!approvalLevels.Any())
                {
                    return false; // No approval levels, so no approval data to save
                }

                // Create approval data entries for each approval level
                foreach (var level in approvalLevels)
                {
                    var approvalData = new ApprovalData
                    {
                        Id = Guid.NewGuid().ToString(),
                        tblvalueid = loanRequestId,
                        ApprovalType = "Loan Request",
                        ApprovaerID = level.ApproverId,
                        LevelOrder = level.LevelOrder, // ✅ ADD THIS LINE - Set the level order
                        Status = Status.Pending, // Initially Pending
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow
                    };
                    await _dbContext.approvalDatas.AddAsync(approvalData, cancellationToken);
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving approval data for loan request {loanRequestId}: {ex.Message}");
                return false;
            }
        }

        public async Task<LoanRequest> GetByIdAsync(string loanRequestId, string companyId, CancellationToken cancellationToken)
        {
            var loanRequest = await _dbContext.LoanRequests
                .Include(lr => lr.Emp)
                .Include(lr => lr.LoanSetup)
                .FirstOrDefaultAsync(lr => lr.Id == loanRequestId && lr.CompanyId == companyId, cancellationToken);
            Console.WriteLine($"GetByIdAsync: Loan request {loanRequestId} for company {companyId} found: {(loanRequest != null ? "Yes" : "No")}");
            return loanRequest;
        }

        public async Task<IEnumerable<LoanRequestDetailsDTO>> GetLoanRequestsDetails(string loanRequestId, string comId, CancellationToken token)
        {
            try
            {
                Console.WriteLine($"[Repository] Searching for LoanRequest ID: {loanRequestId}, Company ID: {comId}");

                // Fetch data from the database
                var query = await _dbContext.LoanRequests
                    .Where(r => r.Id == loanRequestId)
                    .Include(r => r.Emp)
                        .ThenInclude(e => e.Department)
                    .Include(r => r.Emp)
                        .ThenInclude(e => e.Designation)
                    .Include(r => r.LoanSetup)
                    .Where(r => r.Emp.CompanyId == comId)
                    .Select(r => new
                    {
                        Id = r.Id,
                        EmpId = r.Emp.Id,
                        EmployeeCode = r.Emp.EmployeeCode,
                        EmployeeName = $"{r.Emp.FirstName} {r.Emp.LastName}".Trim(),
                        Department = r.Emp.Department != null ? r.Emp.Department.DeptName : string.Empty,
                        Designation = r.Emp.Designation != null ? r.Emp.Designation.DesigName : string.Empty,
                        DesignationId = r.Emp.DesignationId,
                        DepartmentId = r.Emp.DepartmentId,
                        UnitId = r.Emp.UnitId,
                        LineId = r.Emp.LineId,
                        FloorId = r.Emp.FloorId,
                        PhotoPath = string.IsNullOrEmpty(r.Emp.PhotoPath) ? null : r.Emp.PhotoPath,
                        TotalLoan = r.TotalLoan,
                        InstallmentString = r.LoanSetup != null ? r.LoanSetup.Installment : null,
                        LoanType = r.LoanSetup != null ? r.LoanSetup.LoanType : null,
                        StartDate = r.StartDate,
                        EndDate = r.EndDate,
                        Payback = r.Payback,
                        Status = r.Status.ToString(),
                        DocPath = r.DocPath,
                        Remarks = r.Remarks,
                        InsPaymentMethod = (int)r.InsPaymentMethod
                    })
                    .ToListAsync(token);

                Console.WriteLine($"[Repository] Found {query.Count()} records for loan request {loanRequestId}");

                // Map data to LoanRequestDetailsDTO
                var result = query.Select(r => new LoanRequestDetailsDTO
                {
                    Id = r.Id,
                    EmpId = r.EmpId,
                    EmployeeCode = r.EmployeeCode,
                    EmployeeName = r.EmployeeName,
                    Department = r.Department,
                    Designation = r.Designation,
                    DesignationId = r.DesignationId,
                    DepartmentId = r.DepartmentId,
                    UnitId = r.UnitId,
                    LineId = r.LineId,
                    FloorId = r.FloorId,
                    PhotoPath = r.PhotoPath,
                    TotalLoan = r.TotalLoan.HasValue ? (decimal)r.TotalLoan.Value : 0m,
                    Installments = int.TryParse(r.InstallmentString, out var installments) ? installments : 0,
                    LoanType = r.LoanType,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Payback = (int)r.Payback,
                    Status = r.Status,
                    InsPaymentMethod = r.InsPaymentMethod,
                    Remarks = r.Remarks,
                    Documents = !string.IsNullOrEmpty(r.DocPath) ? r.DocPath.Split(new[] { ';' }, StringSplitOptions.None).ToList() : new List<string>()
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Repository] Error retrieving loan request details - Exception: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateLoanRequestStatusAsync(string loanRequestId, Status status, CancellationToken cancellationToken)
        {
            try
            {
                var loanRequest = await _dbContext.LoanRequests
                    .FirstOrDefaultAsync(lr => lr.Id == loanRequestId, cancellationToken);

                if (loanRequest == null)
                {
                    return false; // Loan request not found
                }

                // Update status
                loanRequest.Status = status;
                loanRequest.DateUpdated = DateTime.UtcNow;

                _dbContext.LoanRequests.Update(loanRequest);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating loan request status: {ex.Message}");
                return false;
            }
        }



        public async Task<bool> HasLoanHaltApprovalTypeAsync(string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.approvalLevels
                .AnyAsync(al => al.ApprovalType == "Loan Halt Request" && al.CompanyId == companyId, cancellationToken);
        }

        public async Task<bool> SaveApprovalDataForLoanHaltAsync(string loanHaltId, string companyId, string userId, CancellationToken cancellationToken)
        {
            try
            {
                var approvalLevels = await _dbContext.approvalLevels
                    .Where(al => al.ApprovalType == "Loan Halt Request" && al.CompanyId == companyId)
                    .OrderBy(al => al.LevelOrder) // ✅ Ensure proper ordering
                    .ToListAsync(cancellationToken);

                if (!approvalLevels.Any())
                {
                    return false;
                }

                foreach (var level in approvalLevels)
                {
                    var approvalData = new ApprovalData
                    {
                        Id = Guid.NewGuid().ToString(),
                        tblvalueid = loanHaltId,
                        ApprovalType = "Loan Halt Request",
                        ApprovaerID = level.ApproverId,
                        LevelOrder = level.LevelOrder, // ✅ ADD THIS LINE - Set the level order
                        Status = Status.Pending,
                        CompanyId = companyId,
                        DateAdded = DateTime.UtcNow
                    };
                    await _dbContext.approvalDatas.AddAsync(approvalData, cancellationToken);
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving approval data for loan halt {loanHaltId}: {ex.Message}");
                return false;
            }
        }


        public async Task<(bool success, string message)> InitiateLoanHaltApprovalAsync(
            string loanHaltId, string companyId, string userId, CancellationToken cancellationToken)
        {
            try
            {
                var loanHalt = await _dbContext.LoanHalts
                    .FirstOrDefaultAsync(lh => lh.Id == loanHaltId && lh.CompanyId == companyId, cancellationToken);

                if (loanHalt == null)
                {
                    return (false, "Loan halt request not found");
                }

                loanHalt.Status = Status.InApproval;
                _dbContext.LoanHalts.Update(loanHalt);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return (true, "Loan halt request moved to In Approval status.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initiating loan halt approval for {loanHaltId}: {ex.Message}");
                return (false, $"Error initiating approval: {ex.Message}");
            }
        }
        public void UpdateLoanHalt(LoanHalt loanHalt)
        {
            _dbContext.LoanHalts.Update(loanHalt);
        }
        public async Task<IEnumerable<LoanHaltDetailsDTO>> GetLoanHaltDetails(string loanHaltId, string companyId, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"[Repository] Searching for LoanHalt ID: {loanHaltId}, Company ID: {companyId}");

                var query = await _dbContext.LoanHalts
                    .Where(lh => lh.Id == loanHaltId && lh.CompanyId == companyId)
                    .Include(lh => lh.Emp)
                        .ThenInclude(e => e.Department)
                    .Include(lh => lh.Emp)
                        .ThenInclude(e => e.Designation)
                    .Include(lh => lh.LoanMain)
                        .ThenInclude(lm => lm.LoanRequest)
                            .ThenInclude(lr => lr.LoanSetup)
                    .Include(lh => lh.LoanInstallment)
                    .Select(lh => new
                    {
                        Id = lh.Id,
                        EmpId = lh.Emp.Id,
                        EmployeeCode = lh.Emp.EmployeeCode,
                        EmployeeName = $"{lh.Emp.FirstName} {lh.Emp.LastName}".Trim(),
                        Department = lh.Emp.Department != null ? lh.Emp.Department.DeptName : string.Empty,
                        Designation = lh.Emp.Designation != null ? lh.Emp.Designation.DesigName : string.Empty,
                        DepartmentId = lh.Emp.DepartmentId,
                        DesignationId = lh.Emp.DesignationId,
                        UnitId = lh.Emp.UnitId,
                        LineId = lh.Emp.LineId,
                        FloorId = lh.Emp.FloorId,
                        PhotoPath = string.IsNullOrEmpty(lh.Emp.PhotoPath) ? null : lh.Emp.PhotoPath,
                        LoanName = lh.LoanMain.LoanRequest != null && lh.LoanMain.LoanRequest.LoanSetup != null
                            ? lh.LoanMain.LoanRequest.LoanSetup.LoanType
                            : string.Empty,
                        LoanAmount = lh.LoanMain.LoanRequest != null ? lh.LoanMain.LoanRequest.TotalLoan : 0,
                        LoanProcessDate = lh.LoanInstallment != null ? (DateTime?)lh.LoanInstallment.LoanProcessDate : null,
                        DocPath = lh.DocPath,
                        Status = (int)lh.Status,
                        Remarks = lh.Remarks
                    })
                    .ToListAsync(cancellationToken);

                Console.WriteLine($"[Repository] Found {query.Count()} records for loan halt {loanHaltId}");

                var result = query.Select(r => new LoanHaltDetailsDTO
                {
                    Id = r.Id,
                    EmpCode = r.EmployeeCode,
                    EmpName = r.EmployeeName,
                    Department = r.Department,
                    Designation = r.Designation,
                    DepartmentId = r.DepartmentId,
                    DesignationId = r.DesignationId,
                    UnitId = r.UnitId,
                    LineId = r.LineId,
                    FloorId = r.FloorId,
                    PhotoPath = r.PhotoPath,
                    LoanName = r.LoanName,
                    LoanAmount = r.LoanAmount.HasValue ? (decimal)r.LoanAmount.Value : 0m,
                    LoanProcessDate = r.LoanProcessDate,
                    DocPath = r.DocPath,
                    Status = r.Status,
                    Remarks = r.Remarks
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Repository] Error retrieving loan halt details - Exception: {ex.Message}");
                throw;
            }
        }

        public async Task<List<LoanSetup>> GetSpecialRateLoansAsync(string companyId, CancellationToken cancellationToken)
        {
            return await (from lr in _dbContext.LoanRequests
                          join ls in _dbContext.LoanSetups
                          on lr.LoanSetupId equals ls.Id
                          where lr.CompanyId == companyId
                                && ls.CompanyId == companyId
                                && ls.LoanTypes == LoanTypes.Specialrate
                                && !ls.IsDelete
                                && !lr.IsDelete
                          select new LoanSetup
                          {
                              Id = ls.Id,
                              LoanType = ls.LoanType,
                              Amount = ls.Amount,
                              InterestRate = ls.InterestRate,
                              InterestCalculationType = ls.InterestCalculationType // Add this
                          })
                         .Distinct()
                         .ToListAsync(cancellationToken);
        }

        //public async Task<List<LoanSetup>> GetSpecialRateLoansAsync(string companyId, CancellationToken cancellationToken)
        //{
        //    return await (from lr in _dbContext.LoanRequests
        //                  join ls in _dbContext.LoanSetups
        //                  on lr.LoanSetupId equals ls.Id
        //                  where lr.CompanyId == companyId
        //                        && ls.CompanyId == companyId
        //                        && ls.LoanTypes == LoanTypes.Specialrate
        //                        && !ls.IsDelete
        //                        && !lr.IsDelete
        //                  select new LoanSetup
        //                  {
        //                      Id = ls.Id,
        //                      LoanType = ls.LoanType,
        //                      Amount = ls.Amount,
        //                      InterestRate = ls.InterestRate
        //                  })
        //                 .Distinct()
        //                 .ToListAsync(cancellationToken);
        //}

        public async Task<List<EmployeeDto>> GetEmployeesByLoanSetupIdAsync(string loanSetupId, string companyId, CancellationToken cancellationToken)
        {
            return await (from lr in _dbContext.LoanRequests
                          join emp in _dbContext.Employees
                          on lr.EmpId equals emp.Id
                          where lr.LoanSetupId == loanSetupId
                                && lr.CompanyId == companyId
                                && !lr.IsDelete
                                && !emp.IsDelete
                          select new EmployeeDto
                          {
                              Id = emp.Id,
                              EmployeeCode = emp.EmployeeCode, // Ensure EmployeeCode exists in Employee class
                              FirstName = emp.FirstName,
                              LastName = emp.LastName
                          })
                         .Distinct()
                         .ToListAsync(cancellationToken);
        }

        public async Task<int> UpdateLoanRequestTotalLoanAsync(
    string loanSetupId,
    List<string> employeeIds,
    double totalLoan,
    double totalInterest, // Add this parameter
    string companyId,
    CancellationToken cancellationToken)
        {
            var loanRequests = await _dbContext.LoanRequests
                .Where(lr => lr.LoanSetupId == loanSetupId
                            && employeeIds.Contains(lr.EmpId)
                            && lr.CompanyId == companyId
                            && !lr.IsDelete)
                .ToListAsync(cancellationToken);

            if (!loanRequests.Any())
            {
                return 0;
            }

            foreach (var loanRequest in loanRequests)
            {
                loanRequest.TotalLoan = totalLoan;
                loanRequest.TotalInterest = totalInterest; // Add this line
                loanRequest.DateUpdated = DateTime.UtcNow;
            }

            return await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<SalaryComponent>> GetActiveSalaryComponentsAsync(string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.SalaryComponents
                .Where(sc => sc.CompanyId == companyId && sc.IsActive)
                .Select(sc => new SalaryComponent
                {
                    ColumnName = sc.ColumnName,
                    SalaryComponentName = sc.SalaryComponentName
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<decimal> CalculateFormulaAmountAsync(string companyId, string employeeId, string formula, CancellationToken cancellationToken)
        {
            try
            {
                // Get employee salary data
                var empSalary = await _dbContext.Emp_Sals
                    .FirstOrDefaultAsync(s => s.EmployeeId == employeeId && s.CompanyId == companyId, cancellationToken);

                if (empSalary == null)
                {
                    throw new Exception("Employee salary data not found");
                }

                // Get salary components mapping
                var salaryComponents = await _dbContext.SalaryComponents
                    .Where(sc => sc.CompanyId == companyId && sc.IsActive)
                    .Select(sc => new { sc.ColumnName, sc.SalaryComponentName })
                    .ToListAsync(cancellationToken);

                var componentMap = salaryComponents.ToDictionary(
                    sc => sc.SalaryComponentName,
                    sc => sc.ColumnName,
                    StringComparer.OrdinalIgnoreCase
                );

                // Convert formula back to database column names
                var dbFormula = componentMap.Aggregate(formula, (current, component) =>
                {
                    return Regex.Replace(current, $@"\b{Regex.Escape(component.Key)}\b", component.Value, RegexOptions.IgnoreCase);
                });

                // Parse and evaluate the formula
                var result = EvaluateFormulas(dbFormula, empSalary);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating formula amount: {ex.Message}");
                throw;
            }
        }

        private decimal EvaluateFormulas(string formula, Emp_Sal empSalary)
        {
            try
            {
                // Remove spaces for easier parsing
                formula = formula.Replace(" ", "");

                // Replace column names with their values using reflection
                var processedFormula = formula;

                // Use reflection to get all properties of Emp_Sal
                var properties = typeof(Emp_Sal).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var property in properties)
                {
                    if (property.PropertyType == typeof(double) || property.PropertyType == typeof(double?))
                    {
                        var value = property.GetValue(empSalary);
                        if (value != null)
                        {
                            var doubleValue = Convert.ToDouble(value);
                            processedFormula = processedFormula.Replace(property.Name, doubleValue.ToString(CultureInfo.InvariantCulture));
                        }
                    }
                }

                // Handle percentage signs
                processedFormula = processedFormula.Replace("%", "/100");

                // For now, we'll use a simple custom evaluator for basic operations

                // Simple expression evaluator for basic arithmetic
                var result = EvaluateSimpleExpression(processedFormula);
                return Convert.ToDecimal(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error evaluating formula: {formula}, Error: {ex.Message}");
                throw new Exception($"Error evaluating formula: {formula}", ex);
            }
        }

        private double EvaluateSimpleExpression(string expression)
        {
            // Remove any whitespace
            expression = expression.Replace(" ", "");

            // Use a simple stack-based evaluator for basic arithmetic
            var values = new Stack<double>();
            var operators = new Stack<char>();

            for (int i = 0; i < expression.Length; i++)
            {
                if (expression[i] == ' ') continue;

                if (expression[i] == '(')
                {
                    operators.Push(expression[i]);
                }
                else if (expression[i] == ')')
                {
                    while (operators.Count > 0 && operators.Peek() != '(')
                    {
                        values.Push(ApplyOperation(operators.Pop(), values.Pop(), values.Pop()));
                    }
                    operators.Pop(); // Remove '('
                }
                else if (IsOperator(expression[i]))
                {
                    while (operators.Count > 0 && Precedence(operators.Peek()) >= Precedence(expression[i]))
                    {
                        values.Push(ApplyOperation(operators.Pop(), values.Pop(), values.Pop()));
                    }
                    operators.Push(expression[i]);
                }
                else if (char.IsDigit(expression[i]) || expression[i] == '.')
                {
                    var sb = new StringBuilder();
                    while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.'))
                    {
                        sb.Append(expression[i++]);
                    }
                    i--;
                    values.Push(double.Parse(sb.ToString(), CultureInfo.InvariantCulture));
                }
            }

            while (operators.Count > 0)
            {
                values.Push(ApplyOperation(operators.Pop(), values.Pop(), values.Pop()));
            }

            return values.Pop();
        }

        private bool IsOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/';
        }

        private int Precedence(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/') return 2;
            return 0;
        }

        private double ApplyOperation(char op, double b, double a)
        {
            switch (op)
            {
                case '+': return a + b;
                case '-': return a - b;
                case '*': return a * b;
                case '/': return a / b;
                default: throw new ArgumentException("Invalid operator");
            }
        }


        public async Task<List<object>> GetAllLoansWithDetailsAsync(string companyId, CancellationToken cancellationToken, string searchTerm = null, Dictionary<string, FilterDTO.FilterField> filters = null)
        {
            // Start with base query
            var query = _dbContext.LoanMains
                .Include(lm => lm.Emp)
                    .ThenInclude(e => e.Designation)
                .Include(lm => lm.Emp)
                    .ThenInclude(e => e.Department)
                .Include(lm => lm.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                .Include(lm => lm.LoanInstallment)
                .Where(lm => lm.CompanyId == companyId &&
                             !lm.IsDelete &&
                             (lm.LoanRequest.Status == Status.Approved || lm.LoanRequest.Status == Status.Closed))
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                Console.WriteLine($"Applying search term: {searchTerm}");
                var searchTerms = searchTerm.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var term in searchTerms)
                {
                    var lowerTerm = term.ToLower();
                    query = query.Where(lm =>
                        (lm.Emp.EmployeeCode != null && lm.Emp.EmployeeCode.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.FirstName != null && lm.Emp.FirstName.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.LastName != null && lm.Emp.LastName.ToLower().Contains(lowerTerm)) ||
                        (lm.LoanRequest.LoanSetup.LoanType != null && lm.LoanRequest.LoanSetup.LoanType.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.Designation != null && lm.Emp.Designation.DesigName != null && lm.Emp.Designation.DesigName.ToLower().Contains(lowerTerm)) ||
                        (lm.Emp.Department != null && lm.Emp.Department.DeptName != null && lm.Emp.Department.DeptName.ToLower().Contains(lowerTerm)) ||
                        (lm.LoanRequest.Status.ToString().ToLower().Contains(lowerTerm))
                    );
                }
            }

            // Apply filters (your existing filter logic here)
            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var field = filter.Key.ToLower();
                    var values = filter.Value.Values;
                    Console.WriteLine($"Applying filter: field={field}, values={System.Text.Json.JsonSerializer.Serialize(values)}");
                    if (values == null || !values.Any())
                        continue;

                    switch (field)
                    {
                        case "empcode":
                        case "employee code":
                            query = query.Where(lm => values.Any(v =>
                                lm.Emp.EmployeeCode != null && lm.Emp.EmployeeCode.ToLower().Contains(v.ToLower())));
                            break;
                        case "employeename":
                        case "employee name":
                            query = query.Where(lm => values.Any(v =>
                                (lm.Emp.FirstName + " " + lm.Emp.LastName).ToLower().Contains(v.ToLower())));
                            break;
                        case "loantype":
                        case "loan type":
                            query = query.Where(lm => values.Any(v =>
                                lm.LoanRequest.LoanSetup.LoanType != null && lm.LoanRequest.LoanSetup.LoanType.ToLower().Contains(v.ToLower())));
                            break;
                        case "principleamount":
                        case "principle amount":
                            var parsedPrincipleAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedPrincipleAmounts.Any())
                            {
                                query = query.Where(lm => lm.LoanRequest.PrincipleAmount != null &&
                                                         parsedPrincipleAmounts.Contains(lm.LoanRequest.PrincipleAmount.Value));
                            }
                            break;

                        case "loanamount":
                        case "loan amount":
                            var parsedLoanAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedLoanAmounts.Any())
                            {
                                query = query.Where(lm => lm.TotalLoan != null && parsedLoanAmounts.Contains(lm.TotalLoan.Value));
                            }
                            break;
                        case "installments":
                            var parsedInstallments = values
                                .Select(v => int.TryParse(v, out var result) ? (int?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedInstallments.Any())
                            {
                                query = query.Where(lm => lm.InsNumber != null && parsedInstallments.Contains(lm.InsNumber.Value));
                            }
                            break;
                        case "amountrepaid":
                        case "amount repaid":
                            var parsedAmountRepaids = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedAmountRepaids.Any())
                            {
                                query = query.Where(lm => lm.RepaidAmount != null && parsedAmountRepaids.Contains(lm.RepaidAmount.Value));
                            }
                            break;
                        case "remainingamount":
                        case "remaining amount":
                            var parsedRemainingAmounts = values
                                .Select(v => double.TryParse(v, out var result) ? (double?)result : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedRemainingAmounts.Any())
                            {
                                query = query.Where(lm => lm.RemainingAmount != null && parsedRemainingAmounts.Contains(lm.RemainingAmount.Value));
                            }
                            break;
                        case "startdate":
                        case "start date":
                            var parsedStartDates = values
                                .Select(v => DateTime.TryParse(v, out var result) ? (DateTime?)result.ToUniversalTime() : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedStartDates.Any())
                            {
                                query = query.Where(lm => lm.StartDate != null && parsedStartDates.Contains(lm.StartDate.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "enddate":
                        case "end date":
                            var parsedEndDates = values
                                .Select(v => DateTime.TryParse(v, out var result) ? (DateTime?)result.ToUniversalTime() : null)
                                .Where(v => v.HasValue)
                                .Select(v => v.Value)
                                .ToList();
                            if (parsedEndDates.Any())
                            {
                                query = query.Where(lm => lm.ClosedOn != null && parsedEndDates.Contains(lm.ClosedOn.Value.ToUniversalTime().Date));
                            }
                            break;
                        case "status":
                            var statusValues = new List<Status>();
                            foreach (var value in values)
                            {
                                if (Enum.TryParse<Status>(value, true, out var status))
                                {
                                    statusValues.Add(status);
                                }
                                else if (value.ToLower() == "active")
                                {
                                    statusValues.Add(Status.Approved);
                                }
                                else if (value.ToLower() == "closed")
                                {
                                    statusValues.Add(Status.Closed);
                                }
                            }
                            if (statusValues.Any())
                            {
                                query = query.Where(lm => statusValues.Contains(lm.LoanRequest.Status));
                            }
                            break;
                        case "designation":
                            query = query.Where(lm => values.Any(v =>
                                lm.Emp.Designation != null &&
                                lm.Emp.Designation.DesigName != null &&
                                lm.Emp.Designation.DesigName.ToLower().Contains(v.ToLower())));
                            break;
                        case "department":
                            query = query.Where(lm => values.Any(v =>
                                lm.Emp.Department != null &&
                                lm.Emp.Department.DeptName != null &&
                                lm.Emp.Department.DeptName.ToLower().Contains(v.ToLower())));
                            break;
                    }
                }
            }

            // Execute query and map results
            Console.WriteLine("Executing loan details query...");
            var loans = await query
                .Select(lm => new
                {
                    Id = lm.Id,
                    EmpId = lm.EmpId,
                    EmpCode = lm.Emp.EmployeeCode,
                    EmployeeName = $"{lm.Emp.FirstName} {lm.Emp.LastName}",
                    ImagePath = lm.Emp.PhotoPath,
                    DesignationName = lm.Emp.Designation != null ? lm.Emp.Designation.DesigName : "N/A",
                    Department = lm.Emp.Department != null ? lm.Emp.Department.DeptName : "N/A",
                    LoanType = lm.LoanRequest.LoanSetup.LoanType,
                    PrincipleAmount = lm.LoanRequest.LoanSetup.Amount ?? 0,
                    LoanAmount = lm.TotalLoan ?? 0,
                    Installments = lm.InsNumber ?? 0,
                    AmountRepaid = lm.RepaidAmount ?? 0,
                    RemainingAmount = lm.RemainingAmount ?? 0,
                    TotalBeginningBalance = lm.LoanInstallment.Where(li => !li.IsDelete).Sum(li => li.BeginningBalance ?? 0),
                    TotalEndingBalance = lm.LoanInstallment.Where(li => !li.IsDelete).Sum(li => li.EndingBalance ?? 0),
                    StartDate = lm.StartDate,
                    EndDate = lm.ClosedOn,
                    LoanRequestStatus = lm.LoanRequest.Status,
                    Status = lm.LoanRequest.Status == Status.Approved ? "Active" : "Closed",
                    HasInstallments = lm.LoanInstallment.Any(li => !li.IsDelete)
                })
                .ToListAsync(cancellationToken);

            Console.WriteLine($"Query returned {loans.Count} loan details");
            return loans.Cast<object>().ToList();
        }
        public async Task<LoanInterestUpdate?> GetLatestInterestRateUpdateAsync(string loanSetupId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanInterestUpdates
                .Where(li => li.LoanSetupId == loanSetupId && li.CompanyId == companyId && !li.IsDelete)
                .OrderByDescending(li => li.DateAdded)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> HasExistingLoanReturnAsync(string loanMainId, string employeeId, string companyId, CancellationToken cancellationToken)
        {
            return await _dbContext.LoanReturns
                .AnyAsync(lr => lr.LoanMainId == loanMainId &&
                               lr.EmpId == employeeId &&
                               lr.CompanyId == companyId &&
                               !lr.IsDelete,
                         cancellationToken);
        }


        public async Task<LoanPreviewDto> GenerateLoanInstallmentPreviewAsync(
    string loanRequestId,
    string companyId,
    CancellationToken cancellationToken)
        {
            try
            {
                // Get the loan request details with related data
                var loanRequest = await _dbContext.LoanRequests
                    .Include(lr => lr.LoanSetup)
                    .Include(lr => lr.Emp)
                        .ThenInclude(e => e.Designation)
                    .FirstOrDefaultAsync(lr =>
                        lr.Id == loanRequestId &&
                        lr.CompanyId == companyId,
                        cancellationToken);

                if (loanRequest == null || loanRequest.LoanSetup == null || loanRequest.Emp == null)
                {
                    return null;
                }

                // Get salary setup for the company
                var salarySetup = await _dbContext.salarySetups
                    .FirstOrDefaultAsync(ss => ss.CompanyId == companyId, cancellationToken)
                    ?? new SalarySetup { ProcessDate = 0, IsLastDayProcess = false, IsEndDayLastDay = false };

                // Generate preview installments
                var previewInstallments = await GeneratePreviewInstallmentsAsync(
                    loanRequest,
                    loanRequest.LoanSetup,
                    salarySetup,
                    cancellationToken);

                // Build and return preview DTO
                return new LoanPreviewDto
                {
                    EmployeeName = $"{loanRequest.Emp.FirstName} {loanRequest.Emp.LastName}",
                    EmployeeCode = loanRequest.Emp.EmployeeCode,
                    LoanType = loanRequest.LoanSetup.LoanType,
                    PrincipleAmount = loanRequest.PrincipleAmount ?? loanRequest.LoanSetup.Amount ?? 0,
                    TotalLoan = loanRequest.TotalLoan ?? 0,
                    TotalInterest = loanRequest.TotalInterest ?? 0,
                    Installment = loanRequest.Installment,
                    StartDate = loanRequest.StartDate,
                    EndDate = loanRequest.EndDate,
                    Installments = previewInstallments.Select(inst => new PreviewInstallmentDto
                    {
                        InstallmentNumber = inst.InstallmentNumber,
                        InstallmentStartDate = inst.InstallmentStartDate,
                        InstallmentEndDate = inst.InstallmentEndDate,
                        Principle = inst.Principle,
                        Interest = inst.Interest,
                        InstallmentAmount = inst.InstallmentAmount,
                        BeginningBalance = inst.BeginningBalance,
                        EndingBalance = inst.EndingBalance
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating preview: {ex.Message}");
                return null;
            }
        }

        // Helper method to generate preview installments
        private async Task<List<PreviewInstallmentModel>> GeneratePreviewInstallmentsAsync(
            LoanRequest loanRequest,
            LoanSetup loanSetup,
            SalarySetup salarySetup,
            CancellationToken cancellationToken)
        {
            var installments = new List<PreviewInstallmentModel>();
            var totalInstallments = loanRequest.Installment;
            var currentStartDate = loanRequest.StartDate ?? DateTime.UtcNow;
            var endDate = loanRequest.EndDate ?? DateTime.UtcNow.AddMonths(totalInstallments);

            // Determine months per installment based on Payback
            int monthsPerInstallment = loanRequest.Payback switch
            {
                Payback.EveryMonth => 1,
                Payback.EveryThreeMonths => 3,
                Payback.EverySixMonths => 6,
                _ => 1
            };

            // Use PrincipleAmount from LoanRequest
            double principalAmount = loanRequest.PrincipleAmount ?? loanSetup.Amount ?? 0;
            double interestRate = loanRequest.InterestRate ?? loanSetup.InterestRate ?? 0;
            double totalInterest = loanRequest.TotalInterest ?? 0;
            double totalLoan = loanRequest.TotalLoan ?? 0;

            bool hasInterest = loanSetup.IsInterestEnabled == true && totalInterest > 0;

            List<InstallmentCalculation> installmentCalculations = new List<InstallmentCalculation>();

            if (hasInterest)
            {
                if (loanSetup.InterestCalculationType == InterestInputType.Amount)
                {
                    installmentCalculations = CalculateFixedAmountInstallments(principalAmount, totalInterest, totalInstallments);
                }
                else if (loanSetup.InterestCalculationType == InterestInputType.Rate)
                {
                    if (loanSetup.InterestType == InterestType.FixedAmount)
                    {
                        installmentCalculations = CalculateSimpleInterestInstallments(principalAmount, totalInterest, totalInstallments);
                    }
                    else if (loanSetup.InterestType == InterestType.Previous)
                    {
                        installmentCalculations = CalculateReducingBalanceInstallments(principalAmount, interestRate / 100, totalInstallments);
                    }
                }
            }
            else
            {
                installmentCalculations = CalculateNoInterestInstallments(principalAmount, totalInstallments);
            }

            // Create preview installment records
            for (int i = 0; i < totalInstallments; i++)
            {
                var calculation = installmentCalculations[i];

                DateTime installmentStartDate;
                DateTime installmentEndDate;

                var loanPeriod = loanSetup.LoanPeriod;

                if (loanPeriod == LoanPeriod.Weekly)
                {
                    installmentStartDate = i == 0
                        ? currentStartDate
                        : currentStartDate.AddDays(7 * i);

                    installmentEndDate = i == totalInstallments - 1
                        ? endDate
                        : installmentStartDate.AddDays(6);
                }
                else if (loanPeriod == LoanPeriod.Quartarly)
                {
                    installmentStartDate = i == 0
                        ? currentStartDate
                        : currentStartDate.AddMonths(3 * i);

                    installmentEndDate = i == totalInstallments - 1
                        ? endDate
                        : installmentStartDate.AddMonths(3).AddDays(-1);
                }
                else // Monthly
                {
                    installmentStartDate = i == 0
                        ? currentStartDate
                        : currentStartDate.AddMonths(monthsPerInstallment * i);

                    installmentEndDate = i == totalInstallments - 1
                        ? endDate
                        : installmentStartDate.AddMonths(monthsPerInstallment).AddDays(-1);
                }

                installmentStartDate = DateTime.SpecifyKind(installmentStartDate.Date, DateTimeKind.Utc);
                installmentEndDate = DateTime.SpecifyKind(installmentEndDate.Date, DateTimeKind.Utc);

                var installment = new PreviewInstallmentModel
                {
                    InstallmentNumber = i + 1,
                    InstallmentStartDate = installmentStartDate,
                    InstallmentEndDate = installmentEndDate,
                    InstallmentAmount = Math.Round(calculation.TotalPayment, 2),
                    BeginningBalance = Math.Round(calculation.BeginningBalance, 2),
                    EndingBalance = Math.Round(calculation.EndingBalance, 2),
                    Principle = Math.Round(calculation.PrincipalAmount, 2),
                    Interest = Math.Round(calculation.InterestAmount, 2)
                };

                installments.Add(installment);
            }

            return installments;
        }

        private class PreviewInstallmentModel
        {
            public int InstallmentNumber { get; set; }
            public DateTime InstallmentStartDate { get; set; }
            public DateTime InstallmentEndDate { get; set; }
            public double InstallmentAmount { get; set; }
            public double BeginningBalance { get; set; }
            public double EndingBalance { get; set; }
            public double Principle { get; set; }
            public double Interest { get; set; }
        }


        public class LoanPreviewDto
        {
            public string EmployeeName { get; set; }
            public string EmployeeCode { get; set; }
            public string LoanType { get; set; }
            public double PrincipleAmount { get; set; }
            public double TotalLoan { get; set; }
            public double TotalInterest { get; set; }
            public int Installment { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public List<PreviewInstallmentDto> Installments { get; set; }
        }

        public class PreviewInstallmentDto
        {
            public int InstallmentNumber { get; set; }
            public DateTime InstallmentStartDate { get; set; }
            public DateTime InstallmentEndDate { get; set; }
            public double Principle { get; set; }
            public double Interest { get; set; }
            public double InstallmentAmount { get; set; }
            public double BeginningBalance { get; set; }
            public double EndingBalance { get; set; }
        }

        public async Task<List<string>> GetDistinctLoanNamesAsync(string companyId)
        {
            try
            {
                var loanNames = await _dbContext.LoanMains
                    .Include(lm => lm.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                    .Where(lm => lm.CompanyId == companyId &&
                           lm.LoanRequest != null &&
                           lm.LoanRequest.LoanSetup != null &&
                           !string.IsNullOrEmpty(lm.LoanRequest.LoanSetup.LoanType))
                    .Select(lm => lm.LoanRequest.LoanSetup.LoanType)
                    .Distinct()
                    .OrderBy(ln => ln)
                    .ToListAsync();

                return loanNames;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching loan names: {ex.Message}");
            }
        }

        public async Task<List<EmployeeBasicInfo>> GetEmployeesByLoanNameAsync(string companyId, string loanName)
        {
            try
            {
                var employees = await _dbContext.LoanMains
                    .Include(lm => lm.Emp)
                    .Include(lm => lm.LoanRequest)
                    .ThenInclude(lr => lr.LoanSetup)
                    .Where(lm => lm.CompanyId == companyId &&
                           lm.LoanRequest != null &&
                           lm.LoanRequest.Status == Status.Approved &&
                           lm.LoanRequest.LoanSetup != null &&
                           lm.LoanRequest.LoanSetup.LoanType == loanName &&
                           lm.Emp != null)
                    .Select(lm => new EmployeeBasicInfo
                    {
                        EmpId = lm.EmpId,
                        EmployeeCode = lm.Emp.EmployeeCode,
                        FullName = lm.Emp.FirstName + " " + lm.Emp.LastName
                    })
                    .Distinct()
                    .OrderBy(e => e.EmployeeCode)
                    .ToListAsync();

                return employees;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching employees by loan name: {ex.Message}");
            }
        }

        public async Task<LoanHaltCreationResult> CreateLoanHaltRequestsAsync(
    string companyId,
    string loanName,
    List<string> employeeIds,
    DateTime haltDate) // Add date parameter
        {
            var result = new LoanHaltCreationResult();
            var createdHalts = new List<LoanHalt>();

            try
            {
                // ✅ Convert haltDate to UTC if it's not already
                if (haltDate.Kind == DateTimeKind.Unspecified)
                {
                    haltDate = DateTime.SpecifyKind(haltDate, DateTimeKind.Utc);
                }
                else if (haltDate.Kind == DateTimeKind.Local)
                {
                    haltDate = haltDate.ToUniversalTime();
                }

                foreach (var empId in employeeIds)
                {
                    try
                    {
                        // Find the active loan for this employee with the given loan name
                        var loanMain = await _dbContext.LoanMains
                            .Include(lm => lm.LoanRequest)
                            .ThenInclude(lr => lr.LoanSetup)
                            .FirstOrDefaultAsync(lm =>
                                lm.CompanyId == companyId &&
                                lm.EmpId == empId &&
                                lm.LoanRequest != null &&
                                lm.LoanRequest.Status == Status.Approved &&
                                lm.LoanRequest.LoanSetup != null &&
                                lm.LoanRequest.LoanSetup.LoanType == loanName &&
                                lm.RemainingAmount > 0);

                        if (loanMain == null)
                        {
                            result.FailedCount++;
                            var empInfo = await _dbContext.Employees
                                .Where(e => e.Id == empId)
                                .Select(e => e.EmployeeCode + " - " + e.FirstName + " " + e.LastName)
                                .FirstOrDefaultAsync();
                            result.Messages.Add($"No active loan found for employee {empInfo ?? empId} with loan type '{loanName}'");
                            continue;
                        }

                        // ✅ Find the installment that matches the provided date
                        // Compare using Date component only to avoid timezone issues
                        var installment = await _dbContext.LoanInstallments
                            .Where(li =>
                                li.LoanMainId == loanMain.Id &&
                                !li.IsDelete &&
                                li.InstallmentStartDate.Date <= haltDate.Date &&
                                li.InstallmentEndDate.Date >= haltDate.Date)
                            .OrderBy(li => li.InstallmentNumber)
                            .FirstOrDefaultAsync();

                        if (installment == null)
                        {
                            result.FailedCount++;
                            var empInfo = await _dbContext.Employees
                                .Where(e => e.Id == empId)
                                .Select(e => e.EmployeeCode + " - " + e.FirstName + " " + e.LastName)
                                .FirstOrDefaultAsync();
                            result.Messages.Add($"No installment found for {empInfo ?? empId} with date {haltDate:dd MMM yyyy}");
                            continue;
                        }

                        // Check if a pending loan halt request already exists for this loan
                        var existingHalt = await _dbContext.LoanHalts
                            .FirstOrDefaultAsync(lh =>
                                lh.LoanMainId == loanMain.Id &&
                                lh.Status == Status.Pending &&
                                !lh.IsDelete);

                        if (existingHalt != null)
                        {
                            result.FailedCount++;
                            var empInfo = await _dbContext.Employees
                                .Where(e => e.Id == empId)
                                .Select(e => e.EmployeeCode + " - " + e.FirstName + " " + e.LastName)
                                .FirstOrDefaultAsync();
                            result.Messages.Add($"A pending loan halt request already exists for {empInfo ?? empId}");
                            continue;
                        }

                        // ✅ Create loan halt request with proper UTC timestamp
                        var loanHalt = new LoanHalt
                        {
                            Id = Guid.NewGuid().ToString(),
                            EmpId = empId,
                            LoanMainId = loanMain.Id,
                            LoanInstallmentId = installment.Id, // ✅ Set the installment ID
                            DocType = null,
                            DocPath = null,
                            Remarks = null,
                            Status = Status.Pending,
                            CompanyId = companyId,
                            DateAdded = DateTime.UtcNow, // ✅ Already UTC
                            IsDelete = false
                        };

                        createdHalts.Add(loanHalt);
                        result.CreatedCount++;

                        var employee = await _dbContext.Employees
                            .Where(e => e.Id == empId)
                            .Select(e => e.EmployeeCode + " - " + e.FirstName + " " + e.LastName)
                            .FirstOrDefaultAsync();

                        result.Messages.Add($"Loan halt request created for {employee ?? empId} (Installment #{installment.InstallmentNumber})");
                    }
                    catch (Exception ex)
                    {
                        result.FailedCount++;
                        result.Messages.Add($"Failed for employee {empId}: {ex.Message}");
                    }
                }

                if (createdHalts.Any())
                {
                    await _dbContext.LoanHalts.AddRangeAsync(createdHalts);
                    await _dbContext.SaveChangesAsync();
                }

                result.Success = result.CreatedCount > 0;
                result.Message = result.Success
                    ? $"Successfully created {result.CreatedCount} loan halt request(s)."
                    : "Failed to create any loan halt requests.";

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating loan halt requests: {ex.Message}");
            }
        }

        public async Task<bool> CheckDefaultLoanExistsAsync(string companyId, CancellationToken cancellationToken)
        {
            try
            {
                var defaultLoanExists = await _dbContext.LoanSetups
                    .AnyAsync(l =>
                        l.CompanyId == companyId &&
                        !l.IsDelete &&
                        l.LoanType == "Employee Welfare Loan",
                        cancellationToken);

                return defaultLoanExists;
            }
            catch (Exception ex)
            {
                // Log exception if needed
                return false;
            }
        }
    }
}
