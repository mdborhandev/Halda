using System;
using System.Collections.Generic;

namespace Halda.Core.DTO.Process
{
    public class ManualSalaryProcessRequestDTO
    {
        public List<string> EmployeeIds { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<EditedRowDTO> EditedRows { get; set; }
    }

    public class EditedRowDTO
    {
        public string EmployeeId { get; set; }
        public List<EditedFieldDTO> EditedFields { get; set; }
    }

    public class EditedFieldDTO
    {
        public string FieldName { get; set; }
        public string NewValue { get; set; }
    }
}