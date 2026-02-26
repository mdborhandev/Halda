using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Learning
{
    public class CertificateViewModel
    {
        public string EmployeeFullName { get; set; }           
        public string EmployeeCode { get; set; }               
        public string EmployeeEmail { get; set; }              
        public string EmployeeDepartment { get; set; }         
        public string EmployeeDesignation { get; set; }        
        public string EmployeePhotoUrl { get; set; }           
        public string CourseTitle { get; set; }                
        public float CourseDuration { get; set; }              
        public string CompletionDateString { get; set; }       

        public string CertificateImageUrl { get; set; }        
    }
}
