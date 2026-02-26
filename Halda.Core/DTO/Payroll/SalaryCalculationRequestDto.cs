namespace Halda.Core.DTO.Payroll
{
    public class SalaryCalculationRequest
    {
        public string EmployeeId { get; set; }
        public double BaseValue { get; set; }
        public List<ComponentCalculation> Components { get; set; }
        public List<FixedComponent> FixedComponents { get; set; }
    }

    public class ComponentCalculation
    {
        public string Column { get; set; }
        public string Formula { get; set; }
        public string ColumnFormula { get; set; }
    }

    public class FixedComponent
    {
        public string Column { get; set; }
        public double Value { get; set; }
        public string ComponentId { get; set; }
    }





}
