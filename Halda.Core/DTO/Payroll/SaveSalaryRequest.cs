namespace Halda.Core.DTO.Payroll
{
    public class SaveSalaryRequest
    {
        public string EmployeeId { get; set; }
        public string TemplateId { get; set; }
        public double Base { get; set; }
        public List<ComponentValue> Components { get; set; }
        public double Final { get; set; }
        public DateOnly? EffectiveDate { get;set;}=DateOnly.FromDateTime(DateTime.Now);
    }

    public class ComponentValue
    {
        public string Id { get; set; }
        public string Column { get; set; }
        public double Value { get; set; }
    }

    public class BatchSalaryRequest
    {
        public string TemplateId { get; set; }
        public DateOnly EffectiveDate { get; set; }
        public List<EmployeeSalaryData> Employees { get; set; }
    }

    public class EmployeeSalaryData
    {
        public string EmployeeId { get; set; }
        public double Base { get; set; }
        public double Final { get; set; }
        public List<ComponentValue> Components { get; set; }
    }

   

    public class EmployeeSalaryResult
    {
        public string EmployeeId { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }



}
