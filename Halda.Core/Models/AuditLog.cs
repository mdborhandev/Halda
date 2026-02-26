using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Audit
{
    [Table("AuditLog")]
    public class AuditLog :BaseModel
    {
                          
           
        public string? UserId { get; set; }

                   
        public string? Action { get; set; }

                   
        public string? TableName { get; set; }

                    
        public DateTime? ChangedAt { get; set; }

                    
        public string? OldValues { get; set; }

                    
        public string? NewValues { get; set; }

                 
        public string? ChangedColumns { get; set; }

                      
        public string? Username { get; set; }
    }
}

