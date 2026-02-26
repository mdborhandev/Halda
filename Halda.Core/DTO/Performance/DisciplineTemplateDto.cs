using Microsoft.AspNetCore.Http;

using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Performance;

public class DisciplineTemplateDto
{
    public string? Id { get; set; }
    public string DesignationID { get; set; }
    public string DisciplineName { get; set; }
    [Range(0, 100)]
    public decimal? Weightage { get; set; }
    public string? AppraisalCycleID { get; set; }
    public string? AdminDocument { get; set; }
    public string? AdminExpectation { get; set; }

    public IFormFile? DocumentFile { get; set; }
}
public class DesignationDisiciplineTemplateViewModel
{
    public string DesignationID { get; set; }
    public string DesignationName { get; set; }
    public List<DisciplineTemplateViewModel> DisciplineTemplates { get; set; }
}
public class DisciplineTemplateViewModel
{
    public string Id { get; set; }
    [Required(ErrorMessage = "Designation is required.")]
    public string DesignationID { get; set; }
    public string DesignationName { get; set; }
    public string DisciplineName { get; set; }
    public decimal  Weightage { get; set; }
    public string? AppraisalCycleID { get; set; }
    public string AppraisalCycleName { get; set; }
    public string? AdminDocument { get; set; }
    public string? AdminExpectation { get; set; }
    public string? AdminExpectationText { get; set; }


}
public class DisciplineTemplateListDTO
{
    public string? Id { get; set; }
    public string? Name { get; set; }
}
public class SaveDisciplineTemplatesModel
{
    public List<DisciplineTemplateDto> disciplineTemplates { get; set; }
    public string mode { get; set; }
}

