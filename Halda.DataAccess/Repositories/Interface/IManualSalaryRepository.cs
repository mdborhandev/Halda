using Halda.Core.Models.Process;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IManualSalaryRepository : IBaseRepository<ManualSalary, string>
    {
        Task<IEnumerable<ManualSalary>> GetManualSalariesByMonthYear(string companyId, int month, int year);
        Task ProcessManualSalaryAsync(
                     string companyId,
                     DateTime fromDate,
                     DateTime toDate,
                     string[] employeeIds,          // keep the same signature you already have
                     string editedRowsJson,
                     CancellationToken cancellationToken = default);
    }
}
