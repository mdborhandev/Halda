// Create this class in a suitable location in your project
using Halda.Core.Enums;

public class FinalSettlementTemplateViewModel
{
    public string DesignationId { get; set; }
    public int ComponentType { get; set; } // 0 for Addition, 1 for Deduction
    public List<TemplateComponentViewModel> Components { get; set; }
}

public class TemplateComponentViewModel
{
    public string Type { get; set; } // This is the component ID
    public CalculationViewModel Calculation { get; set; }
}

public class CalculationViewModel
{
    public string ComponentId { get; set; }
    public string Operator { get; set; }
    public string CustomValue { get; set; }

    public override string ToString()
    {
        // Format the calculation as a string (e.g., "BasicSalary * 10")
        if (string.IsNullOrEmpty(ComponentId) || string.IsNullOrEmpty(Operator) || string.IsNullOrEmpty(CustomValue))
        {
            return "";
        }

        return $"{ComponentId} {Operator} {CustomValue}";
    }
}

public class TemplateListViewModel
{
    public string DesignationId { get; set; }
    public string DesignationName { get; set; }
    public SettlementTemplateType TemplateType { get; set; }
    public List<TemplateComponentDetailViewModel> Components { get; set; }
}

public class TemplateComponentDetailViewModel
{
    public string SalaryComponentId { get; set; }
    public string SalaryComponentName { get; set; }
    public string Calculation { get; set; }
}

public class FinalSettlementTemplateRequestViewModel
{
    public string TemplateName { get; set; }
    public List<FinalSettlementComponentViewModel> AdditionComponents { get; set; }
    public List<FinalSettlementComponentViewModel> DeductionComponents { get; set; }
}

public class FinalSettlementComponentViewModel
{
    public string ComponentId { get; set; }
    public double? FixedAmount { get; set; }
    public string Formula { get; set; }
}


// ViewModel for the POST request
public class AssignEmployeesViewModel
{
    public string TemplateName { get; set; }
    public List<string> EmployeeIds { get; set; }
    public Dictionary<string, string> ComponentValues { get; set; } // Component ID -> Calculated value
}


public class BulkDownloadRequest
{
    public List<string> FileUrls { get; set; }
}

public class TemplateInfoViewModel
{
    public string TemplateName { get; set; }
    public string Purpose { get; set; }
    public string EffectiveDate { get; set; }
    public bool IsActive { get; set; }
    public string Remarks { get; set; }
    public string Attachments { get; set; } // Added for file paths
}