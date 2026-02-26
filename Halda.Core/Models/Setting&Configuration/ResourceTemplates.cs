using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Variable
{
    public class ResourceTemplates : BaseModel
    {
        public string? ResourceName { get; set; }
        public string? Description { get; set; }
        public string? OnboardingTask { get; set; }
        public string? DocumentFilePath { get; set; }
        public string? DesignationId { get; set; }
        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }
    }


    public class ResourceTemplateDto
    {
        public string? Id { get; set; }
        public string? ResourceName { get; set; }
        public string? Description { get; set; }
        public string? OnboardingTask { get; set; }
        public IFormFile? File { get; set; }  // For file upload
        public string? DocumentFilePath { get; set; }  // To store the file path after uploading
        public string? DesignationId { get; set; }

    }


    public class DesignationResourceTemplateViewModel
    {
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public List<ResourceTemplateViewModel> ResourceTemplates { get; set; }
    }


    public class ResourceTemplateViewModel
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public string ResourceName { get; set; }
        public string Description { get; set; }
        public string OnboardingTask { get; set; }
        public string DocumentFilePath { get; set; }
    }

    public class ResourceViewModel
    {
        public string? Id { get; set; }
        public string? ResourceName { get; set; }
        public string? Description { get; set; }
        public string? OnboardingTask { get; set; }
        public string? DocumentFilePath { get; set; }
        public string? DesignationId { get; set; }
        public string? DesignationName { get; set; }
    }

}
