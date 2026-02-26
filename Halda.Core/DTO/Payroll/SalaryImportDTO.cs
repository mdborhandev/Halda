using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class SalaryImportDTO
    {
        public class SalaryImportRequest
        {
            public string EffectiveDate { get; set; }
            public bool UpdateExisting { get; set; }
            public List<SalaryImportEmployee> Employees { get; set; } = new List<SalaryImportEmployee>();
        }

        public class SalaryImportEmployee
        {
            public string EmployeeId { get; set; }
            public string EmployeeCode { get; set; }
            public double BaseAmount { get; set; }
            public string BaseComponentColumn { get; set; } // Add this property
            public List<SalaryImportComponent> Components { get; set; }
        }

        public class SalaryImportComponent
        {
            public string ComponentId { get; set; }
            public string ColumnName { get; set; }
            public double Value { get; set; }
        }

        public class SalaryImportResult
        {
            public int SuccessCount { get; set; }
            public int FailedCount { get; set; }
            public int UpdatedCount { get; set; }
            public int CreatedCount { get; set; }
            public List<FailedImportRecord> FailedRecords { get; set; } = new List<FailedImportRecord>();
        }

        public class FailedImportRecord
        {
            public int RowNumber { get; set; }
            public string EmployeeCode { get; set; }
            public string Error { get; set; }
        }

        public class FileColumnMapping
        {
            public string FileColumn { get; set; }
            public string MappedTo { get; set; } // "EmployeeCode" or component ID
            public string SampleValue { get; set; }
            public string DataType { get; set; }
        }
    }
}
